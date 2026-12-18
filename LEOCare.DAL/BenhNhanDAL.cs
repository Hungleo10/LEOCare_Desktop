using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;
using LEOCare.Models;

namespace LEOCare.DAL
{
    public static class BenhNhanDAL
    {
        public const int DoDaiHoTen = 100;
        public const int DoDaiGioiTinh = 10;
        public const int DoDaiEmail = 100;
        public const int DoDaiDienThoai = 15;
        public const int DoDaiDiaChi = 200;
        public const int DoDaiTuKhoa = 100;

        private const string SqlXacMinhAdmin = @"
            SELECT TOP (1) 1 FROM dbo.TaiKhoan WITH (HOLDLOCK)
            WHERE MaTaiKhoan = @MaAdmin AND TrangThai = 1 AND DaXoa = 0
              AND VaiTro COLLATE Latin1_General_100_BIN2 = @Admin
              AND DATALENGTH(VaiTro) = DATALENGTH(@Admin);";

        public enum KetQuaGhi
        {
            ThanhCong,
            KhongTonTai,
            LienKetDaThayDoi,
            TaiKhoanKhongHopLe,
            TaiKhoanDaGan,
            DangCoThaoTacKhac,
            CanXacNhanLienHe,
            EmailKhongBieuDienDuoc,
            ConLichHen,
            HoSoDaThayDoi
        }

        public sealed class PhanHoiLuu
        {
            public KetQuaGhi KetQua { get; internal set; }
            public string TrungDienThoai { get; internal set; }
            public string TrungEmail { get; internal set; }
        }

        private const string TruyVanHoSo = @"
                SELECT b.MaBenhNhan, b.MaTaiKhoan, b.HoTen, b.NgaySinh, b.GioiTinh, b.SoDienThoai, b.Email, b.DiaChi,
                       t.MaTaiKhoan, t.TenDangNhap, t.VaiTro, t.TrangThai, t.DaXoa
                FROM dbo.BenhNhan AS b
                LEFT JOIN dbo.TaiKhoan AS t ON t.MaTaiKhoan = b.MaTaiKhoan";

        public static Task<DanhSachBenhNhanDTO> TaiAsync(int maAdmin, string vaiTroAdmin,
            string tuKhoa, bool? daLienKet, string vaiTro, Action kiemTraPhien, CancellationToken token)
        {
            const string sql = @"
                SELECT COUNT_BIG(*), COUNT_BIG(MaTaiKhoan) FROM dbo.BenhNhan;" + TruyVanHoSo + @"
                WHERE (@LienKet IS NULL OR (@LienKet = 1 AND b.MaTaiKhoan IS NOT NULL)
                                         OR (@LienKet = 0 AND b.MaTaiKhoan IS NULL))
                  AND (@Mau IS NULL
                       OR LOWER(b.HoTen) LIKE LOWER(@Mau) ESCAPE N'~'
                       OR LOWER(b.SoDienThoai) LIKE LOWER(@Mau) ESCAPE N'~'
                       OR LOWER(b.Email) LIKE LOWER(@Mau) ESCAPE N'~')
                ORDER BY b.MaBenhNhan ASC;";

            return TrongGiaoDichAsync(maAdmin, vaiTroAdmin, kiemTraPhien, async (ketNoi, giaoDich) =>
            {
                var ketQua = new DanhSachBenhNhanDTO();
                using (var lenh = new SqlCommand(sql, ketNoi, giaoDich))
                {
                    lenh.Parameters.Add("@LienKet", SqlDbType.Bit).Value = (object)daLienKet ?? DBNull.Value;
                    lenh.Parameters.Add("@Mau", SqlDbType.NVarChar, DoDaiTuKhoa * 2 + 2).Value =
                        tuKhoa.Length == 0 ? (object)DBNull.Value :
                        "%" + tuKhoa.Replace("~", "~~").Replace("%", "~%").Replace("_", "~_").Replace("[", "~[") + "%";
                    using (SqlDataReader reader = await lenh.ExecuteReaderAsync(token).ConfigureAwait(false))
                    {
                        if (!await reader.ReadAsync(token).ConfigureAwait(false))
                        {
                            throw new InvalidOperationException("Thiếu kết quả đếm bệnh nhân.");
                        }

                        ketQua.TongSo = reader.GetInt64(0);
                        ketQua.DaLienKet = reader.GetInt64(1);
                        if (!await reader.NextResultAsync(token).ConfigureAwait(false))
                        {
                            throw new InvalidOperationException("Thiếu danh sách bệnh nhân.");
                        }

                        while (await reader.ReadAsync(token).ConfigureAwait(false))
                        {
                            ketQua.DanhSach.Add(DocHoSo(reader, vaiTro));
                        }
                    }
                }

                return ketQua;
            }, token);
        }

