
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
                    cmd.Parameters.AddWithValue(
                        "@tanggal",
                        DateTime.SpecifyKind(tanggal.Date, DateTimeKind.Unspecified));

                    cmd.Parameters.AddWithValue(
                        "@tanggal_berikutnya",
                        DateTime.SpecifyKind(
                            tanggal.Date.AddDays(1),
                            DateTimeKind.Unspecified));

                    using (var reader = cmd.ExecuteReader())
                    {
                        data.Load(reader);
                    }
                }
            }

            return data;
        }

        // Mengambil laporan berdasarkan rentang tanggal
        public DataTable GetLaporanRentang(
            DateTime tanggalAwal,
            DateTime tanggalAkhir)
        {
            if (tanggalAkhir.Date < tanggalAwal.Date)
            {
                throw new ArgumentException(
                    "Tanggal akhir tidak boleh lebih awal dari tanggal awal.");
            }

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
                    WHERE t.tanggal >= @awal
                    AND t.tanggal < @akhir
                    ORDER BY t.tanggal DESC";

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue(
                        "@awal",
                        DateTime.SpecifyKind(
                            tanggalAwal.Date,
                            DateTimeKind.Unspecified));

                    cmd.Parameters.AddWithValue(
                        "@akhir",
                        DateTime.SpecifyKind(
                            tanggalAkhir.Date.AddDays(1),
                            DateTimeKind.Unspecified));

                    using (var reader = cmd.ExecuteReader())
                    {
                        data.Load(reader);
                    }
                }
            }

            return data;
        }

        // Mengambil detail dari satu transaksi
        public DataTable GetDetailTransaksi(int transaksiId)
        {
            if (transaksiId <= 0)
            {
                throw new ArgumentException("ID transaksi tidak valid.");
            }

            DataTable data = new DataTable();

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string query = @"
                    SELECT
                        COALESCE(NULLIF(d.nama_produk, ''), p.nama) AS produk,
                        d.jumlah,
                        d.satuan,
                        d.harga_satuan,
                        d.subtotal
                    FROM detail_transaksi d
                    LEFT JOIN produk p ON d.produk_id = p.id
                    WHERE d.transaksi_id = @transaksiId
                    ORDER BY d.id";

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@transaksiId", transaksiId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        data.Load(reader);
                    }
                }
            }

            return data;
        }

        // Mengambil laporan berdasarkan bulan
        public DataTable GetLaporanBulanan(int tahun, int bulan)
        {
            if (tahun < 1 || tahun > 9999 || bulan < 1 || bulan > 12)
            {
                throw new ArgumentException(
                    "Tahun atau bulan laporan tidak valid.");
            }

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
                    cmd.Parameters.AddWithValue(
                        "@awal_bulan",
                        DateTime.SpecifyKind(
                            awalBulan,
                            DateTimeKind.Unspecified));

                    cmd.Parameters.AddWithValue(
                        "@awal_bulan_berikutnya",
                        DateTime.SpecifyKind(
                            awalBulanBerikutnya,
                            DateTimeKind.Unspecified));

                    using (var reader = cmd.ExecuteReader())
                    {
                        data.Load(reader);
                    }
                }
            }

            return data;
        }
    }
}
