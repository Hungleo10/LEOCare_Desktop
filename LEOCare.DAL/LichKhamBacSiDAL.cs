using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;
using LEOCare.Models;

namespace LEOCare.DAL
{
    public static class LichKhamBacSiDAL
    {
        public const int DoDaiTuKhoa = 100;

        private const string SqlXacMinhTaiKhoan = @"
            SELECT TOP (1) tk.TrangThai, tk.DaXoa,
                   CASE WHEN tk.VaiTro COLLATE Latin1_General_100_BIN2 = @BacSi
                             AND DATALENGTH(tk.VaiTro) = DATALENGTH(@BacSi)
                        THEN 1 ELSE 0 END AS DungVaiTro
            FROM dbo.TaiKhoan AS tk WITH (HOLDLOCK)
            WHERE tk.MaTaiKhoan = @MaTaiKhoan;";

        private const string SqlHoSoBacSiTheoTaiKhoan = @"
            SELECT TOP (2) b.MaBacSi, b.HoTen, c.TenChuyenKhoa
            FROM dbo.BacSi AS b WITH (HOLDLOCK)
            LEFT JOIN dbo.ChuyenKhoa AS c ON c.MaChuyenKhoa = b.MaChuyenKhoa
            WHERE b.MaTaiKhoan = @MaTaiKhoan
            ORDER BY b.MaBacSi;";

        internal const string CotLichKham = @"
            lh.MaLichHen, lh.MaBenhNhan, lh.MaBacSi,
            bn.HoTen AS TenBenhNhan, bn.SoDienThoai AS SoDienThoaiBenhNhan,
            lh.NgayKham, lh.GioKham, lh.LyDoKham, lh.GhiChu, lh.TrangThai,
            bs.HoTen AS TenBacSi, c.TenChuyenKhoa,
            (SELECT TOP (1) pk.MaPhieuKham
             FROM dbo.PhieuKham AS pk
             WHERE pk.MaLichHen = lh.MaLichHen
             ORDER BY pk.MaPhieuKham ASC) AS MaPhieuKham,
            CONVERT(bit, CASE WHEN lh.TrangThai COLLATE Latin1_General_100_BIN2 = @DaXacNhan
                                   AND NOT EXISTS (
                                       SELECT 1 FROM dbo.PhieuKham AS pk WHERE pk.MaLichHen = lh.MaLichHen
                                   )
                                   AND (lh.NgayKham < CAST(GETDATE() AS date)
                                        OR (lh.NgayKham = CAST(GETDATE() AS date)
                                            AND lh.GioKham <= CAST(GETDATE() AS time)))
                              THEN 1 ELSE 0 END) AS DuDieuKienBatDau";

        internal const string BangLichKham = @"
            FROM dbo.LichHen AS lh
            INNER JOIN dbo.BenhNhan AS bn ON bn.MaBenhNhan = lh.MaBenhNhan
            INNER JOIN dbo.BacSi AS bs ON bs.MaBacSi = lh.MaBacSi
            LEFT JOIN dbo.ChuyenKhoa AS c ON c.MaChuyenKhoa = bs.MaChuyenKhoa";

        public static Task XacMinhQuyenBacSiAsync(int maTaiKhoan, string vaiTroBacSi, Action kiemTraPhien,
            CancellationToken token)
        {
            return TrongGiaoDichAsync(maTaiKhoan, vaiTroBacSi, kiemTraPhien,
                (ketNoi, giaoDich, bacSi) => Task.FromResult(true), token);
        }

        public static Task<BacSiLichKhamDTO> TaiHoSoBacSiAsync(int maTaiKhoan, string vaiTroBacSi,
            Action kiemTraPhien, CancellationToken token)
        {
            return TrongGiaoDichAsync(maTaiKhoan, vaiTroBacSi, kiemTraPhien,
                (ketNoi, giaoDich, bacSi) => Task.FromResult(bacSi), token);
        }

