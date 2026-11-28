namespace ArbayFarmWinForms.Forms
{
    partial class FormPelanggan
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
            DataGridViewCellStyle dgvPelangganHead = new DataGridViewCellStyle();
            dgvPelangganHead.BackColor = Color.DarkGreen;
            dgvPelangganHead.ForeColor = Color.MintCream;
            dgvPelangganHead.SelectionBackColor = Color.DarkGreen;
            dgvPelangganHead.SelectionForeColor = Color.MintCream;
            dgvPelangganHead.Font = new Font("Open Sans", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            DataGridViewCellStyle dgvPelangganCell = new DataGridViewCellStyle();
            dgvPelangganCell.SelectionBackColor = Color.ForestGreen;
            dgvPelangganCell.SelectionForeColor = Color.White;
            dgvPelangganCell.Font = new Font("Open Sans", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DataGridViewCellStyle dgvRiwayatHead = new DataGridViewCellStyle();
            dgvRiwayatHead.BackColor = Color.DarkGreen;
            dgvRiwayatHead.ForeColor = Color.MintCream;
            dgvRiwayatHead.SelectionBackColor = Color.DarkGreen;
            dgvRiwayatHead.SelectionForeColor = Color.MintCream;
            dgvRiwayatHead.Font = new Font("Open Sans", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            DataGridViewCellStyle dgvRiwayatCell = new DataGridViewCellStyle();
            dgvRiwayatCell.SelectionBackColor = Color.ForestGreen;
            dgvRiwayatCell.SelectionForeColor = Color.White;
            dgvRiwayatCell.Font = new Font("Open Sans", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnMenuDashboard = new Button();
            btnMenuProduk = new Button();
            btnMenuTransaksi = new Button();
            btnMenuPelanggan = new Button();
            btnMenuLaporan = new Button();
            btnLogout = new Button();
            label2 = new Label();
            lblNamaUser = new Label();
            label4 = new Label();
            lblRole = new Label();
            panel2 = new Panel();
            label1 = new Label();
            panel1 = new Panel();
            lblJudul = new Label();
            lblId = new Label();
            txtId = new TextBox();
            lblNama = new Label();
            txtNama = new TextBox();
            lblTelepon = new Label();
            txtTelepon = new TextBox();
            lblAlamat = new Label();
            txtAlamat = new TextBox();
            btnTambah = new Button();
            btnUbah = new Button();
            btnHapus = new Button();
            btnBersihkan = new Button();
            panel3 = new Panel();
            txtCari = new TextBox();
            dgvPelanggan = new DataGridView();
            lblRiwayat = new Label();
            lblRingkasan = new Label();
            dgvRiwayat = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvPelanggan).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvRiwayat).BeginInit();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // btnMenuDashboard
            btnMenuDashboard.BackColor = Color.ForestGreen;
            btnMenuDashboard.Cursor = Cursors.Hand;
            btnMenuDashboard.FlatAppearance.BorderSize = 0;
            btnMenuDashboard.FlatStyle = FlatStyle.Flat;
            btnMenuDashboard.Font = new Font("Open Sans", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMenuDashboard.ForeColor = Color.MintCream;
            btnMenuDashboard.Location = new Point(12, 200);
            btnMenuDashboard.Size = new Size(285, 47);
            btnMenuDashboard.Text = "Dashboard";
            btnMenuDashboard.UseVisualStyleBackColor = false;
            btnMenuDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuDashboard.Name = "btnMenuDashboard";
            btnMenuDashboard.TabIndex = 0;
            // btnMenuProduk
            btnMenuProduk.BackColor = Color.ForestGreen;
            btnMenuProduk.Cursor = Cursors.Hand;
            btnMenuProduk.FlatAppearance.BorderSize = 0;
            btnMenuProduk.FlatStyle = FlatStyle.Flat;
            btnMenuProduk.Font = new Font("Open Sans", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMenuProduk.ForeColor = Color.MintCream;
            btnMenuProduk.Location = new Point(12, 253);
            btnMenuProduk.Size = new Size(285, 47);
            btnMenuProduk.Text = "Data Produk";
            btnMenuProduk.UseVisualStyleBackColor = false;
            btnMenuProduk.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuProduk.Name = "btnMenuProduk";
            btnMenuProduk.TabIndex = 1;
            // btnMenuTransaksi
            btnMenuTransaksi.BackColor = Color.ForestGreen;
            btnMenuTransaksi.Cursor = Cursors.Hand;
            btnMenuTransaksi.FlatAppearance.BorderSize = 0;
            btnMenuTransaksi.FlatStyle = FlatStyle.Flat;
            btnMenuTransaksi.Font = new Font("Open Sans", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMenuTransaksi.ForeColor = Color.MintCream;
            btnMenuTransaksi.Location = new Point(12, 306);
            btnMenuTransaksi.Size = new Size(285, 47);
            btnMenuTransaksi.Text = "Transaksi Penjualan";
            btnMenuTransaksi.UseVisualStyleBackColor = false;
            btnMenuTransaksi.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuTransaksi.Name = "btnMenuTransaksi";
            btnMenuTransaksi.TabIndex = 2;
            // btnMenuPelanggan
            btnMenuPelanggan.BackColor = Color.DarkGreen;
            btnMenuPelanggan.Cursor = Cursors.Hand;
            btnMenuPelanggan.FlatAppearance.BorderSize = 0;
            btnMenuPelanggan.FlatStyle = FlatStyle.Flat;
            btnMenuPelanggan.Font = new Font("Open Sans", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMenuPelanggan.ForeColor = Color.MintCream;
            btnMenuPelanggan.Location = new Point(12, 359);
            btnMenuPelanggan.Size = new Size(285, 47);
            btnMenuPelanggan.Text = "Data Pelanggan";
            btnMenuPelanggan.UseVisualStyleBackColor = false;
            btnMenuPelanggan.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuPelanggan.Name = "btnMenuPelanggan";
            btnMenuPelanggan.TabIndex = 3;
            // btnMenuLaporan
            btnMenuLaporan.BackColor = Color.ForestGreen;
            btnMenuLaporan.Cursor = Cursors.Hand;
            btnMenuLaporan.FlatAppearance.BorderSize = 0;
            btnMenuLaporan.FlatStyle = FlatStyle.Flat;
            btnMenuLaporan.Font = new Font("Open Sans", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMenuLaporan.ForeColor = Color.MintCream;
            btnMenuLaporan.Location = new Point(12, 412);
            btnMenuLaporan.Size = new Size(285, 47);
            btnMenuLaporan.Text = "Laporan Penjualan";
            btnMenuLaporan.UseVisualStyleBackColor = false;
            btnMenuLaporan.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuLaporan.Name = "btnMenuLaporan";
            btnMenuLaporan.TabIndex = 4;
            // btnLogout
            btnLogout.BackColor = Color.Red;
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Open Sans", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = Color.MintCream;
            btnLogout.Location = new Point(12, 546);
            btnLogout.Size = new Size(285, 47);
            btnLogout.Text = "Keluar";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Name = "btnLogout";
            btnLogout.TabIndex = 5;
            // label2
            label2.AutoSize = true;
            label2.Font = new Font("Open Sans", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.MintCream;
            label2.Location = new Point(16, 18);
            label2.Text = "Halo,";
            label2.Name = "label2";
            label2.TabIndex = 6;
            // lblNamaUser
            lblNamaUser.AutoSize = true;
            lblNamaUser.Font = new Font("Open Sans", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNamaUser.ForeColor = Color.MintCream;
            lblNamaUser.Location = new Point(74, 18);
            lblNamaUser.Text = "Admin";
            lblNamaUser.Name = "lblNamaUser";
            lblNamaUser.TabIndex = 7;
            // label4
            label4.AutoSize = true;
            label4.Font = new Font("Open Sans SemiBold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.MintCream;
            label4.Location = new Point(16, 41);
            label4.Text = "Peran :";
            label4.Name = "label4";
            label4.TabIndex = 8;
            // lblRole
            lblRole.AutoSize = true;
            lblRole.Font = new Font("Open Sans SemiBold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRole.ForeColor = Color.MintCream;
            lblRole.Location = new Point(74, 41);
            lblRole.Text = "Administrator";
            lblRole.Name = "lblRole";
            lblRole.TabIndex = 9;
            // panel2
            panel2.BackColor = Color.DarkGreen;
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Location = new Point(12, 92);
            panel2.Size = new Size(285, 82);
            panel2.Controls.Add(lblRole);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(lblNamaUser);
            panel2.Controls.Add(label2);
            panel2.Name = "panel2";
            panel2.TabIndex = 10;
            // label1
            label1.AutoSize = true;
            label1.Font = new Font("Open Sans ExtraBold", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.MintCream;
            label1.Location = new Point(12, 30);
            label1.Text = "ARBAY FARM";
            label1.Name = "label1";
            label1.TabIndex = 11;
            // panel1
            panel1.BackColor = Color.ForestGreen;
            panel1.Location = new Point(1, -1);
            panel1.Size = new Size(308, 682);
            panel1.Controls.Add(btnLogout);
            panel1.Controls.Add(btnMenuLaporan);
            panel1.Controls.Add(btnMenuPelanggan);
            panel1.Controls.Add(btnMenuTransaksi);
            panel1.Controls.Add(btnMenuProduk);
            panel1.Controls.Add(btnMenuDashboard);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(label1);
            panel1.Name = "panel1";
            panel1.TabIndex = 12;
            // lblJudul
            lblJudul.AutoSize = true;
            lblJudul.Font = new Font("Open Sans ExtraBold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblJudul.ForeColor = Color.DarkGreen;
            lblJudul.Location = new Point(328, 33);
            lblJudul.Text = "Kelola Data Pelanggan Arbay Farm";
            lblJudul.Name = "lblJudul";
            lblJudul.TabIndex = 13;
            // lblId
            lblId.AutoSize = true;
            lblId.Font = new Font("Open Sans", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblId.ForeColor = Color.DarkGreen;
            lblId.Location = new Point(24, 12);
            lblId.Text = "ID Pelanggan";
            lblId.Name = "lblId";
            lblId.TabIndex = 14;
            // txtId
            txtId.Font = new Font("Open Sans", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtId.Location = new Point(24, 40);
            txtId.Size = new Size(235, 29);
            txtId.ReadOnly = true;
            txtId.BackColor = Color.WhiteSmoke;
            txtId.TabStop = false;
            txtId.Name = "txtId";
            txtId.TabIndex = 15;
            // lblNama
            lblNama.AutoSize = true;
            lblNama.Font = new Font("Open Sans", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNama.ForeColor = Color.DarkGreen;
            lblNama.Location = new Point(24, 82);
            lblNama.Text = "Nama";
            lblNama.Name = "lblNama";
            lblNama.TabIndex = 16;
            // txtNama
            txtNama.Font = new Font("Open Sans", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNama.Location = new Point(24, 110);
            txtNama.Size = new Size(235, 29);
            txtNama.MaxLength = 100;
            txtNama.Name = "txtNama";
            txtNama.TabIndex = 17;
            // lblTelepon
            lblTelepon.AutoSize = true;
            lblTelepon.Font = new Font("Open Sans", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTelepon.ForeColor = Color.DarkGreen;
            lblTelepon.Location = new Point(24, 152);
            lblTelepon.Text = "No. Telepon";
            lblTelepon.Name = "lblTelepon";
            lblTelepon.TabIndex = 18;
            // txtTelepon
            txtTelepon.Font = new Font("Open Sans", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTelepon.Location = new Point(24, 180);
            txtTelepon.Size = new Size(235, 29);
            txtTelepon.MaxLength = 20;
            txtTelepon.Name = "txtTelepon";
            txtTelepon.TabIndex = 19;
            // lblAlamat
            lblAlamat.AutoSize = true;
            lblAlamat.Font = new Font("Open Sans", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAlamat.ForeColor = Color.DarkGreen;
            lblAlamat.Location = new Point(24, 222);
            lblAlamat.Text = "Alamat";
            lblAlamat.Name = "lblAlamat";
            lblAlamat.TabIndex = 20;
            // txtAlamat
            txtAlamat.Font = new Font("Open Sans", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAlamat.Location = new Point(24, 250);
            txtAlamat.Size = new Size(235, 90);
            txtAlamat.MaxLength = 200;
            txtAlamat.Multiline = true;
            txtAlamat.ScrollBars = ScrollBars.Vertical;
            txtAlamat.Name = "txtAlamat";
            txtAlamat.TabIndex = 21;
            // btnTambah
            btnTambah.BackColor = Color.ForestGreen;
            btnTambah.Cursor = Cursors.Hand;
            btnTambah.FlatAppearance.BorderSize = 0;
            btnTambah.FlatStyle = FlatStyle.Flat;
            btnTambah.Font = new Font("Open Sans", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTambah.ForeColor = Color.MintCream;
            btnTambah.Location = new Point(24, 356);
            btnTambah.Size = new Size(235, 40);
            btnTambah.Text = "Tambah";
            btnTambah.UseVisualStyleBackColor = false;
            btnTambah.Name = "btnTambah";
            btnTambah.TabIndex = 22;
            // btnUbah
            btnUbah.BackColor = Color.SteelBlue;
            btnUbah.Cursor = Cursors.Hand;
            btnUbah.FlatAppearance.BorderSize = 0;
            btnUbah.FlatStyle = FlatStyle.Flat;
            btnUbah.Font = new Font("Open Sans", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUbah.ForeColor = Color.MintCream;
            btnUbah.Location = new Point(24, 402);
            btnUbah.Size = new Size(235, 40);
            btnUbah.Text = "Ubah";
            btnUbah.UseVisualStyleBackColor = false;
            btnUbah.Name = "btnUbah";
            btnUbah.TabIndex = 23;
            // btnHapus
            btnHapus.BackColor = Color.Firebrick;
            btnHapus.Cursor = Cursors.Hand;
            btnHapus.FlatAppearance.BorderSize = 0;
            btnHapus.FlatStyle = FlatStyle.Flat;
            btnHapus.Font = new Font("Open Sans", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHapus.ForeColor = Color.MintCream;
            btnHapus.Location = new Point(24, 448);
            btnHapus.Size = new Size(235, 40);
            btnHapus.Text = "Hapus";
            btnHapus.UseVisualStyleBackColor = false;
            btnHapus.Name = "btnHapus";
            btnHapus.TabIndex = 24;
            // btnBersihkan
            btnBersihkan.BackColor = Color.DimGray;
            btnBersihkan.Cursor = Cursors.Hand;
            btnBersihkan.FlatAppearance.BorderSize = 0;
            btnBersihkan.FlatStyle = FlatStyle.Flat;
            btnBersihkan.Font = new Font("Open Sans", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBersihkan.ForeColor = Color.MintCream;
            btnBersihkan.Location = new Point(24, 494);
            btnBersihkan.Size = new Size(235, 40);
            btnBersihkan.Text = "Bersihkan";
            btnBersihkan.UseVisualStyleBackColor = false;
            btnBersihkan.Name = "btnBersihkan";
            btnBersihkan.TabIndex = 25;
            // panel3
            panel3.BackColor = Color.MintCream;
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Location = new Point(328, 91);
            panel3.Size = new Size(285, 552);
            panel3.Controls.Add(lblId);
            panel3.Controls.Add(txtId);
            panel3.Controls.Add(lblNama);
            panel3.Controls.Add(txtNama);
            panel3.Controls.Add(lblTelepon);
            panel3.Controls.Add(txtTelepon);
            panel3.Controls.Add(lblAlamat);
            panel3.Controls.Add(txtAlamat);
            panel3.Controls.Add(btnTambah);
            panel3.Controls.Add(btnUbah);
            panel3.Controls.Add(btnHapus);
            panel3.Controls.Add(btnBersihkan);
            panel3.Name = "panel3";
            panel3.TabIndex = 26;
            // txtCari
            txtCari.Font = new Font("Open Sans", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCari.Location = new Point(630, 91);
            txtCari.Size = new Size(610, 29);
            txtCari.PlaceholderText = "Cari nama atau nomor telepon...";
            txtCari.Name = "txtCari";
            txtCari.TabIndex = 27;
            // dgvPelanggan
            dgvPelanggan.AllowUserToAddRows = false;
            dgvPelanggan.AllowUserToDeleteRows = false;
            dgvPelanggan.AllowUserToResizeRows = false;
            dgvPelanggan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPelanggan.BackgroundColor = Color.MintCream;
            dgvPelanggan.BorderStyle = BorderStyle.FixedSingle;
            dgvPelanggan.ColumnHeadersDefaultCellStyle = dgvPelangganHead;
            dgvPelanggan.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPelanggan.DefaultCellStyle = dgvPelangganCell;
            dgvPelanggan.EnableHeadersVisualStyles = false;
            dgvPelanggan.Location = new Point(630, 128);
            dgvPelanggan.MultiSelect = false;
            dgvPelanggan.ReadOnly = true;
            dgvPelanggan.RowHeadersVisible = false;
            dgvPelanggan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPelanggan.Size = new Size(610, 285);
            dgvPelanggan.Name = "dgvPelanggan";
            dgvPelanggan.TabIndex = 28;
            // lblRiwayat
            lblRiwayat.AutoSize = true;
            lblRiwayat.Font = new Font("Open Sans", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRiwayat.ForeColor = Color.DarkGreen;
            lblRiwayat.Location = new Point(630, 422);
            lblRiwayat.Text = "Riwayat Pembelian";
            lblRiwayat.Name = "lblRiwayat";
            lblRiwayat.TabIndex = 29;
            // lblRingkasan
            lblRingkasan.AutoSize = true;
            lblRingkasan.Font = new Font("Open Sans", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRingkasan.ForeColor = Color.DarkGreen;
            lblRingkasan.Location = new Point(630, 448);
            lblRingkasan.Text = "Pilih pelanggan untuk melihat riwayat pembelian";
            lblRingkasan.Name = "lblRingkasan";
            lblRingkasan.TabIndex = 30;
            // dgvRiwayat
            dgvRiwayat.AllowUserToAddRows = false;
            dgvRiwayat.AllowUserToDeleteRows = false;
            dgvRiwayat.AllowUserToResizeRows = false;
            dgvRiwayat.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRiwayat.BackgroundColor = Color.MintCream;
            dgvRiwayat.BorderStyle = BorderStyle.FixedSingle;
            dgvRiwayat.ColumnHeadersDefaultCellStyle = dgvRiwayatHead;
            dgvRiwayat.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRiwayat.DefaultCellStyle = dgvRiwayatCell;
            dgvRiwayat.EnableHeadersVisualStyles = false;
            dgvRiwayat.Location = new Point(630, 474);
            dgvRiwayat.MultiSelect = false;
            dgvRiwayat.ReadOnly = true;
            dgvRiwayat.RowHeadersVisible = false;
            dgvRiwayat.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRiwayat.Size = new Size(610, 169);
            dgvRiwayat.Name = "dgvRiwayat";
            dgvRiwayat.TabIndex = 31;
            // FormPelanggan
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightGreen;
            ClientSize = new Size(1264, 681);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Controls.Add(panel1);
            Controls.Add(panel3);
            Controls.Add(lblJudul);
            Controls.Add(txtCari);
            Controls.Add(dgvPelanggan);
            Controls.Add(lblRiwayat);
            Controls.Add(lblRingkasan);
            Controls.Add(dgvRiwayat);
            Name = "FormPelanggan";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Data Pelanggan - Arbay Farm";
            Load += FormPelanggan_Load;
            btnMenuDashboard.Click += btnMenuDashboard_Click;
            btnMenuProduk.Click += btnMenuProduk_Click;
            btnMenuTransaksi.Click += btnMenuTransaksi_Click;
            btnMenuLaporan.Click += btnMenuLaporan_Click;
            btnLogout.Click += btnLogout_Click;
            btnTambah.Click += btnTambah_Click;
            btnUbah.Click += btnUbah_Click;
            btnHapus.Click += btnHapus_Click;
            btnBersihkan.Click += btnBersihkan_Click;
            txtCari.TextChanged += txtCari_TextChanged;
            dgvPelanggan.SelectionChanged += dgvPelanggan_SelectionChanged;
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel1.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPelanggan).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvRiwayat).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnMenuDashboard;
        private Button btnMenuProduk;
        private Button btnMenuTransaksi;
        private Button btnMenuPelanggan;
        private Button btnMenuLaporan;
        private Button btnLogout;
        private Label label2;
        private Label lblNamaUser;
        private Label label4;
        private Label lblRole;
        private Panel panel2;
        private Label label1;
        private Panel panel1;
        private Label lblJudul;
        private Label lblId;
        private TextBox txtId;
        private Label lblNama;
        private TextBox txtNama;
        private Label lblTelepon;
        private TextBox txtTelepon;
        private Label lblAlamat;
        private TextBox txtAlamat;
        private Button btnTambah;
        private Button btnUbah;
        private Button btnHapus;
        private Button btnBersihkan;
        private Panel panel3;
        private TextBox txtCari;
        private DataGridView dgvPelanggan;
        private Label lblRiwayat;
        private Label lblRingkasan;
        private DataGridView dgvRiwayat;
    }
}