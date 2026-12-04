using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ArbayFarmWinForms.Models;
using ArbayFarmWinForms.Services;

namespace ArbayFarmWinForms.Forms
{
    public partial class FormProduk : Form
    {
        private static readonly Color Primary = Color.FromArgb(27, 77, 46);
        private static readonly Color Secondary = Color.FromArgb(46, 125, 79);
        private static readonly Color Warning = Color.FromArgb(252, 232, 230);

        private readonly ProdukService _produkService = new ProdukService();
        private readonly Pengguna _pengguna;
        private readonly List<Produk> _daftarProduk = new();

        private readonly Form formTambahStok;
        private readonly Label lblDialogProduk;
        private readonly NumericUpDown nudTambahStok;

        private int _produkIdDipilih;

        public FormProduk(Pengguna pengguna)
        {
            _pengguna = pengguna ?? throw new ArgumentNullException(nameof(pengguna));

            if (_pengguna.HakAkses() != "Admin")
            {
                throw new UnauthorizedAccessException(
                    "Hanya Admin yang dapat mengakses halaman Produk."
                );
            }

            InitializeComponent();

            lblDialogProduk = new Label
            {
                AutoSize = false,
                Location = new Point(20, 18),
                Size = new Size(300, 24),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };

            nudTambahStok = new NumericUpDown
            {
                Location = new Point(20, 52),
                Size = new Size(300, 25),
                Minimum = 1,
                Maximum = 100000,
                Value = 50
            };

            var btnSimpan = new Button
            {
                Text = "Tambahkan",
                Location = new Point(156, 94),
                Size = new Size(164, 32),
                DialogResult = DialogResult.OK
            };

            var btnBatal = new Button
            {
                Text = "Batal",
                Location = new Point(20, 94),
                Size = new Size(120, 32),
                DialogResult = DialogResult.Cancel
            };

            formTambahStok = new Form
            {
                Text = "Tambah Stok Produk",
                ClientSize = new Size(340, 146),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                AcceptButton = btnSimpan,
                CancelButton = btnBatal
            };

            formTambahStok.Controls.Add(lblDialogProduk);
            formTambahStok.Controls.Add(nudTambahStok);
            formTambahStok.Controls.Add(btnSimpan);
            formTambahStok.Controls.Add(btnBatal);
        }

        private void FormProduk_Load(object? sender, EventArgs e)
        {
            if (TopLevel == false)
            {
                panel1.Visible = false;
                topBar.Visible = false;
                mainPanel.Dock = DockStyle.Fill;
            }

            lblNamaUser.Text = _pengguna.Nama;
            lblRole.Text = _pengguna.HakAkses();

            LoadProduk();
        }

        private void TxtCari_TextChanged(object? sender, EventArgs e) => TerapkanFilter();

        private void BtnRefresh_Click(object? sender, EventArgs e) => LoadProduk();

        private void BtnReset_Click(object? sender, EventArgs e) => ResetForm();

        private void BtnMenuDashboard_Click(object? sender, EventArgs e) =>
            ArbayFarmShell.Navigate(this, _pengguna, "Dashboard");

        private void BtnMenuTransaksi_Click(object? sender, EventArgs e) =>
            ArbayFarmShell.Navigate(this, _pengguna, "Transaksi");

        private void BtnMenuPelanggan_Click(object? sender, EventArgs e) =>
            ArbayFarmShell.Navigate(this, _pengguna, "Pelanggan");

        private void BtnMenuLaporan_Click(object? sender, EventArgs e) =>
            ArbayFarmShell.Navigate(this, _pengguna, "Laporan");

        private void BtnLogout_Click(object? sender, EventArgs e) =>
            ArbayFarmShell.Logout(this);

        private void LoadProduk()
        {
            try
            {
                _daftarProduk.Clear();
                _daftarProduk.AddRange(_produkService.GetAll());

                TerapkanFilter();
                PerbaruiRingkasan();

                TampilkanStatus(
                    "Katalog produk berhasil dimuat",
                    "Data tersimpan di PostgreSQL."
                );
            }
            catch (Exception ex)
            {
                TampilkanError("Gagal memuat produk", ex);
            }
        }

