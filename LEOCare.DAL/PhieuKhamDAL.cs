using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;
using LEOCare.Models;

namespace LEOCare.DAL
{
    public static class PhieuKhamDAL
    {
        public const int DoDaiTuKhoa = 100;

        private const string CotHienThi = @"
            pk.MaPhieuKham, pk.MaLichHen, lh.MaBacSi, lh.MaBenhNhan,
            bn.HoTen AS TenBenhNhan, bn.SoDienThoai AS SoDienThoaiBenhNhan,
            bs.HoTen AS TenBacSi, c.TenChuyenKhoa,
            pk.TrieuChung, pk.ChanDoan, pk.GhiChu, pk.NgayKham";

        private const string BangHienThi = @"
            FROM dbo.PhieuKham AS pk
            INNER JOIN dbo.LichHen AS lh ON lh.MaLichHen = pk.MaLichHen
            INNER JOIN dbo.BenhNhan AS bn ON bn.MaBenhNhan = lh.MaBenhNhan
            INNER JOIN dbo.BacSi AS bs ON bs.MaBacSi = lh.MaBacSi
            LEFT JOIN dbo.ChuyenKhoa AS c ON c.MaChuyenKhoa = bs.MaChuyenKhoa";

        private const string SqlXacMinhAdmin = @"
            SELECT TOP (1) 1 FROM dbo.TaiKhoan WITH (HOLDLOCK)
            WHERE MaTaiKhoan = @MaAdmin AND TrangThai = 1 AND DaXoa = 0
              AND VaiTro COLLATE Latin1_General_100_BIN2 = @Admin
              AND DATALENGTH(VaiTro) = DATALENGTH(@Admin);";

        public static Task XacMinhQuyenAdminAsync(int maAdmin, string vaiTroAdmin, Action kiemTraPhien,
            CancellationToken token)
        {
            return TrongGiaoDichAsync(maAdmin, vaiTroAdmin, kiemTraPhien, (ketNoi, giaoDich) =>
                Task.FromResult(true), token);
        }

        public static Task<DanhSachPhieuKhamDTO> TaiAsync(int maAdmin, string vaiTroAdmin, string tuKhoa,
            int? maBacSi, DateTime? ngayKham, DateTime homNay, DateTime dauThang, DateTime dauThangSau,
            Action kiemTraPhien, CancellationToken token)
        {
            const string sql = @"
                SELECT COUNT_BIG(*),
                       COUNT_BIG(CASE WHEN pk.NgayKham >= @HomNay AND pk.NgayKham < @NgayMai THEN 1 END),
                       COUNT_BIG(CASE WHEN pk.NgayKham >= @DauThang AND pk.NgayKham < @DauThangSau THEN 1 END)
                FROM dbo.PhieuKham AS pk;

                SELECT " + CotHienThi + BangHienThi + @"
                WHERE (@TuKhoa IS NULL
                       OR LOWER(bn.HoTen) LIKE LOWER(@TuKhoa) ESCAPE N'~'
                       OR LOWER(bs.HoTen) LIKE LOWER(@TuKhoa) ESCAPE N'~')
                  AND (@BacSi IS NULL OR lh.MaBacSi = @BacSi)
                  AND (@Ngay IS NULL OR (pk.NgayKham >= @Ngay AND pk.NgayKham < DATEADD(day, 1, @Ngay)))
                ORDER BY pk.NgayKham DESC, pk.MaPhieuKham DESC;

                SELECT b.MaBacSi, b.HoTen, c.TenChuyenKhoa, b.TrangThaiLamViec
                FROM dbo.BacSi AS b
                LEFT JOIN dbo.ChuyenKhoa AS c ON c.MaChuyenKhoa = b.MaChuyenKhoa
                ORDER BY b.HoTen, b.MaBacSi;";

            return TrongGiaoDichAsync(maAdmin, vaiTroAdmin, kiemTraPhien, async (ketNoi, giaoDich) =>
            {
                using (var lenh = new SqlCommand(sql, ketNoi, giaoDich))
                {
                    string tim = string.IsNullOrEmpty(tuKhoa) ? null : "%" +
                        tuKhoa.Replace("~", "~~").Replace("%", "~%").Replace("_", "~_").Replace("[", "~[") + "%";
                    lenh.Parameters.Add("@TuKhoa", SqlDbType.NVarChar, 2 * DoDaiTuKhoa + 2).Value =
                        (object)tim ?? DBNull.Value;
                    lenh.Parameters.Add("@BacSi", SqlDbType.Int).Value = (object)maBacSi ?? DBNull.Value;
                    lenh.Parameters.Add("@Ngay", SqlDbType.DateTime).Value =
                        ngayKham.HasValue ? (object)ngayKham.Value.Date : DBNull.Value;
                    lenh.Parameters.Add("@HomNay", SqlDbType.DateTime).Value = homNay.Date;
                    lenh.Parameters.Add("@NgayMai", SqlDbType.DateTime).Value = homNay.Date.AddDays(1);
                    lenh.Parameters.Add("@DauThang", SqlDbType.DateTime).Value = dauThang.Date;
                    lenh.Parameters.Add("@DauThangSau", SqlDbType.DateTime).Value = dauThangSau.Date;
                    using (SqlDataReader reader = await lenh.ExecuteReaderAsync(token).ConfigureAwait(false))
                    {
                        if (!await reader.ReadAsync(token).ConfigureAwait(false))
                        {
                            throw new InvalidOperationException();
                        }

                        var ketQua = new DanhSachPhieuKhamDTO
                        {
                            TongSo = reader.GetInt64(0),
                            HomNay = reader.GetInt64(1),
                            TrongThang = reader.GetInt64(2)
                        };
                        await TapTiepTheoAsync(reader, token).ConfigureAwait(false);
                        while (await reader.ReadAsync(token).ConfigureAwait(false))
                        {
                            ketQua.DanhSach.Add(DocPhieuKham(reader));
                        }

                        await TapTiepTheoAsync(reader, token).ConfigureAwait(false);
                        while (await reader.ReadAsync(token).ConfigureAwait(false))
                        {
                            ketQua.BacSi.Add(new BacSiLocPhieuKhamDTO
                            {
                                MaBacSi = reader.GetInt32(0),
                                HoTen = reader.GetString(1),
                                TenChuyenKhoa = DocChuoi(reader, 2),
                                DangLamViec = reader.GetBoolean(3)
                            });
                        }

                        return ketQua;
                    }
                }
            }, token);
        }

