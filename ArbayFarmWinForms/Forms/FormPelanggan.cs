using System.Globalization;
using System.Text.RegularExpressions;
using ArbayFarmWinForms.Models;
using ArbayFarmWinForms.Services;

namespace ArbayFarmWinForms.Forms
{
    public partial class FormPelanggan : Form
    {
        private readonly PelangganService _service = new PelangganService();
        private readonly Pengguna? _pengguna;
        private static readonly CultureInfo Indo = new CultureInfo("id-ID");

        private List<Pelanggan> _semuaPelanggan = new List<Pelanggan>();
        private int _idTerpilih = 0;
        private bool _sedangMemuat = false;

        // Dipakai oleh designer
        public FormPelanggan() : this(null)
        {
        }

        // Dipakai saat dibuka dari dashboard/login (membawa data pengguna yang login)
        public FormPelanggan(Pengguna? pengguna)
        {
            InitializeComponent();
            _pengguna = pengguna;
            AturHakAkses();
        }

        // ================= HAK AKSES =================

        private void AturHakAkses()
        {
            if (_pengguna == null) return;

            lblNamaUser.Text = _pengguna.Nama;
            lblRole.Text = _pengguna.HakAkses();   // polymorphism: Admin / Kasir

            // Hanya Admin yang boleh mengelola data pelanggan
            if (_pengguna.HakAkses() != "Admin")
            {
                btnTambah.Enabled = false;
                btnUbah.Enabled = false;
                btnHapus.Enabled = false;
            }
        }

        // ================= LOAD DATA =================

        private void FormPelanggan_Load(object? sender, EventArgs e)
        {
            MuatData();
            BersihkanForm();
        }

