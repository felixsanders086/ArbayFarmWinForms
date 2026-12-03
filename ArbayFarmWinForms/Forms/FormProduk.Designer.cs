namespace ArbayFarmWinForms.Forms
{
    partial class FormProduk
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            panel1 = new Panel();
            btnLogout = new Button();
            btnMenuLaporan = new Button();
            btnMenuPelanggan = new Button();
            btnMenuTransaksi = new Button();
            btnMenuProduk = new Button();
            btnMenuDashboard = new Button();
            panel2 = new Panel();
            lblNamaUser = new Label();
            lblRole = new Label();
            label1 = new Label();
            panel3 = new Panel();
            editorLayout = new TableLayoutPanel();
            editorHeader = new Panel();
            _lblMode = new Label();
            lblEditorSubtitle = new Label();
            lblEditorTitle = new Label();
            lblNamaProduk = new Label();
            txtNamaProduk = new TextBox();
            lblHarga = new Label();
            nudHarga = new NumericUpDown();
            lblStok = new Label();
            nudStok = new NumericUpDown();
            lblSatuan = new Label();
            cmbSatuan = new ComboBox();
            actionLayout = new TableLayoutPanel();
            btnTambah = new Button();
            btnUbah = new Button();
            btnHapus = new Button();
            btnReset = new Button();
            alertPanel = new Panel();
            _lblAlertDescription = new Label();
            _lblAlertTitle = new Label();
            lblShortcuts = new Label();
            label7 = new Label();
            dgvProduk = new DataGridView();
            colStatus = new DataGridViewTextBoxColumn();
            colTambahStok = new DataGridViewButtonColumn();
            label3 = new Label();
            mainPanel = new Panel();
            topBar = new Panel();
            lblShiftStatus = new Label();
            lblDatabaseStatus = new Label();
            bodyLayout = new TableLayoutPanel();
            headingPanel = new Panel();
            lblSyncStatus = new Label();
            summaryRow = new TableLayoutPanel();
            metricProdukPanel = new Panel();
            _lblJumlahProduk = new Label();
            lblMetricProduk = new Label();
            metricStokPanel = new Panel();
            _lblTotalStok = new Label();
            lblMetricStok = new Label();
            metricRendahPanel = new Panel();
            _lblStokRendah = new Label();
            lblMetricRendah = new Label();
            workspace = new TableLayoutPanel();
            catalogLayout = new TableLayoutPanel();
            catalogHeader = new Panel();
            lblCatalogHint = new Label();
            _lblTableCount = new Label();
            searchPanel = new TableLayoutPanel();
            txtCari = new TextBox();
            btnRefresh = new Button();
            catalogFooter = new Panel();
            _lblTableFooter = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            editorLayout.SuspendLayout();
            editorHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudHarga).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudStok).BeginInit();
            actionLayout.SuspendLayout();
            alertPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProduk).BeginInit();
            mainPanel.SuspendLayout();
            topBar.SuspendLayout();
            bodyLayout.SuspendLayout();
            headingPanel.SuspendLayout();
            summaryRow.SuspendLayout();
            metricProdukPanel.SuspendLayout();
            metricStokPanel.SuspendLayout();
            metricRendahPanel.SuspendLayout();
            workspace.SuspendLayout();
            catalogLayout.SuspendLayout();
            catalogHeader.SuspendLayout();
            searchPanel.SuspendLayout();
            catalogFooter.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(27, 77, 46);
            panel1.Controls.Add(btnLogout);
            panel1.Controls.Add(btnMenuLaporan);
            panel1.Controls.Add(btnMenuPelanggan);
            panel1.Controls.Add(btnMenuTransaksi);
            panel1.Controls.Add(btnMenuProduk);
            panel1.Controls.Add(btnMenuDashboard);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(4);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(8);
            panel1.Size = new Size(275, 851);
            panel1.TabIndex = 0;
            // 
            // btnLogout
            // 
            btnLogout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnLogout.BackColor = Color.FromArgb(27, 77, 46);
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLogout.ForeColor = Color.FromArgb(225, 239, 227);
            btnLogout.Location = new Point(8, 781);
            btnLogout.Margin = new Padding(4);
            btnLogout.Name = "btnLogout";
            btnLogout.Padding = new Padding(9, 0, 0, 0);
            btnLogout.Size = new Size(260, 45);
            btnLogout.TabIndex = 7;
            btnLogout.Text = "↪  Keluar (F10)";
            btnLogout.TextAlign = ContentAlignment.MiddleLeft;
            btnLogout.UseMnemonic = false;
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += BtnLogout_Click;
            // 
            // btnMenuLaporan
            // 
            btnMenuLaporan.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnMenuLaporan.BackColor = Color.FromArgb(27, 77, 46);
            btnMenuLaporan.FlatAppearance.BorderSize = 0;
            btnMenuLaporan.FlatStyle = FlatStyle.Flat;
            btnMenuLaporan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnMenuLaporan.ForeColor = Color.FromArgb(225, 239, 227);
            btnMenuLaporan.Location = new Point(8, 358);
            btnMenuLaporan.Margin = new Padding(4);
            btnMenuLaporan.Name = "btnMenuLaporan";
            btnMenuLaporan.Padding = new Padding(9, 0, 0, 0);
            btnMenuLaporan.Size = new Size(260, 45);
            btnMenuLaporan.TabIndex = 4;
            btnMenuLaporan.Text = "▥  Laporan Penjualan";
            btnMenuLaporan.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuLaporan.UseMnemonic = false;
            btnMenuLaporan.UseVisualStyleBackColor = false;
            btnMenuLaporan.Click += BtnMenuLaporan_Click;
            // 
            // btnMenuPelanggan
            // 
            btnMenuPelanggan.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnMenuPelanggan.BackColor = Color.FromArgb(27, 77, 46);
            btnMenuPelanggan.FlatAppearance.BorderSize = 0;
            btnMenuPelanggan.FlatStyle = FlatStyle.Flat;
            btnMenuPelanggan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnMenuPelanggan.ForeColor = Color.FromArgb(225, 239, 227);
            btnMenuPelanggan.Location = new Point(8, 305);
            btnMenuPelanggan.Margin = new Padding(4);
            btnMenuPelanggan.Name = "btnMenuPelanggan";
            btnMenuPelanggan.Padding = new Padding(9, 0, 0, 0);
            btnMenuPelanggan.Size = new Size(260, 45);
            btnMenuPelanggan.TabIndex = 3;
            btnMenuPelanggan.Text = "♧  Data Pelanggan";
            btnMenuPelanggan.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuPelanggan.UseMnemonic = false;
            btnMenuPelanggan.UseVisualStyleBackColor = false;
            btnMenuPelanggan.Click += BtnMenuPelanggan_Click;
            // 
            // btnMenuTransaksi
            // 
            btnMenuTransaksi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnMenuTransaksi.BackColor = Color.FromArgb(27, 77, 46);
            btnMenuTransaksi.FlatAppearance.BorderSize = 0;
            btnMenuTransaksi.FlatStyle = FlatStyle.Flat;
            btnMenuTransaksi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnMenuTransaksi.ForeColor = Color.FromArgb(225, 239, 227);
            btnMenuTransaksi.Location = new Point(8, 252);
            btnMenuTransaksi.Margin = new Padding(4);
            btnMenuTransaksi.Name = "btnMenuTransaksi";
            btnMenuTransaksi.Padding = new Padding(9, 0, 0, 0);
            btnMenuTransaksi.Size = new Size(260, 45);
            btnMenuTransaksi.TabIndex = 2;
            btnMenuTransaksi.Text = "▤  Transaksi Penjualan";
            btnMenuTransaksi.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuTransaksi.UseMnemonic = false;
            btnMenuTransaksi.UseVisualStyleBackColor = false;
            btnMenuTransaksi.Click += BtnMenuTransaksi_Click;
            // 
            // btnMenuProduk
            // 
            btnMenuProduk.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnMenuProduk.BackColor = Color.FromArgb(47, 122, 74);
            btnMenuProduk.FlatAppearance.BorderSize = 0;
            btnMenuProduk.FlatStyle = FlatStyle.Flat;
            btnMenuProduk.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnMenuProduk.ForeColor = Color.White;
            btnMenuProduk.Location = new Point(8, 200);
            btnMenuProduk.Margin = new Padding(4);
            btnMenuProduk.Name = "btnMenuProduk";
            btnMenuProduk.Padding = new Padding(9, 0, 0, 0);
            btnMenuProduk.Size = new Size(260, 45);
            btnMenuProduk.TabIndex = 1;
            btnMenuProduk.Text = "▣  Data Produk";
            btnMenuProduk.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuProduk.UseMnemonic = false;
            btnMenuProduk.UseVisualStyleBackColor = false;
            btnMenuProduk.Click += BtnRefresh_Click;
            // 
            // btnMenuDashboard
            // 
            btnMenuDashboard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnMenuDashboard.BackColor = Color.FromArgb(27, 77, 46);
            btnMenuDashboard.FlatAppearance.BorderSize = 0;
            btnMenuDashboard.FlatStyle = FlatStyle.Flat;
            btnMenuDashboard.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnMenuDashboard.ForeColor = Color.FromArgb(225, 239, 227);
            btnMenuDashboard.Location = new Point(8, 148);
            btnMenuDashboard.Margin = new Padding(4);
            btnMenuDashboard.Name = "btnMenuDashboard";
            btnMenuDashboard.Padding = new Padding(9, 0, 0, 0);
            btnMenuDashboard.Size = new Size(260, 45);
            btnMenuDashboard.TabIndex = 0;
            btnMenuDashboard.Text = "▦  Dashboard";
            btnMenuDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuDashboard.UseMnemonic = false;
            btnMenuDashboard.UseVisualStyleBackColor = false;
            btnMenuDashboard.Click += BtnMenuDashboard_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(19, 66, 36);
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(lblNamaUser);
            panel2.Controls.Add(lblRole);
            panel2.Location = new Point(8, 52);
            panel2.Margin = new Padding(4);
            panel2.Name = "panel2";
            panel2.Size = new Size(260, 77);
            panel2.TabIndex = 1;
            // 
            // lblNamaUser
            // 
            lblNamaUser.AutoEllipsis = true;
            lblNamaUser.Font = new Font("Segoe UI", 9F);
            lblNamaUser.ForeColor = Color.FromArgb(190, 220, 195);
            lblNamaUser.Location = new Point(10, 42);
            lblNamaUser.Margin = new Padding(4, 0, 4, 0);
            lblNamaUser.Name = "lblNamaUser";
            lblNamaUser.Size = new Size(235, 28);
            lblNamaUser.TabIndex = 1;
            lblNamaUser.Text = "Admin";
            // 
            // lblRole
            // 
            lblRole.AutoEllipsis = true;
            lblRole.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRole.ForeColor = Color.White;
            lblRole.Location = new Point(10, 10);
            lblRole.Margin = new Padding(4, 0, 4, 0);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(235, 28);
            lblRole.TabIndex = 0;
            lblRole.Text = "Administrator";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(11, 11);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(154, 20);
            label1.TabIndex = 0;
            label1.Text = "●  ARBAY FARM POS";
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(243, 250, 245);
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Controls.Add(editorLayout);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(828, 0);
            panel3.Margin = new Padding(0);
            panel3.Name = "panel3";
            panel3.Padding = new Padding(20);
            panel3.Size = new Size(447, 653);
            panel3.TabIndex = 12;
            // 
            // editorLayout
            // 
            editorLayout.BackColor = Color.FromArgb(243, 250, 245);
            editorLayout.ColumnCount = 1;
            editorLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            editorLayout.Controls.Add(editorHeader, 0, 0);
            editorLayout.Controls.Add(lblNamaProduk, 0, 1);
            editorLayout.Controls.Add(txtNamaProduk, 0, 2);
            editorLayout.Controls.Add(lblHarga, 0, 3);
            editorLayout.Controls.Add(nudHarga, 0, 4);
            editorLayout.Controls.Add(lblStok, 0, 5);
            editorLayout.Controls.Add(nudStok, 0, 6);
            editorLayout.Controls.Add(lblSatuan, 0, 7);
            editorLayout.Controls.Add(cmbSatuan, 0, 8);
            editorLayout.Controls.Add(actionLayout, 0, 9);
            editorLayout.Controls.Add(alertPanel, 0, 10);
            editorLayout.Controls.Add(lblShortcuts, 0, 11);
            editorLayout.Dock = DockStyle.Fill;
            editorLayout.Location = new Point(20, 20);
            editorLayout.Margin = new Padding(4);
            editorLayout.Name = "editorLayout";
            editorLayout.RowCount = 12;
            editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 110F));
            editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 85F));
            editorLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            editorLayout.Size = new Size(405, 611);
            editorLayout.TabIndex = 0;
            // 
            // editorHeader
            // 
            editorHeader.Controls.Add(_lblMode);
            editorHeader.Controls.Add(lblEditorSubtitle);
            editorHeader.Controls.Add(lblEditorTitle);
            editorHeader.Dock = DockStyle.Fill;
            editorHeader.Location = new Point(4, 4);
            editorHeader.Margin = new Padding(4);
            editorHeader.Name = "editorHeader";
            editorHeader.Size = new Size(397, 52);
            editorHeader.TabIndex = 0;
            // 
            // _lblMode
            // 
            _lblMode.BackColor = Color.FromArgb(27, 77, 46);
            _lblMode.Dock = DockStyle.Right;
            _lblMode.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _lblMode.ForeColor = Color.White;
            _lblMode.Location = new Point(237, 0);
            _lblMode.Margin = new Padding(4, 0, 4, 0);
            _lblMode.Name = "_lblMode";
            _lblMode.Size = new Size(160, 52);
            _lblMode.TabIndex = 2;
            _lblMode.Text = "MODE: TAMBAH BARU";
            _lblMode.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblEditorSubtitle
            // 
            lblEditorSubtitle.Font = new Font("Segoe UI", 9F);
            lblEditorSubtitle.ForeColor = Color.FromArgb(90, 105, 94);
            lblEditorSubtitle.Location = new Point(0, 32);
            lblEditorSubtitle.Margin = new Padding(4, 0, 4, 0);
            lblEditorSubtitle.Name = "lblEditorSubtitle";
            lblEditorSubtitle.Size = new Size(238, 28);
            lblEditorSubtitle.TabIndex = 1;
            lblEditorSubtitle.Text = "Ubah rincian atau entri item baru";
            // 
            // lblEditorTitle
            // 
            lblEditorTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblEditorTitle.ForeColor = Color.FromArgb(27, 77, 46);
            lblEditorTitle.Location = new Point(0, 0);
            lblEditorTitle.Margin = new Padding(4, 0, 4, 0);
            lblEditorTitle.Name = "lblEditorTitle";
            lblEditorTitle.Size = new Size(188, 35);
            lblEditorTitle.TabIndex = 0;
            lblEditorTitle.Text = "Form Produk";
            // 
            // lblNamaProduk
            // 
            lblNamaProduk.AutoEllipsis = true;
            lblNamaProduk.Dock = DockStyle.Fill;
            lblNamaProduk.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblNamaProduk.ForeColor = Color.FromArgb(27, 77, 46);
            lblNamaProduk.Location = new Point(4, 60);
            lblNamaProduk.Margin = new Padding(4, 0, 4, 0);
            lblNamaProduk.Name = "lblNamaProduk";
            lblNamaProduk.Size = new Size(397, 35);
            lblNamaProduk.TabIndex = 2;
            lblNamaProduk.Text = "Nama Produk *";
            // 
            // txtNamaProduk
            // 
            txtNamaProduk.BorderStyle = BorderStyle.FixedSingle;
            txtNamaProduk.Dock = DockStyle.Fill;
            txtNamaProduk.Font = new Font("Segoe UI", 10F);
            txtNamaProduk.Location = new Point(4, 99);
            txtNamaProduk.Margin = new Padding(4);
            txtNamaProduk.Name = "txtNamaProduk";
            txtNamaProduk.PlaceholderText = "Masukkan nama produk";
            txtNamaProduk.Size = new Size(397, 30);
            txtNamaProduk.TabIndex = 3;
            // 
            // lblHarga
            // 
            lblHarga.AutoEllipsis = true;
            lblHarga.Dock = DockStyle.Fill;
            lblHarga.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblHarga.ForeColor = Color.FromArgb(27, 77, 46);
            lblHarga.Location = new Point(4, 140);
            lblHarga.Margin = new Padding(4, 0, 4, 0);
            lblHarga.Name = "lblHarga";
            lblHarga.Size = new Size(397, 35);
            lblHarga.TabIndex = 4;
            lblHarga.Text = "Harga (Rp)";
            // 
            // nudHarga
            // 
            nudHarga.Dock = DockStyle.Fill;
            nudHarga.Font = new Font("Segoe UI", 10F);
            nudHarga.Location = new Point(4, 179);
            nudHarga.Margin = new Padding(4);
            nudHarga.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            nudHarga.Name = "nudHarga";
            nudHarga.Size = new Size(397, 30);
            nudHarga.TabIndex = 5;
            nudHarga.ThousandsSeparator = true;
            // 
            // lblStok
            // 
            lblStok.AutoEllipsis = true;
            lblStok.Dock = DockStyle.Fill;
            lblStok.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblStok.ForeColor = Color.FromArgb(27, 77, 46);
            lblStok.Location = new Point(4, 220);
            lblStok.Margin = new Padding(4, 0, 4, 0);
            lblStok.Name = "lblStok";
            lblStok.Size = new Size(397, 35);
            lblStok.TabIndex = 6;
            lblStok.Text = "Stok";
            // 
            // nudStok
            // 
            nudStok.Dock = DockStyle.Fill;
            nudStok.Font = new Font("Segoe UI", 10F);
            nudStok.Location = new Point(4, 259);
            nudStok.Margin = new Padding(4);
            nudStok.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudStok.Name = "nudStok";
            nudStok.Size = new Size(397, 30);
            nudStok.TabIndex = 7;
            // 
            // lblSatuan
            // 
            lblSatuan.AutoEllipsis = true;
            lblSatuan.Dock = DockStyle.Fill;
            lblSatuan.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSatuan.ForeColor = Color.FromArgb(27, 77, 46);
            lblSatuan.Location = new Point(2, 300);
            lblSatuan.Margin = new Padding(2, 0, 2, 0);
            lblSatuan.Name = "lblSatuan";
            lblSatuan.Size = new Size(401, 35);
            lblSatuan.TabIndex = 8;
            lblSatuan.Text = "Satuan";
            // 
            // cmbSatuan
            // 
            cmbSatuan.Dock = DockStyle.Fill;
            cmbSatuan.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSatuan.Font = new Font("Segoe UI", 10F);
            cmbSatuan.Items.AddRange(new object[] { "butir", "tray", "box", "kg", "pak", "pcs" });
            cmbSatuan.Location = new Point(2, 337);
            cmbSatuan.Margin = new Padding(2);
            cmbSatuan.Name = "cmbSatuan";
            cmbSatuan.Size = new Size(401, 31);
            cmbSatuan.TabIndex = 8;
            // 
            // actionLayout
            // 
            actionLayout.ColumnCount = 2;
            actionLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            actionLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            actionLayout.Controls.Add(btnTambah, 0, 0);
            actionLayout.Controls.Add(btnUbah, 1, 0);
            actionLayout.Controls.Add(btnHapus, 0, 1);
            actionLayout.Controls.Add(btnReset, 1, 1);
            actionLayout.Dock = DockStyle.Fill;
            actionLayout.Location = new Point(4, 384);
            actionLayout.Margin = new Padding(4);
            actionLayout.Name = "actionLayout";
            actionLayout.RowCount = 2;
            actionLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            actionLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            actionLayout.Size = new Size(397, 102);
            actionLayout.TabIndex = 8;
            // 
            // btnTambah
            // 
            btnTambah.BackColor = Color.FromArgb(27, 77, 46);
            btnTambah.Dock = DockStyle.Fill;
            btnTambah.FlatAppearance.BorderSize = 0;
            btnTambah.FlatStyle = FlatStyle.Flat;
            btnTambah.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnTambah.ForeColor = Color.White;
            btnTambah.Location = new Point(2, 2);
            btnTambah.Margin = new Padding(2);
            btnTambah.Name = "btnTambah";
            btnTambah.Size = new Size(194, 47);
            btnTambah.TabIndex = 0;
            btnTambah.Text = "⊕  Tambah Baru";
            btnTambah.UseVisualStyleBackColor = false;
            btnTambah.Click += BtnTambah_Click;
            // 
            // btnUbah
            // 
            btnUbah.BackColor = Color.FromArgb(46, 125, 79);
            btnUbah.Dock = DockStyle.Fill;
            btnUbah.FlatAppearance.BorderSize = 0;
            btnUbah.FlatStyle = FlatStyle.Flat;
            btnUbah.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnUbah.ForeColor = Color.White;
            btnUbah.Location = new Point(200, 2);
            btnUbah.Margin = new Padding(2);
            btnUbah.Name = "btnUbah";
            btnUbah.Size = new Size(195, 47);
            btnUbah.TabIndex = 1;
            btnUbah.Text = "✓  Simpan";
            btnUbah.UseVisualStyleBackColor = false;
            btnUbah.Click += BtnUbah_Click;
            // 
            // btnHapus
            // 
            btnHapus.BackColor = Color.FromArgb(192, 57, 43);
            btnHapus.Dock = DockStyle.Fill;
            btnHapus.FlatAppearance.BorderSize = 0;
            btnHapus.FlatStyle = FlatStyle.Flat;
            btnHapus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnHapus.ForeColor = Color.White;
            btnHapus.Location = new Point(2, 53);
            btnHapus.Margin = new Padding(2);
            btnHapus.Name = "btnHapus";
            btnHapus.Size = new Size(194, 47);
            btnHapus.TabIndex = 2;
            btnHapus.Text = "▣  Hapus";
            btnHapus.UseVisualStyleBackColor = false;
            btnHapus.Click += BtnHapus_Click;
            // 
            // btnReset
            // 
            btnReset.BackColor = Color.White;
            btnReset.Dock = DockStyle.Fill;
            btnReset.FlatAppearance.BorderColor = Color.FromArgb(27, 77, 46);
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnReset.ForeColor = Color.FromArgb(27, 77, 46);
            btnReset.Location = new Point(200, 53);
            btnReset.Margin = new Padding(2);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(195, 47);
            btnReset.TabIndex = 3;
            btnReset.Text = "↻  Reset Form";
            btnReset.UseVisualStyleBackColor = false;
            btnReset.Click += BtnReset_Click;
            // 
            // alertPanel
            // 
            alertPanel.BackColor = Color.FromArgb(205, 244, 215);
            alertPanel.Controls.Add(_lblAlertDescription);
            alertPanel.Controls.Add(_lblAlertTitle);
            alertPanel.Dock = DockStyle.Fill;
            alertPanel.Location = new Point(4, 494);
            alertPanel.Margin = new Padding(4);
            alertPanel.Name = "alertPanel";
            alertPanel.Padding = new Padding(10, 5, 10, 4);
            alertPanel.Size = new Size(397, 77);
            alertPanel.TabIndex = 9;
            // 
            // _lblAlertDescription
            // 
            _lblAlertDescription.Dock = DockStyle.Fill;
            _lblAlertDescription.Font = new Font("Segoe UI", 9F);
            _lblAlertDescription.ForeColor = Color.FromArgb(46, 125, 79);
            _lblAlertDescription.Location = new Point(10, 27);
            _lblAlertDescription.Margin = new Padding(4, 0, 4, 0);
            _lblAlertDescription.Name = "_lblAlertDescription";
            _lblAlertDescription.Size = new Size(377, 46);
            _lblAlertDescription.TabIndex = 1;
            _lblAlertDescription.Text = "Pilih produk dari tabel atau isi form baru.";
            // 
            // _lblAlertTitle
            // 
            _lblAlertTitle.Dock = DockStyle.Top;
            _lblAlertTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _lblAlertTitle.ForeColor = Color.FromArgb(46, 125, 79);
            _lblAlertTitle.Location = new Point(10, 5);
            _lblAlertTitle.Margin = new Padding(4, 0, 4, 0);
            _lblAlertTitle.Name = "_lblAlertTitle";
            _lblAlertTitle.Size = new Size(377, 22);
            _lblAlertTitle.TabIndex = 0;
            _lblAlertTitle.Text = "Siap mengelola produk";
            // 
            // lblShortcuts
            // 
            lblShortcuts.Dock = DockStyle.Fill;
            lblShortcuts.Font = new Font("Segoe UI", 9F);
            lblShortcuts.ForeColor = Color.FromArgb(90, 105, 94);
            lblShortcuts.Location = new Point(4, 575);
            lblShortcuts.Margin = new Padding(4, 0, 4, 0);
            lblShortcuts.Name = "lblShortcuts";
            lblShortcuts.Size = new Size(397, 36);
            lblShortcuts.TabIndex = 3;
            lblShortcuts.Text = "[F2] Simpan     [F4] Tambah Baru     [Del] Hapus";
            lblShortcuts.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Dock = DockStyle.Left;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label7.ForeColor = Color.FromArgb(27, 77, 46);
            label7.Location = new Point(10, 0);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(156, 20);
            label7.TabIndex = 0;
            label7.Text = "Katalog Produk Aktif";
            label7.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dgvProduk
            // 
            dgvProduk.AllowUserToAddRows = false;
            dgvProduk.AllowUserToDeleteRows = false;
            dgvProduk.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(243, 250, 245);
            dgvProduk.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvProduk.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProduk.BackgroundColor = Color.White;
            dgvProduk.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(27, 77, 46);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvProduk.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvProduk.ColumnHeadersHeight = 36;
            dgvProduk.Columns.AddRange(new DataGridViewColumn[] { colStatus, colTambahStok });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(204, 232, 211);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(27, 77, 46);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvProduk.DefaultCellStyle = dataGridViewCellStyle3;
            dgvProduk.Dock = DockStyle.Fill;
            dgvProduk.EnableHeadersVisualStyles = false;
            dgvProduk.Location = new Point(4, 114);
            dgvProduk.Margin = new Padding(4);
            dgvProduk.MultiSelect = false;
            dgvProduk.Name = "dgvProduk";
            dgvProduk.ReadOnly = true;
            dgvProduk.RowHeadersVisible = false;
            dgvProduk.RowHeadersWidth = 51;
            dgvProduk.RowTemplate.Height = 34;
            dgvProduk.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProduk.Size = new Size(812, 500);
            dgvProduk.TabIndex = 13;
            dgvProduk.CellClick += DgvProduk_CellClick;
            dgvProduk.CellFormatting += DgvProduk_CellFormatting;
            dgvProduk.SelectionChanged += DgvProduk_SelectionChanged;
            // 
            // colStatus
            // 
            colStatus.FillWeight = 90F;
            colStatus.HeaderText = "STATUS";
            colStatus.MinimumWidth = 95;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // colTambahStok
            // 
            colTambahStok.FillWeight = 115F;
            colTambahStok.FlatStyle = FlatStyle.Flat;
            colTambahStok.HeaderText = "AKSI";
            colTambahStok.MinimumWidth = 120;
            colTambahStok.Name = "colTambahStok";
            colTambahStok.ReadOnly = true;
            colTambahStok.Text = "+ Tambah Stok";
            colTambahStok.UseColumnTextForButtonValue = true;
            // 
            // label3
            // 
            label3.Dock = DockStyle.Left;
            label3.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(27, 77, 46);
            label3.Location = new Point(0, 0);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(625, 72);
            label3.TabIndex = 0;
            label3.Text = "Manajemen Produk dan Stok";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // mainPanel
            // 
            mainPanel.BackColor = Color.FromArgb(232, 243, 228);
            mainPanel.Controls.Add(topBar);
            mainPanel.Controls.Add(bodyLayout);
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.Location = new Point(275, 0);
            mainPanel.Margin = new Padding(4);
            mainPanel.Name = "mainPanel";
            mainPanel.Size = new Size(1305, 851);
            mainPanel.TabIndex = 0;
            // 
            // topBar
            // 
            topBar.BackColor = Color.FromArgb(243, 250, 245);
            topBar.Controls.Add(lblShiftStatus);
            topBar.Controls.Add(lblDatabaseStatus);
            topBar.Dock = DockStyle.Top;
            topBar.Location = new Point(0, 0);
            topBar.Margin = new Padding(4);
            topBar.Name = "topBar";
            topBar.Padding = new Padding(18, 0, 18, 0);
            topBar.Size = new Size(1305, 48);
            topBar.TabIndex = 1;
            // 
            // lblShiftStatus
            // 
            lblShiftStatus.Dock = DockStyle.Right;
            lblShiftStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblShiftStatus.ForeColor = Color.FromArgb(90, 105, 94);
            lblShiftStatus.Location = new Point(1012, 0);
            lblShiftStatus.Margin = new Padding(4, 0, 4, 0);
            lblShiftStatus.Name = "lblShiftStatus";
            lblShiftStatus.Size = new Size(275, 48);
            lblShiftStatus.TabIndex = 1;
            lblShiftStatus.Text = "Shift Pagi: 07:00 - 15:00";
            lblShiftStatus.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDatabaseStatus
            // 
            lblDatabaseStatus.Dock = DockStyle.Left;
            lblDatabaseStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDatabaseStatus.ForeColor = Color.FromArgb(46, 125, 79);
            lblDatabaseStatus.Location = new Point(18, 0);
            lblDatabaseStatus.Margin = new Padding(4, 0, 4, 0);
            lblDatabaseStatus.Name = "lblDatabaseStatus";
            lblDatabaseStatus.Size = new Size(275, 48);
            lblDatabaseStatus.TabIndex = 0;
            lblDatabaseStatus.Text = "●  Server Lokal: Terhubung";
            lblDatabaseStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // bodyLayout
            // 
            bodyLayout.BackColor = Color.FromArgb(232, 243, 228);
            bodyLayout.ColumnCount = 1;
            bodyLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            bodyLayout.Controls.Add(headingPanel, 0, 0);
            bodyLayout.Controls.Add(summaryRow, 0, 1);
            bodyLayout.Controls.Add(workspace, 0, 2);
            bodyLayout.Dock = DockStyle.Fill;
            bodyLayout.Location = new Point(0, 0);
            bodyLayout.Margin = new Padding(4);
            bodyLayout.Name = "bodyLayout";
            bodyLayout.Padding = new Padding(15, 10, 15, 12);
            bodyLayout.RowCount = 3;
            bodyLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F));
            bodyLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 90F));
            bodyLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            bodyLayout.Size = new Size(1305, 851);
            bodyLayout.TabIndex = 0;
            // 
            // headingPanel
            // 
            headingPanel.BackColor = Color.FromArgb(232, 243, 228);
            headingPanel.Controls.Add(label3);
            headingPanel.Controls.Add(lblSyncStatus);
            headingPanel.Dock = DockStyle.Fill;
            headingPanel.Location = new Point(19, 14);
            headingPanel.Margin = new Padding(4);
            headingPanel.Name = "headingPanel";
            headingPanel.Size = new Size(1267, 72);
            headingPanel.TabIndex = 0;
            // 
            // lblSyncStatus
            // 
            lblSyncStatus.Dock = DockStyle.Right;
            lblSyncStatus.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblSyncStatus.ForeColor = Color.FromArgb(46, 125, 79);
            lblSyncStatus.Location = new Point(961, 0);
            lblSyncStatus.Margin = new Padding(4, 0, 4, 0);
            lblSyncStatus.Name = "lblSyncStatus";
            lblSyncStatus.Size = new Size(306, 72);
            lblSyncStatus.TabIndex = 2;
            lblSyncStatus.Text = "↻  SINKRONISASI LOKAL: AKTIF   ●";
            lblSyncStatus.TextAlign = ContentAlignment.MiddleRight;
            // 
            // summaryRow
            // 
            summaryRow.ColumnCount = 3;
            summaryRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            summaryRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            summaryRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            summaryRow.Controls.Add(metricProdukPanel, 0, 0);
            summaryRow.Controls.Add(metricStokPanel, 1, 0);
            summaryRow.Controls.Add(metricRendahPanel, 2, 0);
            summaryRow.Dock = DockStyle.Fill;
            summaryRow.Location = new Point(19, 94);
            summaryRow.Margin = new Padding(4);
            summaryRow.Name = "summaryRow";
            summaryRow.RowCount = 1;
            summaryRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            summaryRow.Size = new Size(1267, 82);
            summaryRow.TabIndex = 1;
            // 
            // metricProdukPanel
            // 
            metricProdukPanel.BackColor = Color.White;
            metricProdukPanel.Controls.Add(_lblJumlahProduk);
            metricProdukPanel.Controls.Add(lblMetricProduk);
            metricProdukPanel.Dock = DockStyle.Fill;
            metricProdukPanel.Location = new Point(0, 0);
            metricProdukPanel.Margin = new Padding(0, 0, 5, 0);
            metricProdukPanel.Name = "metricProdukPanel";
            metricProdukPanel.Padding = new Padding(10, 5, 8, 4);
            metricProdukPanel.Size = new Size(417, 82);
            metricProdukPanel.TabIndex = 0;
            // 
            // _lblJumlahProduk
            // 
            _lblJumlahProduk.Dock = DockStyle.Fill;
            _lblJumlahProduk.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            _lblJumlahProduk.ForeColor = Color.FromArgb(27, 77, 46);
            _lblJumlahProduk.Location = new Point(10, 36);
            _lblJumlahProduk.Margin = new Padding(4, 0, 4, 0);
            _lblJumlahProduk.Name = "_lblJumlahProduk";
            _lblJumlahProduk.Size = new Size(399, 42);
            _lblJumlahProduk.TabIndex = 1;
            _lblJumlahProduk.Text = "0 item";
            // 
            // lblMetricProduk
            // 
            lblMetricProduk.Dock = DockStyle.Top;
            lblMetricProduk.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMetricProduk.ForeColor = Color.FromArgb(90, 105, 94);
            lblMetricProduk.Location = new Point(10, 5);
            lblMetricProduk.Margin = new Padding(4, 0, 4, 0);
            lblMetricProduk.Name = "lblMetricProduk";
            lblMetricProduk.Size = new Size(399, 31);
            lblMetricProduk.TabIndex = 0;
            lblMetricProduk.Text = "JUMLAH PRODUK";
            // 
            // metricStokPanel
            // 
            metricStokPanel.BackColor = Color.White;
            metricStokPanel.Controls.Add(_lblTotalStok);
            metricStokPanel.Controls.Add(lblMetricStok);
            metricStokPanel.Dock = DockStyle.Fill;
            metricStokPanel.Location = new Point(422, 0);
            metricStokPanel.Margin = new Padding(0, 0, 5, 0);
            metricStokPanel.Name = "metricStokPanel";
            metricStokPanel.Padding = new Padding(10, 5, 8, 4);
            metricStokPanel.Size = new Size(417, 82);
            metricStokPanel.TabIndex = 1;
            // 
            // _lblTotalStok
            // 
            _lblTotalStok.Dock = DockStyle.Fill;
            _lblTotalStok.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            _lblTotalStok.ForeColor = Color.FromArgb(27, 77, 46);
            _lblTotalStok.Location = new Point(10, 25);
            _lblTotalStok.Margin = new Padding(4, 0, 4, 0);
            _lblTotalStok.Name = "_lblTotalStok";
            _lblTotalStok.Size = new Size(399, 53);
            _lblTotalStok.TabIndex = 1;
            _lblTotalStok.Text = "0 unit";
            // 
            // lblMetricStok
            // 
            lblMetricStok.Dock = DockStyle.Top;
            lblMetricStok.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMetricStok.ForeColor = Color.FromArgb(90, 105, 94);
            lblMetricStok.Location = new Point(10, 5);
            lblMetricStok.Margin = new Padding(4, 0, 4, 0);
            lblMetricStok.Name = "lblMetricStok";
            lblMetricStok.Size = new Size(399, 20);
            lblMetricStok.TabIndex = 0;
            lblMetricStok.Text = "TOTAL STOK TERSEDIA";
            // 
            // metricRendahPanel
            // 
            metricRendahPanel.BackColor = Color.White;
            metricRendahPanel.Controls.Add(_lblStokRendah);
            metricRendahPanel.Controls.Add(lblMetricRendah);
            metricRendahPanel.Dock = DockStyle.Fill;
            metricRendahPanel.Location = new Point(844, 0);
            metricRendahPanel.Margin = new Padding(0, 0, 5, 0);
            metricRendahPanel.Name = "metricRendahPanel";
            metricRendahPanel.Padding = new Padding(10, 5, 8, 4);
            metricRendahPanel.Size = new Size(418, 82);
            metricRendahPanel.TabIndex = 2;
            // 
            // _lblStokRendah
            // 
            _lblStokRendah.Dock = DockStyle.Fill;
            _lblStokRendah.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            _lblStokRendah.ForeColor = Color.FromArgb(27, 77, 46);
            _lblStokRendah.Location = new Point(10, 25);
            _lblStokRendah.Margin = new Padding(4, 0, 4, 0);
            _lblStokRendah.Name = "_lblStokRendah";
            _lblStokRendah.Size = new Size(400, 53);
            _lblStokRendah.TabIndex = 1;
            _lblStokRendah.Text = "0 produk";
            // 
            // lblMetricRendah
            // 
            lblMetricRendah.Dock = DockStyle.Top;
            lblMetricRendah.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMetricRendah.ForeColor = Color.FromArgb(90, 105, 94);
            lblMetricRendah.Location = new Point(10, 5);
            lblMetricRendah.Margin = new Padding(4, 0, 4, 0);
            lblMetricRendah.Name = "lblMetricRendah";
            lblMetricRendah.Size = new Size(400, 20);
            lblMetricRendah.TabIndex = 0;
            lblMetricRendah.Text = "STOK RENDAH (<50)";
            // 
            // workspace
            // 
            workspace.BackColor = Color.FromArgb(232, 243, 228);
            workspace.ColumnCount = 2;
            workspace.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            workspace.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            workspace.Controls.Add(catalogLayout, 0, 0);
            workspace.Controls.Add(panel3, 1, 0);
            workspace.Dock = DockStyle.Fill;
            workspace.Location = new Point(15, 186);
            workspace.Margin = new Padding(0, 6, 0, 0);
            workspace.Name = "workspace";
            workspace.RowCount = 1;
            workspace.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            workspace.Size = new Size(1275, 653);
            workspace.TabIndex = 2;
            // 
            // catalogLayout
            // 
            catalogLayout.BackColor = Color.White;
            catalogLayout.ColumnCount = 1;
            catalogLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            catalogLayout.Controls.Add(catalogHeader, 0, 0);
            catalogLayout.Controls.Add(searchPanel, 0, 1);
            catalogLayout.Controls.Add(catalogFooter, 0, 3);
            catalogLayout.Controls.Add(dgvProduk, 0, 2);
            catalogLayout.Dock = DockStyle.Fill;
            catalogLayout.Location = new Point(0, 0);
            catalogLayout.Margin = new Padding(0, 0, 8, 0);
            catalogLayout.Name = "catalogLayout";
            catalogLayout.RowCount = 4;
            catalogLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            catalogLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 65F));
            catalogLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            catalogLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            catalogLayout.Size = new Size(820, 653);
            catalogLayout.TabIndex = 0;
            // 
            // catalogHeader
            // 
            catalogHeader.BackColor = Color.FromArgb(243, 250, 245);
            catalogHeader.Controls.Add(lblCatalogHint);
            catalogHeader.Controls.Add(_lblTableCount);
            catalogHeader.Controls.Add(label7);
            catalogHeader.Dock = DockStyle.Fill;
            catalogHeader.Location = new Point(4, 4);
            catalogHeader.Margin = new Padding(4);
            catalogHeader.Name = "catalogHeader";
            catalogHeader.Padding = new Padding(10, 0, 10, 0);
            catalogHeader.Size = new Size(812, 37);
            catalogHeader.TabIndex = 0;
            // 
            // lblCatalogHint
            // 
            lblCatalogHint.Dock = DockStyle.Right;
            lblCatalogHint.Font = new Font("Segoe UI", 9F);
            lblCatalogHint.ForeColor = Color.FromArgb(90, 105, 94);
            lblCatalogHint.Location = new Point(564, 0);
            lblCatalogHint.Margin = new Padding(4, 0, 4, 0);
            lblCatalogHint.Name = "lblCatalogHint";
            lblCatalogHint.Size = new Size(238, 37);
            lblCatalogHint.TabIndex = 2;
            lblCatalogHint.Text = "Pilih baris untuk mengubah data";
            lblCatalogHint.TextAlign = ContentAlignment.MiddleRight;
            // 
            // _lblTableCount
            // 
            _lblTableCount.Dock = DockStyle.Left;
            _lblTableCount.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _lblTableCount.ForeColor = Color.FromArgb(90, 105, 94);
            _lblTableCount.Location = new Point(166, 0);
            _lblTableCount.Margin = new Padding(4, 0, 4, 0);
            _lblTableCount.Name = "_lblTableCount";
            _lblTableCount.Size = new Size(81, 37);
            _lblTableCount.TabIndex = 1;
            _lblTableCount.Text = "0 entri";
            _lblTableCount.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // searchPanel
            // 
            searchPanel.BackColor = Color.White;
            searchPanel.ColumnCount = 2;
            searchPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            searchPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 76F));
            searchPanel.Controls.Add(txtCari, 0, 0);
            searchPanel.Controls.Add(btnRefresh, 1, 0);
            searchPanel.Dock = DockStyle.Fill;
            searchPanel.Location = new Point(4, 49);
            searchPanel.Margin = new Padding(4);
            searchPanel.Name = "searchPanel";
            searchPanel.Padding = new Padding(10, 8, 8, 8);
            searchPanel.RowCount = 1;
            searchPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            searchPanel.Size = new Size(812, 57);
            searchPanel.TabIndex = 3;
            // 
            // txtCari
            // 
            txtCari.BackColor = Color.White;
            txtCari.BorderStyle = BorderStyle.FixedSingle;
            txtCari.Dock = DockStyle.Fill;
            txtCari.Font = new Font("Segoe UI", 10F);
            txtCari.ForeColor = Color.FromArgb(35, 45, 38);
            txtCari.Location = new Point(10, 8);
            txtCari.Margin = new Padding(0);
            txtCari.Name = "txtCari";
            txtCari.PlaceholderText = "Cari nama produk atau kode ID...";
            txtCari.Size = new Size(718, 30);
            txtCari.TabIndex = 0;
            txtCari.TextChanged += TxtCari_TextChanged;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.White;
            btnRefresh.Dock = DockStyle.Fill;
            btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(27, 77, 46);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.FromArgb(27, 77, 46);
            btnRefresh.Location = new Point(734, 8);
            btnRefresh.Margin = new Padding(6, 0, 0, 0);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(70, 41);
            btnRefresh.TabIndex = 1;
            btnRefresh.Text = "↻";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += BtnRefresh_Click;
            // 
            // catalogFooter
            // 
            catalogFooter.BackColor = Color.FromArgb(243, 250, 245);
            catalogFooter.Controls.Add(_lblTableFooter);
            catalogFooter.Dock = DockStyle.Fill;
            catalogFooter.Location = new Point(4, 622);
            catalogFooter.Margin = new Padding(4);
            catalogFooter.Name = "catalogFooter";
            catalogFooter.Padding = new Padding(10, 0, 10, 0);
            catalogFooter.Size = new Size(812, 27);
            catalogFooter.TabIndex = 14;
            // 
            // _lblTableFooter
            // 
            _lblTableFooter.Dock = DockStyle.Left;
            _lblTableFooter.Font = new Font("Segoe UI", 9F);
            _lblTableFooter.ForeColor = Color.FromArgb(90, 105, 94);
            _lblTableFooter.Location = new Point(10, 0);
            _lblTableFooter.Margin = new Padding(4, 0, 4, 0);
            _lblTableFooter.Name = "_lblTableFooter";
            _lblTableFooter.Size = new Size(300, 27);
            _lblTableFooter.TabIndex = 0;
            _lblTableFooter.Text = "Menampilkan 0 produk";
            _lblTableFooter.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // FormProduk
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(232, 243, 228);
            ClientSize = new Size(1580, 851);
            Controls.Add(mainPanel);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 9F);
            KeyPreview = true;
            Margin = new Padding(4);
            MinimumSize = new Size(799, 548);
            Name = "FormProduk";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Manajemen Produk dan Stok - Arbay Farm";
            Load += FormProduk_Load;
            KeyDown += FormProduk_KeyDown;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel3.ResumeLayout(false);
            editorLayout.ResumeLayout(false);
            editorLayout.PerformLayout();
            editorHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudHarga).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudStok).EndInit();
            actionLayout.ResumeLayout(false);
            alertPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvProduk).EndInit();
            mainPanel.ResumeLayout(false);
            topBar.ResumeLayout(false);
            bodyLayout.ResumeLayout(false);
            headingPanel.ResumeLayout(false);
            summaryRow.ResumeLayout(false);
            metricProdukPanel.ResumeLayout(false);
            metricStokPanel.ResumeLayout(false);
            metricRendahPanel.ResumeLayout(false);
            workspace.ResumeLayout(false);
            catalogLayout.ResumeLayout(false);
            catalogHeader.ResumeLayout(false);
            catalogHeader.PerformLayout();
            searchPanel.ResumeLayout(false);
            searchPanel.PerformLayout();
            catalogFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Panel panel1;
        private Button btnLogout;
        private Button btnMenuLaporan;
        private Button btnMenuPelanggan;
        private Button btnMenuTransaksi;
        private Button btnMenuProduk;
        private Button btnMenuDashboard;
        private Panel panel2;
        private Label lblRole;
        private Label lblNamaUser;
        private Label label1;
        private Panel panel3;
        private Label label7;
        private Label label3;
        private Label lblNamaProduk;
        private TextBox txtNamaProduk;
        private Label lblHarga;
        private NumericUpDown nudHarga;
        private Label lblStok;
        private NumericUpDown nudStok;
        private Label lblSatuan;
        private ComboBox cmbSatuan;
        private Button btnTambah;
        private Button btnUbah;
        private Button btnHapus;
        private Button btnReset;
        private DataGridView dgvProduk;
        private Panel mainPanel;
        private Panel topBar;
        private TableLayoutPanel bodyLayout;
        private Panel headingPanel;
        private TableLayoutPanel summaryRow;
        private Panel metricProdukPanel;
        private Panel metricStokPanel;
        private Panel metricRendahPanel;
        private TableLayoutPanel searchPanel;
        private TableLayoutPanel workspace;
        private TableLayoutPanel catalogLayout;
        private Panel catalogHeader;
        private Panel catalogFooter;
        private Panel editorHeader;
        private TableLayoutPanel editorLayout;
        private TableLayoutPanel actionLayout;
        private Panel alertPanel;
        private Label lblDatabaseStatus;
        private Label lblShiftStatus;
        private Label lblSyncStatus;
        private Label lblMetricProduk;
        private Label lblMetricStok;
        private Label lblMetricRendah;
        private Label _lblJumlahProduk;
        private Label _lblTotalStok;
        private Label _lblStokRendah;
        private Label _lblMode;
        private Label _lblAlertTitle;
        private Label _lblAlertDescription;
        private Label _lblTableCount;
        private Label _lblTableFooter;
        private Label lblCatalogHint;
        private Label lblEditorTitle;
        private Label lblEditorSubtitle;
        private Label lblShortcuts;
        private TextBox txtCari;
        private Button btnRefresh;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewButtonColumn colTambahStok;
    }
}