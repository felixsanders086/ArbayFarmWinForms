
using System.Data;
using Npgsql;

namespace ArbayFarmWinForms.Services
{
    public class LaporanService
    {
        // Mengambil laporan berdasarkan tanggal
        public DataTable GetLaporanHarian(DateTime tanggal)
        {
            DataTable data = new DataTable();

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string query = @"
                    SELECT
                        t.id AS nomor_transaksi,
                        t.tanggal,
                        p.nama AS pelanggan,
                        u.nama AS kasir,
                        t.total
                    FROM transaksi t
                    LEFT JOIN pelanggan p ON t.pelanggan_id = p.id
                    JOIN pengguna u ON t.pengguna_id = u.id
                    WHERE t.tanggal >= @tanggal
                    AND t.tanggal < @tanggal_berikutnya
                    ORDER BY t.tanggal DESC";

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@tanggal", tanggal.Date);
                    cmd.Parameters.AddWithValue(
                        "@tanggal_berikutnya", tanggal.Date.AddDays(1));

                    using (var adapter = new NpgsqlDataAdapter(cmd))
                    {
                        adapter.Fill(data);
                    }
                }
            }

            return data;
        }

        // Mengambil laporan berdasarkan bulan
        public DataTable GetLaporanBulanan(int tahun, int bulan)
        {
            DataTable data = new DataTable();

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                DateTime awalBulan = new DateTime(tahun, bulan, 1);
                DateTime awalBulanBerikutnya = awalBulan.AddMonths(1);

                string query = @"
                    SELECT
                        t.id AS nomor_transaksi,
                        t.tanggal,
                        p.nama AS pelanggan,
                        u.nama AS kasir,
                        t.total
                    FROM transaksi t
                    LEFT JOIN pelanggan p ON t.pelanggan_id = p.id
                    JOIN pengguna u ON t.pengguna_id = u.id
                    WHERE t.tanggal >= @awal_bulan
                    AND t.tanggal < @awal_bulan_berikutnya
                    ORDER BY t.tanggal DESC";

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@awal_bulan", awalBulan);
                    cmd.Parameters.AddWithValue(
                        "@awal_bulan_berikutnya", awalBulanBerikutnya);

                    using (var adapter = new NpgsqlDataAdapter(cmd))
                    {
                        adapter.Fill(data);
                    }
                }
            }

            return data;
        }
    }
}
