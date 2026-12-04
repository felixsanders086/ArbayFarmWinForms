
namespace ArbayFarmWinForms.Models
{
    public class Produk
    {
        public int Id { get; set; }
        public string Nama { get; set; } = "";
        public decimal Harga { get; set; }
        public int Stok { get; private set; }
        public string Satuan { get; set; } = "butir";

        public bool UbahStok(int stokBaru)
        {
            if (stokBaru < 0)
                return false;

            Stok = stokBaru;
            return true;
        }

        public void TambahStok(int jumlah)
        {
            if (jumlah > 0)
                Stok += jumlah;
        }

        public bool KurangiStok(int jumlah)
        {
            if (jumlah <= 0 || jumlah > Stok)
                return false;

            Stok -= jumlah;
            return true;
        }
    }
}
