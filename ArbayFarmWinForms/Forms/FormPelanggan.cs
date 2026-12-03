
using System.ComponentModel;
using System.Globalization;
using System.Text.RegularExpressions;
using Npgsql;
using ArbayFarmWinForms.Models;
using ArbayFarmWinForms.Services;

namespace ArbayFarmWinForms.Forms
{
    public partial class FormPelanggan : Form
    {
        private readonly PelangganService _service = new();
        private readonly Pengguna? _pengguna;
        private static readonly CultureInfo Indo = new("id-ID");

        private List<Pelanggan> _semuaPelanggan = new();
        private int _idTerpilih;
        private bool _sedangMemuat;

        private Panel _contentRoot = null!;

        public FormPelanggan() : this(null)
        {
        }

        public FormPelanggan(Pengguna? pengguna)
        {
            if (pengguna == null &&
                LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                throw new ArgumentNullException(nameof(pengguna));
            }

            _pengguna = pengguna;

            InitializeComponent();

            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            SiapkanTampilan();
            AturHakAkses();

            ArbayFarmShell.Build(
                this,
                _pengguna!,
                "Pelanggan",
                _contentRoot);
        }

        // ================= TAMPILAN =================

        private void SiapkanTampilan()
        {
            _contentRoot = new Panel
            {
                Name = "pelangganContent",
                Dock = DockStyle.Fill,
                BackColor = ArbayFarmShell.Background,
                Padding = new Padding(20),
                AutoScroll = true
            };

            Controls.Remove(panel1);

            Controls.Remove(lblJudul);
            Controls.Remove(panel3);
            Controls.Remove(txtCari);
            Controls.Remove(dgvPelanggan);
            Controls.Remove(lblRiwayat);
            Controls.Remove(lblRingkasan);
            Controls.Remove(dgvRiwayat);

            _contentRoot.Controls.Add(lblJudul);
            _contentRoot.Controls.Add(panel3);
            _contentRoot.Controls.Add(txtCari);
            _contentRoot.Controls.Add(dgvPelanggan);
            _contentRoot.Controls.Add(lblRiwayat);
            _contentRoot.Controls.Add(lblRingkasan);
            _contentRoot.Controls.Add(dgvRiwayat);

            lblJudul.Text = "Data Pelanggan";
            lblJudul.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            lblJudul.ForeColor = ArbayFarmShell.Primary;

            // Panel CRUD
            panel3.Location = new Point(20, 65);
            panel3.Size = new Size(285, 550);
            panel3.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            panel3.BackColor = ArbayFarmShell.Surface;
            panel3.BorderStyle = BorderStyle.None;
            panel3.Padding = new Padding(5);

            // Aktifkan scroll pada panel CRUD
            panel3.AutoScroll = true;

            foreach (Control control in panel3.Controls)
            {
                if (control is Label label)
                {
                    label.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                    label.ForeColor = ArbayFarmShell.Primary;
                }
            }

            lblId.Text = "ID Pelanggan";
            lblNama.Text = "Nama Pelanggan";
            lblTelepon.Text = "Nomor Telepon";
            lblAlamat.Text = "Alamat";

            AturTextBox(txtId);
            AturTextBox(txtNama);
            AturTextBox(txtTelepon);
            AturTextBox(txtAlamat);

            txtId.ReadOnly = true;
            txtId.BackColor = Color.FromArgb(240, 244, 240);
            txtAlamat.Multiline = true;

            AturTombol(btnTambah, ArbayFarmShell.Primary);
            AturTombol(btnUbah, ArbayFarmShell.Secondary);
            AturTombol(btnHapus, Color.FromArgb(180, 45, 45));
            AturTombol(btnBersihkan, ArbayFarmShell.TextMuted);

            txtCari.Font = new Font("Segoe UI", 10F);
            txtCari.PlaceholderText = "Cari nama atau nomor telepon...";
            txtCari.BorderStyle = BorderStyle.FixedSingle;

            AturGrid(dgvPelanggan);
            AturGrid(dgvRiwayat);

            lblRiwayat.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblRiwayat.ForeColor = ArbayFarmShell.Primary;
            lblRiwayat.Text = "Riwayat Pembelian";

            lblRingkasan.Font = new Font("Segoe UI", 9F);
            lblRingkasan.ForeColor = ArbayFarmShell.TextMuted;

            // Hitung tinggi seluruh isi panel agar tombol bawah bisa di-scroll
            AturUkuranScrollPanel();

            _contentRoot.Resize += (_, _) => AturPosisiKomponen();

            AturPosisiKomponen();
        }

