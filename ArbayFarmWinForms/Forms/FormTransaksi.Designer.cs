namespace ArbayFarmWinForms.Forms
{
    partial class FormTransaksi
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
            transactionContent = new Panel();
            transactionLayout = new TableLayoutPanel();
            transactionHeading = new Panel();
            transactionSubtitle = new Label();
            transactionTitle = new Label();
            transactionControls = new TableLayoutPanel();
            transactionCustomerField = new Panel();
            transactionCustomer = new ComboBox();
            transactionCustomerLabel = new Label();
            transactionProductField = new Panel();
            transactionProduct = new ComboBox();
            transactionProductLabel = new Label();
            transactionQuantityField = new Panel();
            transactionQuantity = new NumericUpDown();
            transactionQuantityLabel = new Label();
            transactionAddButton = new Button();
            transactionStatus = new Label();
            transactionBasket = new TableLayoutPanel();
            transactionBasketTitle = new Label();
            transactionGrid = new DataGridView();
            transactionProductColumn = new DataGridViewTextBoxColumn();
            transactionQuantityColumn = new DataGridViewTextBoxColumn();
            transactionUnitColumn = new DataGridViewTextBoxColumn();
            transactionUnitPriceColumn = new DataGridViewTextBoxColumn();
            transactionSubtotalColumn = new DataGridViewTextBoxColumn();
            transactionFooter = new TableLayoutPanel();
            transactionSaveButton = new Button();
            transactionResetButton = new Button();
            transactionPaymentPanel = new TableLayoutPanel();
            transactionPaidLabel = new Label();
            transactionPaidAmount = new NumericUpDown();
            transactionChange = new Label();
            transactionTotal = new Label();
            transactionContent.SuspendLayout();
            transactionLayout.SuspendLayout();
            transactionHeading.SuspendLayout();
            transactionControls.SuspendLayout();
            transactionCustomerField.SuspendLayout();
            transactionProductField.SuspendLayout();
            transactionQuantityField.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)transactionQuantity).BeginInit();
            transactionBasket.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)transactionGrid).BeginInit();
            transactionFooter.SuspendLayout();
            transactionPaymentPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)transactionPaidAmount).BeginInit();
            SuspendLayout();
            // 
            // transactionContent
            // 
            transactionContent.BackColor = Color.FromArgb(241, 252, 242);
            transactionContent.Controls.Add(transactionLayout);
            transactionContent.Dock = DockStyle.Fill;
            transactionContent.Location = new Point(0, 0);
            transactionContent.Margin = new Padding(4);
            transactionContent.Name = "transactionContent";
            transactionContent.Size = new Size(1580, 851);
            transactionContent.TabIndex = 0;
            // 
            // transactionLayout
            // 
            transactionLayout.BackColor = Color.FromArgb(241, 252, 242);
            transactionLayout.ColumnCount = 1;
            transactionLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            transactionLayout.Controls.Add(transactionHeading, 0, 0);
            transactionLayout.Controls.Add(transactionControls, 0, 1);
            transactionLayout.Controls.Add(transactionBasket, 0, 2);
            transactionLayout.Dock = DockStyle.Fill;
            transactionLayout.Location = new Point(0, 0);
            transactionLayout.Margin = new Padding(4);
            transactionLayout.Name = "transactionLayout";
            transactionLayout.RowCount = 3;
            transactionLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 85F));
            transactionLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 140F));
            transactionLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            transactionLayout.Size = new Size(1580, 851);
            transactionLayout.TabIndex = 0;
            // 
            // transactionHeading
            // 
            transactionHeading.Controls.Add(transactionSubtitle);
            transactionHeading.Controls.Add(transactionTitle);
            transactionHeading.Dock = DockStyle.Fill;
            transactionHeading.Location = new Point(4, 4);
            transactionHeading.Margin = new Padding(4);
            transactionHeading.Name = "transactionHeading";
            transactionHeading.Size = new Size(1572, 77);
            transactionHeading.TabIndex = 0;
            // 
            // transactionSubtitle
            // 
            transactionSubtitle.Dock = DockStyle.Top;
            transactionSubtitle.Font = new Font("Segoe UI", 9F);
            transactionSubtitle.ForeColor = Color.FromArgb(90, 105, 94);
            transactionSubtitle.Location = new Point(0, 40);
            transactionSubtitle.Margin = new Padding(4, 0, 4, 0);
            transactionSubtitle.Name = "transactionSubtitle";
            transactionSubtitle.Size = new Size(1572, 30);
            transactionSubtitle.TabIndex = 0;
            transactionSubtitle.Text = "Pilih produk, atur jumlah, lalu simpan transaksi.";
            transactionSubtitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // transactionTitle
            // 
            transactionTitle.Dock = DockStyle.Top;
            transactionTitle.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            transactionTitle.ForeColor = Color.FromArgb(0, 43, 18);
            transactionTitle.Location = new Point(0, 0);
            transactionTitle.Margin = new Padding(4, 0, 4, 0);
            transactionTitle.Name = "transactionTitle";
            transactionTitle.Size = new Size(1572, 40);
            transactionTitle.TabIndex = 1;
            transactionTitle.Text = "Transaksi Penjualan";
            transactionTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // transactionControls
            // 
            transactionControls.BackColor = Color.White;
            transactionControls.ColumnCount = 4;
            transactionControls.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            transactionControls.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            transactionControls.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12F));
            transactionControls.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));
            transactionControls.Controls.Add(transactionCustomerField, 0, 0);
            transactionControls.Controls.Add(transactionProductField, 1, 0);
            transactionControls.Controls.Add(transactionQuantityField, 2, 0);
            transactionControls.Controls.Add(transactionAddButton, 3, 0);
            transactionControls.Controls.Add(transactionStatus, 0, 1);
            transactionControls.Dock = DockStyle.Fill;
            transactionControls.Location = new Point(4, 89);
            transactionControls.Margin = new Padding(4);
            transactionControls.Name = "transactionControls";
            transactionControls.Padding = new Padding(15);
            transactionControls.RowCount = 2;
            transactionControls.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            transactionControls.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            transactionControls.Size = new Size(1572, 132);
            transactionControls.TabIndex = 1;
            // 
            // transactionCustomerField
            // 
            transactionCustomerField.Controls.Add(transactionCustomer);
            transactionCustomerField.Controls.Add(transactionCustomerLabel);
            transactionCustomerField.Dock = DockStyle.Fill;
            transactionCustomerField.Location = new Point(19, 19);
            transactionCustomerField.Margin = new Padding(4);
            transactionCustomerField.Name = "transactionCustomerField";
            transactionCustomerField.Padding = new Padding(5, 0, 10, 0);
            transactionCustomerField.Size = new Size(608, 62);
            transactionCustomerField.TabIndex = 0;
            // 
            // transactionCustomer
            // 
            transactionCustomer.Dock = DockStyle.Bottom;
            transactionCustomer.DropDownStyle = ComboBoxStyle.DropDownList;
            transactionCustomer.Font = new Font("Segoe UI", 9F);
            transactionCustomer.FormattingEnabled = true;
            transactionCustomer.Location = new Point(5, 34);
            transactionCustomer.Margin = new Padding(4);
            transactionCustomer.Name = "transactionCustomer";
            transactionCustomer.Size = new Size(593, 28);
            transactionCustomer.TabIndex = 0;
            // 
            // transactionCustomerLabel
            // 
            transactionCustomerLabel.Dock = DockStyle.Top;
            transactionCustomerLabel.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            transactionCustomerLabel.ForeColor = Color.FromArgb(90, 105, 94);
            transactionCustomerLabel.Location = new Point(5, 0);
            transactionCustomerLabel.Margin = new Padding(4, 0, 4, 0);
            transactionCustomerLabel.Name = "transactionCustomerLabel";
            transactionCustomerLabel.Size = new Size(593, 25);
            transactionCustomerLabel.TabIndex = 1;
            transactionCustomerLabel.Text = "Pelanggan (opsional)";
            transactionCustomerLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // transactionProductField
            // 
            transactionProductField.Controls.Add(transactionProduct);
            transactionProductField.Controls.Add(transactionProductLabel);
            transactionProductField.Dock = DockStyle.Fill;
            transactionProductField.Location = new Point(635, 19);
            transactionProductField.Margin = new Padding(4);
            transactionProductField.Name = "transactionProductField";
            transactionProductField.Padding = new Padding(5, 0, 10, 0);
            transactionProductField.Size = new Size(454, 62);
            transactionProductField.TabIndex = 1;
            // 
            // transactionProduct
            // 
            transactionProduct.Dock = DockStyle.Bottom;
            transactionProduct.DropDownStyle = ComboBoxStyle.DropDownList;
            transactionProduct.Font = new Font("Segoe UI", 9F);
            transactionProduct.FormattingEnabled = true;
            transactionProduct.Location = new Point(5, 34);
            transactionProduct.Margin = new Padding(4);
            transactionProduct.Name = "transactionProduct";
            transactionProduct.Size = new Size(439, 28);
            transactionProduct.TabIndex = 0;
            // 
            // transactionProductLabel
            // 
            transactionProductLabel.Dock = DockStyle.Top;
            transactionProductLabel.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            transactionProductLabel.ForeColor = Color.FromArgb(90, 105, 94);
            transactionProductLabel.Location = new Point(5, 0);
            transactionProductLabel.Margin = new Padding(4, 0, 4, 0);
            transactionProductLabel.Name = "transactionProductLabel";
            transactionProductLabel.Size = new Size(439, 25);
            transactionProductLabel.TabIndex = 1;
            transactionProductLabel.Text = "Produk";
            transactionProductLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // transactionQuantityField
            // 
            transactionQuantityField.Controls.Add(transactionQuantity);
            transactionQuantityField.Controls.Add(transactionQuantityLabel);
            transactionQuantityField.Dock = DockStyle.Fill;
            transactionQuantityField.Location = new Point(1097, 19);
            transactionQuantityField.Margin = new Padding(4);
            transactionQuantityField.Name = "transactionQuantityField";
            transactionQuantityField.Padding = new Padding(5, 0, 10, 0);
            transactionQuantityField.Size = new Size(177, 62);
            transactionQuantityField.TabIndex = 2;
            // 
            // transactionQuantity
            // 
            transactionQuantity.Dock = DockStyle.Bottom;
            transactionQuantity.Font = new Font("Segoe UI", 9F);
            transactionQuantity.Location = new Point(5, 35);
            transactionQuantity.Margin = new Padding(4);
            transactionQuantity.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            transactionQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            transactionQuantity.Name = "transactionQuantity";
            transactionQuantity.Size = new Size(162, 27);
            transactionQuantity.TabIndex = 0;
            transactionQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // transactionQuantityLabel
            // 
            transactionQuantityLabel.Dock = DockStyle.Top;
            transactionQuantityLabel.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            transactionQuantityLabel.ForeColor = Color.FromArgb(90, 105, 94);
            transactionQuantityLabel.Location = new Point(5, 0);
            transactionQuantityLabel.Margin = new Padding(4, 0, 4, 0);
            transactionQuantityLabel.Name = "transactionQuantityLabel";
            transactionQuantityLabel.Size = new Size(162, 25);
            transactionQuantityLabel.TabIndex = 1;
            transactionQuantityLabel.Text = "Jumlah";
            transactionQuantityLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // transactionAddButton
            // 
            transactionAddButton.BackColor = Color.FromArgb(41, 107, 60);
            transactionAddButton.Dock = DockStyle.Bottom;
            transactionAddButton.FlatAppearance.BorderSize = 0;
            transactionAddButton.FlatStyle = FlatStyle.Flat;
            transactionAddButton.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            transactionAddButton.ForeColor = Color.White;
            transactionAddButton.Location = new Point(1282, 36);
            transactionAddButton.Margin = new Padding(4);
            transactionAddButton.Name = "transactionAddButton";
            transactionAddButton.Size = new Size(271, 45);
            transactionAddButton.TabIndex = 3;
            transactionAddButton.Text = "Tambah ke Keranjang";
            transactionAddButton.UseVisualStyleBackColor = false;
            // 
            // transactionStatus
            // 
            transactionStatus.AutoEllipsis = true;
            transactionControls.SetColumnSpan(transactionStatus, 4);
            transactionStatus.Dock = DockStyle.Fill;
            transactionStatus.Font = new Font("Segoe UI", 8.5F);
            transactionStatus.ForeColor = Color.FromArgb(90, 105, 94);
            transactionStatus.Location = new Point(19, 85);
            transactionStatus.Margin = new Padding(4, 0, 4, 0);
            transactionStatus.Name = "transactionStatus";
            transactionStatus.Size = new Size(1534, 32);
            transactionStatus.TabIndex = 4;
            transactionStatus.Text = "Pilih produk untuk memulai transaksi.";
            transactionStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // transactionBasket
            // 
            transactionBasket.BackColor = Color.White;
            transactionBasket.ColumnCount = 1;
            transactionBasket.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            transactionBasket.Controls.Add(transactionBasketTitle, 0, 0);
            transactionBasket.Controls.Add(transactionGrid, 0, 1);
            transactionBasket.Controls.Add(transactionFooter, 0, 2);
            transactionBasket.Dock = DockStyle.Fill;
            transactionBasket.Location = new Point(0, 237);
            transactionBasket.Margin = new Padding(0, 12, 0, 0);
            transactionBasket.Name = "transactionBasket";
            transactionBasket.Padding = new Padding(15);
            transactionBasket.RowCount = 3;
            transactionBasket.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            transactionBasket.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            transactionBasket.RowStyles.Add(new RowStyle(SizeType.Absolute, 68F));
            transactionBasket.Size = new Size(1580, 614);
            transactionBasket.TabIndex = 2;
            // 
            // transactionBasketTitle
            // 
            transactionBasketTitle.Dock = DockStyle.Fill;
            transactionBasketTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            transactionBasketTitle.ForeColor = Color.FromArgb(0, 43, 18);
            transactionBasketTitle.Location = new Point(19, 15);
            transactionBasketTitle.Margin = new Padding(4, 0, 4, 0);
            transactionBasketTitle.Name = "transactionBasketTitle";
            transactionBasketTitle.Size = new Size(1542, 42);
            transactionBasketTitle.TabIndex = 0;
            transactionBasketTitle.Text = "Keranjang Transaksi";
            transactionBasketTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // transactionGrid
            // 
            transactionGrid.AllowUserToAddRows = false;
            transactionGrid.AllowUserToDeleteRows = false;
            transactionGrid.AllowUserToResizeRows = false;
            transactionGrid.AutoGenerateColumns = false;
            transactionGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            transactionGrid.BackgroundColor = Color.White;
            transactionGrid.BorderStyle = BorderStyle.None;
            transactionGrid.ColumnHeadersHeight = 34;
            transactionGrid.Columns.AddRange(new DataGridViewColumn[] { transactionProductColumn, transactionQuantityColumn, transactionUnitColumn, transactionUnitPriceColumn, transactionSubtotalColumn });
            transactionGrid.Dock = DockStyle.Fill;
            transactionGrid.Location = new Point(19, 61);
            transactionGrid.Margin = new Padding(4);
            transactionGrid.MultiSelect = false;
            transactionGrid.Name = "transactionGrid";
            transactionGrid.ReadOnly = true;
            transactionGrid.RowHeadersVisible = false;
            transactionGrid.RowHeadersWidth = 51;
            transactionGrid.RowTemplate.Height = 36;
            transactionGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            transactionGrid.Size = new Size(1542, 466);
            transactionGrid.TabIndex = 1;
            transactionProductColumn.DataPropertyName = "NamaProduk";
            transactionProductColumn.HeaderText = "PRODUK";
            transactionProductColumn.Name = "NamaProduk";
            transactionQuantityColumn.DataPropertyName = "Jumlah";
            transactionQuantityColumn.HeaderText = "JUMLAH";
            transactionQuantityColumn.Name = "Jumlah";
            transactionUnitColumn.DataPropertyName = "Satuan";
            transactionUnitColumn.HeaderText = "SATUAN";
            transactionUnitColumn.Name = "Satuan";
            transactionUnitPriceColumn.DataPropertyName = "HargaSatuan";
            transactionUnitPriceColumn.HeaderText = "HARGA SATUAN";
            transactionUnitPriceColumn.Name = "HargaSatuan";
            transactionUnitPriceColumn.DefaultCellStyle.Format = "'Rp' #,##0";
            transactionSubtotalColumn.DataPropertyName = "Subtotal";
            transactionSubtotalColumn.HeaderText = "SUBTOTAL";
            transactionSubtotalColumn.Name = "Subtotal";
            transactionSubtotalColumn.DefaultCellStyle.Format = "'Rp' #,##0";
            // 
            // transactionFooter
            // 
            transactionFooter.ColumnCount = 5;
            transactionFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 206F));
            transactionFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112F));
            transactionFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 238F));
            transactionFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 194F));
            transactionFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            transactionFooter.Controls.Add(transactionSaveButton, 0, 0);
            transactionFooter.Controls.Add(transactionResetButton, 1, 0);
            transactionFooter.Controls.Add(transactionPaymentPanel, 2, 0);
            transactionFooter.Controls.Add(transactionChange, 3, 0);
            transactionFooter.Controls.Add(transactionTotal, 4, 0);
            transactionFooter.Dock = DockStyle.Fill;
            transactionFooter.Location = new Point(19, 535);
            transactionFooter.Margin = new Padding(4);
            transactionFooter.Name = "transactionFooter";
            transactionFooter.RowCount = 1;
            transactionFooter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            transactionFooter.Size = new Size(1542, 60);
            transactionFooter.TabIndex = 2;
            // 
            // transactionSaveButton
            // 
            transactionSaveButton.BackColor = Color.FromArgb(0, 43, 18);
            transactionSaveButton.Dock = DockStyle.Fill;
            transactionSaveButton.FlatAppearance.BorderSize = 0;
            transactionSaveButton.FlatStyle = FlatStyle.Flat;
            transactionSaveButton.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            transactionSaveButton.ForeColor = Color.White;
            transactionSaveButton.Location = new Point(4, 4);
            transactionSaveButton.Margin = new Padding(4);
            transactionSaveButton.Name = "transactionSaveButton";
            transactionSaveButton.Size = new Size(198, 52);
            transactionSaveButton.TabIndex = 0;
            transactionSaveButton.Text = "Simpan Transaksi";
            transactionSaveButton.UseVisualStyleBackColor = false;
            // 
            // transactionResetButton
            // 
            transactionResetButton.BackColor = Color.FromArgb(235, 247, 236);
            transactionResetButton.Dock = DockStyle.Fill;
            transactionResetButton.FlatAppearance.BorderSize = 0;
            transactionResetButton.FlatStyle = FlatStyle.Flat;
            transactionResetButton.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            transactionResetButton.ForeColor = Color.FromArgb(0, 43, 18);
            transactionResetButton.Location = new Point(210, 4);
            transactionResetButton.Margin = new Padding(4);
            transactionResetButton.Name = "transactionResetButton";
            transactionResetButton.Size = new Size(104, 52);
            transactionResetButton.TabIndex = 1;
            transactionResetButton.Text = "Reset";
            transactionResetButton.UseVisualStyleBackColor = false;
            // 
            // transactionPaymentPanel
            // 
            transactionPaymentPanel.ColumnCount = 1;
            transactionPaymentPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            transactionPaymentPanel.Controls.Add(transactionPaidLabel, 0, 0);
            transactionPaymentPanel.Controls.Add(transactionPaidAmount, 0, 1);
            transactionPaymentPanel.Dock = DockStyle.Fill;
            transactionPaymentPanel.Location = new Point(322, 4);
            transactionPaymentPanel.Margin = new Padding(4);
            transactionPaymentPanel.Name = "transactionPaymentPanel";
            transactionPaymentPanel.RowCount = 2;
            transactionPaymentPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            transactionPaymentPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            transactionPaymentPanel.Size = new Size(230, 52);
            transactionPaymentPanel.TabIndex = 2;
            // 
            // transactionPaidLabel
            // 
            transactionPaidLabel.Dock = DockStyle.Fill;
            transactionPaidLabel.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            transactionPaidLabel.ForeColor = Color.FromArgb(90, 105, 94);
            transactionPaidLabel.Location = new Point(4, 0);
            transactionPaidLabel.Margin = new Padding(4, 0, 4, 0);
            transactionPaidLabel.Name = "transactionPaidLabel";
            transactionPaidLabel.Size = new Size(222, 26);
            transactionPaidLabel.TabIndex = 0;
            transactionPaidLabel.Text = "Uang dibayar";
            // 
            // transactionPaidAmount
            // 
            transactionPaidAmount.Dock = DockStyle.Fill;
            transactionPaidAmount.Font = new Font("Segoe UI", 9F);
            transactionPaidAmount.Location = new Point(4, 30);
            transactionPaidAmount.Margin = new Padding(4);
            transactionPaidAmount.Maximum = new decimal(new int[] { -1, -1, -1, 0 });
            transactionPaidAmount.Name = "transactionPaidAmount";
            transactionPaidAmount.Size = new Size(222, 27);
            transactionPaidAmount.TabIndex = 1;
            transactionPaidAmount.ThousandsSeparator = true;
            // 
            // transactionChange
            // 
            transactionChange.AutoEllipsis = true;
            transactionChange.Dock = DockStyle.Fill;
            transactionChange.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            transactionChange.ForeColor = Color.FromArgb(41, 107, 60);
            transactionChange.Location = new Point(560, 0);
            transactionChange.Margin = new Padding(4, 0, 4, 0);
            transactionChange.Name = "transactionChange";
            transactionChange.Size = new Size(186, 60);
            transactionChange.TabIndex = 3;
            transactionChange.Text = "Kembalian: Rp 0";
            transactionChange.TextAlign = ContentAlignment.MiddleRight;
            // 
            // transactionTotal
            // 
            transactionTotal.AutoEllipsis = true;
            transactionTotal.Dock = DockStyle.Fill;
            transactionTotal.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            transactionTotal.ForeColor = Color.FromArgb(41, 107, 60);
            transactionTotal.Location = new Point(754, 0);
            transactionTotal.Margin = new Padding(4, 0, 4, 0);
            transactionTotal.Name = "transactionTotal";
            transactionTotal.Size = new Size(784, 60);
            transactionTotal.TabIndex = 4;
            transactionTotal.Text = "Rp 0";
            transactionTotal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // FormTransaksi
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(241, 252, 242);
            ClientSize = new Size(1580, 851);
            Controls.Add(transactionContent);
            Font = new Font("Segoe UI", 9F);
            Margin = new Padding(4);
            MinimumSize = new Size(1346, 801);
            Name = "FormTransaksi";
            Text = "Transaksi Penjualan - Arbay Farm POS";
            transactionContent.ResumeLayout(false);
            transactionLayout.ResumeLayout(false);
            transactionHeading.ResumeLayout(false);
            transactionControls.ResumeLayout(false);
            transactionCustomerField.ResumeLayout(false);
            transactionProductField.ResumeLayout(false);
            transactionQuantityField.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)transactionQuantity).EndInit();
            transactionBasket.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)transactionGrid).EndInit();
            transactionFooter.ResumeLayout(false);
            transactionPaymentPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)transactionPaidAmount).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel transactionContent;
        private TableLayoutPanel transactionLayout;
        private Panel transactionHeading;
        private Label transactionTitle;
        private Label transactionSubtitle;
        private TableLayoutPanel transactionControls;
        private Panel transactionCustomerField;
        private Label transactionCustomerLabel;
        private ComboBox transactionCustomer;
        private Panel transactionProductField;
        private Label transactionProductLabel;
        private ComboBox transactionProduct;
        private Panel transactionQuantityField;
        private Label transactionQuantityLabel;
        private NumericUpDown transactionQuantity;
        private Button transactionAddButton;
        private Label transactionStatus;
        private TableLayoutPanel transactionBasket;
        private Label transactionBasketTitle;
        private DataGridView transactionGrid;
        private DataGridViewTextBoxColumn transactionProductColumn;
        private DataGridViewTextBoxColumn transactionQuantityColumn;
        private DataGridViewTextBoxColumn transactionUnitColumn;
        private DataGridViewTextBoxColumn transactionUnitPriceColumn;
        private DataGridViewTextBoxColumn transactionSubtotalColumn;
        private TableLayoutPanel transactionFooter;
        private Button transactionSaveButton;
        private Button transactionResetButton;
        private TableLayoutPanel transactionPaymentPanel;
        private Label transactionPaidLabel;
        private NumericUpDown transactionPaidAmount;
        private Label transactionChange;
        private Label transactionTotal;
    }
}