        public static Task<DanhSachLichKhamBacSiDTO> TaiAsync(int maTaiKhoan, string vaiTroBacSi, string tuKhoa,
            DateTime? ngayKham, string trangThai, DateTime bayGio, Action kiemTraPhien, CancellationToken token)
        {
            string sql = "SELECT " + CotLichKham + BangLichKham + @"
                CROSS APPLY (
                    SELECT CAST(lh.NgayKham AS datetime) + CAST(lh.GioKham AS datetime) AS ThoiDiemKham
                ) AS t
                WHERE lh.MaBacSi = @MaBacSi
                  AND (@Mau IS NULL OR LOWER(bn.HoTen) LIKE LOWER(@Mau) ESCAPE N'~')
                  AND (@Ngay IS NULL OR lh.NgayKham = @Ngay)
                  AND (@TrangThai IS NULL OR lh.TrangThai COLLATE Latin1_General_100_BIN2 = @TrangThai)
                ORDER BY
                    CASE WHEN t.ThoiDiemKham >= @BayGio THEN 0 ELSE 1 END ASC,
                    CASE WHEN t.ThoiDiemKham >= @BayGio THEN t.ThoiDiemKham END ASC,
                    CASE WHEN t.ThoiDiemKham < @BayGio THEN t.ThoiDiemKham END DESC,
                    lh.MaLichHen ASC;";

            return TrongGiaoDichAsync(maTaiKhoan, vaiTroBacSi, kiemTraPhien, async (ketNoi, giaoDich, bacSi) =>
            {
                var ketQua = new DanhSachLichKhamBacSiDTO { BacSi = bacSi };
                using (var lenh = new SqlCommand(sql, ketNoi, giaoDich))
                {
                    string mau = tuKhoa.Length == 0 ? null : "%" +
                        tuKhoa.Replace("~", "~~").Replace("%", "~%").Replace("_", "~_").Replace("[", "~[") + "%";
                    lenh.Parameters.Add("@MaBacSi", SqlDbType.Int).Value = bacSi.MaBacSi;
                    lenh.Parameters.Add("@Mau", SqlDbType.NVarChar, 2 * DoDaiTuKhoa + 2).Value =
                        (object)mau ?? DBNull.Value;
                    lenh.Parameters.Add("@Ngay", SqlDbType.Date).Value =
                        ngayKham.HasValue ? (object)ngayKham.Value.Date : DBNull.Value;
                    lenh.Parameters.Add("@TrangThai", SqlDbType.NVarChar, 30).Value =
                        (object)trangThai ?? DBNull.Value;
                    lenh.Parameters.Add("@DaXacNhan", SqlDbType.NVarChar, 30).Value = TrangThaiLichHen.DaXacNhan;
                    lenh.Parameters.Add("@BayGio", SqlDbType.DateTime).Value = bayGio;
                    using (SqlDataReader reader = await lenh.ExecuteReaderAsync(token).ConfigureAwait(false))
                    {
                        while (await reader.ReadAsync(token).ConfigureAwait(false))
                        {
                            ketQua.DanhSach.Add(DocLichKham(reader));
                        }
                    }
                }

                return ketQua;
            }, token);
        }

        public static Task<LichKhamBacSiDTO> TaiChiTietAsync(int maTaiKhoan, string vaiTroBacSi, int maLichHen,
            Action kiemTraPhien, CancellationToken token)
        {
            string sql = "SELECT " + CotLichKham + BangLichKham + @"
                WHERE lh.MaLichHen = @Ma AND lh.MaBacSi = @MaBacSi;";
            return TrongGiaoDichAsync(maTaiKhoan, vaiTroBacSi, kiemTraPhien, async (ketNoi, giaoDich, bacSi) =>
            {
                using (var lenh = new SqlCommand(sql, ketNoi, giaoDich))
                {
                    lenh.Parameters.Add("@Ma", SqlDbType.Int).Value = maLichHen;
                    lenh.Parameters.Add("@MaBacSi", SqlDbType.Int).Value = bacSi.MaBacSi;
                    lenh.Parameters.Add("@DaXacNhan", SqlDbType.NVarChar, 30).Value = TrangThaiLichHen.DaXacNhan;
                    using (SqlDataReader reader = await lenh.ExecuteReaderAsync(CommandBehavior.SingleRow, token)
                        .ConfigureAwait(false))
                    {
                        return await reader.ReadAsync(token).ConfigureAwait(false) ? DocLichKham(reader) : null;
                    }
                }
            }, token);
        }

        internal static async Task<T> TrongGiaoDichAsync<T>(int maTaiKhoan, string vaiTroBacSi, Action kiemTraPhien,
            Func<SqlConnection, SqlTransaction, BacSiLichKhamDTO, Task<T>> thaoTac, CancellationToken token,
            IsolationLevel isolationLevel = IsolationLevel.ReadCommitted)
        {
            using (SqlConnection ketNoi = KetNoi.TaoKetNoi())
            {
                await ketNoi.OpenAsync(token).ConfigureAwait(false);
                using (SqlTransaction giaoDich = ketNoi.BeginTransaction(isolationLevel))
                {
                    BacSiLichKhamDTO bacSi = await XacMinhBacSiAsync(ketNoi, giaoDich, maTaiKhoan, vaiTroBacSi, token)
                        .ConfigureAwait(false);
                    kiemTraPhien();
                    T ketQua = await thaoTac(ketNoi, giaoDich, bacSi).ConfigureAwait(false);
                    kiemTraPhien();
                    giaoDich.Commit();
                    return ketQua;
                }
            }
        }

