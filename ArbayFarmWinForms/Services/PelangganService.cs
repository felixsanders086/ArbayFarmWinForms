
using Npgsql;
using ArbayFarmWinForms.Models;

namespace ArbayFarmWinForms.Services
{
    public class PelangganService
    {
        // Menampilkan semua pelanggan
        public List<Pelanggan> GetAll()
        {
            List<Pelanggan> daftarPelanggan = new List<Pelanggan>();

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string query = "SELECT * FROM pelanggan ORDER BY id";

                using (var cmd = new NpgsqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Pelanggan pelanggan = new Pelanggan
                        {
                            Id = Convert.ToInt32(reader["id"]),
                            Nama = reader["nama"].ToString()!,
                            Telepon = reader["telepon"] == DBNull.Value
                                ? ""
                                : reader["telepon"].ToString()!,
                            Alamat = reader["alamat"] == DBNull.Value
                                ? ""
                                : reader["alamat"].ToString()!
                        };

                        daftarPelanggan.Add(pelanggan);
                    }
                }
            }

            return daftarPelanggan;
        }

        // Menambahkan pelanggan
        public void Tambah(Pelanggan pelanggan)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string query = @"INSERT INTO pelanggan (nama, telepon, alamat)
                                 VALUES (@nama, @telepon, @alamat)";

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nama", pelanggan.Nama);
                    cmd.Parameters.AddWithValue("@telepon",
                        string.IsNullOrWhiteSpace(pelanggan.Telepon)
                            ? DBNull.Value
                            : pelanggan.Telepon);
                    cmd.Parameters.AddWithValue("@alamat",
                        string.IsNullOrWhiteSpace(pelanggan.Alamat)
                            ? DBNull.Value
                            : pelanggan.Alamat);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Mengubah pelanggan
        public void Ubah(Pelanggan pelanggan)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string query = @"UPDATE pelanggan
                                 SET nama = @nama,
                                     telepon = @telepon,
                                     alamat = @alamat
                                 WHERE id = @id";

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", pelanggan.Id);
                    cmd.Parameters.AddWithValue("@nama", pelanggan.Nama);
                    cmd.Parameters.AddWithValue("@telepon",
                        string.IsNullOrWhiteSpace(pelanggan.Telepon)
                            ? DBNull.Value
                            : pelanggan.Telepon);
                    cmd.Parameters.AddWithValue("@alamat",
                        string.IsNullOrWhiteSpace(pelanggan.Alamat)
                            ? DBNull.Value
                            : pelanggan.Alamat);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Menghapus pelanggan
        public void Hapus(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string query = "DELETE FROM pelanggan WHERE id = @id";

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Menampilkan riwayat transaksi milik satu pelanggan
        public List<Transaksi> GetRiwayat(int pelangganId)
        {
            List<Transaksi> daftar = new List<Transaksi>();

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string query = @"SELECT id, tanggal, pelanggan_id, pengguna_id, total
                                 FROM transaksi
                                 WHERE pelanggan_id = @pelanggan_id
                                 ORDER BY tanggal DESC";

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@pelanggan_id", pelangganId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            daftar.Add(new Transaksi
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                Tanggal = Convert.ToDateTime(reader["tanggal"]),
                                PelangganId = reader["pelanggan_id"] == DBNull.Value
                                    ? 0
                                    : Convert.ToInt32(reader["pelanggan_id"]),
                                PenggunaId = Convert.ToInt32(reader["pengguna_id"]),
                                Total = Convert.ToDecimal(reader["total"])
                            });
                        }
                    }
                }
            }

            return daftar;
        }
    }
}