        private void MuatData()
        {
            try
            {
                _semuaPelanggan = _service.GetAll();
                TampilkanDaftar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Data pelanggan tidak dapat dimuat.\n" + ex.Message,
                    "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TampilkanDaftar()
        {
            string kata = txtCari.Text.Trim();

            List<Pelanggan> hasil = _semuaPelanggan
                .Where(p => kata == ""
                    || p.Nama.Contains(kata, StringComparison.OrdinalIgnoreCase)
                    || p.Telepon.Contains(kata, StringComparison.OrdinalIgnoreCase))
                .ToList();

            _sedangMemuat = true;
            dgvPelanggan.DataSource = hasil;
            AturKolom(dgvPelanggan, "Id", "ID", 15);
            AturKolom(dgvPelanggan, "Nama", "Nama", 35);
            AturKolom(dgvPelanggan, "Telepon", "Telepon", 25);
            AturKolom(dgvPelanggan, "Alamat", "Alamat", 45);
            dgvPelanggan.ClearSelection();
            _sedangMemuat = false;
        }

        private static void AturKolom(DataGridView dgv, string nama, string header, float bobot)
        {
            var kolom = dgv.Columns[nama];
            if (kolom == null) return;
            kolom.HeaderText = header;
            kolom.FillWeight = bobot;
        }

        // ================= PILIH PELANGGAN & RIWAYAT =================

        private void dgvPelanggan_SelectionChanged(object? sender, EventArgs e)
        {
            if (_sedangMemuat || dgvPelanggan.SelectedRows.Count == 0) return;

            if (dgvPelanggan.SelectedRows[0].DataBoundItem is Pelanggan p)
            {
                _idTerpilih = p.Id;
                txtId.Text = p.Id.ToString();
                txtNama.Text = p.Nama;
                txtTelepon.Text = p.Telepon;
                txtAlamat.Text = p.Alamat;
                MuatRiwayat(p);
            }
        }

        private void MuatRiwayat(Pelanggan p)
        {
            try
            {
                List<Transaksi> riwayat = p.RiwayatPembelian();

                dgvRiwayat.DataSource = riwayat
                    .Select(t => new
                    {
                        NoTransaksi = t.Id,
                        Tanggal = t.Tanggal.ToString("dd/MM/yyyy HH:mm"),
                        Total = t.Total.ToString("C0", Indo)
                    })
                    .ToList();

                AturKolom(dgvRiwayat, "NoTransaksi", "No. Transaksi", 30);
                AturKolom(dgvRiwayat, "Tanggal", "Tanggal", 40);
                AturKolom(dgvRiwayat, "Total", "Total", 30);

                var kolomTotal = dgvRiwayat.Columns["Total"];
                if (kolomTotal != null)
                    kolomTotal.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

                if (riwayat.Count == 0)
                {
                    lblRingkasan.Text = "Pelanggan ini belum pernah melakukan transaksi.";
                }
                else
                {
                    decimal totalBelanja = riwayat.Sum(t => t.Total);
                    lblRingkasan.Text = riwayat.Count + " transaksi  |  Total belanja: "
                        + totalBelanja.ToString("C0", Indo);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Riwayat pembelian tidak dapat dimuat.\n" + ex.Message,
                    "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtCari_TextChanged(object? sender, EventArgs e)
        {
            TampilkanDaftar();
        }

        // ================= TOMBOL CRUD =================

        private void btnTambah_Click(object? sender, EventArgs e)
        {
            if (!TryAmbilInput(out string nama, out string telepon, out string alamat)) return;

            try
            {
                Pelanggan baru = new Pelanggan();
                baru.UbahData(nama, telepon, alamat);
                _service.Tambah(baru);

                MessageBox.Show("Pelanggan berhasil ditambahkan.", "Berhasil",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                MuatData();
                BersihkanForm();
            }
            catch (Exception ex)
            {
                TampilkanError("menambah pelanggan", ex);
            }
        }

        private void btnUbah_Click(object? sender, EventArgs e)
        {
            if (_idTerpilih == 0)
            {
                MessageBox.Show("Pilih pelanggan di tabel terlebih dahulu.", "Informasi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!TryAmbilInput(out string nama, out string telepon, out string alamat)) return;

            Pelanggan? pelanggan = _semuaPelanggan.FirstOrDefault(p => p.Id == _idTerpilih);
            if (pelanggan == null)
            {
                MessageBox.Show("Data pelanggan tidak ditemukan. Muat ulang data.", "Informasi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                pelanggan.UbahData(nama, telepon, alamat);
                _service.Ubah(pelanggan);

                MessageBox.Show("Data pelanggan berhasil diubah.", "Berhasil",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                MuatData();
                BersihkanForm();
            }
            catch (Exception ex)
            {
                TampilkanError("mengubah pelanggan", ex);
            }
        }

        private void btnHapus_Click(object? sender, EventArgs e)
        {
            if (_idTerpilih == 0)
            {
                MessageBox.Show("Pilih pelanggan di tabel terlebih dahulu.", "Informasi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult konfirmasi = MessageBox.Show(
                "Yakin ingin menghapus pelanggan \"" + txtNama.Text + "\"?",
                "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (konfirmasi != DialogResult.Yes) return;

            try
            {
                _service.Hapus(_idTerpilih);

                MessageBox.Show("Pelanggan berhasil dihapus.", "Berhasil",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                MuatData();
                BersihkanForm();
            }
            catch (Npgsql.PostgresException ex) when (ex.SqlState == "23503")
            {
                // 23503 = pelanggan masih dipakai di tabel transaksi
                MessageBox.Show(
                    "Pelanggan ini sudah memiliki riwayat transaksi sehingga tidak dapat dihapus.",
                    "Tidak Dapat Dihapus", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                TampilkanError("menghapus pelanggan", ex);
            }
        }

        private void btnBersihkan_Click(object? sender, EventArgs e)
        {
            BersihkanForm();
        }

        // ================= VALIDASI & BANTUAN =================

        private bool TryAmbilInput(out string nama, out string telepon, out string alamat)
        {
            nama = txtNama.Text.Trim();
            telepon = Regex.Replace(txtTelepon.Text.Trim(), @"[\s\-]", "");
            alamat = txtAlamat.Text.Trim();

            if (nama == "")
            {
                MessageBox.Show("Nama pelanggan wajib diisi.", "Validasi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNama.Focus();
                return false;
            }

            if (telepon != "" && !Regex.IsMatch(telepon, @"^\+?[0-9]{8,15}$"))
            {
                MessageBox.Show("Nomor telepon harus berupa angka (8-15 digit).", "Validasi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTelepon.Focus();
                return false;
            }

            return true;
        }

        private void BersihkanForm()
        {
            _idTerpilih = 0;
            txtId.Clear();
            txtNama.Clear();
            txtTelepon.Clear();
            txtAlamat.Clear();
            dgvPelanggan.ClearSelection();
            dgvRiwayat.DataSource = null;
            lblRingkasan.Text = "Pilih pelanggan untuk melihat riwayat pembelian";
            txtNama.Focus();
        }

        private static void TampilkanError(string aksi, Exception ex)
        {
            MessageBox.Show("Gagal " + aksi + ".\n" + ex.Message, "Kesalahan",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // ================= NAVIGASI SIDEBAR =================

        private void Pindah(Form tujuan)
        {
            tujuan.FormClosed += (s, e) => Close();
            tujuan.Show();
            Hide();
        }

        private void btnMenuDashboard_Click(object? sender, EventArgs e) { Pindah(new FormDashboard()); }
        private void btnMenuProduk_Click(object? sender, EventArgs e) { Pindah(new FormProduk()); }
        private void btnMenuTransaksi_Click(object? sender, EventArgs e) { Pindah(new FormTransaksi()); }
        private void btnMenuLaporan_Click(object? sender, EventArgs e) { Pindah(new FormLaporan()); }

        private void btnLogout_Click(object? sender, EventArgs e)
        {
            DialogResult konfirmasi = MessageBox.Show("Yakin ingin keluar dari aplikasi?",
                "Keluar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (konfirmasi == DialogResult.Yes) Application.Exit();
        }
    }
}