        public static Task<PhieuKhamDTO> TaiChiTietAsync(int maAdmin, string vaiTroAdmin, int maPhieuKham,
            Action kiemTraPhien, CancellationToken token)
        {
            string sql = "SELECT " + CotHienThi + BangHienThi + " WHERE pk.MaPhieuKham = @Ma;";
            return TrongGiaoDichAsync(maAdmin, vaiTroAdmin, kiemTraPhien, async (ketNoi, giaoDich) =>
            {
                using (var lenh = new SqlCommand(sql, ketNoi, giaoDich))
                {
                    lenh.Parameters.Add("@Ma", SqlDbType.Int).Value = maPhieuKham;
                    using (SqlDataReader reader = await lenh.ExecuteReaderAsync(CommandBehavior.SingleRow, token)
                        .ConfigureAwait(false))
                    {
                        return await reader.ReadAsync(token).ConfigureAwait(false) ? DocPhieuKham(reader) : null;
                    }
                }
            }, token);
        }

        private static async Task<T> TrongGiaoDichAsync<T>(int maAdmin, string vaiTroAdmin, Action kiemTraPhien,
            Func<SqlConnection, SqlTransaction, Task<T>> thaoTac, CancellationToken token)
        {
            using (SqlConnection ketNoi = KetNoi.TaoKetNoi())
            {
                await ketNoi.OpenAsync(token).ConfigureAwait(false);
                using (SqlTransaction giaoDich = ketNoi.BeginTransaction())
                using (var lenh = new SqlCommand(SqlXacMinhAdmin, ketNoi, giaoDich))
                {
                    lenh.Parameters.Add("@MaAdmin", SqlDbType.Int).Value = maAdmin;
                    lenh.Parameters.Add("@Admin", SqlDbType.VarChar, 20).Value = vaiTroAdmin ?? string.Empty;
                    if (await lenh.ExecuteScalarAsync(token).ConfigureAwait(false) == null)
                    {
                        throw new UnauthorizedAccessException("Tài khoản hiện tại không còn quyền quản trị.");
                    }

                    kiemTraPhien();
                    T ketQua = await thaoTac(ketNoi, giaoDich).ConfigureAwait(false);
                    kiemTraPhien();
                    giaoDich.Commit();
                    return ketQua;
                }
            }
        }

        private static PhieuKhamDTO DocPhieuKham(SqlDataReader reader)
        {
            return new PhieuKhamDTO
            {
                MaPhieuKham = reader.GetInt32(0),
                MaLichHen = reader.GetInt32(1),
                MaBacSi = reader.GetInt32(2),
                MaBenhNhan = reader.GetInt32(3),
                TenBenhNhan = reader.GetString(4),
                SoDienThoaiBenhNhan = DocChuoi(reader, 5),
                TenBacSi = reader.GetString(6),
                TenChuyenKhoa = DocChuoi(reader, 7),
                TrieuChung = DocChuoi(reader, 8),
                ChanDoan = DocChuoi(reader, 9),
                GhiChu = DocChuoi(reader, 10),
                NgayKham = reader.GetDateTime(11)
            };
        }

        private static string DocChuoi(SqlDataReader reader, int cot)
        {
            return reader.IsDBNull(cot) ? null : reader.GetString(cot);
        }

        private static async Task TapTiepTheoAsync(SqlDataReader reader, CancellationToken token)
        {
            if (!await reader.NextResultAsync(token).ConfigureAwait(false))
            {
                throw new InvalidOperationException();
            }
        }
    }
}
