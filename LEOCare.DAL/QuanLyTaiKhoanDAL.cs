using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;
using LEOCare.Models;

namespace LEOCare.DAL
{
    public static class QuanLyTaiKhoanDAL
    {
        private const int DoDaiVaiTro = 20;
        public const int DoDaiTuKhoa = TaiKhoanDAL.DoDaiTenDangNhapToiDa;

        public enum ThaoTac
        {
            Them = 0,
            Sua = 1,
            DatLaiMatKhau = 2,
            DoiTrangThai = 3,
            XoaMem = 4
        }

        public enum KetQuaGhi
        {
            ThanhCong = 0,
            MatQuyen = 1,
            KhongTonTai = 2,
            DaThayDoi = 3,
            TrungTenDangNhap = 4,
            TuVoHieuHoa = 5,
            AdminCuoiCung = 6,
            LienKetKhongTuongThich = 7,
            DangBan = 8
        }

        // Khớp phép so sánh vai trò chính xác tại luồng đăng nhập Desktop.
        private const string DieuKienAdminHoatDong = @"
            DaXoa = 0 AND TrangThai = 1
            AND VaiTro COLLATE Latin1_General_100_BIN2 = @Admin
            AND DATALENGTH(VaiTro) = DATALENGTH(@Admin)";

        // Desktop chỉ quản lý tài khoản Admin/BacSi; tài khoản BenhNhan cũ vẫn được giữ trong DB.
        private const string DieuKienVaiTroHoTro = @"
            ((VaiTro COLLATE Latin1_General_100_BIN2 = @Admin AND DATALENGTH(VaiTro) = DATALENGTH(@Admin))
             OR (VaiTro COLLATE Latin1_General_100_BIN2 = @BacSi AND DATALENGTH(VaiTro) = DATALENGTH(@BacSi)))";

        private const string KiemTraQuyenDoc = @"
            SET NOCOUNT ON;
            IF NOT EXISTS (
                SELECT 1 FROM dbo.TaiKhoan WITH (HOLDLOCK)
                WHERE MaTaiKhoan = @NguoiThaoTac AND " + DieuKienAdminHoatDong + @"
            ) BEGIN SELECT CONVERT(bit, 0); RETURN; END;
            SELECT CONVERT(bit, 1);";

        public static Task<DanhSachTaiKhoanDTO> TaiAsync(int nguoiThaoTac, string admin, string bacSi,
            string tuKhoa, string vaiTro, bool? trangThai, CancellationToken token)
        {
            const string sql = KiemTraQuyenDoc + @"
                SELECT COUNT_BIG(*), COUNT_BIG(CASE WHEN TrangThai = 1 THEN 1 END)
                FROM dbo.TaiKhoan WITH (HOLDLOCK)
                WHERE DaXoa = 0
                  AND " + DieuKienVaiTroHoTro + @";

                SELECT MaTaiKhoan, TenDangNhap, VaiTro, TrangThai
                FROM dbo.TaiKhoan
                WHERE DaXoa = 0
                  AND " + DieuKienVaiTroHoTro + @"
                  AND (@Mau IS NULL OR TenDangNhap LIKE @Mau ESCAPE N'~')
                  AND (@VaiTro IS NULL OR (VaiTro COLLATE Latin1_General_100_BIN2 = @VaiTro
                                           AND DATALENGTH(VaiTro) = DATALENGTH(@VaiTro)))
                  AND (@TrangThai IS NULL OR TrangThai = @TrangThai)
                ORDER BY MaTaiKhoan ASC;";

            return DocAsync(sql, nguoiThaoTac, admin, bacSi, lenh =>
            {
                string mau = tuKhoa.Length == 0 ? null :
                    "%" + tuKhoa.Replace("~", "~~").Replace("%", "~%").Replace("_", "~_").Replace("[", "~[") + "%";
                lenh.Parameters.Add("@Mau", SqlDbType.NVarChar, DoDaiTuKhoa * 2 + 2).Value = (object)mau ?? DBNull.Value;
                lenh.Parameters.Add("@VaiTro", SqlDbType.VarChar, DoDaiVaiTro).Value = (object)vaiTro ?? DBNull.Value;
                lenh.Parameters.Add("@TrangThai", SqlDbType.Bit).Value = (object)trangThai ?? DBNull.Value;
            }, async reader =>
            {
                if (!await reader.ReadAsync(token).ConfigureAwait(false))
                {
                    throw new InvalidOperationException();
                }

                var ketQua = new DanhSachTaiKhoanDTO { TongSo = reader.GetInt64(0), DangHoatDong = reader.GetInt64(1) };
                await DocTapKetQuaTiepAsync(reader, token).ConfigureAwait(false);
                while (await reader.ReadAsync(token).ConfigureAwait(false))
                {
                    ketQua.DanhSach.Add(DocTaiKhoan(reader));
                }

                return ketQua;
            }, token);
        }

