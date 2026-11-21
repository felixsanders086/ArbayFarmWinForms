namespace ArbayFarmWinForms.Models
{
    public class Admin : Pengguna
    {
        public override string HakAkses()
        {
            return "Admin";
        }
    }
}