using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;
using LEOCare.Models;

namespace LEOCare.DAL
{
    public static class KeDonThuocBacSiDAL
    {
        public const int DoDaiTuKhoa = 100;
        public const int DoDaiCachDung = 500;

        private const string CotDonThuoc = @"
            dt.MaDonThuoc, dt.MaPhieuKham, lh.MaBacSi, lh.MaBenhNhan,
            bn.HoTen AS TenBenhNhan, bn.SoDienThoai AS SoDienThoaiBenhNhan,
            bs.HoTen AS TenBacSi, c.TenChuyenKhoa,
            dt.NgayKeDon, dt.GhiChu, dt.TrangThai";

        private const string BangDonThuoc = @"
            FROM dbo.DonThuoc AS dt
            INNER JOIN dbo.PhieuKham AS pk ON pk.MaPhieuKham = dt.MaPhieuKham
            INNER JOIN dbo.LichHen AS lh ON lh.MaLichHen = pk.MaLichHen
            INNER JOIN dbo.BenhNhan AS bn ON bn.MaBenhNhan = lh.MaBenhNhan
            INNER JOIN dbo.BacSi AS bs ON bs.MaBacSi = lh.MaBacSi
            LEFT JOIN dbo.ChuyenKhoa AS c ON c.MaChuyenKhoa = bs.MaChuyenKhoa";

        private const string ThongBaoKhongCoDon = "Không tìm thấy đơn thuốc hoặc bạn không có quyền truy cập.";
        private const string ThongBaoKhongCoPhieu = "Không tìm thấy phiếu khám hoặc phiếu khám không thuộc bác sĩ đang đăng nhập.";
        private const string ThongBaoChiBanNhap = "Chỉ được thêm, sửa hoặc xóa dòng thuốc khi đơn ở trạng thái bản nháp.";

        private sealed class KhoaDonInfo
        {
            public int MaPhieuKham { get; set; }
            public int MaLichHen { get; set; }
        }

        public static Task<DanhSachDonThuocBacSiDTO> TaiDanhSachAsync(int maTaiKhoan, string vaiTroBacSi,
            string tuKhoa, DateTime? ngayKeDon, string trangThai, Action kiemTraPhien, CancellationToken token)
        {
            const string sql = @"
                SELECT COUNT_BIG(*),
                       COUNT_BIG(CASE WHEN dt.TrangThai COLLATE Latin1_General_100_BIN2 = @BanNhap THEN 1 END),
                       COUNT_BIG(CASE WHEN dt.TrangThai COLLATE Latin1_General_100_BIN2 = @HoanTat THEN 1 END)
                FROM dbo.DonThuoc AS dt
                INNER JOIN dbo.PhieuKham AS pk ON pk.MaPhieuKham = dt.MaPhieuKham
                INNER JOIN dbo.LichHen AS lh ON lh.MaLichHen = pk.MaLichHen
                WHERE lh.MaBacSi = @MaBacSi
                  AND lh.TrangThai COLLATE Latin1_General_100_BIN2 = @HoanThanh;

                SELECT " + CotDonThuoc + BangDonThuoc + @"
                WHERE lh.MaBacSi = @MaBacSi
                  AND lh.TrangThai COLLATE Latin1_General_100_BIN2 = @HoanThanh
                  AND (@Mau IS NULL
                       OR LOWER(bn.HoTen) LIKE LOWER(@Mau) ESCAPE N'~'
                       OR LOWER(bn.SoDienThoai) LIKE LOWER(@Mau) ESCAPE N'~')
                  AND (@Ngay IS NULL OR (dt.NgayKeDon >= @Ngay
                                         AND dt.NgayKeDon < DATEADD(day, 1, @Ngay)))
                  AND (@TrangThai IS NULL
                       OR dt.TrangThai COLLATE Latin1_General_100_BIN2 = @TrangThai)
                ORDER BY dt.NgayKeDon DESC, dt.MaDonThuoc DESC;";

            return LichKhamBacSiDAL.TrongGiaoDichAsync(maTaiKhoan, vaiTroBacSi, kiemTraPhien,
                async (ketNoi, giaoDich, bacSi) =>
                {
                    using (var lenh = new SqlCommand(sql, ketNoi, giaoDich))
                    {
                        string mau = string.IsNullOrEmpty(tuKhoa) ? null : "%" +
                            tuKhoa.Replace("~", "~~").Replace("%", "~%").Replace("_", "~_").Replace("[", "~[") + "%";
                        lenh.Parameters.Add("@MaBacSi", SqlDbType.Int).Value = bacSi.MaBacSi;
                        lenh.Parameters.Add("@Mau", SqlDbType.NVarChar, 2 * DoDaiTuKhoa + 2).Value =
                            (object)mau ?? DBNull.Value;
                        lenh.Parameters.Add("@Ngay", SqlDbType.DateTime).Value =
                            ngayKeDon.HasValue ? (object)ngayKeDon.Value.Date : DBNull.Value;
                        lenh.Parameters.Add("@TrangThai", SqlDbType.NVarChar, 20).Value =
                            (object)trangThai ?? DBNull.Value;
                        lenh.Parameters.Add("@BanNhap", SqlDbType.NVarChar, 20).Value = TrangThaiDonThuoc.BanNhap;
                        lenh.Parameters.Add("@HoanTat", SqlDbType.NVarChar, 20).Value = TrangThaiDonThuoc.HoanTat;
                        lenh.Parameters.Add("@HoanThanh", SqlDbType.NVarChar, 30).Value = TrangThaiLichHen.HoanThanh;

                        using (SqlDataReader reader = await lenh.ExecuteReaderAsync(token).ConfigureAwait(false))
                        {
                            if (!await reader.ReadAsync(token).ConfigureAwait(false))
                            {
                                throw new InvalidOperationException("Thiếu kết quả thống kê đơn thuốc.");
                            }

                            var ketQua = new DanhSachDonThuocBacSiDTO
                            {
                                BacSi = bacSi,
                                TongSo = reader.GetInt64(0),
                                BanNhap = reader.GetInt64(1),
                                HoanTat = reader.GetInt64(2)
                            };
                            if (!await reader.NextResultAsync(token).ConfigureAwait(false))
                            {
                                throw new InvalidOperationException("Thiếu danh sách đơn thuốc.");
                            }

                            while (await reader.ReadAsync(token).ConfigureAwait(false))
                            {
                                ketQua.DanhSach.Add(DocDonThuoc(reader));
                            }

                            return ketQua;
                        }
                    }
                }, token);
        }