        public static Task<BenhNhanDTO> TaiChiTietAsync(int maAdmin, string vaiTroAdmin, int ma, string vaiTro,
            Action kiemTraPhien, CancellationToken token)
        {
            const string sql = TruyVanHoSo + "\nWHERE b.MaBenhNhan = @Ma;";
            return TrongGiaoDichAsync(maAdmin, vaiTroAdmin, kiemTraPhien, async (ketNoi, giaoDich) =>
            {
                using (var lenh = new SqlCommand(sql, ketNoi, giaoDich))
                {
                    lenh.Parameters.Add("@Ma", SqlDbType.Int).Value = ma;
                    using (SqlDataReader reader = await lenh.ExecuteReaderAsync(CommandBehavior.SingleRow, token).ConfigureAwait(false))
                    {
                        return await reader.ReadAsync(token).ConfigureAwait(false) ? DocHoSo(reader, vaiTro) : null;
                    }
                }
            }, token);
        }

        public static Task<List<TaiKhoanLienKetBenhNhanDTO>> TaiTaiKhoanChuaGanAsync(int maAdmin, string vaiTroAdmin,
            string vaiTro, Action kiemTraPhien, CancellationToken token)
        {
            const string sql = @"
                SELECT t.MaTaiKhoan, t.TenDangNhap FROM dbo.TaiKhoan AS t
                WHERE t.VaiTro COLLATE Latin1_General_100_BIN2 = @VaiTro
                  AND DATALENGTH(CONVERT(nvarchar(max), t.VaiTro)) = DATALENGTH(@VaiTro)
                  AND t.TrangThai = 1 AND t.DaXoa = 0
                  AND NOT EXISTS (SELECT 1 FROM dbo.BenhNhan AS b WHERE b.MaTaiKhoan = t.MaTaiKhoan)
                  AND NOT EXISTS (SELECT 1 FROM dbo.BacSi AS bs WHERE bs.MaTaiKhoan = t.MaTaiKhoan)
                ORDER BY t.TenDangNhap, t.MaTaiKhoan;";

            return TrongGiaoDichAsync(maAdmin, vaiTroAdmin, kiemTraPhien, async (ketNoi, giaoDich) =>
            {
                var ketQua = new List<TaiKhoanLienKetBenhNhanDTO>();
                using (var lenh = new SqlCommand(sql, ketNoi, giaoDich))
                {
                    lenh.Parameters.Add("@VaiTro", SqlDbType.NVarChar, 20).Value = vaiTro;
                    using (SqlDataReader reader = await lenh.ExecuteReaderAsync(token).ConfigureAwait(false))
                    {
                        while (await reader.ReadAsync(token).ConfigureAwait(false))
                        {
                            ketQua.Add(new TaiKhoanLienKetBenhNhanDTO
                            {
                                MaTaiKhoan = reader.GetInt32(0),
                                TenDangNhap = reader.GetString(1)
                            });
                        }
                    }
                }

                return ketQua;
            }, token);
        }

