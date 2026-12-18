using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;
using LEOCare.Models;

namespace LEOCare.DAL
{
    public static class BacSiDAL
    {
        public const int DoDaiHoTen = 100;
        public const int DoDaiGioiTinh = 10;
        public const int DoDaiSoDienThoai = 15;
        public const int DoDaiEmail = 100;
        public const int DoDaiTuKhoa = 100;
        public const int DoDaiHocVi = 100;
        public const int DoDaiDiaChi = 200;
        public const int DoDaiGiayPhep = 50;

        private const string SqlXacMinhAdmin = @"
            SELECT TOP (1) 1 FROM dbo.TaiKhoan WITH (HOLDLOCK)
            WHERE MaTaiKhoan = @MaAdmin AND TrangThai = 1 AND DaXoa = 0
              AND VaiTro COLLATE Latin1_General_100_BIN2 = @Admin
              AND DATALENGTH(VaiTro) = DATALENGTH(@Admin);";

        public enum KetQuaLuu
        {
            ThanhCong,
            KhongTonTai,
            ChuyenKhoaKhongHopLe,
            TaiKhoanKhongHopLe,
            TaiKhoanDaGan,
            KhongLayDuocKhoa,
            LienKetDaThayDoi,
            EmailKhongBieuDienDuoc,
            CanXacNhan,
            AnhDaThayDoi,
            GiayPhepKhongBieuDienDuoc
        }

        public sealed class PhanHoiLuu
        {
            public KetQuaLuu KetQua { get; internal set; }
            public string TrungDienThoai { get; internal set; }
            public string TrungEmail { get; internal set; }
            public string AnhCu { get; internal set; }
        }

        private const string CotHoSoBacSi = @"
                SELECT b.MaBacSi, b.MaTaiKhoan, b.HoTen, b.NgaySinh, b.GioiTinh, b.SoDienThoai, b.Email,
                       b.MaChuyenKhoa, c.TenChuyenKhoa, t.MaTaiKhoan, t.TenDangNhap, t.VaiTro,
                       t.TrangThai, t.DaXoa, b.AnhDaiDien, b.TrangThaiLamViec";

        private const string BangHoSoBacSi = @"
                FROM dbo.BacSi AS b
                INNER JOIN dbo.ChuyenKhoa AS c ON c.MaChuyenKhoa = b.MaChuyenKhoa
                LEFT JOIN dbo.TaiKhoan AS t ON t.MaTaiKhoan = b.MaTaiKhoan";