        private void AturUkuranScrollPanel()
        {
            int batasBawah = 0;

            foreach (Control control in panel3.Controls)
            {
                int bawah = control.Bottom;

                if (bawah > batasBawah)
                    batasBawah = bawah;
            }

            panel3.AutoScroll = true;
            panel3.AutoScrollMinSize = new Size(
                0,
                Math.Max(550, batasBawah + 25));
        }

        private void AturPosisiKomponen()
        {
            if (_contentRoot == null)
                return;

            int lebar = _contentRoot.ClientSize.Width;
            int tinggi = _contentRoot.ClientSize.Height;

            int xKanan = 325;
            int lebarKanan = Math.Max(300, lebar - xKanan - 20);

            lblJudul.Location = new Point(20, 12);

            // Panel CRUD tetap memiliki ukuran yang cukup untuk scroll
            int tinggiPanel = Math.Max(300, tinggi - 85);

            panel3.SetBounds(
                20,
                65,
                285,
                tinggiPanel);

            AturUkuranScrollPanel();

            txtCari.SetBounds(
                xKanan,
                65,
                lebarKanan,
                32);

            txtCari.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Left |
                AnchorStyles.Right;

            dgvPelanggan.SetBounds(
                xKanan,
                107,
                lebarKanan,
                220);

            dgvPelanggan.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Left |
                AnchorStyles.Right;

            lblRiwayat.Location = new Point(xKanan, 340);

            lblRingkasan.SetBounds(
                xKanan,
                367,
                lebarKanan,
                25);

            lblRingkasan.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Left |
                AnchorStyles.Right;

            dgvRiwayat.SetBounds(
                xKanan,
                400,
                lebarKanan,
                Math.Max(120, tinggi - 420));

            dgvRiwayat.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;
        }

        private static void AturTextBox(TextBox textBox)
        {
            textBox.Font = new Font("Segoe UI", 9.5F);
            textBox.BorderStyle = BorderStyle.FixedSingle;
        }

        private static void AturTombol(Button button, Color warna)
        {
            button.BackColor = warna;
            button.ForeColor = Color.White;
            button.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Cursor = Cursors.Hand;
        }

        private static void AturGrid(DataGridView grid)
        {
            grid.BackgroundColor = ArbayFarmShell.Surface;
            grid.BorderStyle = BorderStyle.None;
            grid.EnableHeadersVisualStyles = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.ReadOnly = true;
            grid.MultiSelect = false;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = ArbayFarmShell.Primary,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };

            grid.DefaultCellStyle = new DataGridViewCellStyle
            {
                Font = new Font("Segoe UI", 9F),
                SelectionBackColor = Color.FromArgb(188, 239, 196),
                SelectionForeColor = ArbayFarmShell.Primary
            };

            grid.AlternatingRowsDefaultCellStyle =
                new DataGridViewCellStyle
                {
                    BackColor = ArbayFarmShell.SoftGreen
                };

            grid.ColumnHeadersHeight = 36;
            grid.RowTemplate.Height = 32;
        }

        // ================= HAK AKSES =================

        private void AturHakAkses()
        {
            if (_pengguna == null)
                return;

            lblNamaUser.Text = _pengguna.Nama;
            lblRole.Text = _pengguna.HakAkses();

            bool admin = _pengguna.HakAkses() == "Admin";

            btnTambah.Enabled = admin;
            btnUbah.Enabled = admin;
            btnHapus.Enabled = admin;
        }

        // ================= LOAD DATA =================

