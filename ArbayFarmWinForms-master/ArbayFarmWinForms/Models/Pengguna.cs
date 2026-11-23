namespace ArbayFarmWinForms.Models
{
    public abstract class Pengguna
    {
        public int Id { get; set; }
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
        public string Nama { get; set; } = "";

        public abstract string HakAkses();
    }
}