        public static Task<List<PhieuKhamChoKeDonBacSiDTO>> TaiPhieuKhamChoKeDonAsync(int maTaiKhoan,
            string vaiTroBacSi, Action kiemTraPhien, CancellationToken token)
        {
            const string sql = @"
                SELECT pk.MaPhieuKham, pk.MaLichHen, lh.MaBenhNhan,
                       bn.HoTen AS TenBenhNhan, bn.SoDienThoai AS SoDienThoaiBenhNhan,
                       pk.NgayKham AS NgayLapPhieuKham, lh.LyDoKham, pk.TrieuChung, pk.ChanDoan
                FROM dbo.PhieuKham AS pk
                INNER JOIN dbo.LichHen AS lh ON lh.MaLichHen = pk.MaLichHen
                INNER JOIN dbo.BenhNhan AS bn ON bn.MaBenhNhan = lh.MaBenhNhan
                WHERE lh.MaBacSi = @MaBacSi
                  AND lh.TrangThai COLLATE Latin1_General_100_BIN2 = @HoanThanh
                  AND NOT EXISTS (
                      SELECT 1 FROM dbo.DonThuoc AS dt WHERE dt.MaPhieuKham = pk.MaPhieuKham
                  )
                ORDER BY pk.NgayKham DESC, pk.MaPhieuKham DESC;";

            return LichKhamBacSiDAL.TrongGiaoDichAsync(maTaiKhoan, vaiTroBacSi, kiemTraPhien,
                async (ketNoi, giaoDich, bacSi) =>
                {
                    var danhSach = new List<PhieuKhamChoKeDonBacSiDTO>();
                    using (var lenh = new SqlCommand(sql, ketNoi, giaoDich))
                    {
                        lenh.Parameters.Add("@MaBacSi", SqlDbType.Int).Value = bacSi.MaBacSi;
                        lenh.Parameters.Add("@HoanThanh", SqlDbType.NVarChar, 30).Value = TrangThaiLichHen.HoanThanh;
                        using (SqlDataReader reader = await lenh.ExecuteReaderAsync(token).ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync(token).ConfigureAwait(false))
                            {
                                danhSach.Add(new PhieuKhamChoKeDonBacSiDTO
                                {
                                    MaPhieuKham = reader.GetInt32(0),
                                    MaLichHen = reader.GetInt32(1),
                                    MaBenhNhan = reader.GetInt32(2),
                                    TenBenhNhan = reader.GetString(3),
                                    SoDienThoaiBenhNhan = DocChuoi(reader, 4),
                                    NgayLapPhieuKham = reader.GetDateTime(5),
                                    LyDoKham = DocChuoi(reader, 6),
                                    TrieuChung = DocChuoi(reader, 7),
                                    ChanDoan = DocChuoi(reader, 8)
                                });
                            }
                        }
                    }

                    return danhSach;
                }, token);
        }

        public static Task<DieuHuongKeDonBacSiDTO> TaiDieuHuongKeDonAsync(int maTaiKhoan, string vaiTroBacSi,
            int maPhieuKham, Action kiemTraPhien, CancellationToken token)
        {
            const string sql = @"
                SELECT pk.MaPhieuKham, pk.MaLichHen, lh.MaBenhNhan,
                       bn.HoTen AS TenBenhNhan, bn.SoDienThoai AS SoDienThoaiBenhNhan,
                       pk.NgayKham AS NgayLapPhieuKham, lh.LyDoKham, pk.TrieuChung, pk.ChanDoan,
                       lh.TrangThai AS TrangThaiLichHen, d.MaDonThuoc, d.TrangThai AS TrangThaiDon
                FROM dbo.PhieuKham AS pk
                INNER JOIN dbo.LichHen AS lh ON lh.MaLichHen = pk.MaLichHen
                INNER JOIN dbo.BenhNhan AS bn ON bn.MaBenhNhan = lh.MaBenhNhan
                OUTER APPLY (
                    SELECT TOP (1) dt.MaDonThuoc, dt.TrangThai
                    FROM dbo.DonThuoc AS dt
                    WHERE dt.MaPhieuKham = pk.MaPhieuKham
                    ORDER BY dt.MaDonThuoc ASC
                ) AS d
                WHERE pk.MaPhieuKham = @MaPhieuKham
                  AND lh.MaBacSi = @MaBacSi;";

            return LichKhamBacSiDAL.TrongGiaoDichAsync(maTaiKhoan, vaiTroBacSi, kiemTraPhien,
                async (ketNoi, giaoDich, bacSi) =>
                {
                    using (var lenh = new SqlCommand(sql, ketNoi, giaoDich))
                    {
                        lenh.Parameters.Add("@MaPhieuKham", SqlDbType.Int).Value = maPhieuKham;
                        lenh.Parameters.Add("@MaBacSi", SqlDbType.Int).Value = bacSi.MaBacSi;
                        using (SqlDataReader reader = await lenh.ExecuteReaderAsync(CommandBehavior.SingleRow, token)
                            .ConfigureAwait(false))
                        {
                            if (!await reader.ReadAsync(token).ConfigureAwait(false))
                            {
                                throw new LoiKeDonThuocBacSiException(ThongBaoKhongCoPhieu);
                            }

                            if (!string.Equals(reader.GetString(9), TrangThaiLichHen.HoanThanh,
                                StringComparison.Ordinal))
                            {
                                throw new LoiKeDonThuocBacSiException(
                                    "Chỉ được kê đơn cho buổi khám đã hoàn thành.");
                            }

                            var ketQua = new DieuHuongKeDonBacSiDTO
                            {
                                PhieuKham = new PhieuKhamChoKeDonBacSiDTO
                                {
                                    MaPhieuKham = reader.GetInt32(0),
                                    MaLichHen = reader.GetInt32(1),
                                    MaBenhNhan = reader.GetInt32(2),
                                    TenBenhNhan = reader.GetString(3),
                                    SoDienThoaiBenhNhan = DocChuoi(reader, 4),
                                    NgayLapPhieuKham = reader.GetDateTime(5),
                                    LyDoKham = DocChuoi(reader, 6),
                                    TrieuChung = DocChuoi(reader, 7),
                                    ChanDoan = DocChuoi(reader, 8)
                                }
                            };

                            if (!reader.IsDBNull(10))
                            {
                                ketQua.MaDonThuoc = reader.GetInt32(10);
                                ketQua.TrangThaiDon = DocChuoi(reader, 11);
                                if (ketQua.TrangThaiDon != TrangThaiDonThuoc.BanNhap &&
                                    ketQua.TrangThaiDon != TrangThaiDonThuoc.HoanTat)
                                {
                                    throw new InvalidOperationException("Trạng thái đơn thuốc không hợp lệ.");
                                }
                            }

                            return ketQua;
                        }
                    }
                }, token);
        }