        private static async Task<BacSiLichKhamDTO> XacMinhBacSiAsync(SqlConnection ketNoi, SqlTransaction giaoDich,
            int maTaiKhoan, string vaiTroBacSi, CancellationToken token)
        {
            bool trangThai;
            bool daXoa;
            bool dungVaiTro;
            using (var lenh = new SqlCommand(SqlXacMinhTaiKhoan, ketNoi, giaoDich))
            {
                lenh.Parameters.Add("@MaTaiKhoan", SqlDbType.Int).Value = maTaiKhoan;
                lenh.Parameters.Add("@BacSi", SqlDbType.VarChar, 20).Value = vaiTroBacSi ?? string.Empty;
                using (SqlDataReader reader = await lenh.ExecuteReaderAsync(CommandBehavior.SingleRow, token)
                    .ConfigureAwait(false))
                {
                    if (!await reader.ReadAsync(token).ConfigureAwait(false))
                    {
                        throw new LoiXacMinhBacSiException(LyDoXacMinhBacSi.TaiKhoanKhongTonTai,
                            "Không tìm thấy tài khoản đăng nhập.");
                    }

                    trangThai = reader.GetBoolean(0);
                    daXoa = reader.GetBoolean(1);
                    dungVaiTro = reader.GetInt32(2) == 1;
                }
            }

            if (daXoa)
            {
                throw new LoiXacMinhBacSiException(LyDoXacMinhBacSi.TaiKhoanDaXoa,
                    "Tài khoản đăng nhập đã bị xóa.");
            }

            if (!trangThai)
            {
                throw new LoiXacMinhBacSiException(LyDoXacMinhBacSi.TaiKhoanKhongHoatDong,
                    "Tài khoản bác sĩ đang bị khóa hoặc không hoạt động.");
            }

            if (!dungVaiTro)
            {
                throw new LoiXacMinhBacSiException(LyDoXacMinhBacSi.SaiVaiTro,
                    "Tài khoản hiện tại không có quyền truy cập khu vực bác sĩ.");
            }

            using (var lenh = new SqlCommand(SqlHoSoBacSiTheoTaiKhoan, ketNoi, giaoDich))
            {
                lenh.Parameters.Add("@MaTaiKhoan", SqlDbType.Int).Value = maTaiKhoan;
                using (SqlDataReader reader = await lenh.ExecuteReaderAsync(token).ConfigureAwait(false))
                {
                    if (!await reader.ReadAsync(token).ConfigureAwait(false))
                    {
                        throw new LoiXacMinhBacSiException(LyDoXacMinhBacSi.ThieuHoSoBacSi,
                            "Tài khoản bác sĩ chưa được liên kết với hồ sơ bác sĩ. Vui lòng liên hệ quản trị viên để liên kết hồ sơ.");
                    }

                    BacSiLichKhamDTO bacSi = new BacSiLichKhamDTO
                    {
                        MaBacSi = reader.GetInt32(0),
                        HoTen = reader.GetString(1),
                        TenChuyenKhoa = DocChuoi(reader, 2)
                    };
                    if (await reader.ReadAsync(token).ConfigureAwait(false))
                    {
                        throw new LoiXacMinhBacSiException(LyDoXacMinhBacSi.TrungHoSoBacSi,
                            "Tài khoản bác sĩ đang liên kết với nhiều hồ sơ bác sĩ. Vui lòng liên hệ quản trị viên để kiểm tra liên kết.");
                    }

                    return bacSi;
                }
            }
        }

        internal static LichKhamBacSiDTO DocLichKham(SqlDataReader reader)
        {
            return new LichKhamBacSiDTO
            {
                MaLichHen = reader.GetInt32(0),
                MaBenhNhan = reader.GetInt32(1),
                MaBacSi = reader.GetInt32(2),
                TenBenhNhan = reader.GetString(3),
                SoDienThoaiBenhNhan = DocChuoi(reader, 4),
                NgayKham = reader.GetDateTime(5),
                GioKham = reader.GetTimeSpan(6),
                LyDoKham = DocChuoi(reader, 7),
                GhiChu = DocChuoi(reader, 8),
                TrangThai = DocChuoi(reader, 9),
                TenBacSi = reader.GetString(10),
                TenChuyenKhoa = DocChuoi(reader, 11),
                MaPhieuKham = reader.IsDBNull(12) ? (int?)null : reader.GetInt32(12),
                DuDieuKienBatDau = reader.GetBoolean(13)
            };
        }

        private static string DocChuoi(SqlDataReader reader, int cot)
        {
            return reader.IsDBNull(cot) ? null : reader.GetString(cot);
        }
    }
}
