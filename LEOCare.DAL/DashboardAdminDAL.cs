using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;
using LEOCare.Models;

namespace LEOCare.DAL
{
    public static class DashboardAdminDAL
    {
        private const string SqlXacMinhAdmin = @"
            SELECT TOP (1) 1 FROM dbo.TaiKhoan WITH (HOLDLOCK)
            WHERE MaTaiKhoan = @MaAdmin AND TrangThai = 1 AND DaXoa = 0
              AND VaiTro COLLATE Latin1_General_100_BIN2 = @Admin
              AND DATALENGTH(VaiTro) = DATALENGTH(@Admin);";

        public static Task<DashboardAdminDTO> TaiAsync(int maAdmin, string vaiTroAdmin, DateTime homNay,
            DateTime dauKy, DateTime cuoiKy, Action kiemTraPhien, CancellationToken cancellationToken)
        {
            return TrongGiaoDichAsync(maAdmin, vaiTroAdmin, kiemTraPhien, async (ketNoi, giaoDich) =>
            {
                const string sql = @"
                SELECT (SELECT COUNT(*) FROM dbo.BacSi),
                       (SELECT COUNT(*) FROM dbo.BenhNhan);

                SELECT CONVERT(date, p.NgayKham) AS Ngay, COUNT_BIG(*) AS SoLuot
                FROM dbo.PhieuKham AS p
                INNER JOIN dbo.LichHen AS h ON h.MaLichHen = p.MaLichHen
                WHERE p.NgayKham >= @DauKy AND p.NgayKham < @CuoiKy
                  AND h.TrangThai = @HoanThanh
                GROUP BY CONVERT(date, p.NgayKham)
                ORDER BY Ngay;

                SELECT h.GioKham, bn.HoTen, bs.HoTen, h.TrangThai
                FROM dbo.LichHen AS h
                INNER JOIN dbo.BenhNhan AS bn ON bn.MaBenhNhan = h.MaBenhNhan
                INNER JOIN dbo.BacSi AS bs ON bs.MaBacSi = h.MaBacSi
                WHERE h.NgayKham = @HomNay
                  AND h.TrangThai IN (@ChoXacNhan, @DaXacNhan, @HoanThanh)
                ORDER BY h.GioKham, h.MaLichHen;";

                var dashboard = new DashboardAdminDTO { HomNay = homNay };
                using (var lenh = new SqlCommand(sql, ketNoi, giaoDich))
                {
                    lenh.Parameters.Add("@HomNay", SqlDbType.Date).Value = homNay;
                    lenh.Parameters.Add("@DauKy", SqlDbType.DateTime).Value = dauKy;
                    lenh.Parameters.Add("@CuoiKy", SqlDbType.DateTime).Value = cuoiKy;
                    lenh.Parameters.Add("@ChoXacNhan", SqlDbType.NVarChar, 30).Value = TrangThaiLichHen.ChoXacNhan;
                    lenh.Parameters.Add("@DaXacNhan", SqlDbType.NVarChar, 30).Value = TrangThaiLichHen.DaXacNhan;
                    lenh.Parameters.Add("@HoanThanh", SqlDbType.NVarChar, 30).Value = TrangThaiLichHen.HoanThanh;

                    using (SqlDataReader reader = await lenh.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                    {
                        if (!await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                        {
                            throw new InvalidOperationException("Thiếu kết quả thống kê hồ sơ.");
                        }

                        dashboard.TongBacSi = reader.GetInt32(0);
                        dashboard.TongBenhNhan = reader.GetInt32(1);
                        if (!await reader.NextResultAsync(cancellationToken).ConfigureAwait(false))
                        {
                            throw new InvalidOperationException("Thiếu kết quả thống kê lượt khám.");
                        }

                        while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                        {
                            dashboard.LuotKhamBayNgay.Add(new LuotKhamTheoNgayDTO
                            {
                                Ngay = reader.GetDateTime(0),
                                SoLuot = reader.GetInt64(1)
                            });
                        }

                        if (!await reader.NextResultAsync(cancellationToken).ConfigureAwait(false))
                        {
                            throw new InvalidOperationException("Thiếu kết quả lịch hẹn.");
                        }

                        while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                        {
                            dashboard.LichHenHomNay.Add(new LichHenDashboardDTO
                            {
                                GioKham = reader.GetTimeSpan(0),
                                HoTenBenhNhan = reader.IsDBNull(1) ? null : reader.GetString(1),
                                HoTenBacSi = reader.IsDBNull(2) ? null : reader.GetString(2),
                                TrangThai = reader.GetString(3)
                            });
                        }
                    }
                }

                return dashboard;
            }, cancellationToken);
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
    }
}