        public static Task<ChiTietTaiKhoanDTO> TaiChiTietAsync(int nguoiThaoTac, string admin, string bacSi,
            int ma, CancellationToken token)
        {
            const string sql = KiemTraQuyenDoc + @"
                SELECT MaTaiKhoan, TenDangNhap, VaiTro, TrangThai
                FROM dbo.TaiKhoan WITH (HOLDLOCK)
                WHERE MaTaiKhoan = @Ma AND DaXoa = 0
                  AND " + DieuKienVaiTroHoTro + @";

                SELECT CONVERT(bit, 1) AS LaBacSi, MaBacSi AS MaHoSo, HoTen
                FROM dbo.BacSi WHERE MaTaiKhoan = @Ma
                UNION ALL
                SELECT CONVERT(bit, 0), MaBenhNhan, HoTen
                FROM dbo.BenhNhan WHERE MaTaiKhoan = @Ma
                ORDER BY LaBacSi DESC, MaHoSo ASC;";

            return DocAsync<ChiTietTaiKhoanDTO>(sql, nguoiThaoTac, admin, bacSi,
                lenh => lenh.Parameters.Add("@Ma", SqlDbType.Int).Value = ma, async reader =>
                {
                    if (!await reader.ReadAsync(token).ConfigureAwait(false))
                    {
                        return null;
                    }

                    var chiTiet = new ChiTietTaiKhoanDTO { TaiKhoan = DocTaiKhoan(reader) };
                    await DocTapKetQuaTiepAsync(reader, token).ConfigureAwait(false);
                    while (await reader.ReadAsync(token).ConfigureAwait(false))
                    {
                        chiTiet.HoSoLienKet.Add(new HoSoLienKetTaiKhoanDTO
                        {
                            LaBacSi = reader.GetBoolean(0),
                            MaHoSo = reader.GetInt32(1),
                            HoTen = reader.GetString(2)
                        });
                    }

                    return chiTiet;
                }, token);
        }

        private static async Task<T> DocAsync<T>(string sql, int nguoiThaoTac, string admin, string bacSi,
            Action<SqlCommand> ganThamSo, Func<SqlDataReader, Task<T>> doc, CancellationToken token)
        {
            using (SqlConnection ketNoi = KetNoi.TaoKetNoi())
            {
                await ketNoi.OpenAsync(token).ConfigureAwait(false);
                using (SqlTransaction giaoDich = ketNoi.BeginTransaction())
                using (var lenh = new SqlCommand(sql, ketNoi, giaoDich))
                {
                    GanNguoiThaoTac(lenh, nguoiThaoTac, admin, bacSi);
                    ganThamSo(lenh);
                    T ketQua;
                    using (SqlDataReader reader = await lenh.ExecuteReaderAsync(token).ConfigureAwait(false))
                    {
                        if (!await reader.ReadAsync(token).ConfigureAwait(false))
                        {
                            throw new InvalidOperationException();
                        }

                        if (!reader.GetBoolean(0))
                        {
                            throw new UnauthorizedAccessException("Tài khoản hiện tại không còn quyền quản trị.");
                        }

                        await DocTapKetQuaTiepAsync(reader, token).ConfigureAwait(false);
                        ketQua = await doc(reader).ConfigureAwait(false);
                    }

                    token.ThrowIfCancellationRequested();
                    giaoDich.Commit();
                    return ketQua;
                }
            }
        }

