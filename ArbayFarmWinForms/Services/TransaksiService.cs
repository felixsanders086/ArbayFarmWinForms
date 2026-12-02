
using Npgsql;
using ArbayFarmWinForms.Models;

namespace ArbayFarmWinForms.Services
{
    public class TransaksiService
    {
        public void Simpan(Transaksi transaksi, List<DetailTransaksi> daftarDetail)
        {
            if (daftarDetail == null || daftarDetail.Count == 0)
            {
                throw new Exception("Detail transaksi masih kosong.");
            }

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        decimal total = 0;

                        foreach (var detail in daftarDetail)
                        {
                            if (detail.Jumlah <= 0)
                            {
                                throw new Exception("Jumlah produk harus lebih dari 0.");
                            }

                            detail.HitungSubtotal();
                            total += detail.Subtotal;
                        }

                        // Menyimpan transaksi utama
                        string queryTransaksi = @"
                            INSERT INTO transaksi
                            (tanggal, pelanggan_id, pengguna_id, total)
                            VALUES
                            (@tanggal, @pelanggan_id, @pengguna_id, @total)
                            RETURNING id";

                        int transaksiId;

                        using (var cmd = new NpgsqlCommand(
                            queryTransaksi, conn, (NpgsqlTransaction)transaction))
                        {
                            cmd.Parameters.AddWithValue("@tanggal", DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Unspecified));

                            cmd.Parameters.AddWithValue(
                                "@pelanggan_id",
                                transaksi.PelangganId.HasValue
                                    ? (object)transaksi.PelangganId.Value
                                    : DBNull.Value);

                            cmd.Parameters.AddWithValue(
                                "@pengguna_id", transaksi.PenggunaId);

                            cmd.Parameters.AddWithValue("@total", total);

                            transaksiId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // Menyimpan detail dan mengurangi stok
                        foreach (var detail in daftarDetail)
                        {
                            string queryStok = @"
                                UPDATE produk
                                SET stok = stok - @jumlah
                                WHERE id = @produk_id
                                AND stok >= @jumlah";

                            using (var cmd = new NpgsqlCommand(
                                queryStok, conn, (NpgsqlTransaction)transaction))
                            {
                                cmd.Parameters.AddWithValue(
                                    "@jumlah", detail.Jumlah);

                                cmd.Parameters.AddWithValue(
                                    "@produk_id", detail.ProdukId);

                                int hasil = cmd.ExecuteNonQuery();

                                if (hasil == 0)
                                {
                                    throw new Exception(
                                        "Stok tidak mencukupi atau produk tidak ditemukan.");
                                }
                            }

                            string queryDetail = @"
                                INSERT INTO detail_transaksi
                                (transaksi_id, produk_id, nama_produk, jumlah,
                                 harga_satuan, subtotal, satuan)
                                VALUES
                                (@transaksi_id, @produk_id, @nama_produk, @jumlah,
                                 @harga_satuan, @subtotal, @satuan)";

                            using (var cmd = new NpgsqlCommand(
                                queryDetail, conn, (NpgsqlTransaction)transaction))
                            {
                                cmd.Parameters.AddWithValue(
                                    "@transaksi_id", transaksiId);

                                cmd.Parameters.AddWithValue(
                                    "@produk_id", detail.ProdukId);
                                cmd.Parameters.AddWithValue("@nama_produk", detail.NamaProduk);

                                cmd.Parameters.AddWithValue(
                                    "@jumlah", detail.Jumlah);

                                cmd.Parameters.AddWithValue(
                                    "@harga_satuan", detail.HargaSatuan);

                                cmd.Parameters.AddWithValue(
                                    "@subtotal", detail.Subtotal);
                                cmd.Parameters.AddWithValue("@satuan", detail.Satuan);

                                cmd.ExecuteNonQuery();
                            }
                        }

                        // Menyelesaikan transaksi database
                        transaction.Commit();

                        transaksi.Id = transaksiId;
                        transaksi.Total = total;
                    }
                    catch
                    {
                        // Membatalkan semua perubahan jika gagal
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
