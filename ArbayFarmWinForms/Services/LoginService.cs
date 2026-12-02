using Npgsql;
using ArbayFarmWinForms.Models;

namespace ArbayFarmWinForms.Services
{
    public class LoginService
    {
        public Pengguna? Login(string username, string password)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();

            int userId;
            string usernameValue;
            string storedPassword;
            string name;
            string role;
            using (var cmd = new NpgsqlCommand("SELECT id, username, password, nama, peran FROM pengguna WHERE username = @username", conn))
            {
                cmd.Parameters.AddWithValue("@username", username);
                using var reader = cmd.ExecuteReader();
                if (!reader.Read()) return null;

                userId = Convert.ToInt32(reader["id"]);
                usernameValue = reader["username"].ToString()!;
                storedPassword = reader["password"].ToString()!;
                name = reader["nama"].ToString()!;
                role = reader["peran"].ToString()!;
            }

            if (!PasswordHasher.Verify(password, storedPassword, out var needsUpgrade)) return null;
            if (needsUpgrade)
            {
                using var update = new NpgsqlCommand("UPDATE pengguna SET password = @password WHERE id = @id", conn);
                update.Parameters.AddWithValue("@password", PasswordHasher.Hash(password));
                update.Parameters.AddWithValue("@id", userId);
                update.ExecuteNonQuery();
            }

            Pengguna pengguna = role switch
            {
                "Admin" => new Admin(),
                "Kasir" => new Kasir(),
                _ => throw new InvalidOperationException($"Role pengguna tidak dikenal: {role}")
            };
            pengguna.Id = userId;
            pengguna.Username = usernameValue;
            pengguna.Password = string.Empty;
            pengguna.Nama = name;
            return pengguna;
        }
    }
}