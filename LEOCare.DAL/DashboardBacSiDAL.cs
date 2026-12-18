using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;
using LEOCare.Models;

namespace LEOCare.DAL
{
    public static class DashboardBacSiDAL
    {
        private const int DoDaiTrangThai = 30;

        private const string SqlDashboard = @"
            SELECT
                (SELECT COUNT_BIG(*)
                 FROM dbo.LichHen AS lh
                 WHERE lh.MaBacSi = @MaBacSi
                   AND lh.NgayKham = @HomNay
                   AND (lh.TrangThai COLLATE Latin1_General_100_BIN2 = @DaXacNhan
                        OR lh.TrangThai COLLATE Latin1_General_100_BIN2 = @HoanThanh)) AS LichHenHomNay,
                (SELECT COUNT_BIG(*)
                 FROM dbo.PhieuKham AS pk
                 INNER JOIN dbo.LichHen AS lh ON lh.MaLichHen = pk.MaLichHen
                 WHERE lh.MaBacSi = @MaBacSi
                   AND pk.NgayKham >= @HomNay
                   AND pk.NgayKham < @NgayMai) AS DaKhamHomNay,
                (SELECT COUNT_BIG(*)
                 FROM dbo.LichHen AS lh
                 WHERE lh.MaBacSi = @MaBacSi
                   AND lh.NgayKham >= @TuNgayToi
                   AND lh.NgayKham < @SauBayNgayToi
                   AND lh.TrangThai COLLATE Latin1_General_100_BIN2 = @DaXacNhan) AS LichBayNgayToi,
                (SELECT COUNT_BIG(*)
                 FROM dbo.PhieuKham AS pk
                 INNER JOIN dbo.LichHen AS lh ON lh.MaLichHen = pk.MaLichHen
                 WHERE lh.MaBacSi = @MaBacSi
                   AND pk.NgayKham >= @DauThang
                   AND pk.NgayKham < @DauThangSau) AS PhieuKhamThangNay;

            SELECT " + LichKhamBacSiDAL.CotLichKham + LichKhamBacSiDAL.BangLichKham + @"
            WHERE lh.MaBacSi = @MaBacSi
              AND lh.NgayKham = @HomNay
              AND (lh.TrangThai COLLATE Latin1_General_100_BIN2 = @DaXacNhan
                   OR lh.TrangThai COLLATE Latin1_General_100_BIN2 = @HoanThanh)
            ORDER BY lh.GioKham ASC, lh.MaLichHen ASC;

            SELECT CONVERT(date, pk.NgayKham) AS Ngay, COUNT_BIG(*) AS SoLuot
            FROM dbo.PhieuKham AS pk
            INNER JOIN dbo.LichHen AS lh ON lh.MaLichHen = pk.MaLichHen
            WHERE lh.MaBacSi = @MaBacSi
              AND lh.TrangThai COLLATE Latin1_General_100_BIN2 = @HoanThanh
              AND pk.NgayKham >= @DauBayNgay
              AND pk.NgayKham < @NgayMai
            GROUP BY CONVERT(date, pk.NgayKham)
            ORDER BY Ngay ASC;";

        public static Task<DashboardBacSiDTO> TaiAsync(int maTaiKhoan, string vaiTroBacSi, DateTime homNay,
            Action kiemTraPhien, CancellationToken token)
        {
            DateTime ngay = homNay.Date;
            DateTime ngayMai = ngay.AddDays(1);
            DateTime dauBayNgay = ngay.AddDays(-6);
            DateTime tuNgayToi = ngay.AddDays(1);
            DateTime sauBayNgayToi = ngay.AddDays(8);
            DateTime dauThang = new DateTime(ngay.Year, ngay.Month, 1);
            DateTime dauThangSau = dauThang.AddMonths(1);

            return LichKhamBacSiDAL.TrongGiaoDichAsync(maTaiKhoan, vaiTroBacSi, kiemTraPhien,
                async (ketNoi, giaoDich, bacSi) =>
                {
                    var ketQua = new DashboardBacSiDTO { HomNay = ngay, BacSi = bacSi };
                    using (var lenh = new SqlCommand(SqlDashboard, ketNoi, giaoDich))
                    {
                        lenh.Parameters.Add("@MaBacSi", SqlDbType.Int).Value = bacSi.MaBacSi;
                        lenh.Parameters.Add("@HomNay", SqlDbType.Date).Value = ngay;
                        lenh.Parameters.Add("@NgayMai", SqlDbType.Date).Value = ngayMai;
                        lenh.Parameters.Add("@DauBayNgay", SqlDbType.Date).Value = dauBayNgay;
                        lenh.Parameters.Add("@TuNgayToi", SqlDbType.Date).Value = tuNgayToi;
                        lenh.Parameters.Add("@SauBayNgayToi", SqlDbType.Date).Value = sauBayNgayToi;
                        lenh.Parameters.Add("@DauThang", SqlDbType.Date).Value = dauThang;
                        lenh.Parameters.Add("@DauThangSau", SqlDbType.Date).Value = dauThangSau;
                        lenh.Parameters.Add("@DaXacNhan", SqlDbType.NVarChar, DoDaiTrangThai).Value =
                            TrangThaiLichHen.DaXacNhan;
                        lenh.Parameters.Add("@HoanThanh", SqlDbType.NVarChar, DoDaiTrangThai).Value =
                            TrangThaiLichHen.HoanThanh;

                        using (SqlDataReader reader = await lenh.ExecuteReaderAsync(token).ConfigureAwait(false))
                        {
                            if (!await reader.ReadAsync(token).ConfigureAwait(false))
                            {
                                throw new InvalidOperationException("Thiếu kết quả thống kê Dashboard bác sĩ.");
                            }

                            ketQua.LichHenHomNay = reader.GetInt64(0);
                            ketQua.DaKhamHomNay = reader.GetInt64(1);
                            ketQua.LichBayNgayToi = reader.GetInt64(2);
                            ketQua.PhieuKhamThangNay = reader.GetInt64(3);

                            if (!await reader.NextResultAsync(token).ConfigureAwait(false))
                            {
                                throw new InvalidOperationException("Thiếu kết quả lịch khám hôm nay.");
                            }

                            while (await reader.ReadAsync(token).ConfigureAwait(false))
                            {
                                ketQua.LichKhamHomNay.Add(LichKhamBacSiDAL.DocLichKham(reader));
                            }

                            if (!await reader.NextResultAsync(token).ConfigureAwait(false))
                            {
                                throw new InvalidOperationException("Thiếu kết quả biểu đồ lượt khám.");
                            }

                            while (await reader.ReadAsync(token).ConfigureAwait(false))
                            {
                                ketQua.LuotKhamBayNgay.Add(new LuotKhamBacSiTheoNgayDTO
                                {
                                    Ngay = reader.GetDateTime(0),
                                    SoLuot = reader.GetInt64(1)
                                });
                            }
                        }
                    }

                    return ketQua;
                }, token);
        }
    }
}
