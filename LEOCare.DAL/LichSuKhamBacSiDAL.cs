using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;
using LEOCare.Models;

namespace LEOCare.DAL
{
    public static class LichSuKhamBacSiDAL
    {
        public const int DoDaiTuKhoa = 100;

        private const string CotLichSu = @"
            pk.MaPhieuKham, pk.MaLichHen, lh.MaBenhNhan, lh.MaBacSi,
            bn.HoTen AS TenBenhNhan, bn.SoDienThoai AS SoDienThoaiBenhNhan,
            bn.NgaySinh AS NgaySinhBenhNhan, bn.GioiTinh AS GioiTinhBenhNhan, bn.DiaChi AS DiaChiBenhNhan,
            bs.HoTen AS TenBacSi, c.TenChuyenKhoa,
            lh.NgayKham AS NgayHenKham, lh.GioKham AS GioHenKham, lh.LyDoKham AS LyDoKham,
            pk.TrieuChung, pk.ChanDoan, pk.GhiChu, pk.NgayKham AS NgayLapPhieuKham";

        private const string BangLichSu = @"
            FROM dbo.PhieuKham AS pk
            INNER JOIN dbo.LichHen AS lh ON lh.MaLichHen = pk.MaLichHen
            INNER JOIN dbo.BenhNhan AS bn ON bn.MaBenhNhan = lh.MaBenhNhan
            INNER JOIN dbo.BacSi AS bs ON bs.MaBacSi = lh.MaBacSi
            LEFT JOIN dbo.ChuyenKhoa AS c ON c.MaChuyenKhoa = bs.MaChuyenKhoa";

        public static Task<DanhSachLichSuKhamBacSiDTO> TaiAsync(int maTaiKhoan, string vaiTroBacSi, string tuKhoa,
            DateTime? tuNgay, DateTime? denNgaySau, DateTime dauThang, DateTime dauThangSau,
            Action kiemTraPhien, CancellationToken token)
        {
            const string sql = @"
                SELECT COUNT_BIG(*),
                       COUNT(DISTINCT lh.MaBenhNhan),
                       COUNT_BIG(CASE WHEN pk.NgayKham >= @DauThang AND pk.NgayKham < @DauThangSau THEN 1 END)
                FROM dbo.PhieuKham AS pk
                INNER JOIN dbo.LichHen AS lh ON lh.MaLichHen = pk.MaLichHen
                WHERE lh.MaBacSi = @MaBacSi
                  AND lh.TrangThai COLLATE Latin1_General_100_BIN2 = @HoanThanh;

                SELECT " + CotLichSu + BangLichSu + @"
                WHERE lh.MaBacSi = @MaBacSi
                  AND lh.TrangThai COLLATE Latin1_General_100_BIN2 = @HoanThanh
                  AND (@Mau IS NULL
                       OR LOWER(bn.HoTen) LIKE LOWER(@Mau) ESCAPE N'~'
                       OR LOWER(bn.SoDienThoai) LIKE LOWER(@Mau) ESCAPE N'~')
                  AND (@TuNgay IS NULL OR pk.NgayKham >= @TuNgay)
                  AND (@DenNgaySau IS NULL OR pk.NgayKham < @DenNgaySau)
                ORDER BY pk.NgayKham DESC, pk.MaPhieuKham DESC;";

            return LichKhamBacSiDAL.TrongGiaoDichAsync(maTaiKhoan, vaiTroBacSi, kiemTraPhien,
                async (ketNoi, giaoDich, bacSi) =>
                {
                    var ketQua = new DanhSachLichSuKhamBacSiDTO { BacSi = bacSi };
                    using (var lenh = new SqlCommand(sql, ketNoi, giaoDich))
                    {
                        string mau = string.IsNullOrEmpty(tuKhoa) ? null : "%" +
                            tuKhoa.Replace("~", "~~").Replace("%", "~%").Replace("_", "~_").Replace("[", "~[") + "%";
                        lenh.Parameters.Add("@MaBacSi", SqlDbType.Int).Value = bacSi.MaBacSi;
                        lenh.Parameters.Add("@Mau", SqlDbType.NVarChar, 2 * DoDaiTuKhoa + 2).Value =
                            (object)mau ?? DBNull.Value;
                        lenh.Parameters.Add("@TuNgay", SqlDbType.DateTime).Value =
                            tuNgay.HasValue ? (object)tuNgay.Value.Date : DBNull.Value;
                        lenh.Parameters.Add("@DenNgaySau", SqlDbType.DateTime).Value =
                            denNgaySau.HasValue ? (object)denNgaySau.Value.Date : DBNull.Value;
                        lenh.Parameters.Add("@DauThang", SqlDbType.DateTime).Value = dauThang.Date;
                        lenh.Parameters.Add("@DauThangSau", SqlDbType.DateTime).Value = dauThangSau.Date;
                        lenh.Parameters.Add("@HoanThanh", SqlDbType.NVarChar, 30).Value = TrangThaiLichHen.HoanThanh;

                        using (SqlDataReader reader = await lenh.ExecuteReaderAsync(token).ConfigureAwait(false))
                        {
                            if (!await reader.ReadAsync(token).ConfigureAwait(false))
                            {
                                throw new InvalidOperationException("Thiếu kết quả thống kê lịch sử khám.");
                            }

                            ketQua.TongLuotKham = reader.GetInt64(0);
                            ketQua.SoBenhNhan = Convert.ToInt64(reader.GetValue(1));
                            ketQua.LuotKhamTrongThang = reader.GetInt64(2);
                            if (!await reader.NextResultAsync(token).ConfigureAwait(false))
                            {
                                throw new InvalidOperationException("Thiếu danh sách lịch sử khám.");
                            }

                            while (await reader.ReadAsync(token).ConfigureAwait(false))
                            {
                                ketQua.DanhSach.Add(DocLichSuKham(reader));
                            }
                        }
                    }

                    return ketQua;
                }, token);
        }

