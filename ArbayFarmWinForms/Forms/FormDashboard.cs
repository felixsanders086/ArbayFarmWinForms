
using System.ComponentModel;
using System.Data;
using ArbayFarmWinForms.Models;
using Npgsql;

namespace ArbayFarmWinForms.Forms
{
    public partial class FormDashboard : Form
    {
        private readonly Pengguna _pengguna;

        public FormDashboard(Pengguna pengguna)
        {
            _pengguna = pengguna ?? throw new ArgumentNullException(nameof(pengguna));

            InitializeComponent();
            ApplyDashboardTheme();

            ArbayFarmShell.Build(
                this,
                _pengguna,
                "Dashboard",
                dashboardContent
            );

            Text = "Dashboard - Arbay Farm POS";

            Load += (_, _) =>
            {
                ArbayFarmShell.ConfigureHostedPage(this);

                if (!IsDesignTime)
                    LoadRingkasan();
            };

            Activated += (_, _) =>
            {
                if (!IsDesignTime)
                    LoadRingkasan();
            };
        }

        private bool IsDesignTime =>
            DesignMode ||
            LicenseManager.UsageMode == LicenseUsageMode.Designtime;

        // ================= TAMPILAN =================

        private void ApplyDashboardTheme()
        {
            dashboardContent.BackColor = ArbayFarmShell.Background;
            dashboardLayout.BackColor = ArbayFarmShell.Background;

            dashboardTitle.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            dashboardTitle.ForeColor = ArbayFarmShell.Primary;

            dashboardSubtitle.Font = new Font("Segoe UI", 9F);
            dashboardSubtitle.ForeColor = ArbayFarmShell.TextMuted;

            dashboardOmzetCard.BackColor = ArbayFarmShell.Surface;
            dashboardTransaksiCard.BackColor = ArbayFarmShell.Surface;
            dashboardStokCard.BackColor = ArbayFarmShell.Surface;

            dashboardOmzetTitle.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            dashboardOmzetTitle.ForeColor = ArbayFarmShell.TextMuted;

            dashboardTransaksiTitle.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            dashboardTransaksiTitle.ForeColor = ArbayFarmShell.TextMuted;

            dashboardStokTitle.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            dashboardStokTitle.ForeColor = ArbayFarmShell.TextMuted;

            _omzet.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            _omzet.ForeColor = ArbayFarmShell.Secondary;

            _transaksi.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            _transaksi.ForeColor = ArbayFarmShell.Secondary;

            _stok.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            _stok.ForeColor = ArbayFarmShell.Secondary;

            dashboardGridTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            dashboardGridTitle.ForeColor = ArbayFarmShell.Primary;

            _gridStok.BackgroundColor = ArbayFarmShell.Surface;
            _gridStok.BorderStyle = BorderStyle.None;
            _gridStok.EnableHeadersVisualStyles = false;

            _gridStok.ColumnHeadersDefaultCellStyle =
                new DataGridViewCellStyle
                {
                    BackColor = ArbayFarmShell.Primary,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 8F, FontStyle.Bold)
                };

            _gridStok.DefaultCellStyle = new DataGridViewCellStyle
            {
                Font = new Font("Segoe UI", 9F),
                SelectionBackColor = Color.FromArgb(188, 239, 196),
                SelectionForeColor = ArbayFarmShell.Primary
            };

            _gridStok.AlternatingRowsDefaultCellStyle =
                new DataGridViewCellStyle
                {
                    BackColor = ArbayFarmShell.SoftGreen
                };
        }

        // ================= DATA DASHBOARD =================

        private void LoadRingkasan()
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();

                var hariIni = DateTime.SpecifyKind(
                    DateTime.Today,
                    DateTimeKind.Unspecified
                );

                var besok = hariIni.AddDays(1);

                // Mengambil omzet hari ini
                using var omzetCommand = new NpgsqlCommand(
                    @"SELECT COALESCE(SUM(total), 0)
                      FROM transaksi
                      WHERE tanggal >= @awal AND tanggal < @akhir",
                    conn
                );

                omzetCommand.Parameters.AddWithValue("@awal", hariIni);
                omzetCommand.Parameters.AddWithValue("@akhir", besok);

                _omzet.Text =
                    $"Rp {Convert.ToDecimal(omzetCommand.ExecuteScalar()):N0}";

                // Menghitung jumlah transaksi hari ini
                using var transaksiCommand = new NpgsqlCommand(
                    @"SELECT COUNT(*)
                      FROM transaksi
                      WHERE tanggal >= @awal AND tanggal < @akhir",
                    conn
                );

                transaksiCommand.Parameters.AddWithValue("@awal", hariIni);
                transaksiCommand.Parameters.AddWithValue("@akhir", besok);

                _transaksi.Text =
                    $"{Convert.ToInt32(transaksiCommand.ExecuteScalar())} transaksi";

                // Menghitung total stok produk
                using var stokCommand = new NpgsqlCommand(
                    "SELECT COALESCE(SUM(stok), 0) FROM produk",
                    conn
                );

                _stok.Text =
                    $"{Convert.ToInt32(stokCommand.ExecuteScalar()):N0} unit";

                // Menampilkan daftar stok produk
                using var gridCommand = new NpgsqlCommand(
                    @"SELECT
                        nama,
                        harga,
                        stok,
                        satuan,
                        CASE
                            WHEN stok < 50 THEN 'Stok Rendah'
                            ELSE 'Tersedia'
                        END AS status
                      FROM produk
                      ORDER BY stok, nama",
                    conn
                );

                using var reader = gridCommand.ExecuteReader();

                var table = new DataTable();
                table.Load(reader);

                _gridStok.DataSource = table;

                // Mengatur judul dan format kolom
                if (_gridStok.Columns["nama"] is { } namaColumn)
                    namaColumn.HeaderText = "NAMA PRODUK";

                if (_gridStok.Columns["harga"] is { } hargaColumn)
                {
                    hargaColumn.HeaderText = "HARGA";
                    hargaColumn.DefaultCellStyle.Format = "'Rp' #,##0";
                }

                if (_gridStok.Columns["stok"] is { } stokColumn)
                    stokColumn.HeaderText = "STOK";

                if (_gridStok.Columns["satuan"] is { } satuanColumn)
                    satuanColumn.HeaderText = "SATUAN";

                if (_gridStok.Columns["status"] is { } statusColumn)
                    statusColumn.HeaderText = "STATUS";

                _gridStok.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Gagal memuat dashboard",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
