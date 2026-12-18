using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;
using LEOCare.Models;

namespace LEOCare.DAL
{
    public static class QuanLyBuoiKhamDAL
    {
        public const int DoDaiTenBenhNhan = LichKhamBacSiDAL.DoDaiTuKhoa;
        public const int DoDaiTrieuChung = 2000;
        public const int DoDaiChanDoan = 2000;
        public const int DoDaiGhiChu = 4000;

        public static Task<DanhSachBuoiKhamBacSiDTO> TaiAsync(int maTaiKhoan, string vaiTroBacSi, string tuKhoa,
            DateTime? ngayKham, string trangThai, Action kiemTraPhien, CancellationToken token)
        {
            const string sql = @"
                SELECT COUNT_BIG(*),
                       COUNT_BIG(CASE WHEN lh.TrangThai COLLATE Latin1_General_100_BIN2 = @DaXacNhan THEN 1 END),
                       COUNT_BIG(CASE WHEN lh.TrangThai COLLATE Latin1_General_100_BIN2 = @HoanThanh THEN 1 END)
                FROM dbo.LichHen AS lh
                WHERE lh.MaBacSi = @MaBacSi
                  AND (lh.TrangThai COLLATE Latin1_General_100_BIN2 = @DaXacNhan
                       OR lh.TrangThai COLLATE Latin1_General_100_BIN2 = @HoanThanh);

                SELECT lh.MaLichHen, lh.MaBenhNhan, lh.MaBacSi,
                       bn.HoTen AS TenBenhNhan, bn.SoDienThoai AS SoDienThoaiBenhNhan,
                       lh.NgayKham, lh.GioKham, lh.LyDoKham, lh.GhiChu, lh.TrangThai,
                       bs.HoTen AS TenBacSi, c.TenChuyenKhoa,
                       p.MaPhieuKham,
                       CONVERT(bit, CASE WHEN lh.TrangThai COLLATE Latin1_General_100_BIN2 = @DaXacNhan
                                              AND p.MaPhieuKham IS NULL
                                              AND (lh.NgayKham < CAST(GETDATE() AS date)
                                                   OR (lh.NgayKham = CAST(GETDATE() AS date)
                                                       AND lh.GioKham <= CAST(GETDATE() AS time)))
                                         THEN 1 ELSE 0 END) AS DuDieuKienBatDau
                FROM dbo.LichHen AS lh
                INNER JOIN dbo.BenhNhan AS bn ON bn.MaBenhNhan = lh.MaBenhNhan
                INNER JOIN dbo.BacSi AS bs ON bs.MaBacSi = lh.MaBacSi
                LEFT JOIN dbo.ChuyenKhoa AS c ON c.MaChuyenKhoa = bs.MaChuyenKhoa
                OUTER APPLY (
                    SELECT TOP (1) pk.MaPhieuKham
                    FROM dbo.PhieuKham AS pk
                    WHERE pk.MaLichHen = lh.MaLichHen
                    ORDER BY pk.MaPhieuKham ASC
                ) AS p
                WHERE lh.MaBacSi = @MaBacSi
                  AND (lh.TrangThai COLLATE Latin1_General_100_BIN2 = @DaXacNhan
                       OR lh.TrangThai COLLATE Latin1_General_100_BIN2 = @HoanThanh)
                  AND (@Mau IS NULL OR LOWER(bn.HoTen) LIKE LOWER(@Mau) ESCAPE N'~')
                  AND (@Ngay IS NULL OR lh.NgayKham = @Ngay)
                  AND (@TrangThai IS NULL OR lh.TrangThai COLLATE Latin1_General_100_BIN2 = @TrangThai)
                ORDER BY lh.NgayKham DESC, lh.GioKham ASC, lh.MaLichHen ASC;";

            return LichKhamBacSiDAL.TrongGiaoDichAsync(maTaiKhoan, vaiTroBacSi, kiemTraPhien,
                async (ketNoi, giaoDich, bacSi) =>
                {
                    var ketQua = new DanhSachBuoiKhamBacSiDTO { BacSi = bacSi };
                    using (var lenh = new SqlCommand(sql, ketNoi, giaoDich))
                    {
                        string mau = string.IsNullOrEmpty(tuKhoa) ? null : "%" +
                            tuKhoa.Replace("~", "~~").Replace("%", "~%").Replace("_", "~_").Replace("[", "~[") + "%";
                        lenh.Parameters.Add("@MaBacSi", SqlDbType.Int).Value = bacSi.MaBacSi;
                        lenh.Parameters.Add("@Mau", SqlDbType.NVarChar, 2 * DoDaiTenBenhNhan + 2).Value =
                            (object)mau ?? DBNull.Value;
                        lenh.Parameters.Add("@Ngay", SqlDbType.Date).Value =
                            ngayKham.HasValue ? (object)ngayKham.Value.Date : DBNull.Value;
                        lenh.Parameters.Add("@TrangThai", SqlDbType.NVarChar, 30).Value =
                            (object)trangThai ?? DBNull.Value;
                        lenh.Parameters.Add("@DaXacNhan", SqlDbType.NVarChar, 30).Value = TrangThaiLichHen.DaXacNhan;
                        lenh.Parameters.Add("@HoanThanh", SqlDbType.NVarChar, 30).Value = TrangThaiLichHen.HoanThanh;

                        using (SqlDataReader reader = await lenh.ExecuteReaderAsync(token).ConfigureAwait(false))
                        {
                            if (!await reader.ReadAsync(token).ConfigureAwait(false))
                            {
                                throw new InvalidOperationException("Thiếu kết quả thống kê buổi khám.");
                            }

                            ketQua.TongLuotKham = reader.GetInt64(0);
                            ketQua.ChoKham = reader.GetInt64(1);
                            ketQua.DaHoanThanh = reader.GetInt64(2);
                            if (!await reader.NextResultAsync(token).ConfigureAwait(false))
                            {
                                throw new InvalidOperationException("Thiếu danh sách buổi khám.");
                            }

                            while (await reader.ReadAsync(token).ConfigureAwait(false))
                            {
                                ketQua.DanhSach.Add(new BuoiKhamBacSiDTO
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
                                    TrangThai = reader.GetString(9),
                                    TenBacSi = reader.GetString(10),
                                    TenChuyenKhoa = DocChuoi(reader, 11),
                                    MaPhieuKham = reader.IsDBNull(12) ? (int?)null : reader.GetInt32(12),
                                    DuDieuKienBatDau = reader.GetBoolean(13)
                                });
                            }
                        }
                    }

                    return ketQua;
                }, token);
        }

