
using Npgsql;
using ArbayFarmWinForms.Models;

namespace ArbayFarmWinForms.Services
{
    public class ProdukService
    {
        // Menampilkan semua produk
        public List<Produk> GetAll()
        {
            List<Produk> daftarProduk = new List<Produk>();

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string query = "SELECT * FROM produk ORDER BY id";

                using (var cmd = new NpgsqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Produk produk = new Produk
                        {
                            Id = Convert.ToInt32(reader["id"]),
                            Nama = reader["nama"].ToString()!,
                            Harga = Convert.ToDecimal(reader["harga"]),
                            Stok = Convert.ToInt32(reader["stok"]),
                            Satuan = reader["satuan"].ToString() ?? "butir"
                        };

                        daftarProduk.Add(produk);
                    }
                }
            }

            return daftarProduk;
        }
    
        // Menambahkan produk
        public void Tambah(Produk produk)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string query = @"INSERT INTO produk (nama, harga, stok, satuan)
                                 VALUES (@nama, @harga, @stok, @satuan)";

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nama", produk.Nama);
                    cmd.Parameters.AddWithValue("@harga", produk.Harga);
                    cmd.Parameters.AddWithValue("@stok", produk.Stok);
                    cmd.Parameters.AddWithValue("@satuan", produk.Satuan);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Mengubah produk
        public void Ubah(Produk produk)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string query = @"UPDATE produk
                                 SET nama = @nama,
                                     harga = @harga,
                                     stok = @stok,
                                     satuan = @satuan
                                 WHERE id = @id";

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", produk.Id);
                    cmd.Parameters.AddWithValue("@nama", produk.Nama);
                    cmd.Parameters.AddWithValue("@harga", produk.Harga);
                    cmd.Parameters.AddWithValue("@stok", produk.Stok);
                    cmd.Parameters.AddWithValue("@satuan", produk.Satuan);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Menghapus produk
        public void Hapus(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string query = "DELETE FROM produk WHERE id = @id";

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
