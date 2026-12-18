using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;
using LEOCare.Models;

namespace LEOCare.DAL
{
    public static class BaoCaoAdminDAL
    {
        private const string SqlXacMinhAdmin = @"
            SELECT TOP (1) 1 FROM dbo.TaiKhoan WITH (HOLDLOCK)
            WHERE MaTaiKhoan = @MaAdmin AND TrangThai = 1 AND DaXoa = 0
              AND VaiTro COLLATE Latin1_General_100_BIN2 = @Admin
              AND DATALENGTH(VaiTro) = DATALENGTH(@Admin);";

        public static Task XacMinhQuyenAdminAsync(int maAdmin, string vaiTroAdmin, Action kiemTraPhien,
            CancellationToken token)
        {
            return TrongGiaoDichAsync(maAdmin, vaiTroAdmin, kiemTraPhien,
                (ketNoi, giaoDich) => Task.FromResult(true), token);
        }

        public static Task<BaoCaoAdminRawDTO> TaiAsync(int maAdmin, string vaiTroAdmin, DateTime tuNgay,
            DateTime denNgaySau, bool theoThang, int? maBacSi, int? maChuyenKhoa,
            Action kiemTraPhien, CancellationToken token)
        {
            string bieuThucLichHen = theoThang
                ? "CONVERT(date, DATEADD(month, DATEDIFF(month, 0, h.NgayKham), 0))"
                : "CONVERT(date, h.NgayKham)";
            string bieuThucPhieu = theoThang
                ? "CONVERT(date, DATEADD(month, DATEDIFF(month, 0, p.NgayKham), 0))"
                : "CONVERT(date, p.NgayKham)";

            string sql = @"
                SELECT " + bieuThucLichHen + @" AS Moc, COUNT_BIG(*) AS SoLuong
                FROM dbo.LichHen AS h
                INNER JOIN dbo.BacSi AS bs ON bs.MaBacSi = h.MaBacSi
                WHERE h.NgayKham >= @TuNgay AND h.NgayKham < @DenNgaySau
                  AND (@BacSi IS NULL OR h.MaBacSi = @BacSi)
                  AND (@ChuyenKhoa IS NULL OR bs.MaChuyenKhoa = @ChuyenKhoa)
                GROUP BY " + bieuThucLichHen + @"
                ORDER BY Moc;

                SELECT " + bieuThucPhieu + @" AS Moc, COUNT_BIG(*) AS SoLuong
                FROM dbo.PhieuKham AS p
                INNER JOIN dbo.LichHen AS h ON h.MaLichHen = p.MaLichHen
                INNER JOIN dbo.BacSi AS bs ON bs.MaBacSi = h.MaBacSi
                WHERE p.NgayKham >= @TuNgay AND p.NgayKham < @DenNgaySau
                  AND h.TrangThai COLLATE Latin1_General_100_BIN2 = @HoanThanh
                  AND (@BacSi IS NULL OR h.MaBacSi = @BacSi)
                  AND (@ChuyenKhoa IS NULL OR bs.MaChuyenKhoa = @ChuyenKhoa)
                GROUP BY " + bieuThucPhieu + @"
                ORDER BY Moc;

                SELECT h.TrangThai, COUNT_BIG(*) AS SoLuong
                FROM dbo.LichHen AS h
                INNER JOIN dbo.BacSi AS bs ON bs.MaBacSi = h.MaBacSi
                WHERE h.NgayKham >= @TuNgay AND h.NgayKham < @DenNgaySau
                  AND (@BacSi IS NULL OR h.MaBacSi = @BacSi)
                  AND (@ChuyenKhoa IS NULL OR bs.MaChuyenKhoa = @ChuyenKhoa)
                GROUP BY h.TrangThai
                ORDER BY SoLuong DESC, h.TrangThai ASC;

                SELECT b.MaBacSi, b.HoTen, c.TenChuyenKhoa, b.TrangThaiLamViec
                FROM dbo.BacSi AS b
                LEFT JOIN dbo.ChuyenKhoa AS c ON c.MaChuyenKhoa = b.MaChuyenKhoa
                ORDER BY b.HoTen, b.MaBacSi;

                SELECT MaChuyenKhoa, TenChuyenKhoa
                FROM dbo.ChuyenKhoa
                ORDER BY TenChuyenKhoa, MaChuyenKhoa;";

            return TrongGiaoDichAsync(maAdmin, vaiTroAdmin, kiemTraPhien, async (ketNoi, giaoDich) =>
            {
                using (var lenh = new SqlCommand(sql, ketNoi, giaoDich))
                {
                    lenh.Parameters.Add("@TuNgay", SqlDbType.DateTime).Value = tuNgay.Date;
                    lenh.Parameters.Add("@DenNgaySau", SqlDbType.DateTime).Value = denNgaySau.Date;
                    lenh.Parameters.Add("@BacSi", SqlDbType.Int).Value = (object)maBacSi ?? DBNull.Value;
                    lenh.Parameters.Add("@ChuyenKhoa", SqlDbType.Int).Value = (object)maChuyenKhoa ?? DBNull.Value;
                    lenh.Parameters.Add("@HoanThanh", SqlDbType.NVarChar, 30).Value = TrangThaiLichHen.HoanThanh;
                    using (SqlDataReader reader = await lenh.ExecuteReaderAsync(token).ConfigureAwait(false))
                    {
                        var ketQua = new BaoCaoAdminRawDTO();

                        await DocDiemAsync(reader, ketQua.LichHenTheoMoc, token).ConfigureAwait(false);
                        await TapTiepTheoAsync(reader, token).ConfigureAwait(false);
                        await DocDiemAsync(reader, ketQua.PhieuKhamTheoMoc, token).ConfigureAwait(false);
                        await TapTiepTheoAsync(reader, token).ConfigureAwait(false);
                        while (await reader.ReadAsync(token).ConfigureAwait(false))
                        {
                            ketQua.TrangThaiLichHen.Add(new TrangThaiBaoCaoDTO
                            {
                                TrangThai = DocChuoi(reader, 0),
                                SoLuong = reader.GetInt64(1)
                            });
                        }

                        await TapTiepTheoAsync(reader, token).ConfigureAwait(false);
                        while (await reader.ReadAsync(token).ConfigureAwait(false))
                        {
                            ketQua.BacSi.Add(new BacSiLocBaoCaoDTO
                            {
                                MaBacSi = reader.GetInt32(0),
                                HoTen = reader.GetString(1),
                                TenChuyenKhoa = DocChuoi(reader, 2),
                                DangLamViec = reader.GetBoolean(3)
                            });
                        }

                        await TapTiepTheoAsync(reader, token).ConfigureAwait(false);
                        while (await reader.ReadAsync(token).ConfigureAwait(false))
                        {
                            ketQua.ChuyenKhoa.Add(new ChuyenKhoaBaoCaoDTO
                            {
                                MaChuyenKhoa = reader.GetInt32(0),
                                TenChuyenKhoa = reader.GetString(1)
                            });
                        }

                        return ketQua;
                    }
                }
            }, token);
        }

        private static async Task DocDiemAsync(SqlDataReader reader, System.Collections.Generic.List<DiemDemBaoCaoDTO> dich,
            CancellationToken token)
        {
            while (await reader.ReadAsync(token).ConfigureAwait(false))
            {
                dich.Add(new DiemDemBaoCaoDTO
                {
                    Moc = reader.GetDateTime(0).Date,
                    SoLuong = reader.GetInt64(1)
                });
            }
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
