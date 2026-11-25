using Npgsql;
using ArbayFarmWinForms.Models;

namespace ArbayFarmWinForms.Services
{
    public class LoginService
    {
        public Pengguna? Login(string username, string password)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string query = @"SELECT id, username, password, nama, peran
                                 FROM pengguna
                                 WHERE username = @username
                                 AND password = @password";

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string peran = reader["peran"].ToString()!;

                            Pengguna pengguna;

                            if (peran == "Admin")
                            {
                                pengguna = new Admin();
                            }
                            else
                            {
                                pengguna = new Kasir();
                            }

                            pengguna.Id = Convert.ToInt32(reader["id"]);
                            pengguna.Username = reader["username"].ToString()!;
                            pengguna.Password = reader["password"].ToString()!;
                            pengguna.Nama = reader["nama"].ToString()!;

                            return pengguna;
                        }
                    }
                }
            }

            return null;
        }
    }
}