        public static async Task<PhanHoiLuu> LuuAsync(int maAdmin, string vaiTroAdmin,
            BenhNhanDTO hoSoBanDau, BenhNhanDTO hoSo, string vaiTro, string daXacNhanDienThoai,
            string daXacNhanEmail, Action truocCommit, CancellationToken token)
        {
            const string sql = @"
                SET NOCOUNT ON;
                DECLARE @KetQuaKhoa int, @TaiKhoanCu int;
                DECLARE @TrungDienThoai nvarchar(max) = N'', @TrungEmail nvarchar(max) = N'';
                DECLARE @EmailDaLuu TABLE (Email nvarchar(100));
                EXEC @KetQuaKhoa = sys.sp_getapplock
                    @Resource = N'LEOCare.Desktop.BenhNhan.Luu',
                    @LockMode = N'Exclusive', @LockOwner = N'Transaction', @LockTimeout = 5000;
                IF @KetQuaKhoa < 0 BEGIN SELECT 5; RETURN; END;

                IF @Ma IS NOT NULL
                BEGIN
                    SELECT @TaiKhoanCu = MaTaiKhoan FROM dbo.BenhNhan WITH (UPDLOCK, HOLDLOCK) WHERE MaBenhNhan = @Ma;
                    IF @@ROWCOUNT = 0 BEGIN SELECT 1; RETURN; END;
                    IF @TaiKhoanCu <> @TaiKhoanBanDau
                       OR (@TaiKhoanCu IS NULL AND @TaiKhoanBanDau IS NOT NULL)
                       OR (@TaiKhoanCu IS NOT NULL AND @TaiKhoanBanDau IS NULL)
                    BEGIN SELECT 2; RETURN; END;

                    -- So sánh NULL và chuỗi nguyên gốc, kể cả hoa/thường và khoảng trắng.
                    IF EXISTS (
                        SELECT NgaySinh,
                               CONVERT(varbinary(max), CONVERT(nvarchar(max), HoTen)),
                               CONVERT(varbinary(max), CONVERT(nvarchar(max), GioiTinh)),
                               CONVERT(varbinary(max), CONVERT(nvarchar(max), SoDienThoai)),
                               CONVERT(varbinary(max), CONVERT(nvarchar(max), Email)),
                               CONVERT(varbinary(max), CONVERT(nvarchar(max), DiaChi))
                        FROM dbo.BenhNhan WITH (UPDLOCK, HOLDLOCK)
                        WHERE MaBenhNhan = @Ma
                        EXCEPT
                        SELECT @NgaySinhBanDau,
                               CONVERT(varbinary(max), @HoTenBanDau),
                               CONVERT(varbinary(max), @GioiTinhBanDau),
                               CONVERT(varbinary(max), @DienThoaiBanDau),
                               CONVERT(varbinary(max), @EmailBanDau),
                               CONVERT(varbinary(max), @DiaChiBanDau)
                    ) BEGIN SELECT 9; RETURN; END;
                END;

                IF @TaiKhoan IS NOT NULL AND (@TaiKhoanCu IS NULL OR @TaiKhoanCu <> @TaiKhoan)
                BEGIN
                    -- Cùng khóa dòng TaiKhoan như luồng gán tài khoản bác sĩ.
                    IF NOT EXISTS (
                        SELECT 1 FROM dbo.TaiKhoan WITH (UPDLOCK, HOLDLOCK)
                        WHERE MaTaiKhoan = @TaiKhoan AND VaiTro COLLATE Latin1_General_100_BIN2 = @VaiTro
                          AND DATALENGTH(CONVERT(nvarchar(max), VaiTro)) = DATALENGTH(@VaiTro)
                          AND TrangThai = 1 AND DaXoa = 0
                    ) BEGIN SELECT 3; RETURN; END;

                    IF EXISTS (SELECT 1 FROM dbo.BenhNhan WITH (HOLDLOCK) WHERE MaTaiKhoan = @TaiKhoan)
                       OR EXISTS (SELECT 1 FROM dbo.BacSi WITH (HOLDLOCK) WHERE MaTaiKhoan = @TaiKhoan)
                    BEGIN SELECT 4; RETURN; END;
                END;

                IF @DienThoai IS NOT NULL
                    SET @TrungDienThoai = (SELECT N',' + CONVERT(nvarchar(12), MaBenhNhan)
                        FROM dbo.BenhNhan WITH (HOLDLOCK)
                        WHERE (@Ma IS NULL OR MaBenhNhan <> @Ma)
                          AND LTRIM(RTRIM(SoDienThoai)) = @DienThoai
                        ORDER BY MaBenhNhan FOR XML PATH(''), TYPE).value('.', 'nvarchar(max)');

                IF @Email IS NOT NULL
                    SET @TrungEmail = (SELECT N',' + CONVERT(nvarchar(12), MaBenhNhan)
                        FROM dbo.BenhNhan WITH (HOLDLOCK)
                        WHERE (@Ma IS NULL OR MaBenhNhan <> @Ma)
                          AND LOWER(LTRIM(RTRIM(Email))) = LOWER(@Email)
                        ORDER BY MaBenhNhan FOR XML PATH(''), TYPE).value('.', 'nvarchar(max)');

                IF (@TrungDienThoai <> N'' AND @TrungDienThoai <> @DaXacNhanDienThoai)
                   OR (@TrungEmail <> N'' AND @TrungEmail <> @DaXacNhanEmail)
                BEGIN SELECT 6, @TrungDienThoai, @TrungEmail; RETURN; END;

                -- Desktop chỉ tạo hồ sơ không liên kết tài khoản và không ghi đè MaTaiKhoan khi sửa hồ sơ.
                IF @Ma IS NULL
                    INSERT INTO dbo.BenhNhan (MaTaiKhoan, HoTen, NgaySinh, GioiTinh, SoDienThoai, Email, DiaChi)
                    OUTPUT INSERTED.Email INTO @EmailDaLuu
                    VALUES (NULL, @HoTen, @NgaySinh, @GioiTinh, @DienThoai, @Email, @DiaChi);
                ELSE
                    UPDATE dbo.BenhNhan SET HoTen = @HoTen, NgaySinh = @NgaySinh,
                        GioiTinh = @GioiTinh, SoDienThoai = @DienThoai, Email = @Email, DiaChi = @DiaChi
                    OUTPUT INSERTED.Email INTO @EmailDaLuu
                    WHERE MaBenhNhan = @Ma;

                IF EXISTS (SELECT 1 FROM @EmailDaLuu
                           WHERE DATALENGTH(Email) <> DATALENGTH(@Email)
                              OR CONVERT(varbinary(max), Email) <> CONVERT(varbinary(max), @Email))
                BEGIN SELECT 7; RETURN; END;

                SELECT 0;";

            using (SqlConnection ketNoi = KetNoi.TaoKetNoi())
            {
                await ketNoi.OpenAsync(token).ConfigureAwait(false);
                using (SqlTransaction giaoDich = ketNoi.BeginTransaction())
                using (var lenh = new SqlCommand(sql, ketNoi, giaoDich))
                {
                    await XacMinhQuyenAdminAsync(ketNoi, giaoDich, maAdmin, vaiTroAdmin, token).ConfigureAwait(false);
                    lenh.Parameters.Add("@Ma", SqlDbType.Int).Value = (object)hoSoBanDau?.MaBenhNhan ?? DBNull.Value;
                    lenh.Parameters.Add("@TaiKhoanBanDau", SqlDbType.Int).Value = (object)hoSoBanDau?.MaTaiKhoan ?? DBNull.Value;
                    lenh.Parameters.Add("@NgaySinhBanDau", SqlDbType.DateTime2).Value = (object)hoSoBanDau?.NgaySinh ?? DBNull.Value;
                    lenh.Parameters.Add("@HoTenBanDau", SqlDbType.NVarChar, -1).Value = (object)hoSoBanDau?.HoTen ?? DBNull.Value;
                    lenh.Parameters.Add("@GioiTinhBanDau", SqlDbType.NVarChar, -1).Value = (object)hoSoBanDau?.GioiTinh ?? DBNull.Value;
                    lenh.Parameters.Add("@DienThoaiBanDau", SqlDbType.NVarChar, -1).Value = (object)hoSoBanDau?.SoDienThoai ?? DBNull.Value;
                    lenh.Parameters.Add("@EmailBanDau", SqlDbType.NVarChar, -1).Value = (object)hoSoBanDau?.Email ?? DBNull.Value;
                    lenh.Parameters.Add("@DiaChiBanDau", SqlDbType.NVarChar, -1).Value = (object)hoSoBanDau?.DiaChi ?? DBNull.Value;
                    lenh.Parameters.Add("@TaiKhoan", SqlDbType.Int).Value = (object)hoSo.MaTaiKhoan ?? DBNull.Value;
                    lenh.Parameters.Add("@HoTen", SqlDbType.NVarChar, DoDaiHoTen).Value = hoSo.HoTen;
                    lenh.Parameters.Add("@NgaySinh", SqlDbType.Date).Value = (object)hoSo.NgaySinh ?? DBNull.Value;
                    lenh.Parameters.Add("@GioiTinh", SqlDbType.NVarChar, DoDaiGioiTinh).Value = (object)hoSo.GioiTinh ?? DBNull.Value;
                    lenh.Parameters.Add("@DienThoai", SqlDbType.VarChar, DoDaiDienThoai).Value = (object)hoSo.SoDienThoai ?? DBNull.Value;
                    // SQL chuyển Unicode sang VARCHAR theo collation của cột Email.
                    lenh.Parameters.Add("@Email", SqlDbType.NVarChar, DoDaiEmail).Value = (object)hoSo.Email ?? DBNull.Value;
                    lenh.Parameters.Add("@DiaChi", SqlDbType.NVarChar, DoDaiDiaChi).Value = (object)hoSo.DiaChi ?? DBNull.Value;
                    lenh.Parameters.Add("@VaiTro", SqlDbType.NVarChar, 20).Value = vaiTro;
                    lenh.Parameters.Add("@DaXacNhanDienThoai", SqlDbType.NVarChar, -1).Value = daXacNhanDienThoai ?? string.Empty;
                    lenh.Parameters.Add("@DaXacNhanEmail", SqlDbType.NVarChar, -1).Value = daXacNhanEmail ?? string.Empty;

                    var phanHoi = new PhanHoiLuu();
                    using (SqlDataReader reader = await lenh.ExecuteReaderAsync(token).ConfigureAwait(false))
                    {
                        if (!await reader.ReadAsync(token).ConfigureAwait(false))
                        {
                            throw new InvalidOperationException("Thiếu kết quả lưu hồ sơ bệnh nhân.");
                        }

                        phanHoi.KetQua = (KetQuaGhi)reader.GetInt32(0);
                        if (phanHoi.KetQua == KetQuaGhi.CanXacNhanLienHe)
                        {
                            phanHoi.TrungDienThoai = DocChuoi(reader, 1);
                            phanHoi.TrungEmail = DocChuoi(reader, 2);
                        }
                    }

                    if (phanHoi.KetQua == KetQuaGhi.ThanhCong)
                    {
                        truocCommit();
                        giaoDich.Commit();
                    }

                    return phanHoi;
                }
            }
        }

