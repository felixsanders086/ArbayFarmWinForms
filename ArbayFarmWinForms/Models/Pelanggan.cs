using ArbayFarmWinForms.Services;

namespace ArbayFarmWinForms.Models
{
    public class Pelanggan
    {
        public int Id { get; set; }
        public string Nama { get; set; } = "";
        public string Telepon { get; set; } = "";
        public string Alamat { get; set; } = "";

        // Mengambil riwayat transaksi milik pelanggan ini
        public List<Transaksi> RiwayatPembelian()
        {
            return new PelangganService().GetRiwayat(Id);
        }

        // Memperbarui data pelanggan (belum disimpan ke database)
        public void UbahData(string nama, string telepon, string alamat)
        {
            Nama = nama;
            Telepon = telepon;
            Alamat = alamat;
        }
    }
}