        public static Task<DanhSachBacSiDTO> TaiAsync(int maAdmin, string vaiTroAdmin,
            string tuKhoa, int? maChuyenKhoa, string vaiTroBacSi, bool? trangThaiLamViec,
            Action kiemTraPhien, CancellationToken cancellationToken)
        {
            const string sql = @"
                SELECT COUNT_BIG(*), COUNT_BIG(MaTaiKhoan), COUNT_BIG(*) - COUNT_BIG(MaTaiKhoan)
                FROM dbo.BacSi;" + CotHoSoBacSi + BangHoSoBacSi + @"
                WHERE (@MaChuyenKhoa IS NULL OR b.MaChuyenKhoa = @MaChuyenKhoa)
                  AND (@TrangThaiLamViec IS NULL OR b.TrangThaiLamViec = @TrangThaiLamViec)
                  AND (@Mau IS NULL
                       OR LOWER(b.HoTen) LIKE LOWER(@Mau) ESCAPE N'~'
                       OR LOWER(b.SoDienThoai) LIKE LOWER(@Mau) ESCAPE N'~'
                       OR LOWER(b.Email) LIKE LOWER(@Mau) ESCAPE N'~')
                ORDER BY b.MaBacSi ASC;";

            return TrongGiaoDichAsync(maAdmin, vaiTroAdmin, kiemTraPhien, async (ketNoi, giaoDich) =>
            {
                var ketQua = new DanhSachBacSiDTO();
                using (var lenh = new SqlCommand(sql, ketNoi, giaoDich))
                {
                    lenh.Parameters.Add("@MaChuyenKhoa", SqlDbType.Int).Value = (object)maChuyenKhoa ?? DBNull.Value;
                    lenh.Parameters.Add("@TrangThaiLamViec", SqlDbType.Bit).Value = (object)trangThaiLamViec ?? DBNull.Value;
                    lenh.Parameters.Add("@Mau", SqlDbType.NVarChar, DoDaiTuKhoa * 2 + 2).Value =
                        tuKhoa.Length == 0 ? (object)DBNull.Value :
                        "%" + tuKhoa.Replace("~", "~~").Replace("%", "~%").Replace("_", "~_").Replace("[", "~[") + "%";

                    using (SqlDataReader reader = await lenh.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                    {
                        if (!await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                        {
                            throw new InvalidOperationException("Thiếu kết quả đếm bác sĩ.");
                        }

                        ketQua.TongSoBacSi = reader.GetInt64(0);
                        ketQua.SoBacSiDaLienKet = reader.GetInt64(1);
                        ketQua.SoBacSiChuaLienKet = reader.GetInt64(2);
                        if (!await reader.NextResultAsync(cancellationToken).ConfigureAwait(false))
                        {
                            throw new InvalidOperationException("Thiếu kết quả danh sách bác sĩ.");
                        }

                        while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                        {
                            ketQua.BacSi.Add(DocHoSo(reader, vaiTroBacSi));
                        }
                    }
                }

                return ketQua;
            }, cancellationToken);
        }

        public static Task<BacSiDTO> TaiChiTietAsync(int maAdmin, string vaiTroAdmin, int maBacSi,
            string vaiTroBacSi, Action kiemTraPhien, CancellationToken token)
        {
            const string sql = CotHoSoBacSi + @", b.HocVi, b.SoNamKinhNghiem, b.GioiThieu,
                b.QuaTrinhCongTac, b.DiaChi, b.SoGiayPhepHanhNghe" + BangHoSoBacSi +
                "\nWHERE b.MaBacSi = @MaBacSi;";
            return TrongGiaoDichAsync(maAdmin, vaiTroAdmin, kiemTraPhien, async (ketNoi, giaoDich) =>
            {
                using (var lenh = new SqlCommand(sql, ketNoi, giaoDich))
                {
                    lenh.Parameters.Add("@MaBacSi", SqlDbType.Int).Value = maBacSi;
                    using (SqlDataReader reader = await lenh.ExecuteReaderAsync(CommandBehavior.SingleRow, token)
                        .ConfigureAwait(false))
                    {
                        if (!await reader.ReadAsync(token).ConfigureAwait(false))
                        {
                            return null;
                        }

                        BacSiDTO hoSo = DocHoSo(reader, vaiTroBacSi);
                        hoSo.HocVi = DocChuoi(reader, 16);
                        hoSo.SoNamKinhNghiem = reader.IsDBNull(17) ? (int?)null : reader.GetInt32(17);
                        hoSo.GioiThieu = DocChuoi(reader, 18);
                        hoSo.QuaTrinhCongTac = DocChuoi(reader, 19);
                        hoSo.DiaChi = DocChuoi(reader, 20);
                        hoSo.SoGiayPhepHanhNghe = DocChuoi(reader, 21);
                        return hoSo;
                    }
                }
            }, token);
        }

        private static BacSiDTO DocHoSo(SqlDataReader reader, string vaiTroBacSi)
        {
            return new BacSiDTO
            {
                MaBacSi = reader.GetInt32(0),
                MaTaiKhoan = reader.IsDBNull(1) ? (int?)null : reader.GetInt32(1),
                HoTen = reader.GetString(2),
                NgaySinh = reader.IsDBNull(3) ? (DateTime?)null : reader.GetDateTime(3),
                GioiTinh = DocChuoi(reader, 4),
                SoDienThoai = DocChuoi(reader, 5),
                Email = DocChuoi(reader, 6),
                MaChuyenKhoa = reader.GetInt32(7),
                TenChuyenKhoa = reader.GetString(8),
                TenDangNhap = DocChuoi(reader, 10),
                TrangThaiLienKet = DocTrangThaiLienKet(reader, vaiTroBacSi),
                AnhDaiDien = DocChuoi(reader, 14),
                TrangThaiLamViec = reader.GetBoolean(15)
            };
        }

        public static Task<List<TaiKhoanLienKetBacSiDTO>> TaiTaiKhoanChuaGanAsync(int maAdmin,
            string vaiTroAdmin, string vaiTroBacSi, Action kiemTraPhien, CancellationToken cancellationToken)
        {
            const string sql = @"
                SELECT t.MaTaiKhoan, t.TenDangNhap
                FROM dbo.TaiKhoan AS t
                WHERE t.VaiTro COLLATE Latin1_General_100_BIN2 = @VaiTro
                  AND DATALENGTH(CONVERT(nvarchar(max), t.VaiTro)) = DATALENGTH(@VaiTro)
                  AND t.TrangThai = 1 AND t.DaXoa = 0
                  AND NOT EXISTS (SELECT 1 FROM dbo.BacSi AS b WHERE b.MaTaiKhoan = t.MaTaiKhoan)
                ORDER BY t.TenDangNhap, t.MaTaiKhoan;";

            return TrongGiaoDichAsync(maAdmin, vaiTroAdmin, kiemTraPhien, async (ketNoi, giaoDich) =>
            {
                var taiKhoan = new List<TaiKhoanLienKetBacSiDTO>();
                using (var lenh = new SqlCommand(sql, ketNoi, giaoDich))
                {
                    lenh.Parameters.Add("@VaiTro", SqlDbType.NVarChar, 20).Value = vaiTroBacSi;
                    using (SqlDataReader reader = await lenh.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                    {
                        while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                        {
                            taiKhoan.Add(new TaiKhoanLienKetBacSiDTO
                            {
                                MaTaiKhoan = reader.GetInt32(0),
                                TenDangNhap = reader.GetString(1)
                            });
                        }
                    }
                }

                return taiKhoan;
            }, cancellationToken);
        }

        public static async Task<PhanHoiLuu> LuuAsync(
            int maAdmin, string vaiTroAdmin, int? maBacSi, int? maTaiKhoanBanDau, BacSiDTO bacSi, string vaiTroBacSi,
            bool canXacNhanTuoi, string daXacNhanDienThoai, string daXacNhanEmail,
            bool capNhatAnh, string anhBanDau, string anhMoi, Action truocCommit, Action kiemTraPhien,
            CancellationToken cancellationToken)
        {
            // Khóa ứng dụng lấy trước mọi khóa dòng để các lượt lưu hồ sơ trong module
            // kiểm tra/gán tài khoản theo cùng thứ tự, kể cả khi BacSi chưa có chỉ mục MaTaiKhoan.
            const string sql = @"
                SET NOCOUNT ON;
                DECLARE @KetQuaKhoa int, @TaiKhoanCu int;
                DECLARE @AnhCu nvarchar(255);
                DECLARE @TrungDienThoai nvarchar(max) = N'', @TrungEmail nvarchar(max) = N'';
                DECLARE @DuLieuDaLuu TABLE (Email nvarchar(100), SoGiayPhepHanhNghe nvarchar(50));
                EXEC @KetQuaKhoa = sys.sp_getapplock
                    @Resource = N'LEOCare.Desktop.BacSi.Luu',
                    @LockMode = N'Exclusive', @LockOwner = N'Transaction', @LockTimeout = 5000;
                IF @KetQuaKhoa < 0 BEGIN SELECT 5; RETURN; END;

                IF @MaBacSi IS NOT NULL
                BEGIN
                    SELECT @TaiKhoanCu = MaTaiKhoan, @AnhCu = AnhDaiDien FROM dbo.BacSi WITH (UPDLOCK, HOLDLOCK)
                    WHERE MaBacSi = @MaBacSi;
                    IF @@ROWCOUNT = 0 BEGIN SELECT 1; RETURN; END;

                    IF @TaiKhoanCu <> @TaiKhoanBanDau
                       OR (@TaiKhoanCu IS NULL AND @TaiKhoanBanDau IS NOT NULL)
                       OR (@TaiKhoanCu IS NOT NULL AND @TaiKhoanBanDau IS NULL)
                    BEGIN SELECT 6; RETURN; END;

                    IF @CapNhatAnh = 1 AND (
                        (@AnhCu IS NULL AND @AnhBanDau IS NOT NULL)
                        OR (@AnhCu IS NOT NULL AND @AnhBanDau IS NULL)
                        OR CONVERT(varbinary(510), @AnhCu) <> CONVERT(varbinary(510), @AnhBanDau))
                    BEGIN SELECT 9; RETURN; END;
                END;

                IF NOT EXISTS (SELECT 1 FROM dbo.ChuyenKhoa WITH (HOLDLOCK)
                               WHERE MaChuyenKhoa = @MaChuyenKhoa)
                BEGIN SELECT 2; RETURN; END;

                IF @MaTaiKhoan IS NOT NULL AND (@TaiKhoanCu IS NULL OR @TaiKhoanCu <> @MaTaiKhoan)
                BEGIN
                    IF NOT EXISTS (
                        SELECT 1 FROM dbo.TaiKhoan WITH (UPDLOCK, HOLDLOCK)
                        WHERE MaTaiKhoan = @MaTaiKhoan AND VaiTro COLLATE Latin1_General_100_BIN2 = @VaiTro
                          AND DATALENGTH(CONVERT(nvarchar(max), VaiTro)) = DATALENGTH(@VaiTro)
                          AND TrangThai = 1 AND DaXoa = 0
                    ) BEGIN SELECT 3; RETURN; END;

                    IF EXISTS (SELECT 1 FROM dbo.BacSi WITH (UPDLOCK, HOLDLOCK)
                               WHERE MaTaiKhoan = @MaTaiKhoan AND (@MaBacSi IS NULL OR MaBacSi <> @MaBacSi))
                    BEGIN SELECT 4; RETURN; END;
                END;

                -- Danh sách mã theo thứ tự cố định: chỉ chấp nhận đúng tập bản ghi đã cảnh báo.
                IF @SoDienThoai IS NOT NULL
                    SET @TrungDienThoai = (SELECT N',' + CONVERT(nvarchar(12), MaBacSi)
                        FROM dbo.BacSi WITH (HOLDLOCK)
                        WHERE (@MaBacSi IS NULL OR MaBacSi <> @MaBacSi)
                          AND LTRIM(RTRIM(SoDienThoai)) = @SoDienThoai
                        ORDER BY MaBacSi FOR XML PATH(''), TYPE).value('.', 'nvarchar(max)');

                IF @Email IS NOT NULL
                    SET @TrungEmail = (SELECT N',' + CONVERT(nvarchar(12), MaBacSi)
                        FROM dbo.BacSi WITH (HOLDLOCK)
                        WHERE (@MaBacSi IS NULL OR MaBacSi <> @MaBacSi)
                          AND LOWER(LTRIM(RTRIM(Email))) = LOWER(@Email)
                        ORDER BY MaBacSi FOR XML PATH(''), TYPE).value('.', 'nvarchar(max)');

                IF @CanXacNhanTuoi = 1
                    OR (@TrungDienThoai <> N'' AND @TrungDienThoai <> @DaXacNhanDienThoai)
                    OR (@TrungEmail <> N'' AND @TrungEmail <> @DaXacNhanEmail)
                BEGIN SELECT 8, @TrungDienThoai, @TrungEmail; RETURN; END;

                IF @MaBacSi IS NULL
                    INSERT INTO dbo.BacSi (MaTaiKhoan, HoTen, NgaySinh, GioiTinh, SoDienThoai, Email, MaChuyenKhoa, AnhDaiDien,
                        HocVi, SoNamKinhNghiem, GioiThieu, QuaTrinhCongTac, DiaChi, SoGiayPhepHanhNghe, TrangThaiLamViec)
                    OUTPUT INSERTED.Email, INSERTED.SoGiayPhepHanhNghe INTO @DuLieuDaLuu
                    VALUES (@MaTaiKhoan, @HoTen, @NgaySinh, @GioiTinh, @SoDienThoai, @Email, @MaChuyenKhoa, @AnhMoi,
                        @HocVi, @SoNamKinhNghiem, @GioiThieu, @QuaTrinhCongTac, @DiaChi, @SoGiayPhepHanhNghe, @TrangThaiLamViec);
                ELSE
                    UPDATE dbo.BacSi SET MaTaiKhoan = @MaTaiKhoan, HoTen = @HoTen, NgaySinh = @NgaySinh,
                        GioiTinh = @GioiTinh, SoDienThoai = @SoDienThoai, Email = @Email, MaChuyenKhoa = @MaChuyenKhoa,
                        AnhDaiDien = CASE WHEN @CapNhatAnh = 1 THEN @AnhMoi ELSE AnhDaiDien END,
                        HocVi = @HocVi, SoNamKinhNghiem = @SoNamKinhNghiem, GioiThieu = @GioiThieu,
                        QuaTrinhCongTac = @QuaTrinhCongTac, DiaChi = @DiaChi,
                        SoGiayPhepHanhNghe = @SoGiayPhepHanhNghe, TrangThaiLamViec = @TrangThaiLamViec
                    OUTPUT INSERTED.Email, INSERTED.SoGiayPhepHanhNghe INTO @DuLieuDaLuu
                    WHERE MaBacSi = @MaBacSi;

                IF EXISTS (SELECT 1 FROM @DuLieuDaLuu
                           WHERE CONVERT(varbinary(max), Email) <> CONVERT(varbinary(max), @Email))
                BEGIN SELECT 7; RETURN; END;

                IF EXISTS (SELECT 1 FROM @DuLieuDaLuu
                           WHERE DATALENGTH(SoGiayPhepHanhNghe) <> DATALENGTH(@SoGiayPhepHanhNghe)
                              OR CONVERT(varbinary(max), SoGiayPhepHanhNghe) <> CONVERT(varbinary(max), @SoGiayPhepHanhNghe))
                BEGIN SELECT 10; RETURN; END;

                SELECT 0, CASE WHEN @CapNhatAnh = 1 THEN @AnhCu END;";

            using (SqlConnection ketNoi = KetNoi.TaoKetNoi())
            {
                await ketNoi.OpenAsync(cancellationToken).ConfigureAwait(false);
                using (SqlTransaction giaoDich = ketNoi.BeginTransaction())
                using (var lenh = new SqlCommand(sql, ketNoi, giaoDich))
                {
                    await XacMinhQuyenAdminAsync(ketNoi, giaoDich, maAdmin, vaiTroAdmin, cancellationToken)
                        .ConfigureAwait(false);
                    kiemTraPhien();
                    lenh.Parameters.Add("@MaBacSi", SqlDbType.Int).Value = (object)maBacSi ?? DBNull.Value;
                    lenh.Parameters.Add("@MaTaiKhoan", SqlDbType.Int).Value = (object)bacSi.MaTaiKhoan ?? DBNull.Value;
                    lenh.Parameters.Add("@TaiKhoanBanDau", SqlDbType.Int).Value = (object)maTaiKhoanBanDau ?? DBNull.Value;
                    lenh.Parameters.Add("@HoTen", SqlDbType.NVarChar, DoDaiHoTen).Value = bacSi.HoTen;
                    lenh.Parameters.Add("@NgaySinh", SqlDbType.Date).Value = (object)bacSi.NgaySinh ?? DBNull.Value;
                    lenh.Parameters.Add("@GioiTinh", SqlDbType.NVarChar, DoDaiGioiTinh).Value = (object)bacSi.GioiTinh ?? DBNull.Value;
                    lenh.Parameters.Add("@SoDienThoai", SqlDbType.NVarChar, DoDaiSoDienThoai).Value = (object)bacSi.SoDienThoai ?? DBNull.Value;
                    lenh.Parameters.Add("@Email", SqlDbType.NVarChar, DoDaiEmail).Value = (object)bacSi.Email ?? DBNull.Value;
                    lenh.Parameters.Add("@MaChuyenKhoa", SqlDbType.Int).Value = bacSi.MaChuyenKhoa;
                    lenh.Parameters.Add("@HocVi", SqlDbType.NVarChar, DoDaiHocVi).Value = (object)bacSi.HocVi ?? DBNull.Value;
                    lenh.Parameters.Add("@SoNamKinhNghiem", SqlDbType.Int).Value = (object)bacSi.SoNamKinhNghiem ?? DBNull.Value;
                    lenh.Parameters.Add("@GioiThieu", SqlDbType.NVarChar, -1).Value = (object)bacSi.GioiThieu ?? DBNull.Value;
                    lenh.Parameters.Add("@QuaTrinhCongTac", SqlDbType.NVarChar, -1).Value = (object)bacSi.QuaTrinhCongTac ?? DBNull.Value;
                    lenh.Parameters.Add("@DiaChi", SqlDbType.NVarChar, DoDaiDiaChi).Value = (object)bacSi.DiaChi ?? DBNull.Value;
                    // Truyền Unicode để SQL chuyển đổi theo đúng collation của cột VARCHAR.
                    lenh.Parameters.Add("@SoGiayPhepHanhNghe", SqlDbType.NVarChar, DoDaiGiayPhep).Value =
                        (object)bacSi.SoGiayPhepHanhNghe ?? DBNull.Value;
                    lenh.Parameters.Add("@TrangThaiLamViec", SqlDbType.Bit).Value = bacSi.TrangThaiLamViec;
                    lenh.Parameters.Add("@VaiTro", SqlDbType.NVarChar, 20).Value = vaiTroBacSi;
                    lenh.Parameters.Add("@CanXacNhanTuoi", SqlDbType.Bit).Value = canXacNhanTuoi;
                    lenh.Parameters.Add("@DaXacNhanDienThoai", SqlDbType.NVarChar, -1).Value = daXacNhanDienThoai ?? string.Empty;
                    lenh.Parameters.Add("@DaXacNhanEmail", SqlDbType.NVarChar, -1).Value = daXacNhanEmail ?? string.Empty;
                    lenh.Parameters.Add("@CapNhatAnh", SqlDbType.Bit).Value = capNhatAnh;
                    lenh.Parameters.Add("@AnhBanDau", SqlDbType.NVarChar, 255).Value = (object)anhBanDau ?? DBNull.Value;
                    lenh.Parameters.Add("@AnhMoi", SqlDbType.NVarChar, 255).Value = (object)anhMoi ?? DBNull.Value;

                    var phanHoi = new PhanHoiLuu();
                    using (SqlDataReader reader = await lenh.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                    {
                        if (!await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                        {
                            throw new InvalidOperationException("Thiếu kết quả lưu hồ sơ bác sĩ.");
                        }

                        phanHoi.KetQua = (KetQuaLuu)reader.GetInt32(0);
                        if (phanHoi.KetQua == KetQuaLuu.CanXacNhan)
                        {
                            phanHoi.TrungDienThoai = reader.GetString(1);
                            phanHoi.TrungEmail = reader.GetString(2);
                        }
                        else if (phanHoi.KetQua == KetQuaLuu.ThanhCong)
                        {
                            phanHoi.AnhCu = DocChuoi(reader, 1);
                        }
                    }

                    if (phanHoi.KetQua == KetQuaLuu.ThanhCong)
                    {
                        kiemTraPhien();
                        // Ảnh phải sẵn sàng trước khi đường dẫn được công bố qua commit.
                        truocCommit?.Invoke();
                        giaoDich.Commit();
                    }

                    return phanHoi;
                }
            }
        }

        public static Task<(bool DaXoa, string AnhCu)> XoaAsync(int maAdmin, string vaiTroAdmin, int maBacSi,
            Action kiemTraPhien, CancellationToken cancellationToken)
        {
            // Các FK NO ACTION của lịch hẹn/lịch làm việc bảo vệ cả trường hợp ghi đồng thời.
            const string sql = @"
                SET NOCOUNT ON;
                DECLARE @DaXoa TABLE (AnhCu nvarchar(255));
                DELETE FROM dbo.BacSi OUTPUT DELETED.AnhDaiDien INTO @DaXoa WHERE MaBacSi = @MaBacSi;
                SELECT AnhCu FROM @DaXoa;";

            return TrongGiaoDichAsync(maAdmin, vaiTroAdmin, kiemTraPhien, async (ketNoi, giaoDich) =>
            {
                using (var lenh = new SqlCommand(sql, ketNoi, giaoDich))
                {
                    lenh.Parameters.Add("@MaBacSi", SqlDbType.Int).Value = maBacSi;
                    object ketQua = await lenh.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false);
                    return (ketQua != null, ketQua as string);
                }
            }, cancellationToken);
        }

        public static Task<bool> AnhConDuocThamChieuAsync(int maAdmin, string vaiTroAdmin, string anh,
            Action kiemTraPhien, CancellationToken cancellationToken)
        {
            const string sql = @"
                SELECT CASE WHEN EXISTS (
                    SELECT 1 FROM dbo.BacSi
                    WHERE LOWER(REPLACE(AnhDaiDien, N'\', N'/')) = LOWER(@Anh)
                ) THEN 1 ELSE 0 END;";

            return TrongGiaoDichAsync(maAdmin, vaiTroAdmin, kiemTraPhien, async (ketNoi, giaoDich) =>
            {
                using (var lenh = new SqlCommand(sql, ketNoi, giaoDich))
                {
                    lenh.Parameters.Add("@Anh", SqlDbType.NVarChar, 255).Value = anh;
                    return (int)await lenh.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false) != 0;
                }
            }, cancellationToken);
        }

        private static async Task XacMinhQuyenAdminAsync(SqlConnection ketNoi, SqlTransaction giaoDich, int maAdmin,
            string vaiTroAdmin, CancellationToken token)
        {
            using (var lenh = new SqlCommand(SqlXacMinhAdmin, ketNoi, giaoDich))
            {
                lenh.Parameters.Add("@MaAdmin", SqlDbType.Int).Value = maAdmin;
                lenh.Parameters.Add("@Admin", SqlDbType.VarChar, 20).Value = vaiTroAdmin ?? string.Empty;
                if (await lenh.ExecuteScalarAsync(token).ConfigureAwait(false) == null)
                {
                    throw new UnauthorizedAccessException("Tài khoản hiện tại không còn quyền quản trị.");
                }
            }
        }

        private static async Task<T> TrongGiaoDichAsync<T>(int maAdmin, string vaiTroAdmin, Action kiemTraPhien,
            Func<SqlConnection, SqlTransaction, Task<T>> thaoTac, CancellationToken token)
        {
            using (SqlConnection ketNoi = KetNoi.TaoKetNoi())
            {
                await ketNoi.OpenAsync(token).ConfigureAwait(false);
                using (SqlTransaction giaoDich = ketNoi.BeginTransaction())
                {
                    await XacMinhQuyenAdminAsync(ketNoi, giaoDich, maAdmin, vaiTroAdmin, token).ConfigureAwait(false);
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

        private static TrangThaiLienKetBacSi DocTrangThaiLienKet(SqlDataReader reader, string vaiTroBacSi)
        {
            if (reader.IsDBNull(1))
            {
                return TrangThaiLienKetBacSi.ChuaLienKet;
            }

            if (reader.IsDBNull(9))
            {
                return TrangThaiLienKetBacSi.KhongTonTai;
            }

            if (reader.GetBoolean(13))
            {
                return TrangThaiLienKetBacSi.DaXoa;
            }

            if (!reader.GetBoolean(12))
            {
                return TrangThaiLienKetBacSi.BiKhoa;
            }

            return string.Equals(DocChuoi(reader, 11), vaiTroBacSi, StringComparison.Ordinal)
                ? TrangThaiLienKetBacSi.HoatDong
                : TrangThaiLienKetBacSi.SaiVaiTro;
        }
    }
}
