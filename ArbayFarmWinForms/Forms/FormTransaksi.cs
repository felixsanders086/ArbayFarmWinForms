
using System.ComponentModel;
using ArbayFarmWinForms.Models;
using ArbayFarmWinForms.Services;

namespace ArbayFarmWinForms.Forms
{
    public partial class FormTransaksi : Form
    {
        private readonly Pengguna _pengguna;
        private readonly ProdukService _produkService = new();
        private readonly PelangganService _pelangganService = new();
        private readonly TransaksiService _transaksiService = new();
        private readonly List<DetailTransaksi> _keranjang = new();

        private ComboBox _produk = null!;
        private ComboBox _pelanggan = null!;
        private NumericUpDown _jumlah = null!;
        private DataGridView _grid = null!;
        private Label _total = null!;
        private Label _status = null!;

        // Constructor untuk Designer Visual Studio
        public FormTransaksi() : this(null!)
        {
        }

        // Constructor untuk aplikasi dengan pengguna yang login
        public FormTransaksi(Pengguna pengguna)
        {
            if (pengguna == null &&
                LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                throw new ArgumentNullException(
                    nameof(pengguna),
                    "Data pengguna harus tersedia untuk membuka transaksi.");
            }

            _pengguna = pengguna!;

            InitializeComponent();

            _produk = transactionProduct;
            _pelanggan = transactionCustomer;
            _jumlah = transactionQuantity;
            _grid = transactionGrid;

            _grid.Columns.Clear();

            transactionProductColumn = new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(DetailTransaksi.NamaProduk),
                HeaderText = "PRODUK",
                Name = nameof(DetailTransaksi.NamaProduk)
            };

            transactionQuantityColumn = new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(DetailTransaksi.Jumlah),
                HeaderText = "JUMLAH",
                Name = nameof(DetailTransaksi.Jumlah)
            };

