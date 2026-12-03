
using System.Text.Json;
using Npgsql;

namespace ArbayFarmWinForms
{
    public static class DatabaseHelper
    {
        public static NpgsqlConnection GetConnection()
        {
            var configPath = Path.Combine(
                AppContext.BaseDirectory,
                "appsettings.json"
            );

            if (!File.Exists(configPath))
            {
                throw new FileNotFoundException(
                    $"File konfigurasi database tidak ditemukan: {configPath}. " +
                    "Salin appsettings.example.json menjadi appsettings.json, " +
                    "lalu isi password PostgreSQL.",
                    configPath
                );
            }

            using var config = JsonDocument.Parse(
                File.ReadAllText(configPath)
            );

            if (!config.RootElement.TryGetProperty(
                    "ConnectionStrings", out var connectionStrings)
                || !connectionStrings.TryGetProperty(
                    "Default", out var defaultConnection)
                || string.IsNullOrWhiteSpace(defaultConnection.GetString()))
            {
                throw new InvalidDataException(
                    $"ConnectionStrings:Default belum diatur di {configPath}."
                );
            }

            return new NpgsqlConnection(defaultConnection.GetString());
        }

        public static bool TestConnection()
        {
            try
            {
                using var conn = GetConnection();
                conn.Open();

                MessageBox.Show(
                    "Database berhasil terhubung!",
                    "Koneksi Berhasil",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Koneksi Database Gagal",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return false;
            }
        }
    }
}