        public static Task<LichSuKhamBacSiDTO> TaiChiTietAsync(int maTaiKhoan, string vaiTroBacSi, int maPhieuKham,
            Action kiemTraPhien, CancellationToken token)
        {
            string sql = "SELECT " + CotLichSu + BangLichSu + @"
                WHERE pk.MaPhieuKham = @MaPhieuKham
                  AND lh.MaBacSi = @MaBacSi
                  AND lh.TrangThai COLLATE Latin1_General_100_BIN2 = @HoanThanh;";

            return LichKhamBacSiDAL.TrongGiaoDichAsync(maTaiKhoan, vaiTroBacSi, kiemTraPhien,
                async (ketNoi, giaoDich, bacSi) =>
                {
                    using (var lenh = new SqlCommand(sql, ketNoi, giaoDich))
                    {
                        lenh.Parameters.Add("@MaPhieuKham", SqlDbType.Int).Value = maPhieuKham;
                        lenh.Parameters.Add("@MaBacSi", SqlDbType.Int).Value = bacSi.MaBacSi;
                        lenh.Parameters.Add("@HoanThanh", SqlDbType.NVarChar, 30).Value = TrangThaiLichHen.HoanThanh;
                        using (SqlDataReader reader = await lenh.ExecuteReaderAsync(CommandBehavior.SingleRow, token)
                            .ConfigureAwait(false))
                        {
                            return await reader.ReadAsync(token).ConfigureAwait(false)
                                ? DocLichSuKham(reader)
                                : null;
                        }
                    }
                }, token);
        }

        public static Task<List<LichSuKhamBacSiDTO>> TaiLichSuBenhNhanAsync(int maTaiKhoan, string vaiTroBacSi,
            int maBenhNhan, Action kiemTraPhien, CancellationToken token)
        {
            string sql = "SELECT " + CotLichSu + BangLichSu + @"
                WHERE lh.MaBenhNhan = @MaBenhNhan
                  AND lh.MaBacSi = @MaBacSi
                  AND lh.TrangThai COLLATE Latin1_General_100_BIN2 = @HoanThanh
                ORDER BY pk.NgayKham DESC, pk.MaPhieuKham DESC;";

            return LichKhamBacSiDAL.TrongGiaoDichAsync(maTaiKhoan, vaiTroBacSi, kiemTraPhien,
                async (ketNoi, giaoDich, bacSi) =>
                {
                    var danhSach = new List<LichSuKhamBacSiDTO>();
                    using (var lenh = new SqlCommand(sql, ketNoi, giaoDich))
                    {
                        lenh.Parameters.Add("@MaBenhNhan", SqlDbType.Int).Value = maBenhNhan;
                        lenh.Parameters.Add("@MaBacSi", SqlDbType.Int).Value = bacSi.MaBacSi;
                        lenh.Parameters.Add("@HoanThanh", SqlDbType.NVarChar, 30).Value = TrangThaiLichHen.HoanThanh;
                        using (SqlDataReader reader = await lenh.ExecuteReaderAsync(token).ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync(token).ConfigureAwait(false))
                            {
                                danhSach.Add(DocLichSuKham(reader));
                            }
                        }
                    }

                    return danhSach;
                }, token);
        }

        private static LichSuKhamBacSiDTO DocLichSuKham(SqlDataReader reader)
        {
            return new LichSuKhamBacSiDTO
            {
                MaPhieuKham = reader.GetInt32(0),
                MaLichHen = reader.GetInt32(1),
                MaBenhNhan = reader.GetInt32(2),
                MaBacSi = reader.GetInt32(3),
                TenBenhNhan = reader.GetString(4),
                SoDienThoaiBenhNhan = DocChuoi(reader, 5),
                NgaySinhBenhNhan = reader.IsDBNull(6) ? (DateTime?)null : reader.GetDateTime(6),
                GioiTinhBenhNhan = DocChuoi(reader, 7),
                DiaChiBenhNhan = DocChuoi(reader, 8),
                TenBacSi = reader.GetString(9),
                TenChuyenKhoa = DocChuoi(reader, 10),
                NgayHenKham = reader.GetDateTime(11),
                GioHenKham = reader.GetTimeSpan(12),
                LyDoKham = DocChuoi(reader, 13),
                TrieuChung = DocChuoi(reader, 14),
                ChanDoan = DocChuoi(reader, 15),
                GhiChu = DocChuoi(reader, 16),
                NgayLapPhieuKham = reader.GetDateTime(17)
            };
        }

        private static string DocChuoi(SqlDataReader reader, int cot)
        {
            return reader.IsDBNull(cot) ? null : reader.GetString(cot);
        }
    }
}