        public static async Task<KetQuaGhi> XoaAsync(int maAdmin, string vaiTroAdmin, int ma, Action truocCommit,
            CancellationToken token)
        {
            const string sql = @"
                SET NOCOUNT ON;
                IF NOT EXISTS (SELECT 1 FROM dbo.BenhNhan WITH (UPDLOCK, HOLDLOCK) WHERE MaBenhNhan = @Ma)
                BEGIN SELECT 1; RETURN; END;
                IF EXISTS (SELECT 1 FROM dbo.LichHen WITH (HOLDLOCK) WHERE MaBenhNhan = @Ma)
                BEGIN SELECT 8; RETURN; END;
                DELETE FROM dbo.BenhNhan WHERE MaBenhNhan = @Ma;
                SELECT 0;";

            using (SqlConnection ketNoi = KetNoi.TaoKetNoi())
            {
                await ketNoi.OpenAsync(token).ConfigureAwait(false);
                using (SqlTransaction giaoDich = ketNoi.BeginTransaction())
                using (var lenh = new SqlCommand(sql, ketNoi, giaoDich))
                {
                    await XacMinhQuyenAdminAsync(ketNoi, giaoDich, maAdmin, vaiTroAdmin, token).ConfigureAwait(false);
                    lenh.Parameters.Add("@Ma", SqlDbType.Int).Value = ma;
                    var ketQua = (KetQuaGhi)(int)await lenh.ExecuteScalarAsync(token).ConfigureAwait(false);
                    if (ketQua == KetQuaGhi.ThanhCong)
                    {
                        truocCommit();
                        giaoDich.Commit();
                    }

                    return ketQua;
                }
            }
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

        private static BenhNhanDTO DocHoSo(SqlDataReader reader, string vaiTro)
        {
            return new BenhNhanDTO
            {
                MaBenhNhan = reader.GetInt32(0),
                MaTaiKhoan = reader.IsDBNull(1) ? (int?)null : reader.GetInt32(1),
                HoTen = reader.GetString(2),
                NgaySinh = reader.IsDBNull(3) ? (DateTime?)null : reader.GetDateTime(3),
                GioiTinh = DocChuoi(reader, 4),
                SoDienThoai = DocChuoi(reader, 5),
                Email = DocChuoi(reader, 6),
                DiaChi = DocChuoi(reader, 7),
                TenDangNhap = DocChuoi(reader, 9),
                TrangThaiLienKet = DocTrangThai(reader, vaiTro)
            };
        }

        private static TrangThaiTaiKhoanBenhNhan DocTrangThai(SqlDataReader reader, string vaiTro)
        {
            if (reader.IsDBNull(1))
            {
                return TrangThaiTaiKhoanBenhNhan.ChuaLienKet;
            }

            if (reader.IsDBNull(8))
            {
                return TrangThaiTaiKhoanBenhNhan.KhongTonTai;
            }

            if (reader.GetBoolean(12))
            {
                return TrangThaiTaiKhoanBenhNhan.DaXoa;
            }

            if (!reader.GetBoolean(11))
            {
                return TrangThaiTaiKhoanBenhNhan.BiKhoa;
            }

            return string.Equals(DocChuoi(reader, 10), vaiTro, StringComparison.Ordinal)
                ? TrangThaiTaiKhoanBenhNhan.HoatDong : TrangThaiTaiKhoanBenhNhan.SaiVaiTro;
        }

        private static string DocChuoi(SqlDataReader reader, int cot)
        {
            return reader.IsDBNull(cot) ? null : reader.GetString(cot);
        }
    }
}
