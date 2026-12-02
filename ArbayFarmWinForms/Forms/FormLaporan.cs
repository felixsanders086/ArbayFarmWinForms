using System.ComponentModel;
using System.Data;
using ArbayFarmWinForms.Models;
using ArbayFarmWinForms.Services;

namespace ArbayFarmWinForms.Forms
{
    public partial class FormLaporan : Form
    {
        private readonly Pengguna _pengguna;
        private Panel _pageContent = null!;
        private readonly LaporanService _service = new();

        public FormLaporan() : this(new Admin { Nama = "Admin", Username = "admin" }) { }

        public FormLaporan(Pengguna pengguna)
        {
            _pengguna = pengguna;
            InitializeComponent();
            ApplyReportTheme();
            _pageContent = ArbayFarmShell.Build(this, _pengguna, "Laporan", reportContent);
            UpdatePeriodControls();
            _periode.SelectedIndexChanged += (_, _) =>
            {
                UpdatePeriodControls();
                MuatLaporan();
            };
            reportShowButton.Click += (_, _) => MuatLaporan();
            reportDetailsButton.Click += (_, _) => TampilkanDetailTransaksi();
            _grid.CellDoubleClick += (_, e) =>
            {
                if (e.RowIndex >= 0) TampilkanDetailTransaksi();
            };
            Load += (_, _) =>
            {
                ArbayFarmShell.ConfigureHostedPage(this);
                if (!IsDesignTime) MuatLaporan();
            };
        }

        private bool IsDesignTime => DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime;

        private void ApplyReportTheme()
        {
            reportContent.BackColor = ArbayFarmShell.Background;
            reportLayout.BackColor = ArbayFarmShell.Background;
            reportFilters.BackColor = ArbayFarmShell.Surface;
            reportPanel.BackColor = ArbayFarmShell.Surface;
            reportTitle.ForeColor = ArbayFarmShell.Primary;
            reportSubtitle.ForeColor = ArbayFarmShell.TextMuted;
            reportPeriodLabel.ForeColor = ArbayFarmShell.TextMuted;
            _total.ForeColor = ArbayFarmShell.Secondary;
            reportShowButton.BackColor = ArbayFarmShell.Primary;
            reportShowButton.ForeColor = Color.White;
            _grid.BackgroundColor = ArbayFarmShell.Surface;
            _grid.EnableHeadersVisualStyles = false;
            _grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = ArbayFarmShell.Primary,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold)
            };
            _grid.DefaultCellStyle = new DataGridViewCellStyle
            {
                Font = new Font("Segoe UI", 9F),
                SelectionBackColor = Color.FromArgb(188, 239, 196),
                SelectionForeColor = ArbayFarmShell.Primary
            };
            _grid.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = ArbayFarmShell.SoftGreen };
        }

        private void MuatLaporan()
        {
            try
            {
                DateTime tanggalAwal;
                DateTime tanggalAkhir;
                if (_periode.SelectedIndex == 1)
                {
                    tanggalAwal = new DateTime(_tanggalAwal.Value.Year, _tanggalAwal.Value.Month, 1);
                    tanggalAkhir = tanggalAwal.AddMonths(1).AddDays(-1);
                }
                else
                {
                    tanggalAwal = _tanggalAwal.Value.Date;
                    tanggalAkhir = _periode.SelectedIndex == 0 ? tanggalAwal : _tanggalAkhir.Value.Date;
                }

                if (tanggalAkhir < tanggalAwal)
                {
                    MessageBox.Show("Tanggal akhir tidak boleh lebih awal dari tanggal awal.", "Rentang tanggal tidak valid", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var data = _service.GetLaporanRentang(tanggalAwal, tanggalAkhir);
                _grid.DataSource = data;
                if (_grid.Columns["nomor_transaksi"] is { } transactionColumn) transactionColumn.HeaderText = "NO. TRANSAKSI";
                if (_grid.Columns["tanggal"] is { } dateColumn) dateColumn.HeaderText = "TANGGAL";
                if (_grid.Columns["pelanggan"] is { } customerColumn) customerColumn.HeaderText = "PELANGGAN";
                if (_grid.Columns["kasir"] is { } cashierColumn) cashierColumn.HeaderText = "KASIR";
                if (_grid.Columns["total"] is { } totalColumn)
                {
                    totalColumn.HeaderText = "TOTAL";
                    totalColumn.DefaultCellStyle.Format = "'Rp' #,##0";
                }
                var totalPenjualan = data.Rows.Cast<DataRow>().Sum(row => row["total"] == DBNull.Value ? 0m : Convert.ToDecimal(row["total"]));
                _total.Text = $"{data.Rows.Count} transaksi    ·    Total penjualan: Rp {totalPenjualan:N0}";
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Gagal memuat laporan", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void UpdatePeriodControls()
        {
            reportStartLabel.Text = _periode.SelectedIndex switch
            {
                1 => "Bulan",
                2 => "Dari",
                _ => "Tanggal"
            };
            reportEndLabel.Enabled = _periode.SelectedIndex == 2;
            _tanggalAkhir.Enabled = _periode.SelectedIndex == 2;
        }

        private void TampilkanDetailTransaksi()
        {
            if (_grid.CurrentRow?.DataBoundItem is not DataRowView row)
            {
                MessageBox.Show("Pilih transaksi yang ingin dilihat detailnya.", "Transaksi belum dipilih", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var transactionId = Convert.ToInt32(row["nomor_transaksi"]);
            try
            {
                var detailGrid = new DataGridView
                {
                    Dock = DockStyle.Fill,
                    ReadOnly = true,
                    AllowUserToAddRows = false,
                    AllowUserToDeleteRows = false,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                    DataSource = _service.GetDetailTransaksi(transactionId)
                };
                if (detailGrid.Columns["produk"] is { } productColumn) productColumn.HeaderText = "PRODUK";
                if (detailGrid.Columns["jumlah"] is { } quantityColumn) quantityColumn.HeaderText = "JUMLAH";
                if (detailGrid.Columns["satuan"] is { } unitColumn) unitColumn.HeaderText = "SATUAN";
                if (detailGrid.Columns["harga_satuan"] is { } unitPriceColumn)
                {
                    unitPriceColumn.HeaderText = "HARGA SATUAN";
                    unitPriceColumn.DefaultCellStyle.Format = "'Rp' #,##0";
                }
                if (detailGrid.Columns["subtotal"] is { } subtotalColumn)
                {
                    subtotalColumn.HeaderText = "SUBTOTAL";
                    subtotalColumn.DefaultCellStyle.Format = "'Rp' #,##0";
                }

                using var dialog = new Form
                {
                    Text = $"Detail Transaksi #{transactionId}",
                    StartPosition = FormStartPosition.CenterParent,
                    MinimumSize = new Size(640, 360),
                    Size = new Size(760, 440),
                    Controls = { detailGrid }
                };
                dialog.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Gagal memuat detail transaksi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
