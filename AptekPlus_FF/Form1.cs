#nullable disable
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using Microsoft.Web.WebView2.Core;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows.Forms;
namespace AptekPlus_FF
{
    public partial class Form1 : Form
    {
        string usersFile = Path.Combine(AppContext.BaseDirectory, "users.txt");
        string medsFile = Path.Combine(AppContext.BaseDirectory, "dermanlar.txt");
        string custFile = Path.Combine(AppContext.BaseDirectory, "musteriler.txt");
        string salesFile = Path.Combine(AppContext.BaseDirectory, "satislar.txt");
        string[] branches = { "28 May", "Nərimanov", "Yasamal" };
        string[] titles = { "İdarə paneli", "Dərmanlar", "Satış", "Müştərilər" };
        string[] categories = { "Ağrıkəsici", "Antibiotik", "Vitamin", "Soyuqdəymə", "Həzm sistemi", "Allergiya", "Digər" };
        string[] saleReasons = { "Adi satış", "Reseptli", "Xroniki müalicə", "Təcili" };
        List<UserAccount> users = new List<UserAccount>();
        List<Medicine> medicines = new List<Medicine>();
        List<Customer> customers = new List<Customer>();
        List<Sale> sales = new List<Sale>();
        List<CartItem> cart = new List<CartItem>();
        List<Customer> saleCustomers = new List<Customer>();
        List<KeyValuePair<string, decimal>> chartData = new List<KeyValuePair<string, decimal>>();
        UserAccount currentAccount = null;
        string adminBranchFilter = "Hamısı";
        Panel[] pages = new Panel[0];
        Button[] navButtons = new Button[0];
        bool loading = false;
        int selMedId = -1;
        int selCustId = -1;
        public Form1()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            pages = new[] { pnlDash, pnlMeds, pnlSales, pnlCust };
            navButtons = new[] { btnNavDash, btnNavMeds, btnNavSales, btnNavCust };
            LoadAllData();
            ApplyTheme();
            WireEvents();
            ShowLogin();
            Shown += (s, e) => FitToScreen();
        }
        int S(int v) => (int)Math.Round(v * DeviceDpi / 96.0);
        string Money(decimal v) => v.ToString("N2", CultureInfo.InvariantCulture) + " ₼";
        void Warn(string t) => MessageBox.Show(t, "Diqqət", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        void Info(string t) => MessageBox.Show(t, "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
        bool Confirm(string t) => MessageBox.Show(t, "Təsdiq", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        bool IsAdmin() => currentAccount != null && currentAccount.Role == "Admin";
        string ActiveBranchScope()
        {
            if (currentAccount == null) return branches[0];
            return IsAdmin() ? adminBranchFilter : currentAccount.Branch;
        }
        bool MatchesBranch(string itemBranch)
        {
            string scope = ActiveBranchScope();
            return scope == "Hamısı" || string.Equals(itemBranch, scope, StringComparison.OrdinalIgnoreCase);
        }
        string StatusOf(Medicine m)
        {
            if (m.Expiry.Date < DateTime.Today) return "Vaxtı keçib";
            if (m.Stock <= 0) return "Bitib";
            if ((m.Expiry.Date - DateTime.Today).TotalDays <= 30) return "Müddəti bitir";
            if (m.Stock <= m.MinStock) return "Az qalıb";
            return "Normal";
        }
        Color StatusColor(string s)
        {
            if (s == "Normal") return Clr.Success;
            if (s == "Az qalıb" || s == "Müddəti bitir") return Clr.Warning;
            return Clr.Danger;
        }
        // ===================== Fayllar =====================
        void LoadAllData()
        {
            LoadUsers();
            LoadMedicines();
            LoadCustomers();
            LoadSales();
            if (medicines.Count == 0)
            {
                SeedData();
                SaveAllData();
            }
        }
        void SaveAllData()
        {
            SaveUsers();
            SaveMedicines();
            SaveCustomers();
            SaveSales();
        }
        void LoadUsers()
        {
            users.Clear();
            if (File.Exists(usersFile))
            {
                foreach (string line in File.ReadAllLines(usersFile))
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    string[] p = line.Split('|');
                    if (p.Length < 5) continue;
                    users.Add(new UserAccount { Username = p[0], Password = p[1], FullName = p[2], Role = p[3], Branch = p[4] });
                }
            }
            if (!users.Any(u => u.Username.Equals("admin", StringComparison.OrdinalIgnoreCase)))
            {
                users.Insert(0, new UserAccount { Username = "admin", Password = "1234", FullName = "Administrator", Role = "Admin", Branch = "Hamısı" });
                SaveUsers();
            }
        }
        void SaveUsers() => File.WriteAllLines(usersFile, users.Select(u => $"{u.Username}|{u.Password}|{u.FullName}|{u.Role}|{u.Branch}"));
        void LoadMedicines()
        {
            medicines.Clear();
            if (!File.Exists(medsFile)) return;
            foreach (string line in File.ReadAllLines(medsFile))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                string[] p = line.Split('|');
                if (p.Length < 9) continue;
                medicines.Add(new Medicine
                {
                    Id = int.Parse(p[0]),
                    Branch = p[1],
                    Name = p[2],
                    Category = p[3],
                    Manufacturer = p[4],
                    Price = decimal.Parse(p[5], CultureInfo.InvariantCulture),
                    Stock = int.Parse(p[6]),
                    MinStock = int.Parse(p[7]),
                    Expiry = DateTime.Parse(p[8])
                });
            }
        }
        void SaveMedicines() => File.WriteAllLines(medsFile, medicines.Select(m =>
            $"{m.Id}|{m.Branch}|{m.Name}|{m.Category}|{m.Manufacturer}|{m.Price.ToString(CultureInfo.InvariantCulture)}|{m.Stock}|{m.MinStock}|{m.Expiry:yyyy-MM-dd}"));
        void LoadCustomers()
        {
            customers.Clear();
            if (!File.Exists(custFile)) return;
            foreach (string line in File.ReadAllLines(custFile))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                string[] p = line.Split('|');
                if (p.Length < 5) continue;
                customers.Add(new Customer { Id = int.Parse(p[0]), Branch = p[1], FullName = p[2], Phone = p[3], Registered = DateTime.Parse(p[4]) });
            }
        }
        void SaveCustomers() => File.WriteAllLines(custFile, customers.Select(c =>
            $"{c.Id}|{c.Branch}|{c.FullName}|{c.Phone}|{c.Registered:yyyy-MM-dd}"));
        void LoadSales()
        {
            sales.Clear();
            if (!File.Exists(salesFile)) return;
            foreach (string line in File.ReadAllLines(salesFile))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                string[] p = line.Split('|');
                if (p.Length < 8) continue;
                Sale s = new Sale
                {
                    Id = int.Parse(p[0]),
                    Branch = p[1],
                    Date = DateTime.Parse(p[2]),
                    CustomerId = p[3] == "" ? (int?)null : int.Parse(p[3]),
                    CustomerName = p[4],
                    Pharmacist = p[5],
                    Reason = p[6],
                    Total = decimal.Parse(p[7], CultureInfo.InvariantCulture)
                };
                string itemsRaw = "";
                if (p.Length >= 12)
                {
                    s.PaymentMethod = string.IsNullOrWhiteSpace(p[8]) ? "Nağd" : p[8];
                    s.PaidAmount = decimal.Parse(p[9], CultureInfo.InvariantCulture);
                    s.ChangeAmount = decimal.Parse(p[10], CultureInfo.InvariantCulture);
                    itemsRaw = p[11];
                }
                else if (p.Length >= 9)
                {
                    s.PaymentMethod = "Nağd";
                    s.PaidAmount = s.Total;
                    s.ChangeAmount = 0;
                    itemsRaw = p[8];
                }
                if (!string.IsNullOrWhiteSpace(itemsRaw))
                {
                    foreach (string raw in itemsRaw.Split(';'))
                    {
                        string[] ip = raw.Split('~');
                        if (ip.Length < 4) continue;
                        s.Items.Add(new SaleItem { MedicineId = int.Parse(ip[0]), MedicineName = ip[1], Qty = int.Parse(ip[2]), UnitPrice = decimal.Parse(ip[3], CultureInfo.InvariantCulture) });
                    }
                }
                sales.Add(s);
            }
        }
        void SaveSales()
        {
            List<string> lines = new List<string>();
            foreach (Sale s in sales)
            {
                string cid = s.CustomerId.HasValue ? s.CustomerId.Value.ToString() : "";
                string items = string.Join(";", s.Items.Select(it => $"{it.MedicineId}~{it.MedicineName}~{it.Qty}~{it.UnitPrice.ToString(CultureInfo.InvariantCulture)}"));
                lines.Add($"{s.Id}|{s.Branch}|{s.Date:yyyy-MM-dd HH:mm}|{cid}|{s.CustomerName}|{s.Pharmacist}|{s.Reason}|{s.Total.ToString(CultureInfo.InvariantCulture)}|{s.PaymentMethod}|{s.PaidAmount.ToString(CultureInfo.InvariantCulture)}|{s.ChangeAmount.ToString(CultureInfo.InvariantCulture)}|{items}");
            }
            File.WriteAllLines(salesFile, lines);
        }
        void SeedData()
        {
            DateTime t = DateTime.Today;
            object[][] baseMeds =
            {
                new object[] { "Paracetamol 500 mq", "Ağrıkəsici", "Azerfarm", 1.20m, 140, 20, 540 },
                new object[] { "Ibuprofen 400 mq", "Ağrıkəsici", "Sandoz", 3.80m, 85, 15, 420 },
                new object[] { "Nurofen Forte", "Ağrıkəsici", "Reckitt", 7.50m, 6, 10, 300 },
                new object[] { "Amoksisillin 500 mq", "Antibiotik", "Hemofarm", 6.40m, 45, 15, 250 },
                new object[] { "Vitamin C 1000 mq", "Vitamin", "Bayer", 9.80m, 75, 20, 600 },
                new object[] { "Kalsium D3", "Vitamin", "Nycomed", 14.20m, 4, 10, 520 },
                new object[] { "Coldrex", "Soyuqdəymə", "GSK", 5.40m, 0, 10, 380 },
                new object[] { "Tera-Flu", "Soyuqdəymə", "Novartis", 4.80m, 52, 15, -5 }
            };
            int mid = 1;
            foreach (string br in branches)
                foreach (object[] x in baseMeds)
                    medicines.Add(new Medicine { Id = mid++, Branch = br, Name = (string)x[0], Category = (string)x[1], Manufacturer = (string)x[2], Price = (decimal)x[3], Stock = (int)x[4], MinStock = (int)x[5], Expiry = t.AddDays((int)x[6]) });
            customers.Add(new Customer { Id = 1, Branch = "28 May", FullName = "Elnur Məmmədov", Phone = "050 123 45 67", Registered = t.AddDays(-40) });
            customers.Add(new Customer { Id = 2, Branch = "Nərimanov", FullName = "Aysel Həsənova", Phone = "055 234 56 78", Registered = t.AddDays(-30) });
            customers.Add(new Customer { Id = 3, Branch = "Yasamal", FullName = "Rəşad Quliyev", Phone = "070 345 67 89", Registered = t.AddDays(-20) });
            Random rnd = new Random(7);
            int sid = 1;
            foreach (string br in branches)
            {
                List<Medicine> brMeds = medicines.Where(m => m.Branch == br).ToList();
                for (int d = 6; d >= 0; d--)
                {
                    Medicine m = brMeds[rnd.Next(brMeds.Count)];
                    int qty = rnd.Next(1, 4);
                    decimal total = qty * m.Price;
                    sales.Add(new Sale
                    {
                        Id = sid++,
                        Branch = br,
                        Date = t.AddDays(-d).AddHours(10 + rnd.Next(0, 8)),
                        CustomerName = "Anonim müştəri",
                        Pharmacist = "Əczaçı (" + br + ")",
                        Reason = saleReasons[rnd.Next(saleReasons.Length)],
                        Total = total,
                        PaymentMethod = rnd.Next(2) == 0 ? "Nağd" : "Kart",
                        PaidAmount = total,
                        ChangeAmount = 0,
                        Items = new List<SaleItem> { new SaleItem { MedicineId = m.Id, MedicineName = m.Name, Qty = qty, UnitPrice = m.Price } }
                    });
                }
            }
        }
        // ===================== Dizayn =====================
        void ApplyTheme()
        {
            lblLoginHint.Visible = false;
            foreach (Button b in navButtons)
            {
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 0;
                b.FlatAppearance.MouseOverBackColor = Clr.SidebarHover;
                b.FlatAppearance.MouseDownBackColor = Clr.SidebarHover;
                b.Cursor = Cursors.Hand;
                b.TextAlign = ContentAlignment.MiddleLeft;
                b.Padding = new Padding(S(22), 0, 0, 0);
            }
            foreach (Button hb in new[] { btnOpenHistory, btnOpenUsers })
            {
                hb.FlatStyle = FlatStyle.Flat;
                hb.FlatAppearance.BorderColor = Clr.Border;
                hb.BackColor = Clr.Soft;
                hb.ForeColor = Clr.Text;
                hb.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
                hb.Cursor = Cursors.Hand;
            }
            Btn(btnLogout, Clr.SidebarHover, Clr.Danger);
            Btn(btnLogin, Clr.Primary, Clr.PrimaryDark); btnLogin.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            Btn(btnRegSubmit, Clr.Primary, Clr.PrimaryDark); btnRegSubmit.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
            Btn(btnMedAdd, Clr.Primary, Clr.PrimaryDark);
            Btn(btnMedUpdate, Clr.Info, Color.FromArgb(37, 99, 235));
            Btn(btnMedDelete, Clr.Danger, Clr.DangerDark);
            Btn(btnMedClear, Clr.Gray, Clr.GrayDark);
            Btn(btnCustAdd, Clr.Primary, Clr.PrimaryDark);
            Btn(btnCustUpdate, Clr.Info, Color.FromArgb(37, 99, 235));
            Btn(btnCustDelete, Clr.Danger, Clr.DangerDark);
            Btn(btnCustClear, Clr.Gray, Clr.GrayDark);
            Btn(btnAddCart, Clr.Primary, Clr.PrimaryDark);
            Btn(btnRemoveCart, Clr.Danger, Clr.DangerDark);
            Btn(btnClearCart, Clr.Gray, Clr.GrayDark);
            Btn(btnCheckout, Clr.Success, Clr.SuccessDark);
            btnCheckout.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            btnCheckout.TextAlign = ContentAlignment.MiddleCenter;
            btnCheckout.Padding = Padding.Empty;
            Card[] cards = { cardStat1, cardStat2, cardStat3, cardStat4 };
            Color[] accents = { Clr.Primary, Clr.Info, Clr.Warning, Clr.Danger };
            for (int i = 0; i < 4; i++)
            {
                int k = i;
                cards[k].Paint += (s, e) => { using (SolidBrush b = new SolidBrush(accents[k])) e.Graphics.FillRectangle(b, 0, 18, 5, cards[k].Height - 36); };
            }
            cardStat1.Cursor = lblStatT1.Cursor = lblStatV1.Cursor = Cursors.Hand;
            StyleGrid(dgvAlerts); AddCols(dgvAlerts, "Dərman", "Vəziyyət", "Stok"); ColorStatus(dgvAlerts, 1);
            StyleGrid(dgvMeds); AddCols(dgvMeds, "Dərman adı", "Filial", "Kateqoriya", "İstehsalçı", "Qiymət", "Stok", "Son tarix", "Status"); ColorStatus(dgvMeds, 7);
            StyleGrid(dgvSaleMeds); AddCols(dgvSaleMeds, "Dərman", "Qiymət", "Stok");
            StyleGrid(dgvCart); AddCols(dgvCart, "Dərman", "Say", "Qiymət", "Cəm");
            StyleGrid(dgvCust); AddCols(dgvCust, "Ad Soyad", "Filial", "Telefon", "Qeydiyyat", "Alış sayı", "Məbləğ");
            cmbMedCat.Items.AddRange(categories); cmbMedCat.SelectedIndex = 0;
            cmbRegBranch.Items.AddRange(branches); cmbRegBranch.SelectedIndex = 0;
            cmbAdminBranch.Items.Add("Hamısı"); cmbAdminBranch.Items.AddRange(branches); cmbAdminBranch.SelectedIndex = 0;
            DB(pnlLoginLeft); DB(pnlChart);
            lblSaleTotal.ForeColor = Clr.PrimaryDark;
            txtPass.PlaceholderText = "••••";
            txtUser.PlaceholderText = "İstifadəçi adı";
            txtMedSearch.PlaceholderText = "🔍  Dərman və ya istehsalçı axtar...";
            txtSaleSearch.PlaceholderText = "🔍  Dərman axtar...";
            txtCustSearch.PlaceholderText = "🔍  Ad və ya telefon axtar...";
        }
        void Btn(RoundButton b, Color normal, Color hover) { b.Normal = normal; b.HoverColor = hover; b.Invalidate(); }
        void DB(Control c) => typeof(Control).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)?.SetValue(c, true, null);
        void StyleGrid(DataGridView g)
        {
            DB(g);
            g.BorderStyle = BorderStyle.None; g.BackgroundColor = Color.White;
            g.EnableHeadersVisualStyles = false; g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersDefaultCellStyle.BackColor = Clr.Soft; g.ColumnHeadersDefaultCellStyle.ForeColor = Clr.Muted;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Clr.Soft; g.ColumnHeadersDefaultCellStyle.SelectionForeColor = Clr.Muted;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(S(8), 0, S(8), 0);
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing; g.ColumnHeadersHeight = S(42);
            g.RowHeadersVisible = false; g.AllowUserToAddRows = false; g.AllowUserToDeleteRows = false; g.AllowUserToResizeRows = false;
            g.ReadOnly = true; g.SelectionMode = DataGridViewSelectionMode.FullRowSelect; g.MultiSelect = false; g.RowTemplate.Height = S(40);
            g.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f); g.DefaultCellStyle.ForeColor = Clr.Text; g.DefaultCellStyle.BackColor = Color.White;
            g.DefaultCellStyle.SelectionBackColor = Clr.PrimaryLight; g.DefaultCellStyle.SelectionForeColor = Clr.Text;
            g.DefaultCellStyle.Padding = new Padding(S(8), 0, S(8), 0);
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal; g.GridColor = Clr.Border;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        void AddCols(DataGridView g, params string[] heads)
        {
            foreach (string h in heads) g.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = h, SortMode = DataGridViewColumnSortMode.NotSortable });
        }
        void ColorStatus(DataGridView g, int col)
        {
            g.CellFormatting += (s, e) =>
            {
                if (e.ColumnIndex == col && e.Value is string v)
                {
                    e.CellStyle.ForeColor = StatusColor(v);
                    e.CellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
                }
            };
        }
        // ===================== Hadisələr =====================
        void WireEvents()
        {
            btnNavDash.Click += (s, e) => ShowPage(0);
            btnNavMeds.Click += (s, e) => ShowPage(1);
            btnNavSales.Click += (s, e) => ShowPage(2);
            btnNavCust.Click += (s, e) => ShowPage(3);
            btnLogout.Click += (s, e) => ShowLogin();
            btnLogin.Click += (s, e) => DoLogin();
            btnOpenRegister.Click += (s, e) => ShowRegisterMode();
            btnBackToLogin.Click += (s, e) => ShowLoginMode();
            btnRegSubmit.Click += (s, e) => DoRegister();
            btnOpenHistory.Click += (s, e) => ShowSalesHistory();
            btnOpenUsers.Click += (s, e) => ShowUsersDialog();
            cmbAdminBranch.SelectedIndexChanged += (s, e) => { adminBranchFilter = cmbAdminBranch.SelectedItem.ToString(); RefreshDash(); };
            cardStat1.Click += (s, e) => ShowSalesHistory();
            lblStatT1.Click += (s, e) => ShowSalesHistory();
            lblStatV1.Click += (s, e) => ShowSalesHistory();
            pnlLoginLeft.Paint += LoginLeft_Paint;
            pnlLoginLeft.Resize += (s, e) => pnlLoginLeft.Invalidate();
            pnlLoginRight.Resize += (s, e) => CenterLoginBox();
            pnlChart.Paint += Chart_Paint;
            pnlDash.Resize += (s, e) => LayoutDash();
            pnlSales.Resize += (s, e) => LayoutSales();
            txtMedSearch.TextChanged += (s, e) => LoadMeds();
            dgvMeds.SelectionChanged += (s, e) => MedSelected();
            btnMedAdd.Click += (s, e) => MedAdd();
            btnMedUpdate.Click += (s, e) => MedUpdate();
            btnMedDelete.Click += (s, e) => MedDelete();
            btnMedClear.Click += (s, e) => ClearMed();
            txtSaleSearch.TextChanged += (s, e) => LoadSaleMeds();
            btnAddCart.Click += (s, e) => AddToCart();
            dgvSaleMeds.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) AddToCart(); };
            btnRemoveCart.Click += (s, e) => { if (dgvCart.CurrentRow != null && dgvCart.CurrentRow.Index < cart.Count) { cart.RemoveAt(dgvCart.CurrentRow.Index); RefreshCart(); } };
            btnClearCart.Click += (s, e) => { cart.Clear(); RefreshCart(); };
            btnCheckout.Click += (s, e) => Checkout();
            txtCustSearch.TextChanged += (s, e) => LoadCust();
            dgvCust.SelectionChanged += (s, e) => CustSelected();
            btnCustAdd.Click += (s, e) => CustAdd();
            btnCustUpdate.Click += (s, e) => CustUpdate();
            btnCustDelete.Click += (s, e) => CustDelete();
            btnCustClear.Click += (s, e) => ClearCust();
        }
        // ===================== Giriş / Qeydiyyat =====================
        void ShowLogin()
        {
            currentAccount = null;
            cart.Clear();
            pnlLogin.Visible = true;
            pnlLogin.BringToFront();
            txtPass.Clear();
            lblLoginError.Text = "";
            ShowLoginMode();
            CenterLoginBox();
            txtUser.Focus();
        }
        void ShowLoginMode()
        {
            lblLoginTitle.Text = "Xoş gəlmisiniz 👋";
            lblLoginSub.Text = "Davam etmək üçün hesabınıza daxil olun";
            pnlRegisterForm.Visible = false;
            pnlLoginForm.Visible = true;
            AcceptButton = btnLogin;
        }
        void ShowRegisterMode()
        {
            lblLoginTitle.Text = "İşçi qeydiyyatı 📝";
            lblLoginSub.Text = "Yeni işçi hesabı yaradın və filial seçin";
            pnlLoginForm.Visible = false;
            pnlRegisterForm.Visible = true;
            AcceptButton = btnRegSubmit;
            txtRegName.Focus();
        }
        void DoRegister()
        {
            string fn = txtRegName.Text.Trim();
            string un = txtRegUser.Text.Trim().ToLowerInvariant();
            string pw = txtRegPass.Text.Trim();
            string br = cmbRegBranch.SelectedItem.ToString();
            if (fn == "" || un == "" || pw == "") { Warn("Bütün xanaları doldurun."); return; }
            if (un == "admin" || users.Any(u => u.Username.ToLowerInvariant() == un)) { Warn("Bu istifadəçi adı artıq mövcuddur."); return; }
            users.Add(new UserAccount { FullName = fn, Username = un, Password = pw, Role = "Worker", Branch = br });
            SaveUsers();
            Info("Qeydiyyat tamamlandı. İndi daxil ola bilərsiniz.");
            txtRegName.Clear(); txtRegUser.Clear(); txtRegPass.Clear();
            txtUser.Text = un;
            ShowLoginMode();
            txtPass.Focus();
        }
        void DoLogin()
        {
            string u = txtUser.Text.Trim().ToLowerInvariant();
            string p = txtPass.Text;
            UserAccount acc = users.FirstOrDefault(x => x.Username.ToLowerInvariant() == u && x.Password == p);
            if (acc == null) { lblLoginError.Text = "İstifadəçi adı və ya şifrə yanlışdır."; return; }
            currentAccount = acc;
            adminBranchFilter = "Hamısı";
            cmbAdminBranch.SelectedIndex = 0;
            pnlLogin.Visible = false;
            AcceptButton = null;
            bool admin = IsAdmin();
            btnNavSales.Visible = !admin;
            btnNavCust.Visible = !admin;
            btnOpenUsers.Visible = admin;
            cmbAdminBranch.Visible = admin;
            btnNavMeds.Text = admin ? "💊    Anbar (Bütün filiallar)" : "💊    Dərmanlar";
            ShowPage(0);
        }
        void ShowUsersDialog()
        {
            Form f = new Form { Text = "Qeydiyyatlı işçilər və filiallar", Size = new Size(650, 380), StartPosition = FormStartPosition.CenterParent, BackColor = Clr.Bg };
            DataGridView g = new DataGridView { Dock = DockStyle.Fill };
            StyleGrid(g); AddCols(g, "Ad Soyad", "İstifadəçi adı", "Rol", "Filial");
            foreach (UserAccount u in users) g.Rows.Add(u.FullName, u.Username, u.Role == "Admin" ? "Administrator" : "İşçi", u.Branch);
            f.Controls.Add(g); f.ShowDialog(this);
        }
        void ShowSalesHistory()
        {
            Form f = new Form { Text = "Satış tarixçəsi", Size = new Size(980, 560), StartPosition = FormStartPosition.CenterParent, BackColor = Clr.Bg };
            Label lblTop = new Label { Text = "Satış siyahısı (kimə, nə qədər, nə üçün, ödəniş üsulu, filial və satıcı)", Dock = DockStyle.Top, Height = 34, Font = new Font("Segoe UI", 10.5f, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(12, 0, 0, 0) };
            DataGridView dgvSales = new DataGridView { Dock = DockStyle.Top, Height = 240 };
            Label lblBottom = new Label { Text = "Seçilmiş satışda satılan məhsullar", Dock = DockStyle.Top, Height = 34, Font = new Font("Segoe UI", 10.5f, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(12, 0, 0, 0) };
            DataGridView dgvItems = new DataGridView { Dock = DockStyle.Fill };
            StyleGrid(dgvSales); AddCols(dgvSales, "№", "Filial", "Tarix", "Müştəri", "Səbəb", "Ödəniş", "Satıcı", "Yekun");
            StyleGrid(dgvItems); AddCols(dgvItems, "Dərman adı", "Say", "Vahid qiymət", "Cəm");
            foreach (Sale s in sales.Where(x => MatchesBranch(x.Branch)).OrderByDescending(x => x.Date))
            {
                int r = dgvSales.Rows.Add(s.Id, s.Branch, s.Date.ToString("dd.MM.yyyy HH:mm"), s.CustomerName, s.Reason, s.PaymentMethod, s.Pharmacist, Money(s.Total));
                dgvSales.Rows[r].Tag = s;
            }
            dgvSales.SelectionChanged += (s, e) =>
            {
                dgvItems.Rows.Clear();
                if (dgvSales.CurrentRow?.Tag is Sale selected)
                    foreach (SaleItem it in selected.Items) dgvItems.Rows.Add(it.MedicineName, it.Qty, Money(it.UnitPrice), Money(it.Qty * it.UnitPrice));
            };
            Panel histBar = new Panel { Dock = DockStyle.Bottom, Height = 60, BackColor = Clr.Bg };
            RoundButton bReceipt = new RoundButton { Text = "🖨  Seçilmiş satışın çekini aç / çap et", Location = new Point(12, 10), Size = new Size(300, 40) };
            Btn(bReceipt, Clr.Primary, Clr.PrimaryDark);
            bReceipt.Click += (s, e) => { if (dgvSales.CurrentRow?.Tag is Sale sel) ShowReceiptDialog(sel); else Warn("Əvvəlcə siyahıdan satış seçin."); };
            dgvSales.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0 && dgvSales.Rows[e.RowIndex].Tag is Sale sel) ShowReceiptDialog(sel); };
            histBar.Controls.Add(bReceipt);
            f.Controls.Add(dgvItems); f.Controls.Add(histBar); f.Controls.Add(lblBottom); f.Controls.Add(dgvSales); f.Controls.Add(lblTop);
            if (dgvSales.Rows.Count > 0) dgvSales.Rows[0].Selected = true;
            f.ShowDialog(this);
        }
        void CenterLoginBox()
        {
            pnlLoginBox.Left = Math.Max(0, (pnlLoginRight.Width - pnlLoginBox.Width) / 2);
            pnlLoginBox.Top = Math.Max(0, (pnlLoginRight.Height - pnlLoginBox.Height) / 2);
        }
        void LoginLeft_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics; Rectangle r = pnlLoginLeft.ClientRectangle;
            if (r.Width < 2 || r.Height < 2) return;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (LinearGradientBrush br = new LinearGradientBrush(r, Clr.PrimaryDark, ColorTranslator.FromHtml("#14B8A6"), 55f)) g.FillRectangle(br, r);
            int x = S(52), y = Math.Max(S(60), r.Height / 2 - S(190));
            g.FillEllipse(Brushes.White, x, y, S(84), S(84));
            using (SolidBrush p = new SolidBrush(Clr.Primary)) { g.FillRectangle(p, x + S(32), y + S(20), S(20), S(44)); g.FillRectangle(p, x + S(20), y + S(32), S(44), S(20)); }
            using (Font f1 = new Font("Segoe UI", 30f, FontStyle.Bold)) TextRenderer.DrawText(g, "AptekPlus", f1, new Point(x - S(4), y + S(100)), Color.White);
            using (Font f2 = new Font("Segoe UI", 11.5f)) TextRenderer.DrawText(g, "Filial üzrə aptek idarəetmə sistemi", f2, new Point(x, y + S(160)), Clr.PrimaryLight);
        }
        void ShowPage(int i)
        {
            if (IsAdmin() && (i == 2 || i == 3)) i = 0;
            for (int j = 0; j < pages.Length; j++)
            {
                pages[j].Visible = j == i;
                navButtons[j].BackColor = j == i ? Clr.Primary : Clr.Sidebar;
                navButtons[j].ForeColor = j == i ? Color.White : Color.FromArgb(203, 213, 225);
                navButtons[j].Font = new Font("Segoe UI", 10.5f, j == i ? FontStyle.Bold : FontStyle.Regular);
            }
            lblTitle.Text = titles[i];
            string br = IsAdmin() ? adminBranchFilter : currentAccount.Branch;
            lblUser.Text = $"👤 {currentAccount.FullName} ({br})   📅 {DateTime.Now:dd.MM.yyyy}";
            if (i == 0) { LayoutDash(); RefreshDash(); }
            else if (i == 1) LoadMeds();
            else if (i == 2) { LayoutSales(); LoadSaleMeds(); LoadSaleCustomers(); RefreshCart(); }
            else if (i == 3) LoadCust();
        }
        // ===================== İdarə paneli =====================
        void LayoutDash()
        {
            int w = pnlDash.ClientSize.Width, h = pnlDash.ClientSize.Height;
            if (w < S(400) || h < S(300)) return;
            int gap = S(16), cw = (w - gap * 3) / 4, ch = S(120), top = S(136);
            Card[] cards = { cardStat1, cardStat2, cardStat3, cardStat4 };
            for (int i = 0; i < 4; i++) cards[i].SetBounds(i * (cw + gap), 0, cw, ch);
            int lw = (int)((w - gap) * 0.6);
            pnlChart.SetBounds(0, top, lw, h - top);
            pnlAlerts.SetBounds(lw + gap, top, w - lw - gap, h - top);
            cmbAdminBranch.Location = new Point(lw - cmbAdminBranch.Width - 16, top + 12);
            cmbAdminBranch.BringToFront();
        }
        void RefreshDash()
        {
            DateTime today = DateTime.Today;
            List<Sale> scSales = sales.Where(s => MatchesBranch(s.Branch)).ToList();
            List<Medicine> scMeds = medicines.Where(m => MatchesBranch(m.Branch)).ToList();
            dgvAlerts.Rows.Clear();
            foreach (Medicine m in scMeds.Where(m => StatusOf(m) != "Normal").OrderBy(m => m.Stock))
                dgvAlerts.Rows.Add(m.Name, StatusOf(m), m.Stock);
            lblStatV1.Text = Money(scSales.Where(s => s.Date.Date == today).Sum(s => s.Total));
            lblStatV2.Text = scMeds.Count.ToString();
            lblStatV3.Text = scMeds.Count(m => m.Stock <= m.MinStock).ToString();
            lblStatV4.Text = scMeds.Count(m => m.Expiry.Date <= today.AddDays(30)).ToString();
            chartData = Enumerable.Range(0, 7).Reverse().Select(d =>
            {
                DateTime day = today.AddDays(-d);
                return new KeyValuePair<string, decimal>(day.ToString("dd.MM"), scSales.Where(s => s.Date.Date == day).Sum(s => s.Total));
            }).ToList();
            pnlChart.Invalidate();
        }
        void Chart_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
            if (chartData.Count == 0 || pnlChart.Width < S(200) || pnlChart.Height < S(200)) return;
            int left = S(56), top = S(70), right = S(24), bottom = S(44);
            Rectangle area = new Rectangle(left, top, pnlChart.Width - left - right, pnlChart.Height - top - bottom);
            decimal max = Math.Max(1, chartData.Max(x => x.Value)) * 1.15m;
            float slot = (float)area.Width / chartData.Count, bw = Math.Min(slot * 0.5f, S(60));
            using (Font bold = new Font("Segoe UI", 8.5f, FontStyle.Bold))
            using (Font norm = new Font("Segoe UI", 9f))
            {
                for (int i = 0; i < chartData.Count; i++)
                {
                    float h = (float)(chartData[i].Value / max) * area.Height;
                    float x = area.Left + slot * i + (slot - bw) / 2;
                    if (h >= 3) { using (SolidBrush br = new SolidBrush(Clr.Primary)) g.FillRectangle(br, x, area.Bottom - h, bw, h); }
                    TextRenderer.DrawText(g, chartData[i].Value.ToString("N0"), bold, new Rectangle((int)(x - 20), (int)(area.Bottom - h - 22), (int)bw + 40, 18), Clr.Text, TextFormatFlags.HorizontalCenter);
                    TextRenderer.DrawText(g, chartData[i].Key, norm, new Rectangle((int)(area.Left + slot * i), area.Bottom + 6, (int)slot, 22), Clr.Muted, TextFormatFlags.HorizontalCenter);
                }
            }
        }
        // ===================== Dərmanlar =====================
        void LoadMeds()
        {
            loading = true;
            string q = txtMedSearch.Text.Trim().ToLower();
            dgvMeds.Rows.Clear();
            int n = 0;
            foreach (Medicine m in medicines.Where(x => MatchesBranch(x.Branch)).OrderBy(x => x.Name))
            {
                if (q.Length > 0 && !m.Name.ToLower().Contains(q) && !m.Manufacturer.ToLower().Contains(q)) continue;
                int i = dgvMeds.Rows.Add(m.Name, m.Branch, m.Category, m.Manufacturer, Money(m.Price), m.Stock, m.Expiry.ToString("dd.MM.yyyy"), StatusOf(m));
                dgvMeds.Rows[i].Tag = m.Id; n++;
            }
            lblMedCount.Text = $"Cəmi {n} dərman";
            dgvMeds.ClearSelection(); dgvMeds.CurrentCell = null; loading = false;
        }
        void MedSelected()
        {
            if (loading || !(dgvMeds.CurrentRow?.Tag is int id)) return;
            Medicine m = medicines.FirstOrDefault(x => x.Id == id);
            if (m == null) return;
            selMedId = id; txtMedName.Text = m.Name; cmbMedCat.Text = m.Category; txtMedMaker.Text = m.Manufacturer;
            numMedPrice.Value = Math.Min(numMedPrice.Maximum, m.Price); numMedStock.Value = Math.Min(numMedStock.Maximum, m.Stock); dtpMedExp.Value = m.Expiry;
        }
        void ClearMed() { selMedId = -1; txtMedName.Clear(); txtMedMaker.Clear(); cmbMedCat.SelectedIndex = 0; numMedPrice.Value = 0; numMedStock.Value = 0; dtpMedExp.Value = DateTime.Today.AddYears(1); dgvMeds.ClearSelection(); }
        void MedAdd()
        {
            if (string.IsNullOrWhiteSpace(txtMedName.Text)) { Warn("Dərman adını daxil edin."); return; }
            string br = IsAdmin() ? (adminBranchFilter == "Hamısı" ? branches[0] : adminBranchFilter) : currentAccount.Branch;
            medicines.Add(new Medicine { Id = medicines.Count == 0 ? 1 : medicines.Max(x => x.Id) + 1, Branch = br, Name = txtMedName.Text.Trim(), Category = cmbMedCat.Text.Trim(), Manufacturer = txtMedMaker.Text.Trim(), Price = numMedPrice.Value, Stock = (int)numMedStock.Value, Expiry = dtpMedExp.Value.Date });
            SaveMedicines(); LoadMeds(); ClearMed();
        }
        void MedUpdate()
        {
            Medicine m = medicines.FirstOrDefault(x => x.Id == selMedId);
            if (m == null) { Warn("Dərman seçin."); return; }
            m.Name = txtMedName.Text.Trim(); m.Category = cmbMedCat.Text.Trim(); m.Manufacturer = txtMedMaker.Text.Trim(); m.Price = numMedPrice.Value; m.Stock = (int)numMedStock.Value; m.Expiry = dtpMedExp.Value.Date;
            SaveMedicines(); LoadMeds(); ClearMed();
        }
        void MedDelete()
        {
            Medicine m = medicines.FirstOrDefault(x => x.Id == selMedId);
            if (m == null || !Confirm($"\"{m.Name}\" silinsin?")) return;
            medicines.Remove(m); SaveMedicines(); LoadMeds(); ClearMed();
        }
        // ===================== Satış =====================
        void LayoutSales()
        {
            int w = pnlSales.ClientSize.Width;
            if (w >= S(500)) cardSaleLeft.Width = (int)((w - spacerSale.Width) * 0.58);
        }
        // Pəncərə ekrandan böyükdürsə (yüksək DPI), ekrana sığışdır
        void FitToScreen()
        {
            Rectangle wa = Screen.FromControl(this).WorkingArea;
            int w = Math.Min(Width, wa.Width), h = Math.Min(Height, wa.Height);
            MinimumSize = new Size(Math.Min(MinimumSize.Width, w), Math.Min(MinimumSize.Height, h));
            Size = new Size(w, h);
            Location = new Point(wa.Left + (wa.Width - w) / 2, wa.Top + (wa.Height - h) / 2);
        }
        void LoadSaleMeds()
        {
            string q = txtSaleSearch.Text.Trim().ToLower();
            dgvSaleMeds.Rows.Clear();
            foreach (Medicine m in medicines.Where(x => MatchesBranch(x.Branch)).OrderBy(x => x.Name))
            {
                if (q.Length > 0 && !m.Name.ToLower().Contains(q)) continue;
                int i = dgvSaleMeds.Rows.Add(m.Name, Money(m.Price), m.Stock);
                dgvSaleMeds.Rows[i].Tag = m.Id;
            }
        }
        void LoadSaleCustomers()
        {
            saleCustomers = customers.Where(c => MatchesBranch(c.Branch)).OrderBy(c => c.FullName).ToList();
            cmbSaleCustomer.Items.Clear(); cmbSaleCustomer.Items.Add("Anonim müştəri");
            foreach (Customer c in saleCustomers) cmbSaleCustomer.Items.Add($"{c.FullName} ({c.Phone})");
            cmbSaleCustomer.SelectedIndex = 0;
        }
        void AddToCart()
        {
            if (!(dgvSaleMeds.CurrentRow?.Tag is int id)) { Warn("Dərman seçin."); return; }
            Medicine med = medicines.First(m => m.Id == id);
            int qty = (int)numSaleQty.Value;
            if (med.Expiry.Date < DateTime.Today) { Warn("Müddəti bitib."); return; }
            CartItem ex = cart.FirstOrDefault(c => c.MedId == id);
            if (med.Stock < (ex?.Qty ?? 0) + qty) { Warn($"Stokda {med.Stock} ədəd var."); return; }
            if (ex == null) cart.Add(new CartItem { MedId = id, Name = med.Name, Qty = qty, Price = med.Price }); else ex.Qty += qty;
            numSaleQty.Value = 1; RefreshCart();
        }
        void RefreshCart()
        {
            dgvCart.Rows.Clear();
            decimal total = 0;
            foreach (CartItem it in cart) { decimal sum = it.Qty * it.Price; total += sum; dgvCart.Rows.Add(it.Name, it.Qty, Money(it.Price), Money(sum)); }
            lblSaleTotal.Text = "Yekun:  " + Money(total);
        }
        void Checkout()
        {
            if (cart.Count == 0) { Info("Səbət boşdur."); return; }
            decimal total = cart.Sum(it => it.Qty * it.Price);
            var info = AskSaleDetails(total);
            if (info == null) return;
            Sale sale = new Sale
            {
                Id = sales.Count == 0 ? 1 : sales.Max(s => s.Id) + 1,
                Branch = currentAccount.Branch,
                Date = DateTime.Now,
                Pharmacist = currentAccount.FullName,
                Reason = info.Value.Reason,
                PaymentMethod = info.Value.Method,
                PaidAmount = info.Value.Paid,
                ChangeAmount = info.Value.Change,
                Total = total
            };
            if (cmbSaleCustomer.SelectedIndex > 0) { Customer c = saleCustomers[cmbSaleCustomer.SelectedIndex - 1]; sale.CustomerId = c.Id; sale.CustomerName = c.FullName; }
            foreach (CartItem it in cart)
            {
                Medicine m = medicines.First(x => x.Id == it.MedId);
                m.Stock -= it.Qty;
                sale.Items.Add(new SaleItem { MedicineId = it.MedId, MedicineName = it.Name, Qty = it.Qty, UnitPrice = it.Price });
            }
            sales.Add(sale); SaveAllData();
            ShowReceiptDialog(sale);
            cart.Clear(); LoadSaleMeds(); RefreshCart();
        }
        // ===================== Çek və çap =====================
        // Çekin mətnini hazırlayır (ekranda göstərmək və çap etmək üçün eyni mətn istifadə olunur)
        List<string> ReceiptLines(Sale sale)
        {
            const int W = 38;
            string Center(string t) => t.Length >= W ? t : new string(' ', (W - t.Length) / 2) + t;
            string Row(string l, string r)
            {
                int sp = W - l.Length - r.Length;
                if (sp < 1) { l = l.Substring(0, Math.Max(0, W - r.Length - 1)); sp = 1; }
                return l + new string(' ', sp) + r;
            }
            string M(decimal v) => v.ToString("N2", CultureInfo.InvariantCulture) + " AZN";
            List<string> L = new List<string>();
            L.Add(Center("AptekPlus"));
            L.Add(Center("Aptek İdarəetmə Sistemi"));
            L.Add(Center("Filial: " + sale.Branch));
            L.Add(new string('=', W));
            L.Add(Row("Çek №: " + sale.Id, sale.Date.ToString("dd.MM.yyyy HH:mm")));
            L.Add("Satıcı: " + sale.Pharmacist);
            L.Add("Müştəri: " + sale.CustomerName);
            L.Add("Səbəb: " + sale.Reason);
            L.Add(new string('-', W));
            foreach (SaleItem it in sale.Items)
            {
                L.Add(it.MedicineName.Length > W ? it.MedicineName.Substring(0, W) : it.MedicineName);
                L.Add(Row("  " + it.Qty + " x " + M(it.UnitPrice), M(it.Qty * it.UnitPrice)));
            }
            L.Add(new string('-', W));
            L.Add(Row("YEKUN:", M(sale.Total)));
            L.Add("Ödəniş üsulu: " + sale.PaymentMethod);
            if (sale.PaymentMethod == "Nağd")
            {
                L.Add(Row("Verilən məbləğ:", M(sale.PaidAmount)));
                L.Add(Row("Qalıq:", M(sale.ChangeAmount)));
            }
            else L.Add("Kart əməliyyatı (POS-terminal)");
            L.Add(new string('=', W));
            L.Add(Center("Təşəkkür edirik!"));
            L.Add(Center("Sağlam günlər arzulayırıq"));
            return L;
        }
        // Printer üçün sənəd yaradır (80 mm çek kağızı ölçüsündə)
        PrintDocument CreateReceiptDocument(Sale sale)
        {
            List<string> lines = ReceiptLines(sale);
            int idx = 0;
            PrintDocument doc = new PrintDocument { DocumentName = "Çek № " + sale.Id };
            try
            {
                doc.DefaultPageSettings.PaperSize = new PaperSize("Cek80mm", 315, Math.Max(400, lines.Count * 17 + 120));
                doc.DefaultPageSettings.Margins = new Margins(10, 10, 10, 10);
            }
            catch { }
            doc.BeginPrint += (s, e) => idx = 0;
            doc.PrintPage += (s, e) =>
            {
                using (Font f = new Font("Consolas", 9f))
                using (Font fb = new Font("Consolas", 10f, FontStyle.Bold))
                {
                    float y = e.MarginBounds.Top;
                    while (idx < lines.Count)
                    {
                        bool bold = idx == 0 || lines[idx].StartsWith("YEKUN");
                        Font use = bold ? fb : f;
                        float lh = use.GetHeight(e.Graphics);
                        if (y + lh > e.MarginBounds.Bottom) { e.HasMorePages = true; return; }
                        e.Graphics.DrawString(lines[idx], use, Brushes.Black, e.MarginBounds.Left, y);
                        y += lh; idx++;
                    }
                    e.HasMorePages = false;
                }
            };
            return doc;
        }
        // Çapı başladır: printer seçmə pəncərəsi açılır (kompüterdə quraşdırılmış bütün printerlər görünür)
        void PrintReceipt(Sale sale, bool preview)
        {
            PrintDocument doc = CreateReceiptDocument(sale);
            if (preview)
            {
                using (PrintPreviewDialog pv = new PrintPreviewDialog { Document = doc, Width = 560, Height = 780 }) pv.ShowDialog(this);
                return;
            }
            if (PrinterSettings.InstalledPrinters.Count == 0) { Warn("Bu kompüterdə printer quraşdırılmayıb. \"Önizləmə\" ilə çekə baxa bilərsiniz."); return; }
            using (PrintDialog pd = new PrintDialog { Document = doc, UseEXDialog = true })
            {
                if (pd.ShowDialog(this) == DialogResult.OK) doc.Print();
            }
        }
        // ===================== Edge üslubunda çap pəncərəsi (WebView2) =====================
        // Çeki HTML kimi hazırlayır (kompüterdəki sənəd çapı kimi, kağız görünüşü ilə)
        string ReceiptHtml(Sale sale)
        {
            Func<string, string> H = t => System.Net.WebUtility.HtmlEncode(t ?? "");
            StringBuilder b = new StringBuilder();
            b.Append("<!DOCTYPE html><html><head><meta charset=\"utf-8\"><title>Çek № " + sale.Id + "</title><style>");
            b.Append("@page{margin:8mm}");
            b.Append("body{font-family:'Segoe UI',Arial,sans-serif;color:#0f172a;margin:0;background:#fff}");
            b.Append(".r{width:76mm;margin:0 auto;padding:4mm 0}");
            b.Append("h1{text-align:center;margin:0;font-size:22px;color:#0f766e}");
            b.Append(".sub{text-align:center;font-size:11px;color:#64748b;margin-top:2px}");
            b.Append("hr{border:0;border-top:1px dashed #94a3b8;margin:9px 0}");
            b.Append("table{width:100%;border-collapse:collapse;font-size:12px}");
            b.Append("td{padding:3px 0;vertical-align:top}td.n{text-align:right;white-space:nowrap}");
            b.Append(".meta{font-size:12px;line-height:1.55}.tot td{font-size:16px;font-weight:700;padding-top:6px}");
            b.Append(".thx{text-align:center;font-size:12px;margin-top:10px;color:#475569}");
            b.Append("</style></head><body><div class=\"r\">");
            b.Append("<h1>AptekPlus</h1><div class=\"sub\">Aptek İdarəetmə Sistemi</div><div class=\"sub\">Filial: " + H(sale.Branch) + "</div><hr>");
            b.Append("<div class=\"meta\"><b>Çek №:</b> " + sale.Id + " &nbsp; " + sale.Date.ToString("dd.MM.yyyy HH:mm") + "<br>");
            b.Append("<b>Satıcı:</b> " + H(sale.Pharmacist) + "<br><b>Müştəri:</b> " + H(sale.CustomerName) + "<br><b>Səbəb:</b> " + H(sale.Reason) + "</div><hr>");
            b.Append("<table>");
            foreach (SaleItem it in sale.Items)
                b.Append("<tr><td>" + H(it.MedicineName) + "<br><span style=\"color:#64748b\">" + it.Qty + " x " + Money(it.UnitPrice) + "</span></td><td class=\"n\">" + Money(it.Qty * it.UnitPrice) + "</td></tr>");
            b.Append("</table><hr><table><tr class=\"tot\"><td>YEKUN</td><td class=\"n\">" + Money(sale.Total) + "</td></tr></table>");
            b.Append("<div class=\"meta\" style=\"margin-top:6px\"><b>Ödəniş üsulu:</b> " + H(sale.PaymentMethod) + "<br>");
            if (sale.PaymentMethod == "Nağd") b.Append("<b>Verilən məbləğ:</b> " + Money(sale.PaidAmount) + "<br><b>Qalıq:</b> " + Money(sale.ChangeAmount));
            else b.Append("Kart əməliyyatı (POS-terminal)");
            b.Append("</div><hr><div class=\"thx\">Təşəkkür edirik!<br>Sağlam günlər arzulayırıq</div></div></body></html>");
            return b.ToString();
        }
        // Çek pəncərəsi: çek kağız kimi göstərilir və Edge-in çap paneli (Printer, Copies, Layout, Pages, Color...) açılır
        void ShowPrintWindow(Sale sale)
        {
            Form f = new Form { Text = "Çek № " + sale.Id + " – Çap", Size = new Size(1000, 720), StartPosition = FormStartPosition.CenterParent, BackColor = Color.White };
            Microsoft.Web.WebView2.WinForms.WebView2 wv = new Microsoft.Web.WebView2.WinForms.WebView2 { Dock = DockStyle.Fill };
            Panel bar = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Clr.Bg };
            RoundButton bOpen = new RoundButton { Text = "🖨  Çap et", Location = new Point(12, 8), Size = new Size(150, 40) };
            Btn(bOpen, Clr.Primary, Clr.PrimaryDark);
            bar.Controls.Add(bOpen);
            f.Controls.Add(wv); f.Controls.Add(bar);
            bOpen.Click += (s, e) => { if (wv.CoreWebView2 != null) wv.CoreWebView2.ShowPrintUI(CoreWebView2PrintDialogKind.Browser); };
            f.Shown += async (s, e) =>
            {
                try
                {
                    await wv.EnsureCoreWebView2Async(null);
                    wv.CoreWebView2.NavigationCompleted += (s2, e2) => wv.CoreWebView2.ShowPrintUI(CoreWebView2PrintDialogKind.Browser);
                    wv.CoreWebView2.NavigateToString(ReceiptHtml(sale));
                }
                catch (Exception)
                {
                    f.Close();
                    Warn("Çap pəncərəsi açıla bilmədi (WebView2 Runtime tapılmadı). Klassik çap pəncərəsi açılır.");
                    PrintReceipt(sale, false);
                }
            };
            f.ShowDialog(this);
        }
        // Satış tamamlananda çek pəncərəsi
        void ShowReceiptDialog(Sale sale)
        {
            Form f = new Form { Text = "Satış çeki № " + sale.Id, Size = new Size(470, 660), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, BackColor = Color.White };
            bool hasPrinter = PrinterSettings.InstalledPrinters.Count > 0;
            string printerInfo = hasPrinter ? "🖨  Printer: " + new PrinterSettings().PrinterName : "⚠  Printer tapılmadı (Önizləmə mövcuddur)";
            Label info = new Label { Text = printerInfo, Dock = DockStyle.Top, Height = 34, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(12, 0, 0, 0), ForeColor = hasPrinter ? Clr.PrimaryDark : Clr.Danger, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            TextBox tb = new TextBox { Multiline = true, ReadOnly = true, Font = new Font("Consolas", 10f), Dock = DockStyle.Fill, BackColor = Color.FromArgb(250, 250, 250), BorderStyle = BorderStyle.None, ScrollBars = ScrollBars.Vertical, Text = string.Join(Environment.NewLine, ReceiptLines(sale)) };
            tb.Select(0, 0);
            Panel bar = new Panel { Dock = DockStyle.Bottom, Height = 70, BackColor = Color.White };
            RoundButton bPrint = new RoundButton { Text = "🖨  Çap et", Location = new Point(14, 14), Size = new Size(140, 42) };
            RoundButton bPrev = new RoundButton { Text = "👁  Klassik", Location = new Point(164, 14), Size = new Size(140, 42) };
            RoundButton bClose = new RoundButton { Text = "Bağla", Location = new Point(314, 14), Size = new Size(120, 42) };
            Btn(bPrint, Clr.Primary, Clr.PrimaryDark); Btn(bPrev, Clr.Info, Color.FromArgb(37, 99, 235)); Btn(bClose, Clr.Gray, Clr.GrayDark);
            bPrint.Click += (s, e) => ShowPrintWindow(sale);
            bPrev.Click += (s, e) => PrintReceipt(sale, true);
            bClose.Click += (s, e) => f.Close();
            bar.Controls.AddRange(new Control[] { bPrint, bPrev, bClose });
            f.Controls.Add(tb); f.Controls.Add(bar); f.Controls.Add(info);
            f.ShowDialog(this);
        }
        (string Reason, string Method, decimal Paid, decimal Change)? AskSaleDetails(decimal total)
        {
            Form f = new Form { Text = "Satışın təsdiqi və ödəniş", Size = new Size(370, 295), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, BackColor = Color.White };
            Label lReason = new Label { Text = "Satış səbəbi", Location = new Point(20, 16), AutoSize = true };
            ComboBox cReason = new ComboBox { Location = new Point(20, 38), Size = new Size(315, 28), DropDownStyle = ComboBoxStyle.DropDownList };
            cReason.Items.AddRange(saleReasons); cReason.SelectedIndex = 0;
            Label lMethod = new Label { Text = "Ödəniş üsulu", Location = new Point(20, 76), AutoSize = true };
            ComboBox cMethod = new ComboBox { Location = new Point(20, 98), Size = new Size(315, 28), DropDownStyle = ComboBoxStyle.DropDownList };
            cMethod.Items.AddRange(new object[] { "Nağd", "Kart" }); cMethod.SelectedIndex = 0;
            Label lPaid = new Label { Text = $"Ödəniləcək: {Money(total)}  |  Müştərinin verdiyi (₼)", Location = new Point(20, 136), AutoSize = true };
            NumericUpDown nPaid = new NumericUpDown { Location = new Point(20, 158), Size = new Size(315, 28), DecimalPlaces = 2, Maximum = 100000, Value = total };
            Label lChange = new Label { Text = "Qalıq: 0.00 ₼", Location = new Point(20, 194), AutoSize = true, Font = new Font("Segoe UI", 10f, FontStyle.Bold), ForeColor = Clr.PrimaryDark };
            void SyncPaymentUi()
            {
                bool cash = cMethod.SelectedItem.ToString() == "Nağd";
                nPaid.Enabled = cash;
                if (!cash) { nPaid.Value = total; lChange.Text = "Kart seçildi (POS-terminala yönləndirilir)"; }
                else { decimal diff = nPaid.Value - total; lChange.Text = diff < 0 ? $"Çatmır: {Money(Math.Abs(diff))}" : $"Qalıq: {Money(diff)}"; }
            }
            cMethod.SelectedIndexChanged += (s, e) => SyncPaymentUi();
            nPaid.ValueChanged += (s, e) => SyncPaymentUi();
            SyncPaymentUi();
            Button ok = new Button { Text = "Təsdiqlə və çek çıxar", Location = new Point(20, 224), Size = new Size(315, 34), BackColor = Clr.Success, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            ok.Click += (s, e) =>
            {
                if (cMethod.SelectedItem.ToString() == "Nağd" && nPaid.Value < total) { Warn("Verilən məbləğ yekun məbləğdən az ola bilməz."); return; }
                f.DialogResult = DialogResult.OK; f.Close();
            };
            f.Controls.AddRange(new Control[] { lReason, cReason, lMethod, cMethod, lPaid, nPaid, lChange, ok });
            f.AcceptButton = ok;
            if (f.ShowDialog(this) != DialogResult.OK) return null;
            string method = cMethod.SelectedItem.ToString();
            decimal paid = method == "Nağd" ? nPaid.Value : total;
            decimal change = method == "Nağd" ? Math.Max(0, paid - total) : 0;
            return (cReason.SelectedItem.ToString(), method, paid, change);
        }
        // ===================== Müştərilər =====================
        void LoadCust()
        {
            loading = true;
            string q = txtCustSearch.Text.Trim().ToLower();
            dgvCust.Rows.Clear(); int n = 0;
            foreach (Customer c in customers.Where(x => MatchesBranch(x.Branch)).OrderBy(x => x.FullName))
            {
                if (q.Length > 0 && !c.FullName.ToLower().Contains(q) && !c.Phone.Contains(q)) continue;
                List<Sale> cs = sales.Where(s => s.CustomerId == c.Id).ToList();
                int i = dgvCust.Rows.Add(c.FullName, c.Branch, c.Phone, c.Registered.ToString("dd.MM.yyyy"), cs.Count, Money(cs.Sum(s => s.Total)));
                dgvCust.Rows[i].Tag = c.Id; n++;
            }
            lblCustCount.Text = $"Cəmi {n} müştəri";
            dgvCust.ClearSelection(); dgvCust.CurrentCell = null; loading = false;
        }
        void CustSelected() { if (loading || !(dgvCust.CurrentRow?.Tag is int id)) return; Customer c = customers.FirstOrDefault(x => x.Id == id); if (c == null) return; selCustId = id; txtCustName.Text = c.FullName; txtCustPhone.Text = c.Phone; }
        void ClearCust() { selCustId = -1; txtCustName.Clear(); txtCustPhone.Clear(); dgvCust.ClearSelection(); }
        void CustAdd() { if (string.IsNullOrWhiteSpace(txtCustName.Text)) return; customers.Add(new Customer { Id = customers.Count == 0 ? 1 : customers.Max(x => x.Id) + 1, Branch = currentAccount.Branch, FullName = txtCustName.Text.Trim(), Phone = txtCustPhone.Text.Trim(), Registered = DateTime.Today }); SaveCustomers(); LoadCust(); ClearCust(); }
        void CustUpdate() { Customer c = customers.FirstOrDefault(x => x.Id == selCustId); if (c == null) return; c.FullName = txtCustName.Text.Trim(); c.Phone = txtCustPhone.Text.Trim(); SaveCustomers(); LoadCust(); ClearCust(); }
        void CustDelete() { Customer c = customers.FirstOrDefault(x => x.Id == selCustId); if (c == null || !Confirm($"\"{c.FullName}\" silinsin?")) return; customers.Remove(c); SaveCustomers(); LoadCust(); ClearCust(); }
    }
    public class UserAccount { public string Username = "", Password = "", FullName = "", Role = "Worker", Branch = "28 May"; }
    public class Medicine { public int Id; public string Branch = "28 May", Name = "", Category = "", Manufacturer = ""; public decimal Price; public int Stock, MinStock = 10; public DateTime Expiry = DateTime.Today.AddYears(1); }
    public class Customer { public int Id; public string Branch = "28 May", FullName = "", Phone = ""; public DateTime Registered = DateTime.Today; }
    public class SaleItem { public int MedicineId; public string MedicineName = ""; public int Qty; public decimal UnitPrice; }
    public class Sale
    {
        public int Id;
        public string Branch = "28 May", CustomerName = "Anonim müştəri", Pharmacist = "", Reason = "Adi satış", PaymentMethod = "Nağd";
        public int? CustomerId;
        public DateTime Date = DateTime.Now;
        public decimal Total, PaidAmount, ChangeAmount;
        public List<SaleItem> Items = new List<SaleItem>();
    }
    public class CartItem { public int MedId, Qty; public string Name = ""; public decimal Price; }
    public static class Clr
    {
        public static readonly Color Primary = ColorTranslator.FromHtml("#0D9488"), PrimaryDark = ColorTranslator.FromHtml("#0F766E"), PrimaryLight = ColorTranslator.FromHtml("#CCFBF1"),
            Sidebar = ColorTranslator.FromHtml("#0F172A"), SidebarHover = ColorTranslator.FromHtml("#1E293B"), Bg = ColorTranslator.FromHtml("#F1F5F9"),
            Text = ColorTranslator.FromHtml("#0F172A"), Muted = ColorTranslator.FromHtml("#64748B"), Border = ColorTranslator.FromHtml("#E2E8F0"), Soft = ColorTranslator.FromHtml("#F8FAFC"),
            Danger = ColorTranslator.FromHtml("#EF4444"), DangerDark = ColorTranslator.FromHtml("#DC2626"), Warning = ColorTranslator.FromHtml("#F59E0B"),
            Success = ColorTranslator.FromHtml("#16A34A"), SuccessDark = ColorTranslator.FromHtml("#15803D"), Info = ColorTranslator.FromHtml("#3B82F6"),
            Gray = ColorTranslator.FromHtml("#94A3B8"), GrayDark = ColorTranslator.FromHtml("#64748B");
    }
    public class Card : Panel
    {
        public int Radius { get; set; } = 14;
        public Card() { DoubleBuffered = true; ResizeRedraw = true; BackColor = Color.White; }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e); if (Width < 4 || Height < 4) return;
            Graphics g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
            int rad = Math.Max(1, Math.Min(Radius, Math.Min(Width, Height) / 2)), d = rad * 2;
            using (GraphicsPath inner = new GraphicsPath())
            using (GraphicsPath outer = new GraphicsPath())
            {
                Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
                inner.AddArc(r.X, r.Y, d, d, 180, 90); inner.AddArc(r.Right - d, r.Y, d, d, 270, 90); inner.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90); inner.AddArc(r.X, r.Bottom - d, d, d, 90, 90); inner.CloseFigure();
                outer.AddRectangle(new Rectangle(-1, -1, Width + 2, Height + 2)); outer.AddPath(inner, false);
                using (SolidBrush b = new SolidBrush(Parent?.BackColor ?? Clr.Bg)) g.FillPath(b, outer);
                using (Pen p = new Pen(Clr.Border)) g.DrawPath(p, inner);
            }
        }
    }
    public class RoundButton : Button
    {
        public int Radius { get; set; } = 10;
        public Color Normal { get; set; } = Clr.Primary;
        public Color HoverColor { get; set; } = Clr.PrimaryDark;
        bool hover;
        public RoundButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        }
        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            g.Clear(Parent?.BackColor ?? BackColor);
            if (Width < 4 || Height < 4) return;
            int rad = Math.Max(1, Math.Min(Radius, Math.Min(Width, Height) / 2));
            int d = rad * 2;
            RectangleF rect = new RectangleF(0, 0, Width - 1, Height - 1);
            using (GraphicsPath p = new GraphicsPath())
            {
                p.AddArc(0, 0, d, d, 180, 90);
                p.AddArc(Width - 1 - d, 0, d, d, 270, 90);
                p.AddArc(Width - 1 - d, Height - 1 - d, d, d, 0, 90);
                p.AddArc(0, Height - 1 - d, d, d, 90, 90);
                p.CloseFigure();
                Color fill = Enabled ? (hover ? HoverColor : Normal) : Color.Silver;
                using (SolidBrush b = new SolidBrush(fill))
                    g.FillPath(b, p);
            }
            string label = Text.Replace("✔", "✓").Trim();
            using (StringFormat sf = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center,
                Trimming = StringTrimming.EllipsisCharacter,
                FormatFlags = StringFormatFlags.NoWrap
            })
            using (SolidBrush tb = new SolidBrush(ForeColor))
            {
                g.DrawString(label, Font, tb, rect, sf);
            }
        }
    }
}