        public static async Task<KetQuaGhi> GhiAsync(ThaoTac thaoTac, int nguoiThaoTac, string admin,
            string bacSi, string benhNhan, QuanLyTaiKhoanDTO banDau, string tenDangNhap, string vaiTro,
            string hash, string salt, Action truocCommit, CancellationToken token)
        {
            const string sql = @"
                SET NOCOUNT ON;
                DECLARE @KetQuaKhoa int, @TenCu varchar(50), @VaiTroCu varchar(20), @TrangThaiCu bit;
                EXEC @KetQuaKhoa = sys.sp_getapplock
                    @Resource = N'LEOCare.Desktop.QuanLyTaiKhoan.Ghi',
                    @LockMode = N'Exclusive', @LockOwner = N'Transaction', @LockTimeout = 5000;
                IF @KetQuaKhoa < 0 BEGIN SELECT 8; RETURN; END;

                IF NOT EXISTS (
                    SELECT 1 FROM dbo.TaiKhoan WITH (UPDLOCK, HOLDLOCK)
                    WHERE MaTaiKhoan = @NguoiThaoTac AND " + DieuKienAdminHoatDong + @"
                ) BEGIN SELECT 1; RETURN; END;

                IF @ThaoTac = 0
                BEGIN
                    IF EXISTS (SELECT 1 FROM dbo.TaiKhoan WITH (UPDLOCK, HOLDLOCK) WHERE TenDangNhap = @Ten)
                    BEGIN SELECT 4; RETURN; END;

                    INSERT INTO dbo.TaiKhoan (TenDangNhap, MatKhau, VaiTro, TrangThai, Salt, DaXoa)
                    VALUES (@Ten, @Hash, @VaiTro, 1, @Salt, 0);
                    SELECT 0;
                    RETURN;
                END;

                SELECT @TenCu = TenDangNhap, @VaiTroCu = VaiTro, @TrangThaiCu = TrangThai
                FROM dbo.TaiKhoan WITH (UPDLOCK, HOLDLOCK)
                WHERE MaTaiKhoan = @Ma AND DaXoa = 0;
                IF @@ROWCOUNT = 0 BEGIN SELECT 2; RETURN; END;

                IF NOT ((@VaiTroCu COLLATE Latin1_General_100_BIN2 = @Admin AND DATALENGTH(@VaiTroCu) = DATALENGTH(@Admin))
                        OR (@VaiTroCu COLLATE Latin1_General_100_BIN2 = @BacSi AND DATALENGTH(@VaiTroCu) = DATALENGTH(@BacSi)))
                BEGIN SELECT 2; RETURN; END;

                IF @TenCu COLLATE Latin1_General_100_BIN2 <> @TenBanDau OR DATALENGTH(@TenCu) <> DATALENGTH(@TenBanDau)
                   OR @VaiTroCu COLLATE Latin1_General_100_BIN2 <> @VaiTroBanDau
                   OR DATALENGTH(@VaiTroCu) <> DATALENGTH(@VaiTroBanDau) OR @TrangThaiCu <> @TrangThaiBanDau
                BEGIN SELECT 3; RETURN; END;

                IF @ThaoTac = 4 OR (@ThaoTac = 3 AND @TrangThaiCu = 1)
                   OR (@ThaoTac = 1 AND @VaiTro COLLATE Latin1_General_100_BIN2 <> @Admin)
                BEGIN
                    IF @Ma = @NguoiThaoTac BEGIN SELECT 5; RETURN; END;

                    IF @TrangThaiCu = 1 AND @VaiTroCu COLLATE Latin1_General_100_BIN2 = @Admin
                       AND DATALENGTH(@VaiTroCu) = DATALENGTH(@Admin)
                       AND NOT EXISTS (
                           SELECT 1 FROM dbo.TaiKhoan WITH (UPDLOCK, HOLDLOCK)
                           WHERE MaTaiKhoan <> @Ma AND " + DieuKienAdminHoatDong + @"
                       ) BEGIN SELECT 6; RETURN; END;
                END;

                IF @ThaoTac = 1
                BEGIN
                    IF (@VaiTroCu COLLATE Latin1_General_100_BIN2 <> @VaiTro OR DATALENGTH(@VaiTroCu) <> DATALENGTH(@VaiTro))
                       AND (
                            (@VaiTro COLLATE Latin1_General_100_BIN2 <> @BacSi AND EXISTS
                                (SELECT 1 FROM dbo.BacSi WITH (HOLDLOCK) WHERE MaTaiKhoan = @Ma))
                            OR (@VaiTro COLLATE Latin1_General_100_BIN2 <> @BenhNhan AND EXISTS
                                (SELECT 1 FROM dbo.BenhNhan WITH (HOLDLOCK) WHERE MaTaiKhoan = @Ma))
                       ) BEGIN SELECT 7; RETURN; END;

                    IF EXISTS (SELECT 1 FROM dbo.TaiKhoan WITH (UPDLOCK, HOLDLOCK) WHERE TenDangNhap = @Ten AND MaTaiKhoan <> @Ma)
                    BEGIN SELECT 4; RETURN; END;

                    UPDATE dbo.TaiKhoan SET TenDangNhap = @Ten, VaiTro = @VaiTro WHERE MaTaiKhoan = @Ma;
                END
                ELSE IF @ThaoTac = 2
                    UPDATE dbo.TaiKhoan SET MatKhau = @Hash, Salt = @Salt WHERE MaTaiKhoan = @Ma;
                ELSE IF @ThaoTac = 3
                    UPDATE dbo.TaiKhoan SET TrangThai = CASE WHEN @TrangThaiCu = 1 THEN 0 ELSE 1 END WHERE MaTaiKhoan = @Ma;
                ELSE IF @ThaoTac = 4
                    UPDATE dbo.TaiKhoan SET DaXoa = 1 WHERE MaTaiKhoan = @Ma;
                ELSE
                    THROW 50000, N'Thao tác không hợp lệ.', 1;

                SELECT 0;";

            using (SqlConnection ketNoi = KetNoi.TaoKetNoi())
            {
                await ketNoi.OpenAsync(token).ConfigureAwait(false);
                using (SqlTransaction giaoDich = ketNoi.BeginTransaction())
                using (var lenh = new SqlCommand(sql, ketNoi, giaoDich))
                {
                    GanNguoiThaoTac(lenh, nguoiThaoTac, admin, bacSi);
                    lenh.Parameters.Add("@ThaoTac", SqlDbType.Int).Value = (int)thaoTac;
                    lenh.Parameters.Add("@Ma", SqlDbType.Int).Value = (object)banDau?.MaTaiKhoan ?? DBNull.Value;
                    lenh.Parameters.Add("@TenBanDau", SqlDbType.VarChar, 50).Value = (object)banDau?.TenDangNhap ?? DBNull.Value;
                    lenh.Parameters.Add("@VaiTroBanDau", SqlDbType.VarChar, DoDaiVaiTro).Value = (object)banDau?.VaiTro ?? DBNull.Value;
                    lenh.Parameters.Add("@TrangThaiBanDau", SqlDbType.Bit).Value = (object)banDau?.TrangThai ?? DBNull.Value;
                    lenh.Parameters.Add("@Ten", SqlDbType.VarChar, 50).Value = (object)tenDangNhap ?? DBNull.Value;
                    lenh.Parameters.Add("@VaiTro", SqlDbType.VarChar, DoDaiVaiTro).Value = (object)vaiTro ?? DBNull.Value;
                    lenh.Parameters.Add("@BenhNhan", SqlDbType.VarChar, DoDaiVaiTro).Value = benhNhan;
                    lenh.Parameters.Add("@Hash", SqlDbType.VarChar, 255).Value = (object)hash ?? DBNull.Value;
                    lenh.Parameters.Add("@Salt", SqlDbType.VarChar, 64).Value = (object)salt ?? DBNull.Value;

                    object giaTri = await lenh.ExecuteScalarAsync(token).ConfigureAwait(false);
                    if (!(giaTri is int maKetQua))
                    {
                        throw new InvalidOperationException();
                    }

                    var ketQua = (KetQuaGhi)maKetQua;
                    if (ketQua == KetQuaGhi.ThanhCong)
                    {
                        truocCommit();
                        giaoDich.Commit();
                    }

                    return ketQua;
                }
            }
        }

        private static void GanNguoiThaoTac(SqlCommand lenh, int nguoiThaoTac, string admin, string bacSi)
        {
            lenh.Parameters.Add("@NguoiThaoTac", SqlDbType.Int).Value = nguoiThaoTac;
            lenh.Parameters.Add("@Admin", SqlDbType.VarChar, DoDaiVaiTro).Value = admin;
            lenh.Parameters.Add("@BacSi", SqlDbType.VarChar, DoDaiVaiTro).Value = bacSi;
        }

        private static QuanLyTaiKhoanDTO DocTaiKhoan(SqlDataReader reader)
        {
            return new QuanLyTaiKhoanDTO
            {
                MaTaiKhoan = reader.GetInt32(0),
                TenDangNhap = reader.GetString(1),
                VaiTro = reader.GetString(2),
                TrangThai = reader.GetBoolean(3)
            };
        }

        private static async Task DocTapKetQuaTiepAsync(SqlDataReader reader, CancellationToken token)
        {
            if (!await reader.NextResultAsync(token).ConfigureAwait(false))
            {
                throw new InvalidOperationException();
            }
        }
    }
}