        private void FormPelanggan_Load(object? sender, EventArgs e)
        {
            if (_pengguna == null)
                return;

            ArbayFarmShell.ConfigureHostedPage(this);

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
                MessageBox.Show(
                    "Data pelanggan tidak dapat dimuat.\n" + ex.Message,
                    "Kesalahan Database",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void TampilkanDaftar()
        {
            string kata = txtCari.Text.Trim();

            List<Pelanggan> hasil = _semuaPelanggan
                .Where(p =>
                    kata == "" ||
                    p.Nama.Contains(kata, StringComparison.OrdinalIgnoreCase) ||
                    p.Telepon.Contains(kata, StringComparison.OrdinalIgnoreCase))
                .ToList();

            _sedangMemuat = true;

            try
            {
                dgvPelanggan.DataSource = hasil;

                AturKolom(dgvPelanggan, "Id", "ID", 12);
                AturKolom(dgvPelanggan, "Nama", "Nama Pelanggan", 30);
                AturKolom(dgvPelanggan, "Telepon", "Telepon", 23);
                AturKolom(dgvPelanggan, "Alamat", "Alamat", 35);

                dgvPelanggan.ClearSelection();
            }
            finally
            {
                _sedangMemuat = false;
            }
        }

        private static void AturKolom(
            DataGridView grid,
            string nama,
            string header,
            float bobot)
        {
            if (grid.Columns[nama] is { } kolom)
            {
                kolom.HeaderText = header;
                kolom.FillWeight = bobot;
            }
        }

        // ================= PILIH PELANGGAN =================

        private void dgvPelanggan_SelectionChanged(object? sender, EventArgs e)
        {
            if (_sedangMemuat || dgvPelanggan.SelectedRows.Count == 0)
                return;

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

        // ================= RIWAYAT PEMBELIAN =================

        private void MuatRiwayat(Pelanggan p)
        {
            try
            {
                List<Transaksi> riwayat = _service.GetRiwayat(p.Id);

                dgvRiwayat.DataSource = riwayat
                    .Select(t => new
                    {
                        NoTransaksi = t.Id,
                        Tanggal = t.Tanggal.ToString("dd/MM/yyyy HH:mm"),
                        Total = t.Total
                    })
                    .ToList();

                AturKolom(dgvRiwayat, "NoTransaksi", "No. Transaksi", 25);
                AturKolom(dgvRiwayat, "Tanggal", "Tanggal", 35);
                AturKolom(dgvRiwayat, "Total", "Total", 30);

                if (dgvRiwayat.Columns["Total"] is { } totalColumn)
                {
                    totalColumn.DefaultCellStyle.Format = "'Rp' #,##0";
                    totalColumn.DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleRight;
                }

                if (riwayat.Count == 0)
                {
                    lblRingkasan.Text =
                        "Pelanggan ini belum pernah melakukan transaksi.";
                }
                else
                {
                    decimal totalBelanja = riwayat.Sum(t => t.Total);

                    lblRingkasan.Text =
                        $"{riwayat.Count} transaksi  |  " +
                        $"Total belanja: {totalBelanja.ToString("C0", Indo)}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Riwayat pembelian tidak dapat dimuat.\n" + ex.Message,
                    "Kesalahan Database",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void txtCari_TextChanged(object? sender, EventArgs e)
        {
            TampilkanDaftar();
        }

        // ================= TAMBAH PELANGGAN =================

        private void btnTambah_Click(object? sender, EventArgs e)
        {
            if (!PastikanAdmin())
                return;

            if (!TryAmbilInput(out string nama, out string telepon, out string alamat))
                return;

            try
            {
                Pelanggan baru = new();
                baru.UbahData(nama, telepon, alamat);

                _service.Tambah(baru);

                MessageBox.Show(
                    "Pelanggan berhasil ditambahkan.",
                    "Berhasil",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                MuatData();
                BersihkanForm();
            }
            catch (Exception ex)
            {
                TampilkanError("menambah pelanggan", ex);
            }
        }

        // ================= UBAH PELANGGAN =================

        private void btnUbah_Click(object? sender, EventArgs e)
        {
            if (!PastikanAdmin())
                return;

            if (_idTerpilih == 0)
            {
                MessageBox.Show(
                    "Pilih pelanggan di tabel terlebih dahulu.",
                    "Informasi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            if (!TryAmbilInput(out string nama, out string telepon, out string alamat))
                return;

            Pelanggan? pelanggan =
                _semuaPelanggan.FirstOrDefault(p => p.Id == _idTerpilih);

            if (pelanggan == null)
            {
                MessageBox.Show(
                    "Data pelanggan tidak ditemukan. Muat ulang data.",
                    "Informasi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                pelanggan.UbahData(nama, telepon, alamat);
                _service.Ubah(pelanggan);

                MessageBox.Show(
                    "Data pelanggan berhasil diubah.",
                    "Berhasil",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                MuatData();
                BersihkanForm();
            }
            catch (Exception ex)
            {
                TampilkanError("mengubah pelanggan", ex);
            }
        }

        // ================= HAPUS PELANGGAN =================

        private void btnHapus_Click(object? sender, EventArgs e)
        {
            if (!PastikanAdmin())
                return;

            if (_idTerpilih == 0)
            {
                MessageBox.Show(
                    "Pilih pelanggan di tabel terlebih dahulu.",
                    "Informasi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            DialogResult konfirmasi = MessageBox.Show(
                $"Yakin ingin menghapus pelanggan \"{txtNama.Text}\"?",
                "Konfirmasi Hapus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (konfirmasi != DialogResult.Yes)
                return;

            try
            {
                _service.Hapus(_idTerpilih);

                MessageBox.Show(
                    "Pelanggan berhasil dihapus.",
                    "Berhasil",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                MuatData();
                BersihkanForm();
            }
            catch (PostgresException ex) when (ex.SqlState == "23503")
            {
                MessageBox.Show(
                    "Pelanggan ini sudah memiliki riwayat transaksi sehingga tidak dapat dihapus.",
                    "Tidak Dapat Dihapus",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                TampilkanError("menghapus pelanggan", ex);
            }
        }

        // ================= BERSIHKAN FORM =================

        private void btnBersihkan_Click(object? sender, EventArgs e)
        {
            BersihkanForm();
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

            lblRingkasan.Text =
                "Pilih pelanggan untuk melihat riwayat pembelian";

            txtNama.Focus();
        }

        // ================= VALIDASI =================

        private bool PastikanAdmin()
        {
            if (_pengguna?.HakAkses() == "Admin")
                return true;

            MessageBox.Show(
                "Hanya Admin yang dapat mengelola data pelanggan.",
                "Akses Ditolak",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            return false;
        }

        private bool TryAmbilInput(
            out string nama,
            out string telepon,
            out string alamat)
        {
            nama = txtNama.Text.Trim();
            telepon = Regex.Replace(txtTelepon.Text.Trim(), @"[\s\-]", "");
            alamat = txtAlamat.Text.Trim();

            if (nama == "")
            {
                MessageBox.Show(
                    "Nama pelanggan wajib diisi.",
                    "Validasi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtNama.Focus();
                return false;
            }

            if (telepon != "" &&
                !Regex.IsMatch(telepon, @"^\+?[0-9]{8,15}$"))
            {
                MessageBox.Show(
                    "Nomor telepon harus berupa angka (8-15 digit).",
                    "Validasi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtTelepon.Focus();
                return false;
            }

            return true;
        }

        private static void TampilkanError(string aksi, Exception ex)
        {
            MessageBox.Show(
                $"Gagal {aksi}.\n{ex.Message}",
                "Kesalahan",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        // ================= NAVIGASI =================

        private void btnMenuDashboard_Click(object? sender, EventArgs e)
        {
            if (_pengguna != null)
                ArbayFarmShell.Navigate(this, _pengguna, "Dashboard");
        }

        private void btnMenuProduk_Click(object? sender, EventArgs e)
        {
            if (_pengguna != null)
                ArbayFarmShell.Navigate(this, _pengguna, "Produk");
        }

        private void btnMenuTransaksi_Click(object? sender, EventArgs e)
        {
            if (_pengguna != null)
                ArbayFarmShell.Navigate(this, _pengguna, "Transaksi");
        }

        private void btnMenuLaporan_Click(object? sender, EventArgs e)
        {
            if (_pengguna != null)
                ArbayFarmShell.Navigate(this, _pengguna, "Laporan");
        }

        private void btnLogout_Click(object? sender, EventArgs e)
        {
            DialogResult konfirmasi = MessageBox.Show(
                "Yakin ingin keluar dari aplikasi?",
                "Keluar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (konfirmasi == DialogResult.Yes)
                ArbayFarmShell.Logout(this);
        }
    }
}
