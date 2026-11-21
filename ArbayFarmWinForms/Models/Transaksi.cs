namespace ArbayFarmWinForms.Models
{
    public class Transaksi
    {
        public int Id { get; set; }
        public DateTime Tanggal { get; set; }
        public int? PelangganId { get; set; }
        public int PenggunaId { get; set; }
        public decimal Total { get; set; }
    }
}