namespace ArbayFarmWinForms.Forms
{
    partial class FormDashboard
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
            components = new System.ComponentModel.Container();
            dashboardContent = new Panel();
            dashboardLayout = new TableLayoutPanel();
            dashboardHeading = new Panel();
            dashboardTitle = new Label();
            dashboardSubtitle = new Label();
            dashboardCards = new TableLayoutPanel();
            dashboardOmzetCard = new Panel();
            dashboardOmzetTitle = new Label();
            _omzet = new Label();
            dashboardTransaksiCard = new Panel();
            dashboardTransaksiTitle = new Label();
            _transaksi = new Label();
            dashboardStokCard = new Panel();
            dashboardStokTitle = new Label();
            _stok = new Label();
            dashboardGridTitle = new Label();
            _gridStok = new DataGridView();
            dashboardNamaColumn = new DataGridViewTextBoxColumn();
            dashboardHargaColumn = new DataGridViewTextBoxColumn();
            dashboardStokColumn = new DataGridViewTextBoxColumn();
            dashboardUnitColumn = new DataGridViewTextBoxColumn();
            dashboardStatusColumn = new DataGridViewTextBoxColumn();
            SuspendLayout();
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(241, 252, 242);
            ClientSize = new Size(1264, 681);
            MinimumSize = new Size(1080, 650);
            Name = "FormDashboard";
            Text = "Dashboard - Arbay Farm POS";
            Font = new Font("Segoe UI", 9F);
            dashboardContent.SuspendLayout();
            dashboardLayout.SuspendLayout();
            dashboardHeading.SuspendLayout();
            dashboardCards.SuspendLayout();
            dashboardOmzetCard.SuspendLayout();
            dashboardTransaksiCard.SuspendLayout();
            dashboardStokCard.SuspendLayout();
            dashboardContent.BackColor = Color.FromArgb(241, 252, 242);
            dashboardContent.Dock = DockStyle.Fill;
            dashboardContent.Name = "dashboardContent";
            dashboardLayout.BackColor = Color.FromArgb(241, 252, 242);
            dashboardLayout.ColumnCount = 1;
            dashboardLayout.Dock = DockStyle.Fill;
            dashboardLayout.RowCount = 4;
            dashboardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 68F));
            dashboardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 104F));
            dashboardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            dashboardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            dashboardHeading.Dock = DockStyle.Fill;
            dashboardHeading.Name = "dashboardHeading";
            dashboardTitle.AutoSize = false;
            dashboardTitle.Dock = DockStyle.Top;
            dashboardTitle.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            dashboardTitle.ForeColor = Color.FromArgb(0, 43, 18);
            dashboardTitle.Location = new Point(0, 0);
            dashboardTitle.Name = "dashboardTitle";
            dashboardTitle.Size = new Size(760, 32);
            dashboardTitle.Text = "Ringkasan Operasional";
            dashboardTitle.TextAlign = ContentAlignment.MiddleLeft;
            dashboardSubtitle.AutoSize = false;
            dashboardSubtitle.Dock = DockStyle.Top;
            dashboardSubtitle.Font = new Font("Segoe UI", 9F);
            dashboardSubtitle.ForeColor = Color.FromArgb(90, 105, 94);
            dashboardSubtitle.Location = new Point(2, 36);
            dashboardSubtitle.Name = "dashboardSubtitle";
            dashboardSubtitle.Size = new Size(900, 22);
            dashboardSubtitle.Text = "Pantau penjualan dan persediaan Arbay Farm hari ini.";
            dashboardSubtitle.TextAlign = ContentAlignment.MiddleLeft;
            dashboardHeading.Controls.Add(dashboardTitle);
            dashboardHeading.Controls.Add(dashboardSubtitle);
            dashboardCards.ColumnCount = 3;
            dashboardCards.Dock = DockStyle.Fill;
            dashboardCards.Margin = new Padding(0, 0, 0, 10);
            dashboardCards.Name = "dashboardCards";
            dashboardCards.RowCount = 1;
            dashboardCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            dashboardCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            dashboardCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            dashboardOmzetCard.BackColor = Color.White;
            dashboardOmzetCard.Dock = DockStyle.Fill;
            dashboardOmzetCard.Margin = new Padding(0, 0, 10, 0);
            dashboardOmzetCard.Name = "dashboardOmzetCard";
            dashboardOmzetCard.Padding = new Padding(16, 12, 12, 10);
            dashboardOmzetTitle.AutoSize = false;
            dashboardOmzetTitle.Dock = DockStyle.Top;
            dashboardOmzetTitle.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            dashboardOmzetTitle.ForeColor = Color.FromArgb(90, 105, 94);
            dashboardOmzetTitle.Name = "dashboardOmzetTitle";
            dashboardOmzetTitle.Size = new Size(0, 20);
            dashboardOmzetTitle.Text = "OMZET HARI INI";
            dashboardOmzetTitle.TextAlign = ContentAlignment.MiddleLeft;
            _omzet.AutoSize = false;
            _omzet.Dock = DockStyle.Fill;
            _omzet.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            _omzet.ForeColor = Color.FromArgb(41, 107, 60);
            _omzet.Name = "lblOmzet";
            _omzet.Text = "Rp 0";
            _omzet.TextAlign = ContentAlignment.MiddleLeft;
            dashboardOmzetCard.Controls.Add(dashboardOmzetTitle);
            dashboardOmzetCard.Controls.Add(_omzet);
            dashboardTransaksiCard.BackColor = Color.White;
            dashboardTransaksiCard.Dock = DockStyle.Fill;
            dashboardTransaksiCard.Margin = new Padding(0, 0, 10, 0);
            dashboardTransaksiCard.Name = "dashboardTransaksiCard";
            dashboardTransaksiCard.Padding = new Padding(16, 12, 12, 10);
            dashboardTransaksiTitle.AutoSize = false;
            dashboardTransaksiTitle.Dock = DockStyle.Top;
            dashboardTransaksiTitle.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            dashboardTransaksiTitle.ForeColor = Color.FromArgb(90, 105, 94);
            dashboardTransaksiTitle.Name = "dashboardTransaksiTitle";
            dashboardTransaksiTitle.Size = new Size(0, 20);
            dashboardTransaksiTitle.Text = "TOTAL TRANSAKSI";
            dashboardTransaksiTitle.TextAlign = ContentAlignment.MiddleLeft;
            _transaksi.AutoSize = false;
            _transaksi.Dock = DockStyle.Fill;
            _transaksi.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            _transaksi.ForeColor = Color.FromArgb(41, 107, 60);
            _transaksi.Name = "lblTransaksi";
            _transaksi.Text = "0 transaksi";
            _transaksi.TextAlign = ContentAlignment.MiddleLeft;
            dashboardTransaksiCard.Controls.Add(dashboardTransaksiTitle);
            dashboardTransaksiCard.Controls.Add(_transaksi);
            dashboardStokCard.BackColor = Color.White;
            dashboardStokCard.Dock = DockStyle.Fill;
            dashboardStokCard.Name = "dashboardStokCard";
            dashboardStokCard.Padding = new Padding(16, 12, 12, 10);
            dashboardStokTitle.AutoSize = false;
            dashboardStokTitle.Dock = DockStyle.Top;
            dashboardStokTitle.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            dashboardStokTitle.ForeColor = Color.FromArgb(90, 105, 94);
            dashboardStokTitle.Name = "dashboardStokTitle";
            dashboardStokTitle.Size = new Size(0, 20);
            dashboardStokTitle.Text = "TOTAL STOK";
            dashboardStokTitle.TextAlign = ContentAlignment.MiddleLeft;
            _stok.AutoSize = false;
            _stok.Dock = DockStyle.Fill;
            _stok.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            _stok.ForeColor = Color.FromArgb(41, 107, 60);
            _stok.Name = "lblStokTotal";
            _stok.Text = "0 unit";
            _stok.TextAlign = ContentAlignment.MiddleLeft;
            dashboardStokCard.Controls.Add(dashboardStokTitle);
            dashboardStokCard.Controls.Add(_stok);
            dashboardCards.Controls.Add(dashboardOmzetCard, 0, 0);
            dashboardCards.Controls.Add(dashboardTransaksiCard, 1, 0);
            dashboardCards.Controls.Add(dashboardStokCard, 2, 0);
            dashboardGridTitle.AutoSize = false;
            dashboardGridTitle.Dock = DockStyle.Fill;
            dashboardGridTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            dashboardGridTitle.ForeColor = Color.FromArgb(0, 43, 18);
            dashboardGridTitle.Name = "dashboardGridTitle";
            dashboardGridTitle.Text = "Pantauan Stok Produk";
            dashboardGridTitle.TextAlign = ContentAlignment.MiddleLeft;
            _gridStok.AllowUserToAddRows = false;
            _gridStok.AutoGenerateColumns = false;
            _gridStok.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _gridStok.BackgroundColor = Color.White;
            _gridStok.BorderStyle = BorderStyle.None;
            _gridStok.ColumnHeadersHeight = 34;
            _gridStok.Columns.AddRange(new DataGridViewColumn[] { dashboardNamaColumn, dashboardHargaColumn, dashboardStokColumn, dashboardUnitColumn, dashboardStatusColumn });
            _gridStok.Dock = DockStyle.Fill;
            _gridStok.Name = "gridStok";
            _gridStok.ReadOnly = true;
            _gridStok.RowHeadersVisible = false;
            _gridStok.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dashboardNamaColumn.DataPropertyName = "nama";
            dashboardNamaColumn.HeaderText = "NAMA PRODUK";
            dashboardNamaColumn.Name = "Nama";
            dashboardHargaColumn.DataPropertyName = "harga";
            dashboardHargaColumn.DefaultCellStyle = new DataGridViewCellStyle { Format = "'Rp' #,##0" };
            dashboardHargaColumn.HeaderText = "HARGA";
            dashboardHargaColumn.Name = "Harga";
            dashboardStokColumn.DataPropertyName = "stok";
            dashboardStokColumn.HeaderText = "STOK";
            dashboardStokColumn.Name = "Stok";
            dashboardUnitColumn.DataPropertyName = "satuan";
            dashboardUnitColumn.HeaderText = "SATUAN";
            dashboardUnitColumn.Name = "Satuan";
            dashboardStatusColumn.DataPropertyName = "status";
            dashboardStatusColumn.HeaderText = "STATUS";
            dashboardStatusColumn.Name = "Status";
            dashboardLayout.Controls.Add(dashboardHeading, 0, 0);
            dashboardLayout.Controls.Add(dashboardCards, 0, 1);
            dashboardLayout.Controls.Add(dashboardGridTitle, 0, 2);
            dashboardLayout.Controls.Add(_gridStok, 0, 3);
            dashboardContent.Controls.Add(dashboardLayout);
            Controls.Add(dashboardContent);
            dashboardStokCard.ResumeLayout(false);
            dashboardTransaksiCard.ResumeLayout(false);
            dashboardOmzetCard.ResumeLayout(false);
            dashboardCards.ResumeLayout(false);
            dashboardHeading.ResumeLayout(false);
            dashboardLayout.ResumeLayout(false);
            dashboardContent.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel dashboardContent;
        private TableLayoutPanel dashboardLayout;
        private Panel dashboardHeading;
        private Label dashboardTitle;
        private Label dashboardSubtitle;
        private TableLayoutPanel dashboardCards;
        private Panel dashboardOmzetCard;
        private Label dashboardOmzetTitle;
        private Panel dashboardTransaksiCard;
        private Label dashboardTransaksiTitle;
        private Panel dashboardStokCard;
        private Label dashboardStokTitle;
        private Label dashboardGridTitle;
        private DataGridViewTextBoxColumn dashboardNamaColumn;
        private DataGridViewTextBoxColumn dashboardHargaColumn;
        private DataGridViewTextBoxColumn dashboardStokColumn;
        private DataGridViewTextBoxColumn dashboardUnitColumn;
        private DataGridViewTextBoxColumn dashboardStatusColumn;
        private Label _omzet;
        private Label _transaksi;
        private Label _stok;
        private DataGridView _gridStok;
    }
}