            transactionUnitColumn = new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(DetailTransaksi.Satuan),
                HeaderText = "SATUAN",
                Name = nameof(DetailTransaksi.Satuan)
            };

            transactionUnitPriceColumn = new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(DetailTransaksi.HargaSatuan),
                HeaderText = "HARGA SATUAN",
                Name = nameof(DetailTransaksi.HargaSatuan),
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "'Rp' #,##0"
                }
            };

            transactionSubtotalColumn = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Subtotal",
                HeaderText = "SUBTOTAL",
                Name = "Subtotal",
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "'Rp' #,##0"
                }
            };

            _grid.AutoGenerateColumns = false;

            _grid.Columns.AddRange(new DataGridViewColumn[]
            {
                transactionProductColumn,
                transactionQuantityColumn,
                transactionUnitColumn,
                transactionUnitPriceColumn,
                transactionSubtotalColumn
            });

            _total = transactionTotal;
            _status = transactionStatus;

            ApplyTransactionTheme();

            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                ArbayFarmShell.Build(
                    this,
                    _pengguna,
                    "Transaksi",
                    transactionContent);
            }

            transactionAddButton.Click += (_, _) => TambahKeKeranjang();
            transactionSaveButton.Click += (_, _) => SimpanTransaksi();
            transactionResetButton.Click += (_, _) => ResetTransaksi();
            transactionPaidAmount.ValueChanged += (_, _) => PerbaruiKembalian();

            Load += (_, _) =>
            {
                ArbayFarmShell.ConfigureHostedPage(this);

                if (!IsDesignTime)
                    MuatPilihan();
            };
        }

        private bool IsDesignTime =>
            DesignMode ||
            LicenseManager.UsageMode == LicenseUsageMode.Designtime;

        // ================= TAMPILAN =================

        private void ApplyTransactionTheme()
        {
            transactionContent.BackColor = ArbayFarmShell.Background;
            transactionLayout.BackColor = ArbayFarmShell.Background;
            transactionControls.BackColor = ArbayFarmShell.Surface;
            transactionBasket.BackColor = ArbayFarmShell.Surface;

            transactionTitle.ForeColor = ArbayFarmShell.Primary;
            transactionSubtitle.ForeColor = ArbayFarmShell.TextMuted;
            transactionCustomerLabel.ForeColor = ArbayFarmShell.TextMuted;
            transactionProductLabel.ForeColor = ArbayFarmShell.TextMuted;
            transactionQuantityLabel.ForeColor = ArbayFarmShell.TextMuted;
            transactionBasketTitle.ForeColor = ArbayFarmShell.Primary;

            _status.ForeColor = ArbayFarmShell.TextMuted;
            _total.ForeColor = ArbayFarmShell.Secondary;

            transactionAddButton.BackColor = ArbayFarmShell.Secondary;
            transactionSaveButton.BackColor = ArbayFarmShell.Primary;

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

            _grid.AlternatingRowsDefaultCellStyle =
                new DataGridViewCellStyle
                {
                    BackColor = ArbayFarmShell.SoftGreen
                };
        }

        // ================= MEMUAT PILIHAN =================

        private void MuatPilihan()
        {
            try
            {
                _produk.DataSource = _produkService.GetAll()
                    .Where(p => p.Stok > 0)
                    .ToList();

                _produk.DisplayMember = nameof(Produk.Nama);
                _produk.ValueMember = nameof(Produk.Id);

                _pelanggan.DataSource = _pelangganService.GetAll();
                _pelanggan.DisplayMember = nameof(Pelanggan.Nama);
                _pelanggan.ValueMember = nameof(Pelanggan.Id);

                _produk.SelectedIndex = -1;
                _pelanggan.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                TampilkanError("Gagal memuat pilihan transaksi", ex);
            }
        }

        // ================= KERANJANG =================

        private void TambahKeKeranjang()
        {
            if (_produk.SelectedItem is not Produk produk)
            {
                MessageBox.Show(
                    "Pilih produk terlebih dahulu.",
                    "Validasi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            int qty = decimal.ToInt32(_jumlah.Value);

            if (qty <= 0)
            {
                MessageBox.Show(
                    "Jumlah produk harus lebih dari 0.",
                    "Validasi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (qty > produk.Stok)
            {
                MessageBox.Show(
                    "Jumlah melebihi stok tersedia.",
                    "Stok tidak cukup",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            var detail = _keranjang.FirstOrDefault(
                x => x.ProdukId == produk.Id);

            if (detail != null)
            {
                if (detail.Jumlah + qty > produk.Stok)
                {
                    MessageBox.Show(
                        "Jumlah keranjang melebihi stok tersedia.",
                        "Stok tidak cukup",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                detail.Jumlah += qty;
            }
            else
            {
                _keranjang.Add(new DetailTransaksi
                {
                    ProdukId = produk.Id,
                    NamaProduk = produk.Nama,
                    HargaSatuan = produk.Harga,
                    Jumlah = qty,
                    Satuan = produk.Satuan
                });
            }

            PerbaruiKeranjang();

            _status.Text = $"{produk.Nama} ditambahkan ke keranjang.";
        }

        private void PerbaruiKeranjang()
        {
            _grid.DataSource = null;

            _grid.DataSource = _keranjang.Select(d => new
            {
                d.NamaProduk,
                d.Jumlah,
                d.Satuan,
                d.HargaSatuan,
                Subtotal = d.Jumlah * d.HargaSatuan
            }).ToList();

            _total.Text =
                $"TOTAL  Rp {_keranjang.Sum(d => d.Jumlah * d.HargaSatuan):N0}";

            PerbaruiKembalian();
        }

        // ================= PEMBAYARAN =================

        private void PerbaruiKembalian()
        {
            var total = _keranjang.Sum(
                detail => detail.Jumlah * detail.HargaSatuan);

            var change = transactionPaidAmount.Value - total;

            transactionChange.Text = change >= 0
                ? $"Kembalian: Rp {change:N0}"
                : $"Kurang: Rp {Math.Abs(change):N0}";

            transactionChange.ForeColor = change >= 0
                ? ArbayFarmShell.Secondary
                : Color.FromArgb(186, 26, 26);
        }

        // ================= RESET TRANSAKSI =================

        private void ResetTransaksi()
        {
            _keranjang.Clear();

            transactionPaidAmount.Value = 0;
            _jumlah.Value = 1;

            _produk.SelectedIndex = -1;
            _pelanggan.SelectedIndex = -1;

            PerbaruiKeranjang();

            _status.Text =
                "Transaksi dikosongkan. Siap memulai transaksi baru.";
        }

        // ================= SIMPAN TRANSAKSI =================

        private void SimpanTransaksi()
        {
            if (_keranjang.Count == 0)
            {
                MessageBox.Show(
                    "Keranjang masih kosong.",
                    "Validasi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (_pengguna.Id <= 0)
            {
                MessageBox.Show(
                    "Data pengguna tidak valid. Silakan login kembali.",
                    "Validasi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            var total = _keranjang.Sum(
                detail => detail.Jumlah * detail.HargaSatuan);

            if (transactionPaidAmount.Value < total)
            {
                MessageBox.Show(
                    "Uang yang dibayarkan belum mencukupi total transaksi.",
                    "Pembayaran kurang",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                transactionPaidAmount.Focus();
                return;
            }

            var transaksi = new Transaksi
            {
                PenggunaId = _pengguna.Id,
                PelangganId = _pelanggan.SelectedItem is Pelanggan p
                    ? p.Id
                    : null
            };

            try
            {
                _transaksiService.Simpan(transaksi, _keranjang);

                MessageBox.Show(
                    $"Transaksi #{transaksi.Id} berhasil disimpan. " +
                    $"Total Rp {transaksi.Total:N0}.",
                    "Transaksi berhasil",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                _keranjang.Clear();

                transactionPaidAmount.Value = 0;
                _jumlah.Value = 1;

                PerbaruiKeranjang();
                MuatPilihan();

                _status.Text =
                    "Transaksi berhasil disimpan dan stok diperbarui.";
            }
            catch (Exception ex)
            {
                TampilkanError("Gagal menyimpan transaksi", ex);
            }
        }

        // ================= PESAN ERROR =================

        private void TampilkanError(string title, Exception ex)
        {
            _status.Text = ex.Message;

            MessageBox.Show(
                ex.Message,
                title,
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