        private void TerapkanFilter()
        {
            if (dgvProduk.Columns.Count == 0)
                return;

            var kataKunci = txtCari.Text.Trim();

            var hasil = _daftarProduk.Where(produk =>
                produk.Nama.Contains(kataKunci, StringComparison.OrdinalIgnoreCase) ||
                $"PRD-{produk.Id:000}".Contains(kataKunci, StringComparison.OrdinalIgnoreCase) ||
                produk.Id.ToString().Contains(kataKunci, StringComparison.OrdinalIgnoreCase)
            ).ToList();

            dgvProduk.DataSource = null;
            dgvProduk.DataSource = hasil;

            _lblTableCount.Text = $"{hasil.Count} Entri";
            _lblTableFooter.Text =
                $"Menampilkan {hasil.Count} dari {_daftarProduk.Count} produk";

            if (dgvProduk.Columns.Contains("colId"))
            {
                dgvProduk.ClearSelection();
                dgvProduk.CurrentCell = null;
            }
        }

        private void PerbaruiRingkasan()
        {
            _lblJumlahProduk.Text = $"{_daftarProduk.Count} item";
            _lblTotalStok.Text = $"{_daftarProduk.Sum(produk => produk.Stok):N0} unit";
            _lblStokRendah.Text =
                $"{_daftarProduk.Count(produk => produk.Stok < 50)} produk";
        }

        private void DgvProduk_CellFormatting(
            object? sender,
            DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 ||
                dgvProduk.Rows[e.RowIndex].DataBoundItem is not Produk produk)
                return;

            if (dgvProduk.Columns[e.ColumnIndex].Name == "colId")
            {
                e.Value = $"PRD-{produk.Id:000}";
                e.FormattingApplied = true;
            }
            else if (dgvProduk.Columns[e.ColumnIndex].Name == "colStatus")
            {
                e.Value = produk.Stok < 50 ? "Stok Rendah" : "Tersedia";

                e.CellStyle.BackColor = produk.Stok < 50
                    ? Warning
                    : Color.FromArgb(243, 250, 245);

                e.CellStyle.ForeColor = produk.Stok < 50
                    ? Color.FromArgb(192, 57, 43)
                    : Secondary;

                e.CellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;

                e.FormattingApplied = true;
            }
        }