        public static Task<PhieuKhamDTO> TaiPhieuKhamAsync(int maTaiKhoan, string vaiTroBacSi, int maPhieuKham,
            Action kiemTraPhien, CancellationToken token)
        {
            const string sql = @"
                SELECT pk.MaPhieuKham, pk.MaLichHen, lh.MaBacSi, lh.MaBenhNhan,
                       bn.HoTen AS TenBenhNhan, bn.SoDienThoai AS SoDienThoaiBenhNhan,
                       bs.HoTen AS TenBacSi, c.TenChuyenKhoa,
                       pk.TrieuChung, pk.ChanDoan, pk.GhiChu, pk.NgayKham
                FROM dbo.PhieuKham AS pk
                INNER JOIN dbo.LichHen AS lh ON lh.MaLichHen = pk.MaLichHen
                INNER JOIN dbo.BenhNhan AS bn ON bn.MaBenhNhan = lh.MaBenhNhan
                INNER JOIN dbo.BacSi AS bs ON bs.MaBacSi = lh.MaBacSi
                LEFT JOIN dbo.ChuyenKhoa AS c ON c.MaChuyenKhoa = bs.MaChuyenKhoa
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
                            if (!await reader.ReadAsync(token).ConfigureAwait(false))
                            {
                                return null;
                            }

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
                    }
                }, token);
        }

        public static Task<DieuHuongBuoiKhamBacSiDTO> TaiDieuHuongAsync(int maTaiKhoan, string vaiTroBacSi,
            int maLichHen, Action kiemTraPhien, CancellationToken token)
        {
            const string sql = @"
                SELECT lh.MaLichHen, lh.MaBenhNhan, lh.MaBacSi,
                       bn.HoTen AS TenBenhNhan, bn.SoDienThoai AS SoDienThoaiBenhNhan,
                       lh.NgayKham, lh.GioKham, lh.LyDoKham, lh.GhiChu, lh.TrangThai,
                       bs.HoTen AS TenBacSi, c.TenChuyenKhoa,
                       p.MaPhieuKham,
                       CONVERT(bit, CASE WHEN lh.NgayKham < CAST(GETDATE() AS date)
                                              OR (lh.NgayKham = CAST(GETDATE() AS date)
                                                  AND lh.GioKham <= CAST(GETDATE() AS time))
                                         THEN 1 ELSE 0 END) AS DaDenGio
                FROM dbo.LichHen AS lh
                INNER JOIN dbo.BenhNhan AS bn ON bn.MaBenhNhan = lh.MaBenhNhan
                INNER JOIN dbo.BacSi AS bs ON bs.MaBacSi = lh.MaBacSi
                LEFT JOIN dbo.ChuyenKhoa AS c ON c.MaChuyenKhoa = bs.MaChuyenKhoa
                OUTER APPLY (
                    SELECT TOP (1) pk.MaPhieuKham
                    FROM dbo.PhieuKham AS pk
                    WHERE pk.MaLichHen = lh.MaLichHen
                    ORDER BY pk.MaPhieuKham ASC
                ) AS p
                WHERE lh.MaLichHen = @MaLichHen
                  AND lh.MaBacSi = @MaBacSi;";

            return LichKhamBacSiDAL.TrongGiaoDichAsync(maTaiKhoan, vaiTroBacSi, kiemTraPhien,
                async (ketNoi, giaoDich, bacSi) =>
                {
                    using (var lenh = new SqlCommand(sql, ketNoi, giaoDich))
                    {
                        lenh.Parameters.Add("@MaLichHen", SqlDbType.Int).Value = maLichHen;
                        lenh.Parameters.Add("@MaBacSi", SqlDbType.Int).Value = bacSi.MaBacSi;
                        using (SqlDataReader reader = await lenh.ExecuteReaderAsync(CommandBehavior.SingleRow, token)
                            .ConfigureAwait(false))
                        {
                            if (!await reader.ReadAsync(token).ConfigureAwait(false))
                            {
                                return null;
                            }

                            return new DieuHuongBuoiKhamBacSiDTO
                            {
                                DaDenGio = reader.GetBoolean(13),
                                LichHen = new BuoiKhamBacSiDTO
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
                                    TrangThai = reader.GetString(9),
                                    TenBacSi = reader.GetString(10),
                                    TenChuyenKhoa = DocChuoi(reader, 11),
                                    MaPhieuKham = reader.IsDBNull(12) ? (int?)null : reader.GetInt32(12)
                                }
                            };
                        }
                    }
                }, token);
        }

        public static Task<KetQuaTaoPhieuKhamDTO> HoanThanhBuoiKhamAsync(int maTaiKhoan, string vaiTroBacSi,
            BuoiKhamBacSiDTO lichDaHienThi, string trieuChung, string chanDoan, string ghiChu,
            Action kiemTraPhien, CancellationToken token)
        {
            return LichKhamBacSiDAL.TrongGiaoDichAsync(maTaiKhoan, vaiTroBacSi, kiemTraPhien,
                async (ketNoi, giaoDich, bacSi) =>
                {
                    const string sqlLich = @"
                        SELECT lh.MaLichHen, lh.MaBenhNhan, lh.MaBacSi,
                               bn.HoTen AS TenBenhNhan, bn.SoDienThoai AS SoDienThoaiBenhNhan,
                               lh.NgayKham, lh.GioKham, lh.LyDoKham, lh.GhiChu, lh.TrangThai,
                               bs.HoTen AS TenBacSi, c.TenChuyenKhoa,
                               CASE WHEN (lh.NgayKham < CAST(GETDATE() AS date)
                                          OR (lh.NgayKham = CAST(GETDATE() AS date)
                                              AND lh.GioKham <= CAST(GETDATE() AS time)))
                                    THEN CONVERT(bit, 1) ELSE CONVERT(bit, 0) END AS DaDenGio
                        FROM dbo.LichHen AS lh WITH (UPDLOCK, HOLDLOCK)
                        INNER JOIN dbo.BenhNhan AS bn ON bn.MaBenhNhan = lh.MaBenhNhan
                        INNER JOIN dbo.BacSi AS bs ON bs.MaBacSi = lh.MaBacSi
                        LEFT JOIN dbo.ChuyenKhoa AS c ON c.MaChuyenKhoa = bs.MaChuyenKhoa
                        WHERE lh.MaLichHen = @MaLichHen
                          AND lh.MaBacSi = @MaBacSi;";

                    BuoiKhamBacSiDTO hienTai = null;
                    bool daDenGio = false;
                    using (var lenh = new SqlCommand(sqlLich, ketNoi, giaoDich))
                    {
                        lenh.Parameters.Add("@MaLichHen", SqlDbType.Int).Value =
                            lichDaHienThi == null ? 0 : lichDaHienThi.MaLichHen;
                        lenh.Parameters.Add("@MaBacSi", SqlDbType.Int).Value = bacSi.MaBacSi;
                        using (SqlDataReader reader = await lenh.ExecuteReaderAsync(CommandBehavior.SingleRow, token)
                            .ConfigureAwait(false))
                        {
                            if (await reader.ReadAsync(token).ConfigureAwait(false))
                            {
                                hienTai = new BuoiKhamBacSiDTO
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
                                    TrangThai = reader.GetString(9),
                                    TenBacSi = reader.GetString(10),
                                    TenChuyenKhoa = DocChuoi(reader, 11)
                                };
                                daDenGio = reader.GetBoolean(12);
                            }
                        }
                    }

                    if (hienTai == null)
                    {
                        return new KetQuaTaoPhieuKhamDTO { KetQua = KetQuaHoanThanhBuoiKham.KhongTimThayLich };
                    }

                    if (lichDaHienThi == null || !lichDaHienThi.TrungThongTinBuoiKham(hienTai))
                    {
                        return new KetQuaTaoPhieuKhamDTO { KetQua = KetQuaHoanThanhBuoiKham.ThongTinDaThayDoi };
                    }

                    int soPhieu;
                    using (var lenh = new SqlCommand(@"
                        SELECT COUNT(*)
                        FROM dbo.PhieuKham AS pk WITH (UPDLOCK, HOLDLOCK)
                        WHERE pk.MaLichHen = @MaLichHen;", ketNoi, giaoDich))
                    {
                        lenh.Parameters.Add("@MaLichHen", SqlDbType.Int).Value = hienTai.MaLichHen;
                        soPhieu = Convert.ToInt32(await lenh.ExecuteScalarAsync(token).ConfigureAwait(false));
                    }

                    if (soPhieu > 0)
                    {
                        return new KetQuaTaoPhieuKhamDTO { KetQua = KetQuaHoanThanhBuoiKham.DaCoPhieuKham };
                    }

                    if (!string.Equals(hienTai.TrangThai, TrangThaiLichHen.DaXacNhan, StringComparison.Ordinal))
                    {
                        return new KetQuaTaoPhieuKhamDTO { KetQua = KetQuaHoanThanhBuoiKham.KhongDungTrangThai };
                    }

                    if (!daDenGio)
                    {
                        return new KetQuaTaoPhieuKhamDTO { KetQua = KetQuaHoanThanhBuoiKham.ChuaDenGioKham };
                    }

                    int maPhieuKham;
                    DateTime ngayKhamDb;
                    using (var lenh = new SqlCommand(@"
                        INSERT INTO dbo.PhieuKham (MaLichHen, TrieuChung, ChanDoan, GhiChu, NgayKham)
                        OUTPUT INSERTED.MaPhieuKham, INSERTED.NgayKham
                        VALUES (@MaLichHen, @TrieuChung, @ChanDoan, @GhiChu, GETDATE());", ketNoi, giaoDich))
                    {
                        lenh.Parameters.Add("@MaLichHen", SqlDbType.Int).Value = hienTai.MaLichHen;
                        lenh.Parameters.Add("@TrieuChung", SqlDbType.NVarChar, DoDaiTrieuChung).Value = trieuChung;
                        lenh.Parameters.Add("@ChanDoan", SqlDbType.NVarChar, DoDaiChanDoan).Value = chanDoan;
                        lenh.Parameters.Add("@GhiChu", SqlDbType.NVarChar, DoDaiGhiChu).Value =
                            string.IsNullOrWhiteSpace(ghiChu) ? (object)DBNull.Value : ghiChu;
                        using (SqlDataReader reader = await lenh.ExecuteReaderAsync(CommandBehavior.SingleRow, token)
                            .ConfigureAwait(false))
                        {
                            if (!await reader.ReadAsync(token).ConfigureAwait(false))
                            {
                                throw new InvalidOperationException("Không thể tạo phiếu khám.");
                            }

                            maPhieuKham = reader.GetInt32(0);
                            ngayKhamDb = reader.GetDateTime(1);
                        }
                    }

                    using (var lenh = new SqlCommand(@"
                        UPDATE dbo.LichHen
                        SET TrangThai = @HoanThanh
                        WHERE MaLichHen = @MaLichHen
                          AND MaBacSi = @MaBacSi
                          AND TrangThai COLLATE Latin1_General_100_BIN2 = @DaXacNhan;", ketNoi, giaoDich))
                    {
                        lenh.Parameters.Add("@MaLichHen", SqlDbType.Int).Value = hienTai.MaLichHen;
                        lenh.Parameters.Add("@MaBacSi", SqlDbType.Int).Value = bacSi.MaBacSi;
                        lenh.Parameters.Add("@HoanThanh", SqlDbType.NVarChar, 30).Value = TrangThaiLichHen.HoanThanh;
                        lenh.Parameters.Add("@DaXacNhan", SqlDbType.NVarChar, 30).Value = TrangThaiLichHen.DaXacNhan;
                        if (await lenh.ExecuteNonQueryAsync(token).ConfigureAwait(false) != 1)
                        {
                            throw new InvalidOperationException("Không thể cập nhật trạng thái lịch hẹn.");
                        }
                    }

                    return new KetQuaTaoPhieuKhamDTO
                    {
                        KetQua = KetQuaHoanThanhBuoiKham.ThanhCong,
                        PhieuKham = new PhieuKhamDTO
                        {
                            MaPhieuKham = maPhieuKham,
                            MaLichHen = hienTai.MaLichHen,
                            MaBacSi = bacSi.MaBacSi,
                            MaBenhNhan = hienTai.MaBenhNhan,
                            TenBenhNhan = hienTai.TenBenhNhan,
                            SoDienThoaiBenhNhan = hienTai.SoDienThoaiBenhNhan,
                            TenBacSi = bacSi.HoTen,
                            TenChuyenKhoa = bacSi.TenChuyenKhoa,
                            TrieuChung = trieuChung,
                            ChanDoan = chanDoan,
                            GhiChu = ghiChu,
                            NgayKham = ngayKhamDb
                        }
                    };
                }, token, IsolationLevel.Serializable);
        }

        private static string DocChuoi(SqlDataReader reader, int cot)
        {
            return reader.IsDBNull(cot) ? null : reader.GetString(cot);
        }
    }
}