        public static Task<DonThuocBacSiChiTietDTO> TaiChiTietDonAsync(int maTaiKhoan, string vaiTroBacSi,
            int maDonThuoc, Action kiemTraPhien, CancellationToken token)
        {
            const string sql = @"
                SELECT dt.MaDonThuoc, dt.MaPhieuKham, lh.MaBacSi, lh.MaBenhNhan,
                       bn.HoTen AS TenBenhNhan, bn.SoDienThoai AS SoDienThoaiBenhNhan,
                       bs.HoTen AS TenBacSi, c.TenChuyenKhoa,
                       dt.NgayKeDon, dt.GhiChu, dt.TrangThai,
                       pk.MaLichHen, pk.NgayKham AS NgayLapPhieuKham,
                       lh.LyDoKham, pk.TrieuChung, pk.ChanDoan
                FROM dbo.DonThuoc AS dt
                INNER JOIN dbo.PhieuKham AS pk ON pk.MaPhieuKham = dt.MaPhieuKham
                INNER JOIN dbo.LichHen AS lh ON lh.MaLichHen = pk.MaLichHen
                INNER JOIN dbo.BenhNhan AS bn ON bn.MaBenhNhan = lh.MaBenhNhan
                INNER JOIN dbo.BacSi AS bs ON bs.MaBacSi = lh.MaBacSi
                LEFT JOIN dbo.ChuyenKhoa AS c ON c.MaChuyenKhoa = bs.MaChuyenKhoa
                WHERE dt.MaDonThuoc = @MaDonThuoc
                  AND lh.MaBacSi = @MaBacSi
                  AND lh.TrangThai COLLATE Latin1_General_100_BIN2 = @HoanThanh;

                SELECT ct.MaChiTiet, ct.MaDonThuoc, ct.MaThuoc, t.TenThuoc, t.DonViTinh,
                       ct.DonGia, ct.SoLuong, ct.CachDung
                FROM dbo.ChiTietDonThuoc AS ct
                INNER JOIN dbo.Thuoc AS t ON t.MaThuoc = ct.MaThuoc
                WHERE ct.MaDonThuoc = @MaDonThuoc
                ORDER BY ct.MaChiTiet;";

            return LichKhamBacSiDAL.TrongGiaoDichAsync(maTaiKhoan, vaiTroBacSi, kiemTraPhien,
                async (ketNoi, giaoDich, bacSi) =>
                {
                    using (var lenh = new SqlCommand(sql, ketNoi, giaoDich))
                    {
                        lenh.Parameters.Add("@MaDonThuoc", SqlDbType.Int).Value = maDonThuoc;
                        lenh.Parameters.Add("@MaBacSi", SqlDbType.Int).Value = bacSi.MaBacSi;
                        lenh.Parameters.Add("@HoanThanh", SqlDbType.NVarChar, 30).Value = TrangThaiLichHen.HoanThanh;
                        using (SqlDataReader reader = await lenh.ExecuteReaderAsync(token).ConfigureAwait(false))
                        {
                            if (!await reader.ReadAsync(token).ConfigureAwait(false))
                            {
                                return null;
                            }

                            var ketQua = new DonThuocBacSiChiTietDTO
                            {
                                DonThuoc = new DonThuocDTO
                                {
                                    MaDonThuoc = reader.GetInt32(0),
                                    MaPhieuKham = reader.GetInt32(1),
                                    MaBacSi = reader.GetInt32(2),
                                    MaBenhNhan = reader.GetInt32(3),
                                    TenBenhNhan = reader.GetString(4),
                                    SoDienThoaiBenhNhan = DocChuoi(reader, 5),
                                    TenBacSi = reader.GetString(6),
                                    TenChuyenKhoa = DocChuoi(reader, 7),
                                    NgayKeDon = reader.GetDateTime(8),
                                    GhiChu = DocChuoi(reader, 9),
                                    TrangThai = reader.GetString(10)
                                },
                                MaLichHen = reader.GetInt32(11),
                                NgayLapPhieuKham = reader.GetDateTime(12),
                                LyDoKham = DocChuoi(reader, 13),
                                TrieuChung = DocChuoi(reader, 14),
                                ChanDoan = DocChuoi(reader, 15)
                            };
                            if (!await reader.NextResultAsync(token).ConfigureAwait(false))
                            {
                                throw new InvalidOperationException("Thiếu chi tiết đơn thuốc.");
                            }

                            while (await reader.ReadAsync(token).ConfigureAwait(false))
                            {
                                ketQua.ChiTiet.Add(new ChiTietDonThuocDTO
                                {
                                    MaChiTiet = reader.GetInt32(0),
                                    MaDonThuoc = reader.GetInt32(1),
                                    MaThuoc = reader.GetInt32(2),
                                    TenThuoc = reader.GetString(3),
                                    DonViTinh = reader.GetString(4),
                                    DonGia = reader.IsDBNull(5) ? (decimal?)null : reader.GetDecimal(5),
                                    SoLuong = reader.GetInt32(6),
                                    CachDung = DocChuoi(reader, 7)
                                });
                            }

                            return ketQua;
                        }
                    }
                }, token);
        }

        public static Task<List<ThuocDTO>> TaiDanhSachThuocAsync(int maTaiKhoan, string vaiTroBacSi,
            Action kiemTraPhien, CancellationToken token)
        {
            const string sql = @"
                SELECT MaThuoc, TenThuoc, DonViTinh, Gia, SoLuongTon, TrangThai
                FROM dbo.Thuoc
                ORDER BY TenThuoc, MaThuoc;";

            return LichKhamBacSiDAL.TrongGiaoDichAsync(maTaiKhoan, vaiTroBacSi, kiemTraPhien,
                async (ketNoi, giaoDich, bacSi) =>
                {
                    var danhSach = new List<ThuocDTO>();
                    using (var lenh = new SqlCommand(sql, ketNoi, giaoDich))
                    using (SqlDataReader reader = await lenh.ExecuteReaderAsync(token).ConfigureAwait(false))
                    {
                        while (await reader.ReadAsync(token).ConfigureAwait(false))
                        {
                            danhSach.Add(new ThuocDTO
                            {
                                MaThuoc = reader.GetInt32(0),
                                TenThuoc = reader.GetString(1),
                                DonViTinh = reader.GetString(2),
                                Gia = reader.GetDecimal(3),
                                SoLuongTon = reader.GetInt32(4),
                                TrangThai = reader.GetBoolean(5)
                            });
                        }
                    }

                    return danhSach;
                }, token);
        }