        private void DgvProduk_CellClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 ||
                e.ColumnIndex < 0 ||
                dgvProduk.Rows[e.RowIndex].DataBoundItem is not Produk produk)
                return;

            if (dgvProduk.Columns[e.ColumnIndex].Name == "colTambahStok")
                TambahStok(produk);
        }

        private void DgvProduk_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvProduk.CurrentRow?.DataBoundItem is not Produk produk)
                return;

            _produkIdDipilih = produk.Id;

            txtNamaProduk.Text = produk.Nama;
            nudHarga.Value = Batasi(produk.Harga, nudHarga.Minimum, nudHarga.Maximum);
            nudStok.Value = Batasi(produk.Stok, nudStok.Minimum, nudStok.Maximum);

            cmbSatuan.SelectedItem = produk.Satuan;

            if (cmbSatuan.SelectedIndex < 0)
                cmbSatuan.SelectedItem = "butir";

            _lblMode.Text = $"EDIT MODE: PRD-{produk.Id:000}";
            _lblMode.BackColor = Primary;

            TampilkanStatus(
                $"Mode edit: PRD-{produk.Id:000}",
                "Rincian produk siap disunting."
            );
        }

        private void BtnTambah_Click(object? sender, EventArgs e)
        {
            if (!Validasi(out Produk produk))
                return;

            try
            {
                _produkService.Tambah(produk);

                LoadProduk();
                ResetForm();

                TampilkanStatus(
                    "Produk baru ditambahkan",
                    $"'{produk.Nama}' berhasil disimpan."
                );
            }
            catch (Exception ex)
            {
                TampilkanError("Gagal menambah produk", ex);
            }
        }

        private void BtnUbah_Click(object? sender, EventArgs e)
        {
            if (_produkIdDipilih <= 0)
            {
                MessageBox.Show(
                    "Pilih produk yang akan diubah dari tabel.",
                    "Produk belum dipilih",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (!Validasi(out Produk produk))
                return;

            produk.Id = _produkIdDipilih;

            try
            {
                _produkService.Ubah(produk);

                LoadProduk();
                ResetForm();

                TampilkanStatus(
                    "Perubahan berhasil disimpan",
                    $"Data produk PRD-{produk.Id:000} telah diperbarui."
                );
            }
            catch (Exception ex)
            {
                TampilkanError("Gagal mengubah produk", ex);
            }
        }

        private void BtnHapus_Click(object? sender, EventArgs e)
        {
            if (_produkIdDipilih <= 0)
            {
                MessageBox.Show(
                    "Pilih produk yang akan dihapus dari tabel.",
                    "Produk belum dipilih",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            var konfirmasi = MessageBox.Show(
                "Hapus produk yang dipilih?",
                "Konfirmasi hapus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (konfirmasi != DialogResult.Yes)
                return;

            try
            {
                _produkService.Hapus(_produkIdDipilih);

                LoadProduk();
                ResetForm();

                TampilkanStatus(
                    "Produk dihapus",
                    "Produk telah dihapus dari katalog."
                );
            }
            catch (Exception ex)
            {
                TampilkanError("Gagal menghapus produk", ex);
            }
        }

        private void TambahStok(Produk produk)
        {
            lblDialogProduk.Text = $"{produk.Nama}  (PRD-{produk.Id:000})";
            nudTambahStok.Value = 50;

            if (formTambahStok.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                int jumlahTambah = decimal.ToInt32(nudTambahStok.Value);
                int stokBaru = checked(produk.Stok + jumlahTambah);

                if (!produk.UbahStok(stokBaru))
                    throw new Exception("Jumlah stok tidak valid.");

                _produkService.Ubah(produk);

                LoadProduk();

                TampilkanStatus(
                    "Stok berhasil ditambahkan",
                    $"Stok {produk.Nama} bertambah {jumlahTambah:N0} {produk.Satuan}."
                );
            }
            catch (Exception ex)
            {
                TampilkanError("Gagal menambah stok", ex);
            }
        }

        private bool Validasi(out Produk produk)
        {
            produk = new Produk();

            if (string.IsNullOrWhiteSpace(txtNamaProduk.Text))
            {
                MessageBox.Show(
                    "Nama produk tidak boleh kosong.",
                    "Validasi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtNamaProduk.Focus();
                return false;
            }

            if (nudHarga.Value <= 0)
            {
                MessageBox.Show(
                    "Harga harus lebih dari 0.",
                    "Validasi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                nudHarga.Focus();
                return false;
            }

            produk.Nama = txtNamaProduk.Text.Trim();
            produk.Harga = nudHarga.Value;

            if (!produk.UbahStok(decimal.ToInt32(nudStok.Value)))
            {
                MessageBox.Show(
                    "Stok tidak boleh negatif.",
                    "Validasi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                nudStok.Focus();
                return false;
            }

            produk.Satuan = cmbSatuan.SelectedItem?.ToString() ?? "butir";

            return true;
        }

        private void ResetForm()
        {
            _produkIdDipilih = 0;

            txtNamaProduk.Clear();
            nudHarga.Value = 0;
            nudStok.Value = 0;

            cmbSatuan.SelectedItem = "butir";

            dgvProduk.ClearSelection();
            dgvProduk.CurrentCell = null;

            _lblMode.Text = "MODE: TAMBAH BARU";
            _lblMode.BackColor = Secondary;

            TampilkanStatus(
                "Form siap",
                "Masukkan rincian produk baru."
            );

            txtNamaProduk.Focus();
        }

        private void TampilkanStatus(string judul, string deskripsi)
        {
            _lblAlertTitle.Text = judul;
            _lblAlertDescription.Text = deskripsi;
        }

        private void TampilkanError(string judul, Exception ex)
        {
            TampilkanStatus(judul, ex.Message);

            MessageBox.Show(
                ex.Message,
                judul,
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }

        private void FormProduk_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F3)
            {
                txtCari.Focus();
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.F4)
            {
                ResetForm();
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.F2)
            {
                if (_produkIdDipilih > 0)
                    BtnUbah_Click(this, EventArgs.Empty);
                else
                    BtnTambah_Click(this, EventArgs.Empty);

                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Delete && _produkIdDipilih > 0)
            {
                BtnHapus_Click(this, EventArgs.Empty);
                e.SuppressKeyPress = true;
            }
        }

        private static decimal Batasi(
            decimal nilai,
            decimal minimum,
            decimal maksimum)
        {
            return nilai < minimum
                ? minimum
                : nilai > maksimum
                    ? maksimum
                    : nilai;
        }
    }
}