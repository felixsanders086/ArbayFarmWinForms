namespace ArbayFarmWinForms.Forms
{
    partial class FormLaporan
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
            reportContent = new Panel();
            reportLayout = new TableLayoutPanel();
            reportHeading = new Panel();
            reportSubtitle = new Label();
            reportTitle = new Label();
            reportFilters = new TableLayoutPanel();
            reportPeriodLabel = new Label();
            _periode = new ComboBox();
            reportStartLabel = new Label();
            _tanggalAwal = new DateTimePicker();
            reportEndLabel = new Label();
            _tanggalAkhir = new DateTimePicker();
            reportShowButton = new Button();
            reportDetailsButton = new Button();
            _total = new Label();
            reportPanel = new Panel();
            _grid = new DataGridView();
            reportContent.SuspendLayout();
            reportLayout.SuspendLayout();
            reportHeading.SuspendLayout();
            reportFilters.SuspendLayout();
            reportPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)_grid).BeginInit();
            SuspendLayout();
            // 
            // reportContent
            // 
            reportContent.BackColor = Color.FromArgb(241, 252, 242);
            reportContent.Controls.Add(reportLayout);
            reportContent.Dock = DockStyle.Fill;
            reportContent.Location = new Point(0, 0);
            reportContent.Margin = new Padding(4);
            reportContent.Name = "reportContent";
            reportContent.Size = new Size(1580, 851);
            reportContent.TabIndex = 0;
            // 
            // reportLayout
            // 
            reportLayout.BackColor = Color.FromArgb(241, 252, 242);
            reportLayout.ColumnCount = 1;
            reportLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            reportLayout.Controls.Add(reportHeading, 0, 0);
            reportLayout.Controls.Add(reportFilters, 0, 1);
            reportLayout.Controls.Add(reportPanel, 0, 2);
            reportLayout.Dock = DockStyle.Fill;
            reportLayout.Location = new Point(0, 0);
            reportLayout.Margin = new Padding(4);
            reportLayout.Name = "reportLayout";
            reportLayout.RowCount = 3;
            reportLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 85F));
            reportLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 88F));
            reportLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            reportLayout.Size = new Size(1580, 851);
            reportLayout.TabIndex = 0;
            // 
            // reportHeading
            // 
            reportHeading.Controls.Add(reportSubtitle);
            reportHeading.Controls.Add(reportTitle);
            reportHeading.Dock = DockStyle.Fill;
            reportHeading.Location = new Point(4, 4);
            reportHeading.Margin = new Padding(4);
            reportHeading.Name = "reportHeading";
            reportHeading.Size = new Size(1572, 77);
            reportHeading.TabIndex = 0;
            // 
            // reportSubtitle
            // 
            reportSubtitle.Dock = DockStyle.Top;
            reportSubtitle.Font = new Font("Segoe UI", 9F);
            reportSubtitle.ForeColor = Color.FromArgb(90, 105, 94);
            reportSubtitle.Location = new Point(0, 40);
            reportSubtitle.Margin = new Padding(4, 0, 4, 0);
            reportSubtitle.Name = "reportSubtitle";
            reportSubtitle.Size = new Size(1572, 30);
            reportSubtitle.TabIndex = 0;
            reportSubtitle.Text = "Tinjau transaksi berdasarkan periode harian atau bulanan.";
            reportSubtitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // reportTitle
            // 
            reportTitle.Dock = DockStyle.Top;
            reportTitle.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            reportTitle.ForeColor = Color.FromArgb(0, 43, 18);
            reportTitle.Location = new Point(0, 0);
            reportTitle.Margin = new Padding(4, 0, 4, 0);
            reportTitle.Name = "reportTitle";
            reportTitle.Size = new Size(1572, 40);
            reportTitle.TabIndex = 1;
            reportTitle.Text = "Laporan Penjualan";
            reportTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // reportFilters
            // 
            reportFilters.BackColor = Color.White;
            reportFilters.ColumnCount = 9;
            reportFilters.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 66F));
            reportFilters.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 128F));
            reportFilters.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 38F));
            reportFilters.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 132F));
            reportFilters.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 35F));
            reportFilters.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 132F));
            reportFilters.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            reportFilters.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            reportFilters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            reportFilters.Controls.Add(reportPeriodLabel, 0, 0);
            reportFilters.Controls.Add(_periode, 1, 0);
            reportFilters.Controls.Add(reportStartLabel, 2, 0);
            reportFilters.Controls.Add(_tanggalAwal, 3, 0);
            reportFilters.Controls.Add(reportEndLabel, 4, 0);
            reportFilters.Controls.Add(_tanggalAkhir, 5, 0);
            reportFilters.Controls.Add(reportShowButton, 6, 0);
            reportFilters.Controls.Add(reportDetailsButton, 7, 0);
            reportFilters.Controls.Add(_total, 8, 0);
            reportFilters.Dock = DockStyle.Fill;
            reportFilters.Location = new Point(4, 89);
            reportFilters.Margin = new Padding(4);
            reportFilters.Name = "reportFilters";
            reportFilters.Padding = new Padding(15, 10, 15, 10);
            reportFilters.RowCount = 1;
            reportFilters.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            reportFilters.Size = new Size(1572, 80);
            reportFilters.TabIndex = 1;
            // 
            // reportPeriodLabel
            // 
            reportPeriodLabel.Dock = DockStyle.Fill;
            reportPeriodLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            reportPeriodLabel.ForeColor = Color.FromArgb(90, 105, 94);
            reportPeriodLabel.Location = new Point(19, 10);
            reportPeriodLabel.Margin = new Padding(4, 0, 4, 0);
            reportPeriodLabel.Name = "reportPeriodLabel";
            reportPeriodLabel.Size = new Size(58, 60);
            reportPeriodLabel.TabIndex = 0;
            reportPeriodLabel.Text = "Periode:";
            reportPeriodLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // _periode
            // 
            _periode.Dock = DockStyle.Fill;
            _periode.DropDownStyle = ComboBoxStyle.DropDownList;
            _periode.Font = new Font("Segoe UI", 9F);
            _periode.FormattingEnabled = true;
            _periode.Items.AddRange(new object[] { "Harian", "Bulanan", "Rentang tanggal" });
            _periode.Location = new Point(85, 14);
            _periode.Margin = new Padding(4);
            _periode.Name = "_periode";
            _periode.Size = new Size(120, 28);
            _periode.TabIndex = 1;
            // 
            // reportStartLabel
            // 
            reportStartLabel.Dock = DockStyle.Fill;
            reportStartLabel.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            reportStartLabel.Location = new Point(211, 10);
            reportStartLabel.Margin = new Padding(2, 0, 2, 0);
            reportStartLabel.Name = "reportStartLabel";
            reportStartLabel.Size = new Size(34, 60);
            reportStartLabel.TabIndex = 2;
            reportStartLabel.Text = "Dari";
            reportStartLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // _tanggalAwal
            // 
            _tanggalAwal.Dock = DockStyle.Fill;
            _tanggalAwal.Font = new Font("Segoe UI", 8.5F);
            _tanggalAwal.Format = DateTimePickerFormat.Short;
            _tanggalAwal.Location = new Point(249, 12);
            _tanggalAwal.Margin = new Padding(2);
            _tanggalAwal.Name = "_tanggalAwal";
            _tanggalAwal.Size = new Size(128, 26);
            _tanggalAwal.TabIndex = 3;
            // 
            // reportEndLabel
            // 
            reportEndLabel.Dock = DockStyle.Fill;
            reportEndLabel.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            reportEndLabel.Location = new Point(381, 10);
            reportEndLabel.Margin = new Padding(2, 0, 2, 0);
            reportEndLabel.Name = "reportEndLabel";
            reportEndLabel.Size = new Size(31, 60);
            reportEndLabel.TabIndex = 4;
            reportEndLabel.Text = "S.d.";
            reportEndLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // _tanggalAkhir
            // 
            _tanggalAkhir.Dock = DockStyle.Fill;
            _tanggalAkhir.Font = new Font("Segoe UI", 8.5F);
            _tanggalAkhir.Format = DateTimePickerFormat.Short;
            _tanggalAkhir.Location = new Point(416, 12);
            _tanggalAkhir.Margin = new Padding(2);
            _tanggalAkhir.Name = "_tanggalAkhir";
            _tanggalAkhir.Size = new Size(128, 26);
            _tanggalAkhir.TabIndex = 5;
            // 
            // reportShowButton
            // 
            reportShowButton.BackColor = Color.FromArgb(0, 43, 18);
            reportShowButton.Dock = DockStyle.Fill;
            reportShowButton.FlatStyle = FlatStyle.Flat;
            reportShowButton.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            reportShowButton.ForeColor = Color.White;
            reportShowButton.Location = new Point(551, 15);
            reportShowButton.Margin = new Padding(5);
            reportShowButton.Name = "reportShowButton";
            reportShowButton.Size = new Size(140, 50);
            reportShowButton.TabIndex = 3;
            reportShowButton.Text = "Tampilkan";
            reportShowButton.UseVisualStyleBackColor = false;
            // 
            // reportDetailsButton
            // 
            reportDetailsButton.BackColor = Color.FromArgb(235, 247, 236);
            reportDetailsButton.Dock = DockStyle.Fill;
            reportDetailsButton.FlatStyle = FlatStyle.Flat;
            reportDetailsButton.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            reportDetailsButton.ForeColor = Color.FromArgb(0, 43, 18);
            reportDetailsButton.Location = new Point(698, 12);
            reportDetailsButton.Margin = new Padding(2);
            reportDetailsButton.Name = "reportDetailsButton";
            reportDetailsButton.Size = new Size(116, 56);
            reportDetailsButton.TabIndex = 6;
            reportDetailsButton.Text = "Detail transaksi";
            reportDetailsButton.UseVisualStyleBackColor = false;
            // 
            // _total
            // 
            _total.AutoEllipsis = true;
            _total.Dock = DockStyle.Fill;
            _total.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            _total.ForeColor = Color.FromArgb(41, 107, 60);
            _total.Location = new Point(820, 10);
            _total.Margin = new Padding(4, 0, 4, 0);
            _total.Name = "_total";
            _total.Size = new Size(733, 60);
            _total.TabIndex = 4;
            _total.Text = "Total penjualan: Rp 0";
            _total.TextAlign = ContentAlignment.MiddleRight;
            // 
            // reportPanel
            // 
            reportPanel.BackColor = Color.White;
            reportPanel.Controls.Add(_grid);
            reportPanel.Dock = DockStyle.Fill;
            reportPanel.Location = new Point(4, 177);
            reportPanel.Margin = new Padding(4);
            reportPanel.Name = "reportPanel";
            reportPanel.Padding = new Padding(12);
            reportPanel.Size = new Size(1572, 670);
            reportPanel.TabIndex = 2;
            // 
            // _grid
            // 
            _grid.AllowUserToAddRows = false;
            _grid.AllowUserToDeleteRows = false;
            _grid.AllowUserToResizeRows = false;
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _grid.BackgroundColor = Color.White;
            _grid.BorderStyle = BorderStyle.None;
            _grid.ColumnHeadersHeight = 34;
            _grid.Dock = DockStyle.Fill;
            _grid.Location = new Point(12, 12);
            _grid.Margin = new Padding(4);
            _grid.MultiSelect = false;
            _grid.Name = "_grid";
            _grid.ReadOnly = true;
            _grid.RowHeadersVisible = false;
            _grid.RowHeadersWidth = 51;
            _grid.RowTemplate.Height = 36;
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _grid.Size = new Size(1548, 646);
            _grid.TabIndex = 0;
            // 
            // FormLaporan
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(241, 252, 242);
            ClientSize = new Size(1580, 851);
            Controls.Add(reportContent);
            Font = new Font("Segoe UI", 9F);
            Margin = new Padding(4);
            MinimumSize = new Size(1346, 799);
            Name = "FormLaporan";
            Text = "Laporan Penjualan - Arbay Farm POS";
            reportContent.ResumeLayout(false);
            reportLayout.ResumeLayout(false);
            reportHeading.ResumeLayout(false);
            reportFilters.ResumeLayout(false);
            reportPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)_grid).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel reportContent;
        private TableLayoutPanel reportLayout;
        private Panel reportHeading;
        private Label reportTitle;
        private Label reportSubtitle;
        private TableLayoutPanel reportFilters;
        private Label reportPeriodLabel;
        private ComboBox _periode;
        private Label reportStartLabel;
        private DateTimePicker _tanggalAwal;
        private Label reportEndLabel;
        private DateTimePicker _tanggalAkhir;
        private Button reportShowButton;
        private Button reportDetailsButton;
        private Label _total;
        private Panel reportPanel;
        private DataGridView _grid;
    }
}