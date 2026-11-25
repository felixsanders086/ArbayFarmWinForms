namespace ArbayFarmWinForms.Models
{
    public class Kasir : Pengguna
    {
        public override string HakAkses()
        {
            return "Kasir";
        }
    }
}