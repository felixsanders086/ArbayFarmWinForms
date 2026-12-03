
using Npgsql;
using ArbayFarmWinForms.Models;

namespace ArbayFarmWinForms.Services
{
    public class LoginService
    {
        public Pengguna? Login(string username, string password)
        {
            username = username.Trim();

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrEmpty(password))
            {
                return null;
            }

            using var conn = DatabaseHelper.GetConnection();
            conn.Open();

            int userId;
            string usernameValue;
            string storedPassword;
            string name;
            string role;

            string query = @"
                SELECT id, username, password, nama, peran
                FROM pengguna
                WHERE username = @username";

            using (var cmd = new NpgsqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@username", username);

                using var reader = cmd.ExecuteReader();

                if (!reader.Read())
                    return null;

                userId = Convert.ToInt32(reader["id"]);
                usernameValue = reader["username"].ToString()!;
                storedPassword = reader["password"] == DBNull.Value
                    ? ""
                    : reader["password"].ToString()!;
                name = reader["nama"].ToString()!;
                role = reader["peran"].ToString()!;
            }

            // Memeriksa password
            if (!PasswordHasher.Verify(
                password,
                storedPassword,
                out bool needsUpgrade))
            {
                return null;
            }

            // Memperbarui hash password lama
            if (needsUpgrade)
            {
                using var update = new NpgsqlCommand(
                    "UPDATE pengguna SET password = @password WHERE id = @id",
                    conn);

                update.Parameters.AddWithValue(
                    "@password",
                    PasswordHasher.Hash(password));

                update.Parameters.AddWithValue("@id", userId);

                update.ExecuteNonQuery();
            }

            // Menentukan jenis pengguna berdasarkan role
            Pengguna pengguna = role switch
            {
                "Admin" => new Admin(),
                "Kasir" => new Kasir(),
                _ => throw new InvalidOperationException(
                    $"Role pengguna tidak dikenal: {role}")
            };

            pengguna.Id = userId;
            pengguna.Username = usernameValue;
            pengguna.Password = string.Empty;
            pengguna.Nama = name;

            return pengguna;
        }
    }
}
