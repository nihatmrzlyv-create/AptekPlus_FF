#nullable disable
using System.Drawing;
using System.Windows.Forms;
namespace AptekPlus_FF
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }
        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            pnlContent = new Panel();
            pnlDash = new Panel();
            cmbAdminBranch = new ComboBox();
            cardStat1 = new Card();
            lblStatT1 = new Label();
            lblStatV1 = new Label();
            cardStat2 = new Card();
            lblStatT2 = new Label();
            lblStatV2 = new Label();
            cardStat3 = new Card();
            lblStatT3 = new Label();
            lblStatV3 = new Label();
            cardStat4 = new Card();
            lblStatT4 = new Label();
            lblStatV4 = new Label();
            pnlChart = new Card();
            lblChartTitle = new Label();
            pnlAlerts = new Card();
            dgvAlerts = new DataGridView();
            lblAlertTitle = new Label();
            pnlMeds = new Panel();
            cardMeds = new Card();
            dgvMeds = new DataGridView();
            pnlMedEdit = new Panel();
            lblMedL1 = new Label();
            lblMedL2 = new Label();
            lblMedL3 = new Label();
            lblMedL4 = new Label();
            lblMedL5 = new Label();
            lblMedL6 = new Label();
            txtMedName = new TextBox();
            cmbMedCat = new ComboBox();
            txtMedMaker = new TextBox();
            numMedPrice = new NumericUpDown();
            numMedStock = new NumericUpDown();
            dtpMedExp = new DateTimePicker();
            btnMedAdd = new RoundButton();
            btnMedUpdate = new RoundButton();
            btnMedDelete = new RoundButton();
            btnMedClear = new RoundButton();
            pnlMedTop = new Panel();
            wrapMedSearch = new Card();
            txtMedSearch = new TextBox();
            lblMedCount = new Label();
            pnlSales = new Panel();
            cardCart = new Card();
            dgvCart = new DataGridView();
            pnlCartBottom = new Panel();
            btnRemoveCart = new RoundButton();
            btnClearCart = new RoundButton();
            cmbSaleCustomer = new ComboBox();
            lblSaleCust = new Label();
            lblSaleTotal = new Label();
            pnlCheckGap = new Panel();
            btnCheckout = new RoundButton();
            lblCartTitle = new Label();
            spacerSale = new Panel();
            cardSaleLeft = new Card();
            dgvSaleMeds = new DataGridView();
            pnlSaleBar = new Panel();
            wrapSaleSearch = new Card();
            txtSaleSearch = new TextBox();
            numSaleQty = new NumericUpDown();
            btnAddCart = new RoundButton();
            lblSaleTitle = new Label();
            pnlCust = new Panel();
            cardCust = new Card();
            dgvCust = new DataGridView();
            pnlCustEdit = new Panel();
            lblCustL1 = new Label();
            lblCustL2 = new Label();
            txtCustName = new TextBox();
            txtCustPhone = new TextBox();
            btnCustAdd = new RoundButton();
            btnCustUpdate = new RoundButton();
            btnCustDelete = new RoundButton();
            btnCustClear = new RoundButton();
            pnlCustTop = new Panel();
            wrapCustSearch = new Card();
            txtCustSearch = new TextBox();
            lblCustCount = new Label();
            pnlHeader = new Panel();
            lblTitle = new Label();
            btnOpenUsers = new Button();
            btnOpenHistory = new Button();
            lblUser = new Label();
            pnlSidebar = new Panel();
            lblLogo = new Label();
            btnNavDash = new Button();
            btnNavMeds = new Button();
            btnNavSales = new Button();
            btnNavCust = new Button();
            btnLogout = new RoundButton();
            pnlLogin = new Panel();
            pnlLoginRight = new Panel();
            pnlLoginBox = new Panel();
            lblLoginTitle = new Label();
            lblLoginSub = new Label();
            pnlLoginForm = new Panel();
            lblLoginU = new Label();
            wrapUser = new Card();
            txtUser = new TextBox();
            lblLoginP = new Label();
            wrapPass = new Card();
            txtPass = new TextBox();
            lblLoginError = new Label();
            btnLogin = new RoundButton();
            btnOpenRegister = new Button();
            lblLoginHint = new Label();
            pnlRegisterForm = new Panel();
            lblRegName = new Label();
            txtRegName = new TextBox();
            lblRegUser = new Label();
            txtRegUser = new TextBox();
            lblRegPass = new Label();
            txtRegPass = new TextBox();
            lblRegBranch = new Label();
            cmbRegBranch = new ComboBox();
            btnRegSubmit = new RoundButton();
            btnBackToLogin = new Button();
            pnlLoginLeft = new Panel();
            pnlContent.SuspendLayout();
            pnlDash.SuspendLayout();
            cardStat1.SuspendLayout();
            cardStat2.SuspendLayout();
            cardStat3.SuspendLayout();
            cardStat4.SuspendLayout();
            pnlChart.SuspendLayout();
            pnlAlerts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAlerts).BeginInit();
            pnlMeds.SuspendLayout();
            cardMeds.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMeds).BeginInit();
            pnlMedEdit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numMedPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numMedStock).BeginInit();
            pnlMedTop.SuspendLayout();
            wrapMedSearch.SuspendLayout();
            pnlSales.SuspendLayout();
            cardCart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            pnlCartBottom.SuspendLayout();
            cardSaleLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSaleMeds).BeginInit();
            pnlSaleBar.SuspendLayout();
            wrapSaleSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numSaleQty).BeginInit();
            pnlCust.SuspendLayout();
            cardCust.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCust).BeginInit();
            pnlCustEdit.SuspendLayout();
            pnlCustTop.SuspendLayout();
            wrapCustSearch.SuspendLayout();
            pnlHeader.SuspendLayout();
            pnlSidebar.SuspendLayout();
            pnlLogin.SuspendLayout();
            pnlLoginRight.SuspendLayout();
            pnlLoginBox.SuspendLayout();
            pnlLoginForm.SuspendLayout();
            wrapUser.SuspendLayout();
            wrapPass.SuspendLayout();
            pnlRegisterForm.SuspendLayout();
            SuspendLayout();
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.FromArgb(241, 245, 249);
            pnlContent.Controls.Add(pnlDash);
            pnlContent.Controls.Add(pnlMeds);
            pnlContent.Controls.Add(pnlSales);
            pnlContent.Controls.Add(pnlCust);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(240, 70);
            pnlContent.Name = "pnlContent";
            pnlContent.Padding = new Padding(24);
            pnlContent.Size = new Size(1040, 690);
            pnlContent.TabIndex = 0;
            // 
            // pnlDash
            // 
            pnlDash.BackColor = Color.FromArgb(241, 245, 249);
            pnlDash.Controls.Add(cmbAdminBranch);
            pnlDash.Controls.Add(cardStat1);
            pnlDash.Controls.Add(cardStat2);
            pnlDash.Controls.Add(cardStat3);
            pnlDash.Controls.Add(cardStat4);
            pnlDash.Controls.Add(pnlChart);
            pnlDash.Controls.Add(pnlAlerts);
            pnlDash.Dock = DockStyle.Fill;
            pnlDash.Location = new Point(24, 24);
            pnlDash.Name = "pnlDash";
            pnlDash.Size = new Size(992, 642);
            pnlDash.TabIndex = 0;
            // 
            // cmbAdminBranch
            // 
            cmbAdminBranch.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAdminBranch.Font = new Font("Segoe UI", 9.5F);
            cmbAdminBranch.Location = new Point(420, 148);
            cmbAdminBranch.Name = "cmbAdminBranch";
            cmbAdminBranch.Size = new Size(150, 29);
            cmbAdminBranch.TabIndex = 0;
            cmbAdminBranch.Visible = false;
            // 
            // cardStat1
            // 
            cardStat1.BackColor = Color.White;
            cardStat1.Controls.Add(lblStatT1);
            cardStat1.Controls.Add(lblStatV1);
            cardStat1.Location = new Point(0, 0);
            cardStat1.Name = "cardStat1";
            cardStat1.Radius = 14;
            cardStat1.Size = new Size(236, 120);
            cardStat1.TabIndex = 1;
            // 
            // lblStatT1
            // 
            lblStatT1.AutoSize = true;
            lblStatT1.ForeColor = Color.FromArgb(100, 116, 139);
            lblStatT1.Location = new Point(22, 20);
            lblStatT1.Name = "lblStatT1";
            lblStatT1.Size = new Size(137, 21);
            lblStatT1.TabIndex = 0;
            lblStatT1.Text = "💰  Bugünkü satış";
            // 
            // lblStatV1
            // 
            lblStatV1.AutoSize = true;
            lblStatV1.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblStatV1.Location = new Point(20, 50);
            lblStatV1.Name = "lblStatV1";
            lblStatV1.Size = new Size(43, 50);
            lblStatV1.TabIndex = 1;
            lblStatV1.Text = "0";
            // 
            // cardStat2
            // 
            cardStat2.BackColor = Color.White;
            cardStat2.Controls.Add(lblStatT2);
            cardStat2.Controls.Add(lblStatV2);
            cardStat2.Location = new Point(0, 0);
            cardStat2.Name = "cardStat2";
            cardStat2.Radius = 14;
            cardStat2.Size = new Size(236, 120);
            cardStat2.TabIndex = 2;
            // 
            // lblStatT2
            // 
            lblStatT2.AutoSize = true;
            lblStatT2.ForeColor = Color.FromArgb(100, 116, 139);
            lblStatT2.Location = new Point(22, 20);
            lblStatT2.Name = "lblStatT2";
            lblStatT2.Size = new Size(135, 21);
            lblStatT2.TabIndex = 0;
            lblStatT2.Text = "💊  Dərman növü";
            // 
            // lblStatV2
            // 
            lblStatV2.AutoSize = true;
            lblStatV2.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblStatV2.Location = new Point(20, 50);
            lblStatV2.Name = "lblStatV2";
            lblStatV2.Size = new Size(43, 50);
            lblStatV2.TabIndex = 1;
            lblStatV2.Text = "0";
            // 
            // cardStat3
            // 
            cardStat3.BackColor = Color.White;
            cardStat3.Controls.Add(lblStatT3);
            cardStat3.Controls.Add(lblStatV3);
            cardStat3.Location = new Point(0, 0);
            cardStat3.Name = "cardStat3";
            cardStat3.Radius = 14;
            cardStat3.Size = new Size(236, 120);
            cardStat3.TabIndex = 3;
            // 
            // lblStatT3
            // 
            lblStatT3.AutoSize = true;
            lblStatT3.ForeColor = Color.FromArgb(100, 116, 139);
            lblStatT3.Location = new Point(22, 20);
            lblStatT3.Name = "lblStatT3";
            lblStatT3.Size = new Size(132, 21);
            lblStatT3.TabIndex = 0;
            lblStatT3.Text = "📉  Az qalan stok";
            // 
            // lblStatV3
            // 
            lblStatV3.AutoSize = true;
            lblStatV3.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblStatV3.Location = new Point(20, 50);
            lblStatV3.Name = "lblStatV3";
            lblStatV3.Size = new Size(43, 50);
            lblStatV3.TabIndex = 1;
            lblStatV3.Text = "0";
            // 
            // cardStat4
            // 
            cardStat4.BackColor = Color.White;
            cardStat4.Controls.Add(lblStatT4);
            cardStat4.Controls.Add(lblStatV4);
            cardStat4.Location = new Point(0, 0);
            cardStat4.Name = "cardStat4";
            cardStat4.Radius = 14;
            cardStat4.Size = new Size(236, 120);
            cardStat4.TabIndex = 4;
            // 
            // lblStatT4
            // 
            lblStatT4.AutoSize = true;
            lblStatT4.ForeColor = Color.FromArgb(100, 116, 139);
            lblStatT4.Location = new Point(22, 20);
            lblStatT4.Name = "lblStatT4";
            lblStatT4.Size = new Size(179, 21);
            lblStatT4.TabIndex = 0;
            lblStatT4.Text = "⏰  Müddəti bitən / bitir";
            // 
            // lblStatV4
            // 
            lblStatV4.AutoSize = true;
            lblStatV4.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblStatV4.Location = new Point(20, 50);
            lblStatV4.Name = "lblStatV4";
            lblStatV4.Size = new Size(43, 50);
            lblStatV4.TabIndex = 1;
            lblStatV4.Text = "0";
            // 
            // pnlChart
            // 
            pnlChart.BackColor = Color.White;
            pnlChart.Controls.Add(lblChartTitle);
            pnlChart.Location = new Point(0, 0);
            pnlChart.Name = "pnlChart";
            pnlChart.Radius = 14;
            pnlChart.Size = new Size(200, 100);
            pnlChart.TabIndex = 5;
            // 
            // lblChartTitle
            // 
            lblChartTitle.AutoSize = true;
            lblChartTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblChartTitle.Location = new Point(20, 16);
            lblChartTitle.Name = "lblChartTitle";
            lblChartTitle.Size = new Size(288, 28);
            lblChartTitle.TabIndex = 0;
            lblChartTitle.Text = "📈  Son 7 günün satışları (₼)";
            // 
            // pnlAlerts
            // 
            pnlAlerts.BackColor = Color.White;
            pnlAlerts.Controls.Add(dgvAlerts);
            pnlAlerts.Controls.Add(lblAlertTitle);
            pnlAlerts.Location = new Point(0, 0);
            pnlAlerts.Name = "pnlAlerts";
            pnlAlerts.Radius = 14;
            pnlAlerts.Size = new Size(200, 100);
            pnlAlerts.TabIndex = 6;
            // 
            // dgvAlerts
            // 
            dgvAlerts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvAlerts.ColumnHeadersHeight = 29;
            dgvAlerts.Location = new Point(20, 58);
            dgvAlerts.Name = "dgvAlerts";
            dgvAlerts.RowHeadersWidth = 51;
            dgvAlerts.Size = new Size(346, 422);
            dgvAlerts.TabIndex = 0;
            // 
            // lblAlertTitle
            // 
            lblAlertTitle.AutoSize = true;
            lblAlertTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblAlertTitle.Location = new Point(20, 16);
            lblAlertTitle.Name = "lblAlertTitle";
            lblAlertTitle.Size = new Size(325, 28);
            lblAlertTitle.TabIndex = 1;
            lblAlertTitle.Text = "⚠️  Diqqət tələb edən dərmanlar";
            // 
            // pnlMeds
            // 
            pnlMeds.BackColor = Color.FromArgb(241, 245, 249);
            pnlMeds.Controls.Add(cardMeds);
            pnlMeds.Dock = DockStyle.Fill;
            pnlMeds.Location = new Point(24, 24);
            pnlMeds.Name = "pnlMeds";
            pnlMeds.Size = new Size(992, 642);
            pnlMeds.TabIndex = 1;
            pnlMeds.Visible = false;
            // 
            // cardMeds
            // 
            cardMeds.BackColor = Color.White;
            cardMeds.Controls.Add(dgvMeds);
            cardMeds.Controls.Add(pnlMedEdit);
            cardMeds.Controls.Add(pnlMedTop);
            cardMeds.Dock = DockStyle.Fill;
            cardMeds.Location = new Point(0, 0);
            cardMeds.Name = "cardMeds";
            cardMeds.Padding = new Padding(20);
            cardMeds.Radius = 14;
            cardMeds.Size = new Size(992, 642);
            cardMeds.TabIndex = 0;
            // 
            // dgvMeds
            // 
            dgvMeds.ColumnHeadersHeight = 29;
            dgvMeds.Dock = DockStyle.Fill;
            dgvMeds.Location = new Point(20, 80);
            dgvMeds.Name = "dgvMeds";
            dgvMeds.RowHeadersWidth = 51;
            dgvMeds.Size = new Size(952, 392);
            dgvMeds.TabIndex = 0;
            // 
            // pnlMedEdit
            // 
            pnlMedEdit.BackColor = Color.White;
            pnlMedEdit.Controls.Add(lblMedL1);
            pnlMedEdit.Controls.Add(lblMedL2);
            pnlMedEdit.Controls.Add(lblMedL3);
            pnlMedEdit.Controls.Add(lblMedL4);
            pnlMedEdit.Controls.Add(lblMedL5);
            pnlMedEdit.Controls.Add(lblMedL6);
            pnlMedEdit.Controls.Add(txtMedName);
            pnlMedEdit.Controls.Add(cmbMedCat);
            pnlMedEdit.Controls.Add(txtMedMaker);
            pnlMedEdit.Controls.Add(numMedPrice);
            pnlMedEdit.Controls.Add(numMedStock);
            pnlMedEdit.Controls.Add(dtpMedExp);
            pnlMedEdit.Controls.Add(btnMedAdd);
            pnlMedEdit.Controls.Add(btnMedUpdate);
            pnlMedEdit.Controls.Add(btnMedDelete);
            pnlMedEdit.Controls.Add(btnMedClear);
            pnlMedEdit.Dock = DockStyle.Bottom;
            pnlMedEdit.Location = new Point(20, 472);
            pnlMedEdit.Name = "pnlMedEdit";
            pnlMedEdit.Size = new Size(952, 150);
            pnlMedEdit.TabIndex = 1;
            // 
            // lblMedL1
            // 
            lblMedL1.AutoSize = true;
            lblMedL1.Location = new Point(0, 10);
            lblMedL1.Name = "lblMedL1";
            lblMedL1.Size = new Size(91, 21);
            lblMedL1.TabIndex = 0;
            lblMedL1.Text = "Dərman adı";
            // 
            // lblMedL2
            // 
            lblMedL2.AutoSize = true;
            lblMedL2.Location = new Point(212, 10);
            lblMedL2.Name = "lblMedL2";
            lblMedL2.Size = new Size(84, 21);
            lblMedL2.TabIndex = 1;
            lblMedL2.Text = "Kateqoriya";
            // 
            // lblMedL3
            // 
            lblMedL3.AutoSize = true;
            lblMedL3.Location = new Point(374, 10);
            lblMedL3.Name = "lblMedL3";
            lblMedL3.Size = new Size(73, 21);
            lblMedL3.TabIndex = 2;
            lblMedL3.Text = "İstehsalçı";
            // 
            // lblMedL4
            // 
            lblMedL4.AutoSize = true;
            lblMedL4.Location = new Point(556, 10);
            lblMedL4.Name = "lblMedL4";
            lblMedL4.Size = new Size(87, 21);
            lblMedL4.TabIndex = 3;
            lblMedL4.Text = "Qiymət (₼)";
            // 
            // lblMedL5
            // 
            lblMedL5.AutoSize = true;
            lblMedL5.Location = new Point(668, 10);
            lblMedL5.Name = "lblMedL5";
            lblMedL5.Size = new Size(40, 21);
            lblMedL5.TabIndex = 4;
            lblMedL5.Text = "Stok";
            // 
            // lblMedL6
            // 
            lblMedL6.AutoSize = true;
            lblMedL6.Location = new Point(770, 10);
            lblMedL6.Name = "lblMedL6";
            lblMedL6.Size = new Size(129, 21);
            lblMedL6.TabIndex = 5;
            lblMedL6.Text = "Son istifadə tarixi";
            // 
            // txtMedName
            // 
            txtMedName.Font = new Font("Segoe UI", 10.5F);
            txtMedName.Location = new Point(0, 34);
            txtMedName.Name = "txtMedName";
            txtMedName.Size = new Size(200, 31);
            txtMedName.TabIndex = 6;
            // 
            // cmbMedCat
            // 
            cmbMedCat.Font = new Font("Segoe UI", 10.5F);
            cmbMedCat.Location = new Point(212, 34);
            cmbMedCat.Name = "cmbMedCat";
            cmbMedCat.Size = new Size(150, 31);
            cmbMedCat.TabIndex = 7;
            // 
            // txtMedMaker
            // 
            txtMedMaker.Font = new Font("Segoe UI", 10.5F);
            txtMedMaker.Location = new Point(374, 34);
            txtMedMaker.Name = "txtMedMaker";
            txtMedMaker.Size = new Size(170, 31);
            txtMedMaker.TabIndex = 8;
            // 
            // numMedPrice
            // 
            numMedPrice.DecimalPlaces = 2;
            numMedPrice.Font = new Font("Segoe UI", 10.5F);
            numMedPrice.Location = new Point(556, 34);
            numMedPrice.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numMedPrice.Name = "numMedPrice";
            numMedPrice.Size = new Size(100, 31);
            numMedPrice.TabIndex = 9;
            // 
            // numMedStock
            // 
            numMedStock.Font = new Font("Segoe UI", 10.5F);
            numMedStock.Location = new Point(668, 34);
            numMedStock.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numMedStock.Name = "numMedStock";
            numMedStock.Size = new Size(90, 31);
            numMedStock.TabIndex = 10;
            // 
            // dtpMedExp
            // 
            dtpMedExp.Font = new Font("Segoe UI", 10.5F);
            dtpMedExp.Format = DateTimePickerFormat.Short;
            dtpMedExp.Location = new Point(770, 34);
            dtpMedExp.Name = "dtpMedExp";
            dtpMedExp.Size = new Size(140, 31);
            dtpMedExp.TabIndex = 11;
            // 
            // btnMedAdd
            // 
            btnMedAdd.FlatStyle = FlatStyle.Flat;
            btnMedAdd.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnMedAdd.ForeColor = Color.White;
            btnMedAdd.HoverColor = Color.FromArgb(15, 118, 110);
            btnMedAdd.Location = new Point(0, 92);
            btnMedAdd.Name = "btnMedAdd";
            btnMedAdd.Normal = Color.FromArgb(13, 148, 136);
            btnMedAdd.Radius = 10;
            btnMedAdd.Size = new Size(130, 40);
            btnMedAdd.TabIndex = 12;
            btnMedAdd.Text = "＋  Əlavə et";
            // 
            // btnMedUpdate
            // 
            btnMedUpdate.FlatStyle = FlatStyle.Flat;
            btnMedUpdate.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnMedUpdate.ForeColor = Color.White;
            btnMedUpdate.HoverColor = Color.FromArgb(15, 118, 110);
            btnMedUpdate.Location = new Point(140, 92);
            btnMedUpdate.Name = "btnMedUpdate";
            btnMedUpdate.Normal = Color.FromArgb(13, 148, 136);
            btnMedUpdate.Radius = 10;
            btnMedUpdate.Size = new Size(130, 40);
            btnMedUpdate.TabIndex = 13;
            btnMedUpdate.Text = "✎  Yenilə";
            // 
            // btnMedDelete
            // 
            btnMedDelete.FlatStyle = FlatStyle.Flat;
            btnMedDelete.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnMedDelete.ForeColor = Color.White;
            btnMedDelete.HoverColor = Color.FromArgb(15, 118, 110);
            btnMedDelete.Location = new Point(280, 92);
            btnMedDelete.Name = "btnMedDelete";
            btnMedDelete.Normal = Color.FromArgb(13, 148, 136);
            btnMedDelete.Radius = 10;
            btnMedDelete.Size = new Size(110, 40);
            btnMedDelete.TabIndex = 14;
            btnMedDelete.Text = "🗑  Sil";
            // 
            // btnMedClear
            // 
            btnMedClear.FlatStyle = FlatStyle.Flat;
            btnMedClear.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnMedClear.ForeColor = Color.White;
            btnMedClear.HoverColor = Color.FromArgb(15, 118, 110);
            btnMedClear.Location = new Point(400, 92);
            btnMedClear.Name = "btnMedClear";
            btnMedClear.Normal = Color.FromArgb(13, 148, 136);
            btnMedClear.Radius = 10;
            btnMedClear.Size = new Size(110, 40);
            btnMedClear.TabIndex = 15;
            btnMedClear.Text = "Təmizlə";
            // 
            // pnlMedTop
            // 
            pnlMedTop.BackColor = Color.White;
            pnlMedTop.Controls.Add(wrapMedSearch);
            pnlMedTop.Controls.Add(lblMedCount);
            pnlMedTop.Dock = DockStyle.Top;
            pnlMedTop.Location = new Point(20, 20);
            pnlMedTop.Name = "pnlMedTop";
            pnlMedTop.Size = new Size(952, 60);
            pnlMedTop.TabIndex = 2;
            // 
            // wrapMedSearch
            // 
            wrapMedSearch.BackColor = Color.FromArgb(248, 250, 252);
            wrapMedSearch.Controls.Add(txtMedSearch);
            wrapMedSearch.Location = new Point(0, 4);
            wrapMedSearch.Name = "wrapMedSearch";
            wrapMedSearch.Padding = new Padding(14, 10, 14, 0);
            wrapMedSearch.Radius = 10;
            wrapMedSearch.Size = new Size(300, 40);
            wrapMedSearch.TabIndex = 0;
            // 
            // txtMedSearch
            // 
            txtMedSearch.BackColor = Color.FromArgb(248, 250, 252);
            txtMedSearch.BorderStyle = BorderStyle.None;
            txtMedSearch.Dock = DockStyle.Fill;
            txtMedSearch.Font = new Font("Segoe UI", 10.5F);
            txtMedSearch.Location = new Point(14, 10);
            txtMedSearch.Name = "txtMedSearch";
            txtMedSearch.Size = new Size(272, 24);
            txtMedSearch.TabIndex = 0;
            // 
            // lblMedCount
            // 
            lblMedCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblMedCount.Location = new Point(752, 14);
            lblMedCount.Name = "lblMedCount";
            lblMedCount.Size = new Size(200, 24);
            lblMedCount.TabIndex = 1;
            lblMedCount.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pnlSales
            // 
            pnlSales.BackColor = Color.FromArgb(241, 245, 249);
            pnlSales.Controls.Add(cardCart);
            pnlSales.Controls.Add(spacerSale);
            pnlSales.Controls.Add(cardSaleLeft);
            pnlSales.Dock = DockStyle.Fill;
            pnlSales.Location = new Point(24, 24);
            pnlSales.Name = "pnlSales";
            pnlSales.Size = new Size(992, 642);
            pnlSales.TabIndex = 2;
            pnlSales.Visible = false;
            // 
            // cardCart
            // 
            cardCart.BackColor = Color.White;
            cardCart.Controls.Add(dgvCart);
            cardCart.Controls.Add(pnlCartBottom);
            cardCart.Controls.Add(lblSaleTotal);
            cardCart.Controls.Add(pnlCheckGap);
            cardCart.Controls.Add(btnCheckout);
            cardCart.Controls.Add(lblCartTitle);
            cardCart.Dock = DockStyle.Fill;
            cardCart.Location = new Point(616, 0);
            cardCart.Name = "cardCart";
            cardCart.Padding = new Padding(20);
            cardCart.Radius = 14;
            cardCart.Size = new Size(376, 642);
            cardCart.TabIndex = 0;
            // 
            // dgvCart
            // 
            dgvCart.ColumnHeadersHeight = 29;
            dgvCart.Dock = DockStyle.Fill;
            dgvCart.Location = new Point(20, 58);
            dgvCart.Name = "dgvCart";
            dgvCart.RowHeadersWidth = 51;
            dgvCart.Size = new Size(336, 330);
            dgvCart.TabIndex = 0;
            // 
            // pnlCartBottom
            // 
            pnlCartBottom.BackColor = Color.White;
            pnlCartBottom.Controls.Add(btnRemoveCart);
            pnlCartBottom.Controls.Add(btnClearCart);
            pnlCartBottom.Controls.Add(cmbSaleCustomer);
            pnlCartBottom.Controls.Add(lblSaleCust);
            pnlCartBottom.Dock = DockStyle.Bottom;
            pnlCartBottom.Location = new Point(20, 388);
            pnlCartBottom.Name = "pnlCartBottom";
            pnlCartBottom.Size = new Size(336, 124);
            pnlCartBottom.TabIndex = 1;
            // 
            // btnRemoveCart
            // 
            btnRemoveCart.FlatStyle = FlatStyle.Flat;
            btnRemoveCart.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnRemoveCart.ForeColor = Color.White;
            btnRemoveCart.HoverColor = Color.FromArgb(15, 118, 110);
            btnRemoveCart.Location = new Point(0, 70);
            btnRemoveCart.Name = "btnRemoveCart";
            btnRemoveCart.Normal = Color.FromArgb(13, 148, 136);
            btnRemoveCart.Radius = 10;
            btnRemoveCart.Size = new Size(90, 38);
            btnRemoveCart.TabIndex = 0;
            btnRemoveCart.Text = "Sil";
            // 
            // btnClearCart
            // 
            btnClearCart.FlatStyle = FlatStyle.Flat;
            btnClearCart.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnClearCart.ForeColor = Color.White;
            btnClearCart.HoverColor = Color.FromArgb(15, 118, 110);
            btnClearCart.Location = new Point(100, 70);
            btnClearCart.Name = "btnClearCart";
            btnClearCart.Normal = Color.FromArgb(13, 148, 136);
            btnClearCart.Radius = 10;
            btnClearCart.Size = new Size(100, 38);
            btnClearCart.TabIndex = 1;
            btnClearCart.Text = "Təmizlə";
            // 
            // cmbSaleCustomer
            // 
            cmbSaleCustomer.Dock = DockStyle.Top;
            cmbSaleCustomer.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSaleCustomer.Location = new Point(0, 26);
            cmbSaleCustomer.Name = "cmbSaleCustomer";
            cmbSaleCustomer.Size = new Size(336, 29);
            cmbSaleCustomer.TabIndex = 2;
            // 
            // lblSaleCust
            // 
            lblSaleCust.Dock = DockStyle.Top;
            lblSaleCust.Location = new Point(0, 0);
            lblSaleCust.Name = "lblSaleCust";
            lblSaleCust.Size = new Size(336, 26);
            lblSaleCust.TabIndex = 3;
            lblSaleCust.Text = "Müştəri";
            lblSaleCust.TextAlign = ContentAlignment.BottomLeft;
            // 
            // lblSaleTotal
            // 
            lblSaleTotal.Dock = DockStyle.Bottom;
            lblSaleTotal.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblSaleTotal.Location = new Point(20, 512);
            lblSaleTotal.Name = "lblSaleTotal";
            lblSaleTotal.Size = new Size(336, 44);
            lblSaleTotal.TabIndex = 2;
            lblSaleTotal.Text = "Yekun:  0.00 ₼";
            lblSaleTotal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pnlCheckGap
            // 
            pnlCheckGap.BackColor = Color.White;
            pnlCheckGap.Dock = DockStyle.Bottom;
            pnlCheckGap.Location = new Point(20, 556);
            pnlCheckGap.Name = "pnlCheckGap";
            pnlCheckGap.Size = new Size(336, 10);
            pnlCheckGap.TabIndex = 3;
            // 
            // btnCheckout
            // 
            btnCheckout.Dock = DockStyle.Bottom;
            btnCheckout.FlatStyle = FlatStyle.Flat;
            btnCheckout.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCheckout.ForeColor = Color.White;
            btnCheckout.HoverColor = Color.FromArgb(15, 118, 110);
            btnCheckout.Location = new Point(20, 566);
            btnCheckout.Name = "btnCheckout";
            btnCheckout.Normal = Color.FromArgb(13, 148, 136);
            btnCheckout.Radius = 10;
            btnCheckout.Size = new Size(336, 56);
            btnCheckout.TabIndex = 4;
            btnCheckout.Text = "✔  Satışı tamamla";
            // 
            // lblCartTitle
            // 
            lblCartTitle.Dock = DockStyle.Top;
            lblCartTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCartTitle.Location = new Point(20, 20);
            lblCartTitle.Name = "lblCartTitle";
            lblCartTitle.Size = new Size(336, 38);
            lblCartTitle.TabIndex = 5;
            lblCartTitle.Text = "\U0001f6d2  Səbət";
            // 
            // spacerSale
            // 
            spacerSale.BackColor = Color.FromArgb(241, 245, 249);
            spacerSale.Dock = DockStyle.Left;
            spacerSale.Location = new Point(600, 0);
            spacerSale.Name = "spacerSale";
            spacerSale.Size = new Size(16, 642);
            spacerSale.TabIndex = 1;
            // 
            // cardSaleLeft
            // 
            cardSaleLeft.BackColor = Color.White;
            cardSaleLeft.Controls.Add(dgvSaleMeds);
            cardSaleLeft.Controls.Add(pnlSaleBar);
            cardSaleLeft.Controls.Add(lblSaleTitle);
            cardSaleLeft.Dock = DockStyle.Left;
            cardSaleLeft.Location = new Point(0, 0);
            cardSaleLeft.Name = "cardSaleLeft";
            cardSaleLeft.Padding = new Padding(20);
            cardSaleLeft.Radius = 14;
            cardSaleLeft.Size = new Size(600, 642);
            cardSaleLeft.TabIndex = 2;
            // 
            // dgvSaleMeds
            // 
            dgvSaleMeds.ColumnHeadersHeight = 29;
            dgvSaleMeds.Dock = DockStyle.Fill;
            dgvSaleMeds.Location = new Point(20, 116);
            dgvSaleMeds.Name = "dgvSaleMeds";
            dgvSaleMeds.RowHeadersWidth = 51;
            dgvSaleMeds.Size = new Size(560, 506);
            dgvSaleMeds.TabIndex = 0;
            // 
            // pnlSaleBar
            // 
            pnlSaleBar.BackColor = Color.White;
            pnlSaleBar.Controls.Add(wrapSaleSearch);
            pnlSaleBar.Controls.Add(numSaleQty);
            pnlSaleBar.Controls.Add(btnAddCart);
            pnlSaleBar.Dock = DockStyle.Top;
            pnlSaleBar.Location = new Point(20, 58);
            pnlSaleBar.Name = "pnlSaleBar";
            pnlSaleBar.Size = new Size(560, 58);
            pnlSaleBar.TabIndex = 1;
            // 
            // wrapSaleSearch
            // 
            wrapSaleSearch.BackColor = Color.FromArgb(248, 250, 252);
            wrapSaleSearch.Controls.Add(txtSaleSearch);
            wrapSaleSearch.Location = new Point(0, 6);
            wrapSaleSearch.Name = "wrapSaleSearch";
            wrapSaleSearch.Padding = new Padding(14, 10, 14, 0);
            wrapSaleSearch.Radius = 10;
            wrapSaleSearch.Size = new Size(260, 40);
            wrapSaleSearch.TabIndex = 0;
            // 
            // txtSaleSearch
            // 
            txtSaleSearch.BackColor = Color.FromArgb(248, 250, 252);
            txtSaleSearch.BorderStyle = BorderStyle.None;
            txtSaleSearch.Dock = DockStyle.Fill;
            txtSaleSearch.Font = new Font("Segoe UI", 10.5F);
            txtSaleSearch.Location = new Point(14, 10);
            txtSaleSearch.Name = "txtSaleSearch";
            txtSaleSearch.Size = new Size(232, 24);
            txtSaleSearch.TabIndex = 0;
            // 
            // numSaleQty
            // 
            numSaleQty.Location = new Point(276, 12);
            numSaleQty.Maximum = new decimal(new int[] { 999, 0, 0, 0 });
            numSaleQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numSaleQty.Name = "numSaleQty";
            numSaleQty.Size = new Size(70, 29);
            numSaleQty.TabIndex = 1;
            numSaleQty.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnAddCart
            // 
            btnAddCart.FlatStyle = FlatStyle.Flat;
            btnAddCart.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAddCart.ForeColor = Color.White;
            btnAddCart.HoverColor = Color.FromArgb(15, 118, 110);
            btnAddCart.Location = new Point(358, 6);
            btnAddCart.Name = "btnAddCart";
            btnAddCart.Normal = Color.FromArgb(13, 148, 136);
            btnAddCart.Radius = 10;
            btnAddCart.Size = new Size(150, 40);
            btnAddCart.TabIndex = 2;
            btnAddCart.Text = "Səbətə at  ➜";
            // 
            // lblSaleTitle
            // 
            lblSaleTitle.Dock = DockStyle.Top;
            lblSaleTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblSaleTitle.Location = new Point(20, 20);
            lblSaleTitle.Name = "lblSaleTitle";
            lblSaleTitle.Size = new Size(560, 38);
            lblSaleTitle.TabIndex = 2;
            lblSaleTitle.Text = "💊  Dərman seçin  (ikiqat klik = səbətə at)";
            // 
            // pnlCust
            // 
            pnlCust.BackColor = Color.FromArgb(241, 245, 249);
            pnlCust.Controls.Add(cardCust);
            pnlCust.Dock = DockStyle.Fill;
            pnlCust.Location = new Point(24, 24);
            pnlCust.Name = "pnlCust";
            pnlCust.Size = new Size(992, 642);
            pnlCust.TabIndex = 3;
            pnlCust.Visible = false;
            // 
            // cardCust
            // 
            cardCust.BackColor = Color.White;
            cardCust.Controls.Add(dgvCust);
            cardCust.Controls.Add(pnlCustEdit);
            cardCust.Controls.Add(pnlCustTop);
            cardCust.Dock = DockStyle.Fill;
            cardCust.Location = new Point(0, 0);
            cardCust.Name = "cardCust";
            cardCust.Padding = new Padding(20);
            cardCust.Radius = 14;
            cardCust.Size = new Size(992, 642);
            cardCust.TabIndex = 0;
            // 
            // dgvCust
            // 
            dgvCust.ColumnHeadersHeight = 29;
            dgvCust.Dock = DockStyle.Fill;
            dgvCust.Location = new Point(20, 80);
            dgvCust.Name = "dgvCust";
            dgvCust.RowHeadersWidth = 51;
            dgvCust.Size = new Size(952, 392);
            dgvCust.TabIndex = 0;
            // 
            // pnlCustEdit
            // 
            pnlCustEdit.BackColor = Color.White;
            pnlCustEdit.Controls.Add(lblCustL1);
            pnlCustEdit.Controls.Add(lblCustL2);
            pnlCustEdit.Controls.Add(txtCustName);
            pnlCustEdit.Controls.Add(txtCustPhone);
            pnlCustEdit.Controls.Add(btnCustAdd);
            pnlCustEdit.Controls.Add(btnCustUpdate);
            pnlCustEdit.Controls.Add(btnCustDelete);
            pnlCustEdit.Controls.Add(btnCustClear);
            pnlCustEdit.Dock = DockStyle.Bottom;
            pnlCustEdit.Location = new Point(20, 472);
            pnlCustEdit.Name = "pnlCustEdit";
            pnlCustEdit.Size = new Size(952, 150);
            pnlCustEdit.TabIndex = 1;
            // 
            // lblCustL1
            // 
            lblCustL1.AutoSize = true;
            lblCustL1.Location = new Point(0, 10);
            lblCustL1.Name = "lblCustL1";
            lblCustL1.Size = new Size(76, 21);
            lblCustL1.TabIndex = 0;
            lblCustL1.Text = "Ad Soyad";
            // 
            // lblCustL2
            // 
            lblCustL2.AutoSize = true;
            lblCustL2.Location = new Point(276, 10);
            lblCustL2.Name = "lblCustL2";
            lblCustL2.Size = new Size(59, 21);
            lblCustL2.TabIndex = 1;
            lblCustL2.Text = "Telefon";
            // 
            // txtCustName
            // 
            txtCustName.Font = new Font("Segoe UI", 10.5F);
            txtCustName.Location = new Point(0, 34);
            txtCustName.Name = "txtCustName";
            txtCustName.Size = new Size(260, 31);
            txtCustName.TabIndex = 2;
            // 
            // txtCustPhone
            // 
            txtCustPhone.Font = new Font("Segoe UI", 10.5F);
            txtCustPhone.Location = new Point(276, 34);
            txtCustPhone.Name = "txtCustPhone";
            txtCustPhone.Size = new Size(200, 31);
            txtCustPhone.TabIndex = 3;
            // 
            // btnCustAdd
            // 
            btnCustAdd.FlatStyle = FlatStyle.Flat;
            btnCustAdd.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCustAdd.ForeColor = Color.White;
            btnCustAdd.HoverColor = Color.FromArgb(15, 118, 110);
            btnCustAdd.Location = new Point(0, 92);
            btnCustAdd.Name = "btnCustAdd";
            btnCustAdd.Normal = Color.FromArgb(13, 148, 136);
            btnCustAdd.Radius = 10;
            btnCustAdd.Size = new Size(130, 40);
            btnCustAdd.TabIndex = 4;
            btnCustAdd.Text = "＋  Əlavə et";
            // 
            // btnCustUpdate
            // 
            btnCustUpdate.FlatStyle = FlatStyle.Flat;
            btnCustUpdate.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCustUpdate.ForeColor = Color.White;
            btnCustUpdate.HoverColor = Color.FromArgb(15, 118, 110);
            btnCustUpdate.Location = new Point(140, 92);
            btnCustUpdate.Name = "btnCustUpdate";
            btnCustUpdate.Normal = Color.FromArgb(13, 148, 136);
            btnCustUpdate.Radius = 10;
            btnCustUpdate.Size = new Size(130, 40);
            btnCustUpdate.TabIndex = 5;
            btnCustUpdate.Text = "✎  Yenilə";
            // 
            // btnCustDelete
            // 
            btnCustDelete.FlatStyle = FlatStyle.Flat;
            btnCustDelete.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCustDelete.ForeColor = Color.White;
            btnCustDelete.HoverColor = Color.FromArgb(15, 118, 110);
            btnCustDelete.Location = new Point(280, 92);
            btnCustDelete.Name = "btnCustDelete";
            btnCustDelete.Normal = Color.FromArgb(13, 148, 136);
            btnCustDelete.Radius = 10;
            btnCustDelete.Size = new Size(110, 40);
            btnCustDelete.TabIndex = 6;
            btnCustDelete.Text = "🗑  Sil";
            // 
            // btnCustClear
            // 
            btnCustClear.FlatStyle = FlatStyle.Flat;
            btnCustClear.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCustClear.ForeColor = Color.White;
            btnCustClear.HoverColor = Color.FromArgb(15, 118, 110);
            btnCustClear.Location = new Point(400, 92);
            btnCustClear.Name = "btnCustClear";
            btnCustClear.Normal = Color.FromArgb(13, 148, 136);
            btnCustClear.Radius = 10;
            btnCustClear.Size = new Size(110, 40);
            btnCustClear.TabIndex = 7;
            btnCustClear.Text = "Təmizlə";
            // 
            // pnlCustTop
            // 
            pnlCustTop.BackColor = Color.White;
            pnlCustTop.Controls.Add(wrapCustSearch);
            pnlCustTop.Controls.Add(lblCustCount);
            pnlCustTop.Dock = DockStyle.Top;
            pnlCustTop.Location = new Point(20, 20);
            pnlCustTop.Name = "pnlCustTop";
            pnlCustTop.Size = new Size(952, 60);
            pnlCustTop.TabIndex = 2;
            // 
            // wrapCustSearch
            // 
            wrapCustSearch.BackColor = Color.FromArgb(248, 250, 252);
            wrapCustSearch.Controls.Add(txtCustSearch);
            wrapCustSearch.Location = new Point(0, 4);
            wrapCustSearch.Name = "wrapCustSearch";
            wrapCustSearch.Padding = new Padding(14, 10, 14, 0);
            wrapCustSearch.Radius = 10;
            wrapCustSearch.Size = new Size(300, 40);
            wrapCustSearch.TabIndex = 0;
            // 
            // txtCustSearch
            // 
            txtCustSearch.BackColor = Color.FromArgb(248, 250, 252);
            txtCustSearch.BorderStyle = BorderStyle.None;
            txtCustSearch.Dock = DockStyle.Fill;
            txtCustSearch.Font = new Font("Segoe UI", 10.5F);
            txtCustSearch.Location = new Point(14, 10);
            txtCustSearch.Name = "txtCustSearch";
            txtCustSearch.Size = new Size(272, 24);
            txtCustSearch.TabIndex = 0;
            // 
            // lblCustCount
            // 
            lblCustCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblCustCount.Location = new Point(752, 14);
            lblCustCount.Name = "lblCustCount";
            lblCustCount.Size = new Size(200, 24);
            lblCustCount.TabIndex = 1;
            lblCustCount.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(btnOpenUsers);
            pnlHeader.Controls.Add(btnOpenHistory);
            pnlHeader.Controls.Add(lblUser);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(240, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1040, 70);
            pnlHeader.TabIndex = 1;
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitle.Location = new Point(28, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(320, 70);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "İdarə paneli";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnOpenUsers
            // 
            btnOpenUsers.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnOpenUsers.Location = new Point(445, 18);
            btnOpenUsers.Name = "btnOpenUsers";
            btnOpenUsers.Size = new Size(88, 34);
            btnOpenUsers.TabIndex = 1;
            btnOpenUsers.Text = "İşçilər";
            btnOpenUsers.Visible = false;
            // 
            // btnOpenHistory
            // 
            btnOpenHistory.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnOpenHistory.Location = new Point(541, 18);
            btnOpenHistory.Name = "btnOpenHistory";
            btnOpenHistory.Size = new Size(134, 34);
            btnOpenHistory.TabIndex = 2;
            btnOpenHistory.Text = "Satış tarixçəsi";
            // 
            // lblUser
            // 
            lblUser.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUser.Font = new Font("Segoe UI", 9.5F);
            lblUser.ForeColor = Color.FromArgb(100, 116, 139);
            lblUser.Location = new Point(685, 0);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(330, 70);
            lblUser.TabIndex = 3;
            lblUser.Text = "👤";
            lblUser.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(15, 23, 42);
            pnlSidebar.Controls.Add(lblLogo);
            pnlSidebar.Controls.Add(btnNavDash);
            pnlSidebar.Controls.Add(btnNavMeds);
            pnlSidebar.Controls.Add(btnNavSales);
            pnlSidebar.Controls.Add(btnNavCust);
            pnlSidebar.Controls.Add(btnLogout);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(240, 760);
            pnlSidebar.TabIndex = 2;
            // 
            // lblLogo
            // 
            lblLogo.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(0, 0);
            lblLogo.Name = "lblLogo";
            lblLogo.Padding = new Padding(24, 0, 0, 0);
            lblLogo.Size = new Size(240, 96);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "✚  AptekPlus";
            lblLogo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnNavDash
            // 
            btnNavDash.Location = new Point(0, 110);
            btnNavDash.Name = "btnNavDash";
            btnNavDash.Size = new Size(240, 50);
            btnNavDash.TabIndex = 1;
            btnNavDash.Text = "📊    İdarə paneli";
            // 
            // btnNavMeds
            // 
            btnNavMeds.Location = new Point(0, 164);
            btnNavMeds.Name = "btnNavMeds";
            btnNavMeds.Size = new Size(240, 50);
            btnNavMeds.TabIndex = 2;
            btnNavMeds.Text = "💊    Dərmanlar";
            // 
            // btnNavSales
            // 
            btnNavSales.Location = new Point(0, 218);
            btnNavSales.Name = "btnNavSales";
            btnNavSales.Size = new Size(240, 50);
            btnNavSales.TabIndex = 3;
            btnNavSales.Text = "\U0001f6d2    Satış";
            // 
            // btnNavCust
            // 
            btnNavCust.Location = new Point(0, 272);
            btnNavCust.Name = "btnNavCust";
            btnNavCust.Size = new Size(240, 50);
            btnNavCust.TabIndex = 4;
            btnNavCust.Text = "👥    Müştərilər";
            // 
            // btnLogout
            // 
            btnLogout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.HoverColor = Color.FromArgb(15, 118, 110);
            btnLogout.Location = new Point(20, 676);
            btnLogout.Name = "btnLogout";
            btnLogout.Normal = Color.FromArgb(13, 148, 136);
            btnLogout.Radius = 10;
            btnLogout.Size = new Size(200, 44);
            btnLogout.TabIndex = 5;
            btnLogout.Text = "⎋   Çıxış";
            // 
            // pnlLogin
            // 
            pnlLogin.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlLogin.BackColor = Color.White;
            pnlLogin.Controls.Add(pnlLoginRight);
            pnlLogin.Controls.Add(pnlLoginLeft);
            pnlLogin.Location = new Point(0, 0);
            pnlLogin.Name = "pnlLogin";
            pnlLogin.Size = new Size(1280, 760);
            pnlLogin.TabIndex = 3;
            // 
            // pnlLoginRight
            // 
            pnlLoginRight.BackColor = Color.White;
            pnlLoginRight.Controls.Add(pnlLoginBox);
            pnlLoginRight.Dock = DockStyle.Fill;
            pnlLoginRight.Location = new Point(440, 0);
            pnlLoginRight.Name = "pnlLoginRight";
            pnlLoginRight.Size = new Size(840, 760);
            pnlLoginRight.TabIndex = 0;
            // 
            // pnlLoginBox
            // 
            pnlLoginBox.BackColor = Color.White;
            pnlLoginBox.Controls.Add(lblLoginTitle);
            pnlLoginBox.Controls.Add(lblLoginSub);
            pnlLoginBox.Controls.Add(pnlLoginForm);
            pnlLoginBox.Controls.Add(pnlRegisterForm);
            pnlLoginBox.Location = new Point(230, 130);
            pnlLoginBox.Name = "pnlLoginBox";
            pnlLoginBox.Size = new Size(380, 500);
            pnlLoginBox.TabIndex = 0;
            // 
            // lblLoginTitle
            // 
            lblLoginTitle.AutoSize = true;
            lblLoginTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblLoginTitle.Location = new Point(0, 0);
            lblLoginTitle.Name = "lblLoginTitle";
            lblLoginTitle.Size = new Size(358, 54);
            lblLoginTitle.TabIndex = 0;
            lblLoginTitle.Text = "Xoş gəlmisiniz 👋";
            // 
            // lblLoginSub
            // 
            lblLoginSub.AutoSize = true;
            lblLoginSub.ForeColor = Color.FromArgb(100, 116, 139);
            lblLoginSub.Location = new Point(2, 56);
            lblLoginSub.Name = "lblLoginSub";
            lblLoginSub.Size = new Size(292, 21);
            lblLoginSub.TabIndex = 1;
            lblLoginSub.Text = "Davam etmək üçün hesabınıza daxil olun";
            // 
            // pnlLoginForm
            // 
            pnlLoginForm.BackColor = Color.White;
            pnlLoginForm.Controls.Add(lblLoginU);
            pnlLoginForm.Controls.Add(wrapUser);
            pnlLoginForm.Controls.Add(lblLoginP);
            pnlLoginForm.Controls.Add(wrapPass);
            pnlLoginForm.Controls.Add(lblLoginError);
            pnlLoginForm.Controls.Add(btnLogin);
            pnlLoginForm.Controls.Add(btnOpenRegister);
            pnlLoginForm.Controls.Add(lblLoginHint);
            pnlLoginForm.Location = new Point(0, 108);
            pnlLoginForm.Name = "pnlLoginForm";
            pnlLoginForm.Size = new Size(380, 380);
            pnlLoginForm.TabIndex = 2;
            // 
            // lblLoginU
            // 
            lblLoginU.AutoSize = true;
            lblLoginU.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblLoginU.Location = new Point(2, 0);
            lblLoginU.Name = "lblLoginU";
            lblLoginU.Size = new Size(108, 21);
            lblLoginU.TabIndex = 0;
            lblLoginU.Text = "İstifadəçi adı";
            // 
            // wrapUser
            // 
            wrapUser.BackColor = Color.FromArgb(248, 250, 252);
            wrapUser.Controls.Add(txtUser);
            wrapUser.Location = new Point(0, 24);
            wrapUser.Name = "wrapUser";
            wrapUser.Padding = new Padding(14, 12, 14, 0);
            wrapUser.Radius = 10;
            wrapUser.Size = new Size(380, 46);
            wrapUser.TabIndex = 1;
            // 
            // txtUser
            // 
            txtUser.BackColor = Color.FromArgb(248, 250, 252);
            txtUser.BorderStyle = BorderStyle.None;
            txtUser.Dock = DockStyle.Fill;
            txtUser.Font = new Font("Segoe UI", 11F);
            txtUser.Location = new Point(14, 12);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(352, 25);
            txtUser.TabIndex = 0;
            // 
            // lblLoginP
            // 
            lblLoginP.AutoSize = true;
            lblLoginP.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblLoginP.Location = new Point(2, 86);
            lblLoginP.Name = "lblLoginP";
            lblLoginP.Size = new Size(45, 21);
            lblLoginP.TabIndex = 2;
            lblLoginP.Text = "Şifrə";
            // 
            // wrapPass
            // 
            wrapPass.BackColor = Color.FromArgb(248, 250, 252);
            wrapPass.Controls.Add(txtPass);
            wrapPass.Location = new Point(0, 110);
            wrapPass.Name = "wrapPass";
            wrapPass.Padding = new Padding(14, 12, 14, 0);
            wrapPass.Radius = 10;
            wrapPass.Size = new Size(380, 46);
            wrapPass.TabIndex = 3;
            // 
            // txtPass
            // 
            txtPass.BackColor = Color.FromArgb(248, 250, 252);
            txtPass.BorderStyle = BorderStyle.None;
            txtPass.Dock = DockStyle.Fill;
            txtPass.Font = new Font("Segoe UI", 11F);
            txtPass.Location = new Point(14, 12);
            txtPass.Name = "txtPass";
            txtPass.Size = new Size(352, 25);
            txtPass.TabIndex = 0;
            txtPass.UseSystemPasswordChar = true;
            // 
            // lblLoginError
            // 
            lblLoginError.ForeColor = Color.FromArgb(239, 68, 68);
            lblLoginError.Location = new Point(2, 166);
            lblLoginError.Name = "lblLoginError";
            lblLoginError.Size = new Size(380, 22);
            lblLoginError.TabIndex = 4;
            // 
            // btnLogin
            // 
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.HoverColor = Color.FromArgb(15, 118, 110);
            btnLogin.Location = new Point(0, 196);
            btnLogin.Name = "btnLogin";
            btnLogin.Normal = Color.FromArgb(13, 148, 136);
            btnLogin.Radius = 10;
            btnLogin.Size = new Size(380, 50);
            btnLogin.TabIndex = 5;
            btnLogin.Text = "Daxil ol";
            // 
            // btnOpenRegister
            // 
            btnOpenRegister.Cursor = Cursors.Hand;
            btnOpenRegister.FlatAppearance.BorderSize = 0;
            btnOpenRegister.FlatStyle = FlatStyle.Flat;
            btnOpenRegister.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnOpenRegister.ForeColor = Color.FromArgb(15, 118, 110);
            btnOpenRegister.Location = new Point(0, 256);
            btnOpenRegister.Name = "btnOpenRegister";
            btnOpenRegister.Size = new Size(190, 34);
            btnOpenRegister.TabIndex = 6;
            btnOpenRegister.Text = "Qeydiyyatdan keç";
            // 
            // lblLoginHint
            // 
            lblLoginHint.AutoSize = true;
            lblLoginHint.Location = new Point(2, 300);
            lblLoginHint.Name = "lblLoginHint";
            lblLoginHint.Size = new Size(0, 21);
            lblLoginHint.TabIndex = 7;
            lblLoginHint.Visible = false;
            // 
            // pnlRegisterForm
            // 
            pnlRegisterForm.BackColor = Color.White;
            pnlRegisterForm.Controls.Add(lblRegName);
            pnlRegisterForm.Controls.Add(txtRegName);
            pnlRegisterForm.Controls.Add(lblRegUser);
            pnlRegisterForm.Controls.Add(txtRegUser);
            pnlRegisterForm.Controls.Add(lblRegPass);
            pnlRegisterForm.Controls.Add(txtRegPass);
            pnlRegisterForm.Controls.Add(lblRegBranch);
            pnlRegisterForm.Controls.Add(cmbRegBranch);
            pnlRegisterForm.Controls.Add(btnRegSubmit);
            pnlRegisterForm.Controls.Add(btnBackToLogin);
            pnlRegisterForm.Location = new Point(0, 108);
            pnlRegisterForm.Name = "pnlRegisterForm";
            pnlRegisterForm.Size = new Size(380, 380);
            pnlRegisterForm.TabIndex = 3;
            pnlRegisterForm.Visible = false;
            // 
            // lblRegName
            // 
            lblRegName.AutoSize = true;
            lblRegName.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblRegName.Location = new Point(2, 0);
            lblRegName.Name = "lblRegName";
            lblRegName.Size = new Size(82, 21);
            lblRegName.TabIndex = 0;
            lblRegName.Text = "Ad Soyad";
            // 
            // txtRegName
            // 
            txtRegName.Font = new Font("Segoe UI", 10.5F);
            txtRegName.Location = new Point(0, 22);
            txtRegName.Name = "txtRegName";
            txtRegName.Size = new Size(380, 31);
            txtRegName.TabIndex = 1;
            // 
            // lblRegUser
            // 
            lblRegUser.AutoSize = true;
            lblRegUser.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblRegUser.Location = new Point(2, 62);
            lblRegUser.Name = "lblRegUser";
            lblRegUser.Size = new Size(108, 21);
            lblRegUser.TabIndex = 2;
            lblRegUser.Text = "İstifadəçi adı";
            // 
            // txtRegUser
            // 
            txtRegUser.Font = new Font("Segoe UI", 10.5F);
            txtRegUser.Location = new Point(0, 84);
            txtRegUser.Name = "txtRegUser";
            txtRegUser.Size = new Size(380, 31);
            txtRegUser.TabIndex = 3;
            // 
            // lblRegPass
            // 
            lblRegPass.AutoSize = true;
            lblRegPass.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblRegPass.Location = new Point(2, 124);
            lblRegPass.Name = "lblRegPass";
            lblRegPass.Size = new Size(45, 21);
            lblRegPass.TabIndex = 4;
            lblRegPass.Text = "Şifrə";
            // 
            // txtRegPass
            // 
            txtRegPass.Font = new Font("Segoe UI", 10.5F);
            txtRegPass.Location = new Point(0, 146);
            txtRegPass.Name = "txtRegPass";
            txtRegPass.Size = new Size(380, 31);
            txtRegPass.TabIndex = 5;
            txtRegPass.UseSystemPasswordChar = true;
            // 
            // lblRegBranch
            // 
            lblRegBranch.AutoSize = true;
            lblRegBranch.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblRegBranch.Location = new Point(2, 186);
            lblRegBranch.Name = "lblRegBranch";
            lblRegBranch.Size = new Size(47, 21);
            lblRegBranch.TabIndex = 6;
            lblRegBranch.Text = "Filial";
            // 
            // cmbRegBranch
            // 
            cmbRegBranch.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRegBranch.Font = new Font("Segoe UI", 10.5F);
            cmbRegBranch.Location = new Point(0, 208);
            cmbRegBranch.Name = "cmbRegBranch";
            cmbRegBranch.Size = new Size(380, 31);
            cmbRegBranch.TabIndex = 7;
            // 
            // btnRegSubmit
            // 
            btnRegSubmit.FlatStyle = FlatStyle.Flat;
            btnRegSubmit.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnRegSubmit.ForeColor = Color.White;
            btnRegSubmit.HoverColor = Color.FromArgb(15, 118, 110);
            btnRegSubmit.Location = new Point(0, 254);
            btnRegSubmit.Name = "btnRegSubmit";
            btnRegSubmit.Normal = Color.FromArgb(13, 148, 136);
            btnRegSubmit.Radius = 10;
            btnRegSubmit.Size = new Size(380, 46);
            btnRegSubmit.TabIndex = 8;
            btnRegSubmit.Text = "Qeydiyyatı tamamla";
            // 
            // btnBackToLogin
            // 
            btnBackToLogin.Cursor = Cursors.Hand;
            btnBackToLogin.FlatAppearance.BorderSize = 0;
            btnBackToLogin.FlatStyle = FlatStyle.Flat;
            btnBackToLogin.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnBackToLogin.ForeColor = Color.FromArgb(15, 118, 110);
            btnBackToLogin.Location = new Point(0, 310);
            btnBackToLogin.Name = "btnBackToLogin";
            btnBackToLogin.Size = new Size(220, 34);
            btnBackToLogin.TabIndex = 9;
            btnBackToLogin.Text = "← Daxil ol hissəsinə qayıt";
            // 
            // pnlLoginLeft
            // 
            pnlLoginLeft.Dock = DockStyle.Left;
            pnlLoginLeft.Location = new Point(0, 0);
            pnlLoginLeft.Name = "pnlLoginLeft";
            pnlLoginLeft.Size = new Size(440, 760);
            pnlLoginLeft.TabIndex = 1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1280, 760);
            Controls.Add(pnlContent);
            Controls.Add(pnlHeader);
            Controls.Add(pnlSidebar);
            Controls.Add(pnlLogin);
            Font = new Font("Segoe UI", 9.5F);
            MinimumSize = new Size(1150, 720);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AptekPlus – Aptek İdarəetmə Sistemi";
            pnlContent.ResumeLayout(false);
            pnlDash.ResumeLayout(false);
            cardStat1.ResumeLayout(false);
            cardStat1.PerformLayout();
            cardStat2.ResumeLayout(false);
            cardStat2.PerformLayout();
            cardStat3.ResumeLayout(false);
            cardStat3.PerformLayout();
            cardStat4.ResumeLayout(false);
            cardStat4.PerformLayout();
            pnlChart.ResumeLayout(false);
            pnlChart.PerformLayout();
            pnlAlerts.ResumeLayout(false);
            pnlAlerts.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAlerts).EndInit();
            pnlMeds.ResumeLayout(false);
            cardMeds.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMeds).EndInit();
            pnlMedEdit.ResumeLayout(false);
            pnlMedEdit.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numMedPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)numMedStock).EndInit();
            pnlMedTop.ResumeLayout(false);
            wrapMedSearch.ResumeLayout(false);
            wrapMedSearch.PerformLayout();
            pnlSales.ResumeLayout(false);
            cardCart.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            pnlCartBottom.ResumeLayout(false);
            cardSaleLeft.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvSaleMeds).EndInit();
            pnlSaleBar.ResumeLayout(false);
            wrapSaleSearch.ResumeLayout(false);
            wrapSaleSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numSaleQty).EndInit();
            pnlCust.ResumeLayout(false);
            cardCust.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCust).EndInit();
            pnlCustEdit.ResumeLayout(false);
            pnlCustEdit.PerformLayout();
            pnlCustTop.ResumeLayout(false);
            wrapCustSearch.ResumeLayout(false);
            wrapCustSearch.PerformLayout();
            pnlHeader.ResumeLayout(false);
            pnlSidebar.ResumeLayout(false);
            pnlLogin.ResumeLayout(false);
            pnlLoginRight.ResumeLayout(false);
            pnlLoginBox.ResumeLayout(false);
            pnlLoginBox.PerformLayout();
            pnlLoginForm.ResumeLayout(false);
            pnlLoginForm.PerformLayout();
            wrapUser.ResumeLayout(false);
            wrapUser.PerformLayout();
            wrapPass.ResumeLayout(false);
            wrapPass.PerformLayout();
            pnlRegisterForm.ResumeLayout(false);
            pnlRegisterForm.PerformLayout();
            ResumeLayout(false);
        }
        #endregion
        private Panel pnlContent, pnlHeader, pnlSidebar, pnlLogin;
        private Label lblLogo, lblTitle, lblUser;
        private Button btnNavDash, btnNavMeds, btnNavSales, btnNavCust, btnOpenHistory, btnOpenUsers;
        private RoundButton btnLogout;
        private Panel pnlDash, pnlMeds, pnlSales, pnlCust;
        private ComboBox cmbAdminBranch;
        private Card cardStat1, cardStat2, cardStat3, cardStat4, pnlChart, pnlAlerts;
        private Label lblStatT1, lblStatV1, lblStatT2, lblStatV2, lblStatT3, lblStatV3, lblStatT4, lblStatV4, lblChartTitle, lblAlertTitle;
        private DataGridView dgvAlerts;
        private Card cardMeds, wrapMedSearch;
        private DataGridView dgvMeds;
        private Panel pnlMedEdit, pnlMedTop;
        private TextBox txtMedSearch, txtMedName, txtMedMaker;
        private Label lblMedCount, lblMedL1, lblMedL2, lblMedL3, lblMedL4, lblMedL5, lblMedL6;
        private ComboBox cmbMedCat;
        private NumericUpDown numMedPrice, numMedStock;
        private DateTimePicker dtpMedExp;
        private RoundButton btnMedAdd, btnMedUpdate, btnMedDelete, btnMedClear;
        private Card cardCart, cardSaleLeft, wrapSaleSearch;
        private Panel spacerSale, pnlSaleBar, pnlCartBottom, pnlCheckGap;
        private DataGridView dgvSaleMeds, dgvCart;
        private Label lblSaleTitle, lblCartTitle, lblSaleCust, lblSaleTotal;
        private TextBox txtSaleSearch;
        private NumericUpDown numSaleQty;
        private ComboBox cmbSaleCustomer;
        private RoundButton btnAddCart, btnRemoveCart, btnClearCart, btnCheckout;
        private Card cardCust, wrapCustSearch;
        private DataGridView dgvCust;
        private Panel pnlCustEdit, pnlCustTop;
        private TextBox txtCustSearch, txtCustName, txtCustPhone;
        private Label lblCustCount, lblCustL1, lblCustL2;
        private RoundButton btnCustAdd, btnCustUpdate, btnCustDelete, btnCustClear;
        private Panel pnlLoginRight, pnlLoginLeft, pnlLoginBox, pnlLoginForm, pnlRegisterForm;
        private Label lblLoginTitle, lblLoginSub, lblLoginU, lblLoginP, lblLoginError, lblLoginHint;
        private Card wrapUser, wrapPass;
        private TextBox txtUser, txtPass;
        private RoundButton btnLogin, btnRegSubmit;
        private Button btnOpenRegister, btnBackToLogin;
        private Label lblRegName, lblRegUser, lblRegPass, lblRegBranch;
        private TextBox txtRegName, txtRegUser, txtRegPass;
        private ComboBox cmbRegBranch;
    }
}
