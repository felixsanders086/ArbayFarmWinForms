namespace ArbayFarmWinForms.Models
{
    public class DetailTransaksi
    {
        public int Id { get; set; }
        public int TransaksiId { get; set; }
        public int ProdukId { get; set; }
        public string NamaProduk { get; set; } = "";
        public int Jumlah { get; set; }
        public decimal HargaSatuan { get; set; }
        public decimal Subtotal { get; set; }
        public string Satuan { get; set; } = "butir";

        public void HitungSubtotal()
        {
            Subtotal = Jumlah * HargaSatuan;
        }
    }
}