        public static Task<int> TaoDonThuocAsync(int maTaiKhoan, string vaiTroBacSi, int maPhieuKham,
            Action kiemTraPhien, CancellationToken token)
        {
            return LichKhamBacSiDAL.TrongGiaoDichAsync(maTaiKhoan, vaiTroBacSi, kiemTraPhien,
                async (ketNoi, giaoDich, bacSi) =>
                {
                    await KhoaPhieuKhamCuaBacSiAsync(ketNoi, giaoDich, maPhieuKham, bacSi.MaBacSi, true, token)
                        .ConfigureAwait(false);

                    using (var lenh = new SqlCommand(@"
                        SELECT TOP (1) MaDonThuoc
                        FROM dbo.DonThuoc WITH (UPDLOCK, HOLDLOCK)
                        WHERE MaPhieuKham = @MaPhieuKham;", ketNoi, giaoDich))
                    {
                        lenh.Parameters.Add("@MaPhieuKham", SqlDbType.Int).Value = maPhieuKham;
                        object daCo = await lenh.ExecuteScalarAsync(token).ConfigureAwait(false);
                        if (daCo != null && daCo != DBNull.Value)
                        {
                            throw new LoiKeDonThuocBacSiException(
                                "Phiếu khám đã có đơn thuốc. Mỗi phiếu khám chỉ được kê tối đa một đơn.");
                        }
                    }

                    using (var lenh = new SqlCommand(@"
                        INSERT INTO dbo.DonThuoc (MaPhieuKham, NgayKeDon, GhiChu, TrangThai)
                        OUTPUT INSERTED.MaDonThuoc
                        VALUES (@MaPhieuKham, GETDATE(), NULL, @BanNhap);", ketNoi, giaoDich))
                    {
                        lenh.Parameters.Add("@MaPhieuKham", SqlDbType.Int).Value = maPhieuKham;
                        lenh.Parameters.Add("@BanNhap", SqlDbType.NVarChar, 20).Value = TrangThaiDonThuoc.BanNhap;
                        object ketQua = await lenh.ExecuteScalarAsync(token).ConfigureAwait(false);
                        if (!(ketQua is int maDonThuoc) || maDonThuoc <= 0)
                        {
                            throw new InvalidOperationException("Không thể tạo đơn thuốc.");
                        }

                        return maDonThuoc;
                    }
                }, token, IsolationLevel.Serializable);
        }

        public static Task ThemDongThuocAsync(int maTaiKhoan, string vaiTroBacSi, int maDonThuoc, int maThuoc,
            int soLuong, string cachDung, Action kiemTraPhien, CancellationToken token)
        {
            return LichKhamBacSiDAL.TrongGiaoDichAsync<bool>(maTaiKhoan, vaiTroBacSi, kiemTraPhien,
                async (ketNoi, giaoDich, bacSi) =>
                {
                    await KhoaDonThuocAsync(ketNoi, giaoDich, maDonThuoc, bacSi.MaBacSi,
                        TrangThaiDonThuoc.BanNhap, ThongBaoChiBanNhap, token).ConfigureAwait(false);

                    decimal gia;
                    int tonKho;
                    bool dangKinhDoanh;
                    using (var lenh = new SqlCommand(@"
                        SELECT Gia, SoLuongTon, TrangThai
                        FROM dbo.Thuoc WITH (UPDLOCK, HOLDLOCK)
                        WHERE MaThuoc = @MaThuoc;", ketNoi, giaoDich))
                    {
                        lenh.Parameters.Add("@MaThuoc", SqlDbType.Int).Value = maThuoc;
                        using (SqlDataReader reader = await lenh.ExecuteReaderAsync(CommandBehavior.SingleRow, token)
                            .ConfigureAwait(false))
                        {
                            if (!await reader.ReadAsync(token).ConfigureAwait(false))
                            {
                                throw new LoiKeDonThuocBacSiException("Thuốc không tồn tại.");
                            }

                            gia = reader.GetDecimal(0);
                            tonKho = reader.GetInt32(1);
                            dangKinhDoanh = reader.GetBoolean(2);
                        }
                    }

                    if (!dangKinhDoanh)
                    {
                        throw new LoiKeDonThuocBacSiException("Thuốc đã ngừng kinh doanh, không thể kê.");
                    }

                    if (tonKho < soLuong)
                    {
                        throw new LoiKeDonThuocBacSiException("Số lượng thuốc tồn kho không đủ.");
                    }

                    using (var lenh = new SqlCommand(@"
                        UPDATE dbo.Thuoc
                        SET SoLuongTon = SoLuongTon - @SoLuong
                        WHERE MaThuoc = @MaThuoc AND TrangThai = 1 AND SoLuongTon >= @SoLuong;", ketNoi, giaoDich))
                    {
                        lenh.Parameters.Add("@MaThuoc", SqlDbType.Int).Value = maThuoc;
                        lenh.Parameters.Add("@SoLuong", SqlDbType.Int).Value = soLuong;
                        if (await lenh.ExecuteNonQueryAsync(token).ConfigureAwait(false) != 1)
                        {
                            throw new LoiKeDonThuocBacSiException("Số lượng thuốc tồn kho không đủ.");
                        }
                    }

                    using (var lenh = new SqlCommand(@"
                        INSERT INTO dbo.ChiTietDonThuoc (MaDonThuoc, MaThuoc, SoLuong, CachDung, DonGia)
                        VALUES (@MaDonThuoc, @MaThuoc, @SoLuong, @CachDung, @DonGia);", ketNoi, giaoDich))
                    {
                        lenh.Parameters.Add("@MaDonThuoc", SqlDbType.Int).Value = maDonThuoc;
                        lenh.Parameters.Add("@MaThuoc", SqlDbType.Int).Value = maThuoc;
                        lenh.Parameters.Add("@SoLuong", SqlDbType.Int).Value = soLuong;
                        lenh.Parameters.Add("@CachDung", SqlDbType.NVarChar, DoDaiCachDung).Value =
                            (object)cachDung ?? DBNull.Value;
                        var thamSoGia = lenh.Parameters.Add("@DonGia", SqlDbType.Decimal);
                        thamSoGia.Precision = 18;
                        thamSoGia.Scale = 2;
                        thamSoGia.Value = gia;
                        if (await lenh.ExecuteNonQueryAsync(token).ConfigureAwait(false) != 1)
                        {
                            throw new InvalidOperationException("Không thể thêm dòng thuốc vào đơn.");
                        }
                    }

                    return true;
                }, token, IsolationLevel.Serializable);
        }

        public static Task CapNhatDongThuocAsync(int maTaiKhoan, string vaiTroBacSi, int maDonThuoc, int maChiTiet,
            int maThuocMoi, int soLuongMoi, string cachDung, int maThuocLucMo, Action kiemTraPhien,
            CancellationToken token)
        {
            return LichKhamBacSiDAL.TrongGiaoDichAsync<bool>(maTaiKhoan, vaiTroBacSi, kiemTraPhien,
                async (ketNoi, giaoDich, bacSi) =>
                {
                    await KhoaDonThuocAsync(ketNoi, giaoDich, maDonThuoc, bacSi.MaBacSi,
                        TrangThaiDonThuoc.BanNhap, ThongBaoChiBanNhap, token).ConfigureAwait(false);

                    int maThuocCu;
                    int soLuongCu;
                    using (var lenh = new SqlCommand(@"
                        SELECT MaThuoc, SoLuong
                        FROM dbo.ChiTietDonThuoc WITH (UPDLOCK, HOLDLOCK)
                        WHERE MaChiTiet = @MaChiTiet AND MaDonThuoc = @MaDonThuoc;", ketNoi, giaoDich))
                    {
                        lenh.Parameters.Add("@MaChiTiet", SqlDbType.Int).Value = maChiTiet;
                        lenh.Parameters.Add("@MaDonThuoc", SqlDbType.Int).Value = maDonThuoc;
                        using (SqlDataReader reader = await lenh.ExecuteReaderAsync(CommandBehavior.SingleRow, token)
                            .ConfigureAwait(false))
                        {
                            if (!await reader.ReadAsync(token).ConfigureAwait(false))
                            {
                                throw new LoiKeDonThuocBacSiException("Không tìm thấy dòng thuốc trong đơn.");
                            }

                            maThuocCu = reader.GetInt32(0);
                            soLuongCu = reader.GetInt32(1);
                        }
                    }

                    if (maThuocCu != maThuocLucMo)
                    {
                        throw new LoiKeDonThuocBacSiException(
                            "Loại thuốc trên dòng này đã thay đổi. Vui lòng mở lại dòng thuốc.");
                    }

                    if (maThuocMoi == maThuocCu)
                    {
                        await CapNhatCungThuocAsync(ketNoi, giaoDich, maChiTiet, maDonThuoc, maThuocCu,
                            soLuongCu, soLuongMoi, cachDung, token).ConfigureAwait(false);
                    }
                    else
                    {
                        await DoiThuocTrenDongAsync(ketNoi, giaoDich, maChiTiet, maDonThuoc, maThuocCu, soLuongCu,
                            maThuocMoi, soLuongMoi, cachDung, token).ConfigureAwait(false);
                    }

                    return true;
                }, token, IsolationLevel.Serializable);
        }

        private static async Task CapNhatCungThuocAsync(SqlConnection ketNoi, SqlTransaction giaoDich, int maChiTiet,
            int maDonThuoc, int maThuoc, int soLuongCu, int soLuongMoi, string cachDung, CancellationToken token)
        {
            bool dangKinhDoanh;
            int tonKho;
            using (var lenh = new SqlCommand(@"
                SELECT SoLuongTon, TrangThai
                FROM dbo.Thuoc WITH (UPDLOCK, HOLDLOCK)
                WHERE MaThuoc = @MaThuoc;", ketNoi, giaoDich))
            {
                lenh.Parameters.Add("@MaThuoc", SqlDbType.Int).Value = maThuoc;
                using (SqlDataReader reader = await lenh.ExecuteReaderAsync(CommandBehavior.SingleRow, token)
                    .ConfigureAwait(false))
                {
                    if (!await reader.ReadAsync(token).ConfigureAwait(false))
                    {
                        throw new LoiKeDonThuocBacSiException("Thuốc không tồn tại.");
                    }

                    tonKho = reader.GetInt32(0);
                    dangKinhDoanh = reader.GetBoolean(1);
                }
            }

            if (!dangKinhDoanh)
            {
                throw new LoiKeDonThuocBacSiException("Thuốc đã ngừng kinh doanh, không thể kê.");
            }

            int chenhLech = soLuongMoi - soLuongCu;
            if (chenhLech > 0)
            {
                if (tonKho < chenhLech)
                {
                    throw new LoiKeDonThuocBacSiException("Số lượng thuốc tồn kho không đủ.");
                }

                using (var lenh = new SqlCommand(@"
                    UPDATE dbo.Thuoc
                    SET SoLuongTon = SoLuongTon - @ChenhLech
                    WHERE MaThuoc = @MaThuoc AND TrangThai = 1 AND SoLuongTon >= @ChenhLech;", ketNoi, giaoDich))
                {
                    lenh.Parameters.Add("@MaThuoc", SqlDbType.Int).Value = maThuoc;
                    lenh.Parameters.Add("@ChenhLech", SqlDbType.Int).Value = chenhLech;
                    if (await lenh.ExecuteNonQueryAsync(token).ConfigureAwait(false) != 1)
                    {
                        throw new LoiKeDonThuocBacSiException("Số lượng thuốc tồn kho không đủ.");
                    }
                }
            }
            else if (chenhLech < 0)
            {
                using (var lenh = new SqlCommand(@"
                    UPDATE dbo.Thuoc
                    SET SoLuongTon = SoLuongTon + @Hoan
                    WHERE MaThuoc = @MaThuoc;", ketNoi, giaoDich))
                {
                    lenh.Parameters.Add("@MaThuoc", SqlDbType.Int).Value = maThuoc;
                    lenh.Parameters.Add("@Hoan", SqlDbType.Int).Value = -chenhLech;
                    if (await lenh.ExecuteNonQueryAsync(token).ConfigureAwait(false) != 1)
                    {
                        throw new InvalidOperationException("Không thể hoàn trả thuốc vào kho.");
                    }
                }
            }

            using (var lenh = new SqlCommand(@"
                UPDATE dbo.ChiTietDonThuoc
                SET SoLuong = @SoLuong, CachDung = @CachDung
                WHERE MaChiTiet = @MaChiTiet AND MaDonThuoc = @MaDonThuoc;", ketNoi, giaoDich))
            {
                lenh.Parameters.Add("@MaChiTiet", SqlDbType.Int).Value = maChiTiet;
                lenh.Parameters.Add("@MaDonThuoc", SqlDbType.Int).Value = maDonThuoc;
                lenh.Parameters.Add("@SoLuong", SqlDbType.Int).Value = soLuongMoi;
                lenh.Parameters.Add("@CachDung", SqlDbType.NVarChar, DoDaiCachDung).Value =
                    (object)cachDung ?? DBNull.Value;
                if (await lenh.ExecuteNonQueryAsync(token).ConfigureAwait(false) != 1)
                {
                    throw new InvalidOperationException("Không thể cập nhật dòng thuốc.");
                }
            }
        }

        private static async Task DoiThuocTrenDongAsync(SqlConnection ketNoi, SqlTransaction giaoDich, int maChiTiet,
            int maDonThuoc, int maThuocCu, int soLuongCu, int maThuocMoi, int soLuongMoi, string cachDung,
            CancellationToken token)
        {
            decimal giaMoi = 0m;
            int tonMoi = 0;
            bool hoatDongMoi = false;
            bool coThuocCu = false;
            bool coThuocMoi = false;
            int maNho = Math.Min(maThuocCu, maThuocMoi);
            int maLon = Math.Max(maThuocCu, maThuocMoi);
            // Khóa tuần tự hai dòng thuốc theo MaThuoc tăng dần để tránh deadlock khi đổi thuốc đồng thời.
            for (int buoc = 0; buoc < 2; buoc++)
            {
                int maKhoa = buoc == 0 ? maNho : maLon;
                using (var lenh = new SqlCommand(@"
                    SELECT MaThuoc, Gia, SoLuongTon, TrangThai
                    FROM dbo.Thuoc WITH (UPDLOCK, HOLDLOCK)
                    WHERE MaThuoc = @MaThuoc;", ketNoi, giaoDich))
                {
                    lenh.Parameters.Add("@MaThuoc", SqlDbType.Int).Value = maKhoa;
                    using (SqlDataReader reader = await lenh.ExecuteReaderAsync(CommandBehavior.SingleRow, token)
                        .ConfigureAwait(false))
                    {
                        if (await reader.ReadAsync(token).ConfigureAwait(false))
                        {
                            if (maKhoa == maThuocCu)
                            {
                                coThuocCu = true;
                            }

                            if (maKhoa == maThuocMoi)
                            {
                                coThuocMoi = true;
                                giaMoi = reader.GetDecimal(1);
                                tonMoi = reader.GetInt32(2);
                                hoatDongMoi = reader.GetBoolean(3);
                            }
                        }
                    }
                }
            }

            if (!coThuocCu)
            {
                throw new InvalidOperationException("Không tìm thấy thuốc cũ trong kho.");
            }

            if (!coThuocMoi)
            {
                throw new LoiKeDonThuocBacSiException("Thuốc không tồn tại.");
            }

            if (!hoatDongMoi)
            {
                throw new LoiKeDonThuocBacSiException("Thuốc đã ngừng kinh doanh, không thể kê.");
            }

            if (tonMoi < soLuongMoi)
            {
                throw new LoiKeDonThuocBacSiException("Số lượng thuốc tồn kho không đủ.");
            }

            using (var lenh = new SqlCommand(@"
                UPDATE dbo.Thuoc
                SET SoLuongTon = SoLuongTon + @SoLuongCu
                WHERE MaThuoc = @MaThuocCu;", ketNoi, giaoDich))
            {
                lenh.Parameters.Add("@MaThuocCu", SqlDbType.Int).Value = maThuocCu;
                lenh.Parameters.Add("@SoLuongCu", SqlDbType.Int).Value = soLuongCu;
                if (await lenh.ExecuteNonQueryAsync(token).ConfigureAwait(false) != 1)
                {
                    throw new InvalidOperationException("Không thể hoàn trả thuốc cũ vào kho.");
                }
            }

            using (var lenh = new SqlCommand(@"
                UPDATE dbo.Thuoc
                SET SoLuongTon = SoLuongTon - @SoLuongMoi
                WHERE MaThuoc = @MaThuocMoi AND TrangThai = 1 AND SoLuongTon >= @SoLuongMoi;", ketNoi, giaoDich))
            {
                lenh.Parameters.Add("@MaThuocMoi", SqlDbType.Int).Value = maThuocMoi;
                lenh.Parameters.Add("@SoLuongMoi", SqlDbType.Int).Value = soLuongMoi;
                if (await lenh.ExecuteNonQueryAsync(token).ConfigureAwait(false) != 1)
                {
                    throw new LoiKeDonThuocBacSiException("Số lượng thuốc tồn kho không đủ.");
                }
            }

            using (var lenh = new SqlCommand(@"
                UPDATE dbo.ChiTietDonThuoc
                SET MaThuoc = @MaThuocMoi, DonGia = @DonGiaMoi, SoLuong = @SoLuongMoi, CachDung = @CachDung
                WHERE MaChiTiet = @MaChiTiet AND MaDonThuoc = @MaDonThuoc;", ketNoi, giaoDich))
            {
                lenh.Parameters.Add("@MaChiTiet", SqlDbType.Int).Value = maChiTiet;
                lenh.Parameters.Add("@MaDonThuoc", SqlDbType.Int).Value = maDonThuoc;
                lenh.Parameters.Add("@MaThuocMoi", SqlDbType.Int).Value = maThuocMoi;
                var thamSoGia = lenh.Parameters.Add("@DonGiaMoi", SqlDbType.Decimal);
                thamSoGia.Precision = 18;
                thamSoGia.Scale = 2;
                thamSoGia.Value = giaMoi;
                lenh.Parameters.Add("@SoLuongMoi", SqlDbType.Int).Value = soLuongMoi;
                lenh.Parameters.Add("@CachDung", SqlDbType.NVarChar, DoDaiCachDung).Value =
                    (object)cachDung ?? DBNull.Value;
                if (await lenh.ExecuteNonQueryAsync(token).ConfigureAwait(false) != 1)
                {
                    throw new InvalidOperationException("Không thể cập nhật dòng thuốc.");
                }
            }
        }

        public static Task XoaDongThuocAsync(int maTaiKhoan, string vaiTroBacSi, int maDonThuoc, int maChiTiet,
            Action kiemTraPhien, CancellationToken token)
        {
            return LichKhamBacSiDAL.TrongGiaoDichAsync<bool>(maTaiKhoan, vaiTroBacSi, kiemTraPhien,
                async (ketNoi, giaoDich, bacSi) =>
                {
                    await KhoaDonThuocAsync(ketNoi, giaoDich, maDonThuoc, bacSi.MaBacSi,
                        TrangThaiDonThuoc.BanNhap, ThongBaoChiBanNhap, token).ConfigureAwait(false);

                    int maThuoc;
                    int soLuong;
                    using (var lenh = new SqlCommand(@"
                        SELECT MaThuoc, SoLuong
                        FROM dbo.ChiTietDonThuoc WITH (UPDLOCK, HOLDLOCK)
                        WHERE MaChiTiet = @MaChiTiet AND MaDonThuoc = @MaDonThuoc;", ketNoi, giaoDich))
                    {
                        lenh.Parameters.Add("@MaChiTiet", SqlDbType.Int).Value = maChiTiet;
                        lenh.Parameters.Add("@MaDonThuoc", SqlDbType.Int).Value = maDonThuoc;
                        using (SqlDataReader reader = await lenh.ExecuteReaderAsync(CommandBehavior.SingleRow, token)
                            .ConfigureAwait(false))
                        {
                            if (!await reader.ReadAsync(token).ConfigureAwait(false))
                            {
                                throw new LoiKeDonThuocBacSiException("Không tìm thấy dòng thuốc trong đơn.");
                            }

                            maThuoc = reader.GetInt32(0);
                            soLuong = reader.GetInt32(1);
                        }
                    }

                    using (var lenh = new SqlCommand(@"
                        UPDATE dbo.Thuoc
                        SET SoLuongTon = SoLuongTon + @SoLuong
                        WHERE MaThuoc = @MaThuoc;", ketNoi, giaoDich))
                    {
                        lenh.Parameters.Add("@MaThuoc", SqlDbType.Int).Value = maThuoc;
                        lenh.Parameters.Add("@SoLuong", SqlDbType.Int).Value = soLuong;
                        if (await lenh.ExecuteNonQueryAsync(token).ConfigureAwait(false) != 1)
                        {
                            throw new InvalidOperationException("Không thể hoàn trả thuốc vào kho.");
                        }
                    }

                    using (var lenh = new SqlCommand(@"
                        DELETE FROM dbo.ChiTietDonThuoc
                        WHERE MaChiTiet = @MaChiTiet AND MaDonThuoc = @MaDonThuoc;", ketNoi, giaoDich))
                    {
                        lenh.Parameters.Add("@MaChiTiet", SqlDbType.Int).Value = maChiTiet;
                        lenh.Parameters.Add("@MaDonThuoc", SqlDbType.Int).Value = maDonThuoc;
                        if (await lenh.ExecuteNonQueryAsync(token).ConfigureAwait(false) != 1)
                        {
                            throw new InvalidOperationException("Không thể xóa dòng thuốc.");
                        }
                    }

                    return true;
                }, token, IsolationLevel.Serializable);
        }

        public static Task ChotDonThuocAsync(int maTaiKhoan, string vaiTroBacSi, int maDonThuoc,
            Action kiemTraPhien, CancellationToken token)
        {
            return LichKhamBacSiDAL.TrongGiaoDichAsync<bool>(maTaiKhoan, vaiTroBacSi, kiemTraPhien,
                async (ketNoi, giaoDich, bacSi) =>
                {
                    await KhoaDonThuocAsync(ketNoi, giaoDich, maDonThuoc, bacSi.MaBacSi,
                        TrangThaiDonThuoc.BanNhap, "Chỉ có thể chốt đơn thuốc đang ở trạng thái bản nháp.", token)
                        .ConfigureAwait(false);

                    int soDong;
                    using (var lenh = new SqlCommand(@"
                        SELECT COUNT(*)
                        FROM dbo.ChiTietDonThuoc WITH (HOLDLOCK)
                        WHERE MaDonThuoc = @MaDonThuoc;", ketNoi, giaoDich))
                    {
                        lenh.Parameters.Add("@MaDonThuoc", SqlDbType.Int).Value = maDonThuoc;
                        soDong = Convert.ToInt32(await lenh.ExecuteScalarAsync(token).ConfigureAwait(false));
                    }

                    if (soDong == 0)
                    {
                        throw new LoiKeDonThuocBacSiException(
                            "Vui lòng thêm ít nhất một thuốc vào đơn trước khi chốt đơn.");
                    }

                    using (var lenh = new SqlCommand(@"
                        UPDATE dbo.DonThuoc
                        SET TrangThai = @HoanTat
                        WHERE MaDonThuoc = @MaDonThuoc
                          AND TrangThai COLLATE Latin1_General_100_BIN2 = @BanNhap;", ketNoi, giaoDich))
                    {
                        lenh.Parameters.Add("@MaDonThuoc", SqlDbType.Int).Value = maDonThuoc;
                        lenh.Parameters.Add("@HoanTat", SqlDbType.NVarChar, 20).Value = TrangThaiDonThuoc.HoanTat;
                        lenh.Parameters.Add("@BanNhap", SqlDbType.NVarChar, 20).Value = TrangThaiDonThuoc.BanNhap;
                        if (await lenh.ExecuteNonQueryAsync(token).ConfigureAwait(false) != 1)
                        {
                            throw new LoiKeDonThuocBacSiException(
                                "Chỉ có thể chốt đơn thuốc đang ở trạng thái bản nháp.");
                        }
                    }

                    return true;
                }, token, IsolationLevel.Serializable);
        }

        public static Task MoLaiDonThuocAsync(int maTaiKhoan, string vaiTroBacSi, int maDonThuoc,
            Action kiemTraPhien, CancellationToken token)
        {
            return LichKhamBacSiDAL.TrongGiaoDichAsync<bool>(maTaiKhoan, vaiTroBacSi, kiemTraPhien,
                async (ketNoi, giaoDich, bacSi) =>
                {
                    await KhoaDonThuocAsync(ketNoi, giaoDich, maDonThuoc, bacSi.MaBacSi,
                        TrangThaiDonThuoc.HoanTat, "Chỉ có thể mở lại đơn thuốc đã hoàn tất.", token)
                        .ConfigureAwait(false);

                    using (var lenh = new SqlCommand(@"
                        UPDATE dbo.DonThuoc
                        SET TrangThai = @BanNhap
                        WHERE MaDonThuoc = @MaDonThuoc
                          AND TrangThai COLLATE Latin1_General_100_BIN2 = @HoanTat;", ketNoi, giaoDich))
                    {
                        lenh.Parameters.Add("@MaDonThuoc", SqlDbType.Int).Value = maDonThuoc;
                        lenh.Parameters.Add("@BanNhap", SqlDbType.NVarChar, 20).Value = TrangThaiDonThuoc.BanNhap;
                        lenh.Parameters.Add("@HoanTat", SqlDbType.NVarChar, 20).Value = TrangThaiDonThuoc.HoanTat;
                        if (await lenh.ExecuteNonQueryAsync(token).ConfigureAwait(false) != 1)
                        {
                            throw new LoiKeDonThuocBacSiException("Chỉ có thể mở lại đơn thuốc đã hoàn tất.");
                        }
                    }

                    return true;
                }, token, IsolationLevel.Serializable);
        }

        private static async Task<int> KhoaPhieuKhamCuaBacSiAsync(SqlConnection ketNoi, SqlTransaction giaoDich,
            int maPhieuKham, int maBacSi, bool yeuCauHoanThanh, CancellationToken token)
        {
            int maLichHen;
            using (var lenh = new SqlCommand(@"
                SELECT MaLichHen FROM dbo.PhieuKham WITH (READCOMMITTED) WHERE MaPhieuKham = @MaPhieuKham;",
                ketNoi, giaoDich))
            {
                lenh.Parameters.Add("@MaPhieuKham", SqlDbType.Int).Value = maPhieuKham;
                object giaTri = await lenh.ExecuteScalarAsync(token).ConfigureAwait(false);
                if (giaTri == null || giaTri == DBNull.Value)
                {
                    throw new LoiKeDonThuocBacSiException(ThongBaoKhongCoPhieu);
                }

                maLichHen = Convert.ToInt32(giaTri);
            }

            using (var lenh = new SqlCommand(@"
                SELECT MaBacSi, TrangThai
                FROM dbo.LichHen WITH (UPDLOCK, HOLDLOCK)
                WHERE MaLichHen = @MaLichHen;", ketNoi, giaoDich))
            {
                lenh.Parameters.Add("@MaLichHen", SqlDbType.Int).Value = maLichHen;
                using (SqlDataReader reader = await lenh.ExecuteReaderAsync(CommandBehavior.SingleRow, token)
                    .ConfigureAwait(false))
                {
                    if (!await reader.ReadAsync(token).ConfigureAwait(false) || reader.GetInt32(0) != maBacSi)
                    {
                        throw new LoiKeDonThuocBacSiException(ThongBaoKhongCoPhieu);
                    }

                    if (yeuCauHoanThanh && !string.Equals(reader.GetString(1), TrangThaiLichHen.HoanThanh,
                        StringComparison.Ordinal))
                    {
                        throw new LoiKeDonThuocBacSiException("Chỉ được kê đơn cho buổi khám đã hoàn thành.");
                    }
                }
            }

            using (var lenh = new SqlCommand(@"
                SELECT MaPhieuKham
                FROM dbo.PhieuKham WITH (HOLDLOCK)
                WHERE MaPhieuKham = @MaPhieuKham AND MaLichHen = @MaLichHen;", ketNoi, giaoDich))
            {
                lenh.Parameters.Add("@MaPhieuKham", SqlDbType.Int).Value = maPhieuKham;
                lenh.Parameters.Add("@MaLichHen", SqlDbType.Int).Value = maLichHen;
                object tonTai = await lenh.ExecuteScalarAsync(token).ConfigureAwait(false);
                if (tonTai == null || tonTai == DBNull.Value)
                {
                    throw new LoiKeDonThuocBacSiException(ThongBaoKhongCoPhieu);
                }
            }

            return maLichHen;
        }

        private static async Task<KhoaDonInfo> KhoaDonThuocAsync(SqlConnection ketNoi, SqlTransaction giaoDich,
            int maDonThuoc, int maBacSi, string trangThaiMongDoi, string thongBaoSaiTrangThai,
            CancellationToken token)
        {
            int maPhieuKham;
            using (var lenh = new SqlCommand(@"
                SELECT MaPhieuKham FROM dbo.DonThuoc WITH (READCOMMITTED) WHERE MaDonThuoc = @MaDonThuoc;",
                ketNoi, giaoDich))
            {
                lenh.Parameters.Add("@MaDonThuoc", SqlDbType.Int).Value = maDonThuoc;
                object giaTri = await lenh.ExecuteScalarAsync(token).ConfigureAwait(false);
                if (giaTri == null || giaTri == DBNull.Value)
                {
                    throw new LoiKeDonThuocBacSiException(ThongBaoKhongCoDon);
                }

                maPhieuKham = Convert.ToInt32(giaTri);
            }

            int maLichHen = await KhoaPhieuKhamCuaBacSiAsync(ketNoi, giaoDich, maPhieuKham, maBacSi, true, token)
                .ConfigureAwait(false);

            using (var lenh = new SqlCommand(@"
                SELECT MaPhieuKham, TrangThai
                FROM dbo.DonThuoc WITH (UPDLOCK, HOLDLOCK)
                WHERE MaDonThuoc = @MaDonThuoc;", ketNoi, giaoDich))
            {
                lenh.Parameters.Add("@MaDonThuoc", SqlDbType.Int).Value = maDonThuoc;
                using (SqlDataReader reader = await lenh.ExecuteReaderAsync(CommandBehavior.SingleRow, token)
                    .ConfigureAwait(false))
                {
                    if (!await reader.ReadAsync(token).ConfigureAwait(false) || reader.GetInt32(0) != maPhieuKham)
                    {
                        throw new LoiKeDonThuocBacSiException(ThongBaoKhongCoDon);
                    }

                    if (!string.Equals(reader.GetString(1), trangThaiMongDoi, StringComparison.Ordinal))
                    {
                        throw new LoiKeDonThuocBacSiException(thongBaoSaiTrangThai);
                    }
                }
            }

            return new KhoaDonInfo { MaPhieuKham = maPhieuKham, MaLichHen = maLichHen };
        }

        private static DonThuocDTO DocDonThuoc(SqlDataReader reader)
        {
            return new DonThuocDTO
            {
                MaDonThuoc = reader.GetInt32(0),
                MaPhieuKham = reader.GetInt32(1),
                MaBacSi = reader.GetInt32(2),
                MaBenhNhan = reader.GetInt32(3),
                TenBenhNhan = reader.GetString(4),
                SoDienThoaiBenhNhan = DocChuoi(reader, 5),
                TenBacSi = reader.GetString(6),
                TenChuyenKhoa = DocChuoi(reader, 7),
                NgayKeDon = reader.GetDateTime(8),
                GhiChu = DocChuoi(reader, 9),
                TrangThai = reader.GetString(10)
            };
        }

        private static string DocChuoi(SqlDataReader reader, int cot)
        {
            return reader.IsDBNull(cot) ? null : reader.GetString(cot);
        }
    }
}
