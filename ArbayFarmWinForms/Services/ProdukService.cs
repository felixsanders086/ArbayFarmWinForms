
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

                string query = @"SELECT id, nama, harga, stok, satuan
                                 FROM produk
                                 ORDER BY id";

                using (var cmd = new NpgsqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Produk produk = new Produk
                        {
                            Id = Convert.ToInt32(reader["id"]),
                            Nama = reader["nama"].ToString() ?? "",
                            Harga = Convert.ToDecimal(reader["harga"]),
                            Satuan = reader["satuan"].ToString() ?? "butir"
                        };

                        produk.UbahStok(Convert.ToInt32(reader["stok"]));

                        daftarProduk.Add(produk);
                    }
                }
            }

            return daftarProduk;
        }

        // Validasi data produk
        private void ValidasiProduk(Produk produk)
        {
            if (produk == null)
                throw new ArgumentNullException(nameof(produk));

            if (string.IsNullOrWhiteSpace(produk.Nama))
                throw new ArgumentException("Nama produk wajib diisi.");

            if (produk.Harga <= 0)
                throw new ArgumentException("Harga produk harus lebih dari 0.");

            if (produk.Stok < 0)
                throw new ArgumentException("Stok produk tidak boleh negatif.");

            if (string.IsNullOrWhiteSpace(produk.Satuan))
                throw new ArgumentException("Satuan produk wajib diisi.");
        }

        // Menambahkan produk
        public void Tambah(Produk produk)
        {
            ValidasiProduk(produk);

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string query = @"INSERT INTO produk (nama, harga, stok, satuan)
                                 VALUES (@nama, @harga, @stok, @satuan)";

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nama", produk.Nama.Trim());
                    cmd.Parameters.AddWithValue("@harga", produk.Harga);
                    cmd.Parameters.AddWithValue("@stok", produk.Stok);
                    cmd.Parameters.AddWithValue("@satuan", produk.Satuan.Trim());

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Mengubah produk
        public void Ubah(Produk produk)
        {
            ValidasiProduk(produk);

            if (produk.Id <= 0)
                throw new ArgumentException("ID produk tidak valid.");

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
                    cmd.Parameters.AddWithValue("@nama", produk.Nama.Trim());
                    cmd.Parameters.AddWithValue("@harga", produk.Harga);
                    cmd.Parameters.AddWithValue("@stok", produk.Stok);
                    cmd.Parameters.AddWithValue("@satuan", produk.Satuan.Trim());

                    int hasil = cmd.ExecuteNonQuery();

                    if (hasil == 0)
                        throw new Exception("Produk tidak ditemukan.");
                }
            }
        }

        // Menghapus produk
        public void Hapus(int id)
        {
            if (id <= 0)
                throw new ArgumentException("ID produk tidak valid.");

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string query = "DELETE FROM produk WHERE id = @id";

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    int hasil = cmd.ExecuteNonQuery();

                    if (hasil == 0)
                        throw new Exception("Produk tidak ditemukan.");
                }
            }
        }
    }
}
