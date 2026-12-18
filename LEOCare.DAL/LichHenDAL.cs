using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using LEOCare.Models;

namespace LEOCare.DAL
{
    public static class LichHenDAL
    {
        public const int DoDaiLyDo = 500;
        public const int DoDaiGhiChu = 1000;
        public const int DoDaiTuKhoa = 100;
        public const int DoDaiTrangThai = 30;
        public static readonly TimeSpan ThoiLuongKham = TimeSpan.FromMinutes(30);

        public enum ThaoTac
        {
            Them = 0,
            Sua = 1,
            DoiTrangThai = 2
        }

        // Mã kết quả trả về từ SQL phải khớp đúng giá trị với enum này.
        public enum KetQuaGhi
        {
            ThanhCong = 0,
            KhongTonTai = 1,
            DaThayDoi = 2,
            BenhNhanKhongHopLe = 3,
            BacSiKhongHopLe = 4,
            BacSiNgungLamViec = 5,
            BacSiKhongCoCa = 6,
            NgoaiGioLamViec = 7,
            // Mã 8 trước đây dành cho khung giờ đã hủy; đã bỏ vì lịch hủy không còn chặn khung giờ.
            TrungLichBacSi = 9,
            TrungLichBenhNhan = 10,
            QuaKhu = 11,
            TrangThaiKhongHopLe = 12,
            CoPhieuKham = 13,
            DangBan = 14
        }

        private const string CotHienThi = @"
            h.MaLichHen, h.MaBacSi, h.MaBenhNhan, h.NgayKham, h.GioKham, h.LyDoKham, h.GhiChu,
            h.TrangThai, h.NgayTao, bn.HoTen, bn.SoDienThoai, bs.HoTen, c.TenChuyenKhoa, bs.TrangThaiLamViec";

        private const string BangHienThi = @"
            FROM dbo.LichHen AS h
            INNER JOIN dbo.BenhNhan AS bn ON bn.MaBenhNhan = h.MaBenhNhan
            INNER JOIN dbo.BacSi AS bs ON bs.MaBacSi = h.MaBacSi
            LEFT JOIN dbo.ChuyenKhoa AS c ON c.MaChuyenKhoa = bs.MaChuyenKhoa";

        public static Task<DanhSachLichHenDTO> TaiAsync(int maAdmin, string vaiTroAdmin, string tuKhoa,
            DateTime? tuNgay, DateTime? denNgay, int? maBacSi, string trangThai,
            Action kiemTraPhien, CancellationToken token)
        {
            const string sql = @"
                SELECT COUNT_BIG(*),
                       COUNT_BIG(CASE WHEN TrangThai = @ChoXacNhan THEN 1 END),
                       COUNT_BIG(CASE WHEN TrangThai = @DaXacNhan THEN 1 END),
                       COUNT_BIG(CASE WHEN TrangThai = @HoanThanh THEN 1 END),
                       COUNT_BIG(CASE WHEN TrangThai = @DaHuy THEN 1 END)
                FROM dbo.LichHen;

                SELECT " + CotHienThi + BangHienThi + @"
                WHERE (@TuNgay IS NULL OR h.NgayKham >= @TuNgay)
                  AND (@DenNgay IS NULL OR h.NgayKham <= @DenNgay)
                  AND (@BacSi IS NULL OR h.MaBacSi = @BacSi)
                  AND (@TrangThai IS NULL OR h.TrangThai = @TrangThai)
                  AND (@Mau IS NULL
                       OR LOWER(bn.HoTen) LIKE LOWER(@Mau) ESCAPE N'~'
                       OR LOWER(bn.SoDienThoai) LIKE LOWER(@Mau) ESCAPE N'~'
                       OR LOWER(bs.HoTen) LIKE LOWER(@Mau) ESCAPE N'~')
                ORDER BY h.NgayKham ASC, h.GioKham ASC, h.MaLichHen ASC;

                SELECT b.MaBacSi, b.HoTen, b.MaChuyenKhoa, c.TenChuyenKhoa, b.TrangThaiLamViec
                FROM dbo.BacSi AS b
                LEFT JOIN dbo.ChuyenKhoa AS c ON c.MaChuyenKhoa = b.MaChuyenKhoa
                ORDER BY b.HoTen, b.MaBacSi;

                SELECT bn.MaBenhNhan, bn.HoTen, bn.SoDienThoai
                FROM dbo.BenhNhan AS bn
                ORDER BY bn.HoTen, bn.MaBenhNhan;";

            return TrongGiaoDichAsync(maAdmin, vaiTroAdmin, kiemTraPhien, async (ketNoi, giaoDich) =>
            {
                using (var lenh = new SqlCommand(sql, ketNoi, giaoDich))
                {
                    string mau = tuKhoa.Length == 0 ? null : "%" +
                        tuKhoa.Replace("~", "~~").Replace("%", "~%").Replace("_", "~_").Replace("[", "~[") + "%";
                    lenh.Parameters.Add("@Mau", SqlDbType.NVarChar, 2 * DoDaiTuKhoa + 2).Value = (object)mau ?? DBNull.Value;
                    lenh.Parameters.Add("@TuNgay", SqlDbType.Date).Value = (object)tuNgay?.Date ?? DBNull.Value;
                    lenh.Parameters.Add("@DenNgay", SqlDbType.Date).Value = (object)denNgay?.Date ?? DBNull.Value;
                    lenh.Parameters.Add("@BacSi", SqlDbType.Int).Value = (object)maBacSi ?? DBNull.Value;
                    lenh.Parameters.Add("@TrangThai", SqlDbType.NVarChar, DoDaiTrangThai).Value = (object)trangThai ?? DBNull.Value;
                    lenh.Parameters.Add("@ChoXacNhan", SqlDbType.NVarChar, DoDaiTrangThai).Value = TrangThaiLichHen.ChoXacNhan;
                    lenh.Parameters.Add("@DaXacNhan", SqlDbType.NVarChar, DoDaiTrangThai).Value = TrangThaiLichHen.DaXacNhan;
                    lenh.Parameters.Add("@HoanThanh", SqlDbType.NVarChar, DoDaiTrangThai).Value = TrangThaiLichHen.HoanThanh;
                    lenh.Parameters.Add("@DaHuy", SqlDbType.NVarChar, DoDaiTrangThai).Value = TrangThaiLichHen.DaHuy;
                    using (SqlDataReader reader = await lenh.ExecuteReaderAsync(token).ConfigureAwait(false))
                    {
                        if (!await reader.ReadAsync(token).ConfigureAwait(false))
                        {
                            throw new InvalidOperationException();
                        }

                        var ketQua = new DanhSachLichHenDTO
                        {
                            TongSo = reader.GetInt64(0),
                            ChoXacNhan = reader.GetInt64(1),
                            DaXacNhan = reader.GetInt64(2),
                            HoanThanh = reader.GetInt64(3),
                            DaHuy = reader.GetInt64(4)
                        };
                        await TapTiepTheoAsync(reader, token).ConfigureAwait(false);
                        while (await reader.ReadAsync(token).ConfigureAwait(false))
                        {
                            ketQua.DanhSach.Add(DocHienThi(reader));
                        }

                        await TapTiepTheoAsync(reader, token).ConfigureAwait(false);
                        while (await reader.ReadAsync(token).ConfigureAwait(false))
                        {
                            ketQua.BacSi.Add(new BacSiChonLichHenDTO
                            {
                                MaBacSi = reader.GetInt32(0),
                                HoTen = reader.GetString(1),
                                MaChuyenKhoa = reader.GetInt32(2),
                                TenChuyenKhoa = DocChuoi(reader, 3),
                                DangLamViec = reader.GetBoolean(4)
                            });
                        }

                        await TapTiepTheoAsync(reader, token).ConfigureAwait(false);
                        while (await reader.ReadAsync(token).ConfigureAwait(false))
                        {
                            ketQua.BenhNhan.Add(new BenhNhanChonLichHenDTO
                            {
                                MaBenhNhan = reader.GetInt32(0),
                                HoTen = reader.GetString(1),
                                SoDienThoai = DocChuoi(reader, 2)
                            });
                        }

                        return ketQua;
                    }
                }
            }, token);
        }

        public static Task<LichHenHienThiDTO> TaiChiTietAsync(int maAdmin, string vaiTroAdmin, int maLichHen,
            Action kiemTraPhien, CancellationToken token)
        {
            string sql = "SELECT " + CotHienThi + BangHienThi + " WHERE h.MaLichHen = @Ma;";
            return TrongGiaoDichAsync(maAdmin, vaiTroAdmin, kiemTraPhien, async (ketNoi, giaoDich) =>
            {
                using (var lenh = new SqlCommand(sql, ketNoi, giaoDich))
                {
                    lenh.Parameters.Add("@Ma", SqlDbType.Int).Value = maLichHen;
                    using (SqlDataReader reader = await lenh.ExecuteReaderAsync(CommandBehavior.SingleRow, token).ConfigureAwait(false))
                    {
                        return await reader.ReadAsync(token).ConfigureAwait(false) ? DocHienThi(reader) : null;
                    }
                }
            }, token);
        }

        public static Task<KhungGioKhaDungDTO> TaiKhungGioKhaDungAsync(int maAdmin, string vaiTroAdmin, int maBacSi,
            DateTime ngayKham, int maBenhNhan, int? maLichHenBoQua, Action kiemTraPhien, CancellationToken token)
        {
            const string sql = @"
                SELECT DATEADD(hour, 7, CAST(SYSUTCDATETIME() AS datetime)) AS BayGio;

                SELECT GioBatDau, GioKetThuc
                FROM dbo.LichLamViec
                WHERE MaBacSi = @BacSi AND NgayLam = @Ngay
                ORDER BY GioBatDau;

                SELECT GioKham
                FROM dbo.LichHen
                WHERE NgayKham = @Ngay
                  AND (@MaLichHenBoQua IS NULL OR MaLichHen <> @MaLichHenBoQua)
                  AND TrangThai COLLATE Latin1_General_100_BIN2 <> @DaHuy
                  AND (MaBacSi = @BacSi OR (@BenhNhan > 0 AND MaBenhNhan = @BenhNhan));";

            return TrongGiaoDichAsync(maAdmin, vaiTroAdmin, kiemTraPhien, async (ketNoi, giaoDich) =>
            {
                using (var lenh = new SqlCommand(sql, ketNoi, giaoDich))
                {
                    lenh.Parameters.Add("@BacSi", SqlDbType.Int).Value = maBacSi;
                    lenh.Parameters.Add("@Ngay", SqlDbType.Date).Value = ngayKham.Date;
                    lenh.Parameters.Add("@BenhNhan", SqlDbType.Int).Value = maBenhNhan;
                    lenh.Parameters.Add("@MaLichHenBoQua", SqlDbType.Int).Value = (object)maLichHenBoQua ?? DBNull.Value;
                    lenh.Parameters.Add("@DaHuy", SqlDbType.NVarChar, DoDaiTrangThai).Value = TrangThaiLichHen.DaHuy;
                    using (SqlDataReader reader = await lenh.ExecuteReaderAsync(token).ConfigureAwait(false))
                    {
                        if (!await reader.ReadAsync(token).ConfigureAwait(false))
                        {
                            throw new InvalidOperationException();
                        }

                        DateTime bayGio = reader.GetDateTime(0);
                        var ketQua = new KhungGioKhaDungDTO();
                        await TapTiepTheoAsync(reader, token).ConfigureAwait(false);
                        var caLamViec = new List<(TimeSpan BatDau, TimeSpan KetThuc)>();
                        while (await reader.ReadAsync(token).ConfigureAwait(false))
                        {
                            caLamViec.Add((reader.GetTimeSpan(0), reader.GetTimeSpan(1)));
                        }

                        await TapTiepTheoAsync(reader, token).ConfigureAwait(false);
                        var gioDangChiem = new List<TimeSpan>();
                        while (await reader.ReadAsync(token).ConfigureAwait(false))
                        {
                            gioDangChiem.Add(reader.GetTimeSpan(0));
                        }

                        ketQua.CoLichLamViec = caLamViec.Count > 0;
                        if (ketQua.CoLichLamViec)
                        {
                            var khung = new SortedSet<TimeSpan>();
                            foreach (var ca in caLamViec)
                            {
                                for (TimeSpan gio = ca.BatDau; gio + ThoiLuongKham <= ca.KetThuc; gio += ThoiLuongKham)
                                {
                                    // Khung đang diễn ra vẫn khả dụng; khung đã kết thúc (kể cả đúng lúc hiện tại) bị loại.
                                    // Lịch đã hủy không nằm trong gioDangChiem nên khung giờ của lịch hủy được giải phóng.
                                    if (ngayKham.Date.Add(gio + ThoiLuongKham) <= bayGio)
                                    {
                                        continue;
                                    }

                                    bool trung = false;
                                    foreach (TimeSpan gioKhac in gioDangChiem)
                                    {
                                        if (gioKhac < gio + ThoiLuongKham && gioKhac + ThoiLuongKham > gio)
                                        {
                                            trung = true;
                                            break;
                                        }
                                    }

                                    if (!trung)
                                    {
                                        khung.Add(gio);
                                    }
                                }
                            }

                            ketQua.KhungGio.AddRange(khung);
                        }

                        return ketQua;
                    }
                }
            }, token);
        }

        public static Task<KetQuaGhi> ThemAsync(int maAdmin, string vaiTroAdmin, LichHenDTO duLieu,
            Action kiemTraPhien, CancellationToken token)
        {
            if (duLieu == null)
            {
                throw new ArgumentNullException(nameof(duLieu));
            }

            return GhiAsync(ThaoTac.Them, maAdmin, vaiTroAdmin, null, duLieu, null, kiemTraPhien, token);
        }

        public static Task<KetQuaGhi> SuaAsync(int maAdmin, string vaiTroAdmin, LichHenDTO banGoc, LichHenDTO duLieu,
            Action kiemTraPhien, CancellationToken token)
        {
            if (banGoc == null)
            {
                throw new ArgumentNullException(nameof(banGoc));
            }

            if (duLieu == null)
            {
                throw new ArgumentNullException(nameof(duLieu));
            }

            return GhiAsync(ThaoTac.Sua, maAdmin, vaiTroAdmin, banGoc, duLieu, null, kiemTraPhien, token);
        }

        public static Task<KetQuaGhi> DoiTrangThaiAsync(int maAdmin, string vaiTroAdmin, LichHenDTO banGoc,
            string trangThaiMoi, Action kiemTraPhien, CancellationToken token)
        {
            if (banGoc == null)
            {
                throw new ArgumentNullException(nameof(banGoc));
            }

            return GhiAsync(ThaoTac.DoiTrangThai, maAdmin, vaiTroAdmin, banGoc, banGoc, trangThaiMoi, kiemTraPhien, token);
        }

        private static Task<KetQuaGhi> GhiAsync(ThaoTac thaoTac, int maAdmin, string vaiTroAdmin,
            LichHenDTO banGoc, LichHenDTO duLieu, string trangThaiMoi, Action kiemTraPhien, CancellationToken token)
        {
            LichHenDTO dich = duLieu;
            return TrongGiaoDichAsync(maAdmin, vaiTroAdmin, kiemTraPhien, async (ketNoi, giaoDich) =>
            {
                // Cùng khóa ứng dụng (MaBacSi, Ngay) với luồng sửa ca làm việc và các lượt ghi lịch hẹn khác.
                var phamViBacSi = new List<(int MaBacSi, DateTime Ngay)>();
                var phamViBenhNhan = new List<(int MaBenhNhan, DateTime Ngay)>();
                if (banGoc != null)
                {
                    phamViBacSi.Add((banGoc.MaBacSi, banGoc.NgayKham));
                    phamViBenhNhan.Add((banGoc.MaBenhNhan, banGoc.NgayKham));
                }

                if (dich != null)
                {
                    phamViBacSi.Add((dich.MaBacSi, dich.NgayKham));
                    phamViBenhNhan.Add((dich.MaBenhNhan, dich.NgayKham));
                }

                if (phamViBacSi.Count > 0 &&
                    !await KhoaLichBacSiDAL.LayAsync(ketNoi, giaoDich, phamViBacSi, token).ConfigureAwait(false))
                {
                    // Chưa commit: khi thoát khỏi using, transaction sẽ rollback và nhả khóa.
                    return KetQuaGhi.DangBan;
                }

                // Khóa theo (bệnh nhân, ngày) để tuần tự hóa kiểm tra chồng lấn của cùng bệnh nhân
                // kể cả khi hai lịch thuộc hai bác sĩ khác nhau.
                if (!await KhoaLichBenhNhanAsync(ketNoi, giaoDich, phamViBenhNhan, token).ConfigureAwait(false))
                {
                    return KetQuaGhi.DangBan;
                }

                kiemTraPhien();
                return await GhiTrongGiaoDichAsync(ketNoi, giaoDich, thaoTac, banGoc, duLieu, trangThaiMoi, token)
                    .ConfigureAwait(false);
            }, token, ketQua => ketQua == KetQuaGhi.ThanhCong);
        }

        private static async Task<bool> KhoaLichBenhNhanAsync(SqlConnection ketNoi, SqlTransaction giaoDich,
            IEnumerable<(int MaBenhNhan, DateTime Ngay)> phamVi, CancellationToken token)
        {
            const string sql = @"
                DECLARE @KetQua int;
                EXEC @KetQua = sys.sp_getapplock @Resource = @TenKhoa, @LockMode = N'Exclusive',
                    @LockOwner = N'Transaction', @LockTimeout = 5000, @DbPrincipal = N'public';
                SELECT @KetQua;";
            using (var lenh = new SqlCommand(sql, ketNoi, giaoDich))
            {
                SqlParameter tenKhoa = lenh.Parameters.Add("@TenKhoa", SqlDbType.NVarChar, 255);
                var cacKhoa = phamVi.Where(muc => muc.MaBenhNhan > 0)
                    .Select(muc => (MaBenhNhan: muc.MaBenhNhan, Ngay: muc.Ngay.Date))
                    .Distinct().OrderBy(muc => muc.MaBenhNhan).ThenBy(muc => muc.Ngay);
                foreach (var muc in cacKhoa)
                {
                    tenKhoa.Value = "LEOCare.Desktop.LichBenhNhan:" + muc.MaBenhNhan.ToString(CultureInfo.InvariantCulture) +
                        ":" + muc.Ngay.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
                    object ketQua = await lenh.ExecuteScalarAsync(token).ConfigureAwait(false);
                    token.ThrowIfCancellationRequested();
                    if (!(ketQua is int maKetQua) || maKetQua < 0)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        private static async Task<KetQuaGhi> GhiTrongGiaoDichAsync(SqlConnection ketNoi, SqlTransaction giaoDich,
            ThaoTac thaoTac, LichHenDTO banGoc, LichHenDTO duLieu, string trangThaiMoi, CancellationToken token)
        {
            const string sql = @"
                SET NOCOUNT ON;
                DECLARE @BayGio datetime = DATEADD(hour, 7, CAST(SYSUTCDATETIME() AS datetime));
                DECLARE @HieuLuc bit = 0;
                DECLARE @BacSiDangLamViec bit = NULL;
                DECLARE @GioKetThucKham time(7);
                DECLARE @BacSiCu int, @NgayCu date, @GioCu time(7), @TrangThaiCu nvarchar(30);

                IF @ThaoTac = 0
                BEGIN
                    SET @HieuLuc = 1;
                END
                ELSE
                BEGIN
                    IF NOT EXISTS (SELECT 1 FROM dbo.LichHen WITH (UPDLOCK, HOLDLOCK) WHERE MaLichHen = @Ma)
                    BEGIN
                        SELECT 1; RETURN;
                    END;

                    SELECT @BacSiCu = MaBacSi, @NgayCu = NgayKham, @GioCu = GioKham, @TrangThaiCu = TrangThai
                    FROM dbo.LichHen WITH (UPDLOCK, HOLDLOCK)
                    WHERE MaLichHen = @Ma;

                    -- So khớp nguyên trạng bản gốc (kể cả NULL, hoa/thường, khoảng trắng) để phát hiện thay đổi đồng thời.
                    IF EXISTS (
                        SELECT MaBacSi, MaBenhNhan, NgayKham, GioKham,
                               CONVERT(varbinary(max), CONVERT(nvarchar(max), LyDoKham)),
                               CONVERT(varbinary(max), CONVERT(nvarchar(max), GhiChu)),
                               CONVERT(varbinary(max), CONVERT(nvarchar(max), TrangThai))
                        FROM dbo.LichHen
                        WHERE MaLichHen = @Ma
                        EXCEPT
                        SELECT @BacSiBanDau, @BenhNhanBanDau, @NgayBanDau, @GioBanDau,
                               CONVERT(varbinary(max), @LyDoBanDau),
                               CONVERT(varbinary(max), @GhiChuBanDau),
                               CONVERT(varbinary(max), @TrangThaiBanDau)
                    )
                    BEGIN
                        SELECT 2; RETURN;
                    END;

                    IF @ThaoTac = 1
                    BEGIN
                        -- Lịch đã có phiếu khám thì không được sửa, bất kể trạng thái hiện tại của lịch hẹn.
                        IF EXISTS (SELECT 1 FROM dbo.PhieuKham WITH (HOLDLOCK) WHERE MaLichHen = @Ma)
                        BEGIN
                            SELECT 13; RETURN;
                        END;
                        IF NOT (
                            (@TrangThaiCu COLLATE Latin1_General_100_BIN2 = @ChoXacNhan)
                            OR (@TrangThaiCu COLLATE Latin1_General_100_BIN2 = @DaXacNhan)
                        )
                        BEGIN
                            SELECT 12; RETURN;
                        END;
                        SET @HieuLuc = 1;
                    END
                    ELSE IF @ThaoTac = 2
                    BEGIN
                        -- Admin chỉ được xác nhận (Chờ xác nhận -> Đã xác nhận) hoặc hủy lịch;
                        -- không được tự chuyển sang Hoàn thành (thuộc luồng bác sĩ lập phiếu khám).
                        IF NOT (
                            (@TrangThaiCu COLLATE Latin1_General_100_BIN2 = @ChoXacNhan AND
                                ((@TrangThai COLLATE Latin1_General_100_BIN2 = @DaXacNhan)
                                 OR (@TrangThai COLLATE Latin1_General_100_BIN2 = @DaHuy)))
                            OR (@TrangThaiCu COLLATE Latin1_General_100_BIN2 = @DaXacNhan AND
                                (@TrangThai COLLATE Latin1_General_100_BIN2 = @DaHuy))
                        )
                        BEGIN
                            SELECT 12; RETURN;
                        END;
                        IF @TrangThai COLLATE Latin1_General_100_BIN2 = @DaXacNhan
                            SET @HieuLuc = 1;
                    END
                    ELSE
                    BEGIN
                        ;THROW 50000, N'Thao tác không hợp lệ.', 1;
                    END;
                END;

                -- Các ràng buộc chỉ áp dụng khi trạng thái đích còn hiệu lực (Chờ xác nhận / Đã xác nhận).
                IF @HieuLuc = 1
                BEGIN
                    -- Khung giờ phải chưa kết thúc tại thời điểm ghi (giờ Việt Nam, UTC+7);
                    -- khung đang diễn ra vẫn hợp lệ, khung kết thúc đúng lúc hiện tại bị từ chối.
                    IF DATEADD(MINUTE, 30, CAST(@Ngay AS datetime) + CAST(@Gio AS datetime)) <= @BayGio
                    BEGIN
                        SELECT 11; RETURN;
                    END;
                    IF @ThaoTac = 1 AND
                       DATEADD(MINUTE, 30, CAST(@NgayCu AS datetime) + CAST(@GioCu AS datetime)) <= @BayGio
                    BEGIN
                        SELECT 11; RETURN;
                    END;
                    IF NOT EXISTS (SELECT 1 FROM dbo.BenhNhan WITH (HOLDLOCK) WHERE MaBenhNhan = @BenhNhan)
                    BEGIN
                        SELECT 3; RETURN;
                    END;
                    SELECT @BacSiDangLamViec = TrangThaiLamViec FROM dbo.BacSi WITH (HOLDLOCK) WHERE MaBacSi = @BacSi;
                    IF @@ROWCOUNT = 0
                    BEGIN
                        SELECT 4; RETURN;
                    END;
                    -- Khi xác nhận lịch (ThaoTac = 2, trạng thái đích Đã xác nhận) cũng phải kiểm tra bác sĩ còn làm việc.
                    IF @BacSiDangLamViec = 0 AND (@ThaoTac = 0 OR @BacSi <> @BacSiBanDau OR @ThaoTac = 2)
                    BEGIN
                        SELECT 5; RETURN;
                    END;

                    -- Bác sĩ phải có lịch làm việc trong ngày khám.
                    IF NOT EXISTS (
                        SELECT 1 FROM dbo.LichLamViec WITH (HOLDLOCK)
                        WHERE MaBacSi = @BacSi AND NgayLam = @Ngay
                    )
                    BEGIN
                        SELECT 6; RETURN;
                    END;

                    -- Giờ khám phải nằm đúng lưới 30 phút tính từ giờ bắt đầu ca và kết thúc không quá giờ kết thúc ca.
                    IF NOT EXISTS (
                        SELECT 1 FROM dbo.LichLamViec WITH (HOLDLOCK)
                        WHERE MaBacSi = @BacSi AND NgayLam = @Ngay
                          AND @Gio >= GioBatDau
                          AND DATEDIFF(MINUTE, GioBatDau, @Gio) % 30 = 0
                          AND (CASE WHEN DATEDIFF(MINUTE, GioBatDau, @Gio) >= 0
                                    THEN DATEADD(MINUTE, DATEDIFF(MINUTE, GioBatDau, @Gio), GioBatDau) END) = @Gio
                          AND DATEADD(MINUTE, 30, CAST(@Gio AS datetime2)) <= CAST(GioKetThuc AS datetime2)
                    )
                    BEGIN
                        SELECT 7; RETURN;
                    END;

                    SET @GioKetThucKham = DATEADD(MINUTE, 30, @Gio);

                    -- Lịch đã hủy không chiếm khung giờ nhưng bản ghi lịch sử vẫn được giữ nguyên.
                    -- Chồng lấn khung 30 phút với lịch chưa hủy của cùng bác sĩ.
                    IF EXISTS (
                        SELECT 1 FROM dbo.LichHen WITH (HOLDLOCK)
                        WHERE MaBacSi = @BacSi AND NgayKham = @Ngay
                          AND (@Ma IS NULL OR MaLichHen <> @Ma)
                          AND TrangThai COLLATE Latin1_General_100_BIN2 <> @DaHuy
                          AND GioKham < @GioKetThucKham
                          AND DATEADD(MINUTE, 30, CAST(GioKham AS datetime2)) > CAST(@Gio AS datetime2)
                    )
                    BEGIN
                        SELECT 9; RETURN;
                    END;

                    -- Chồng lấn khung 30 phút với lịch chưa hủy của cùng bệnh nhân (kể cả bác sĩ khác).
                    IF EXISTS (
                        SELECT 1 FROM dbo.LichHen WITH (HOLDLOCK)
                        WHERE MaBenhNhan = @BenhNhan AND NgayKham = @Ngay
                          AND (@Ma IS NULL OR MaLichHen <> @Ma)
                          AND TrangThai COLLATE Latin1_General_100_BIN2 <> @DaHuy
                          AND GioKham < @GioKetThucKham
                          AND DATEADD(MINUTE, 30, CAST(GioKham AS datetime2)) > CAST(@Gio AS datetime2)
                    )
                    BEGIN
                        SELECT 10; RETURN;
                    END;
                END;

                IF @ThaoTac = 0
                BEGIN
                    INSERT INTO dbo.LichHen (MaBacSi, MaBenhNhan, NgayKham, GioKham, LyDoKham, GhiChu, TrangThai, NgayTao)
                    VALUES (@BacSi, @BenhNhan, @Ngay, @Gio, @LyDo, @GhiChu, @ChoXacNhan, SYSUTCDATETIME());
                END
                ELSE IF @ThaoTac = 1
                BEGIN
                    UPDATE dbo.LichHen
                    SET MaBacSi = @BacSi, MaBenhNhan = @BenhNhan, NgayKham = @Ngay, GioKham = @Gio,
                        LyDoKham = @LyDo, GhiChu = @GhiChu,
                        TrangThai = CASE
                            WHEN (@TrangThaiCu COLLATE Latin1_General_100_BIN2 = @DaXacNhan)
                                 AND (@BacSi <> @BacSiCu OR @Ngay <> @NgayCu OR @Gio <> @GioCu)
                            THEN @ChoXacNhan
                            ELSE TrangThai
                        END
                    WHERE MaLichHen = @Ma;
                END
                ELSE IF @ThaoTac = 2
                BEGIN
                    UPDATE dbo.LichHen SET TrangThai = @TrangThai WHERE MaLichHen = @Ma;
                END;

                SELECT 0;";

            using (var lenh = new SqlCommand(sql, ketNoi, giaoDich))
            {
                lenh.Parameters.Add("@ThaoTac", SqlDbType.Int).Value = (int)thaoTac;
                lenh.Parameters.Add("@Ma", SqlDbType.Int).Value = GiaTri((object)banGoc?.MaLichHen);
                lenh.Parameters.Add("@BacSiBanDau", SqlDbType.Int).Value = GiaTri((object)banGoc?.MaBacSi);
                lenh.Parameters.Add("@BenhNhanBanDau", SqlDbType.Int).Value = GiaTri((object)banGoc?.MaBenhNhan);
                lenh.Parameters.Add("@NgayBanDau", SqlDbType.Date).Value = GiaTri((object)banGoc?.NgayKham.Date);
                SqlParameter gioBanDau = lenh.Parameters.Add("@GioBanDau", SqlDbType.Time);
                gioBanDau.Scale = 7;
                gioBanDau.Value = banGoc == null ? (object)DBNull.Value : banGoc.GioKham;
                lenh.Parameters.Add("@LyDoBanDau", SqlDbType.NVarChar, DoDaiLyDo).Value =
                    GiaTri((object)banGoc?.LyDoKham);
                lenh.Parameters.Add("@GhiChuBanDau", SqlDbType.NVarChar, DoDaiGhiChu).Value =
                    GiaTri((object)banGoc?.GhiChu);
                lenh.Parameters.Add("@TrangThaiBanDau", SqlDbType.NVarChar, DoDaiTrangThai).Value =
                    GiaTri((object)banGoc?.TrangThai);

                lenh.Parameters.Add("@BacSi", SqlDbType.Int).Value = GiaTri((object)duLieu?.MaBacSi);
                lenh.Parameters.Add("@BenhNhan", SqlDbType.Int).Value = GiaTri((object)duLieu?.MaBenhNhan);
                lenh.Parameters.Add("@Ngay", SqlDbType.Date).Value = GiaTri((object)duLieu?.NgayKham.Date);
                SqlParameter gio = lenh.Parameters.Add("@Gio", SqlDbType.Time);
                gio.Scale = 7;
                gio.Value = duLieu == null ? (object)DBNull.Value : duLieu.GioKham;
                lenh.Parameters.Add("@LyDo", SqlDbType.NVarChar, DoDaiLyDo).Value = GiaTri((object)duLieu?.LyDoKham);
                lenh.Parameters.Add("@GhiChu", SqlDbType.NVarChar, DoDaiGhiChu).Value = GiaTri((object)duLieu?.GhiChu);
                lenh.Parameters.Add("@TrangThai", SqlDbType.NVarChar, DoDaiTrangThai).Value = GiaTri(trangThaiMoi);

                lenh.Parameters.Add("@ChoXacNhan", SqlDbType.NVarChar, DoDaiTrangThai).Value = TrangThaiLichHen.ChoXacNhan;
                lenh.Parameters.Add("@DaXacNhan", SqlDbType.NVarChar, DoDaiTrangThai).Value = TrangThaiLichHen.DaXacNhan;
                lenh.Parameters.Add("@DaHuy", SqlDbType.NVarChar, DoDaiTrangThai).Value = TrangThaiLichHen.DaHuy;

                object giaTri = await lenh.ExecuteScalarAsync(token).ConfigureAwait(false);
                if (!(giaTri is int maKetQua))
                {
                    throw new InvalidOperationException();
                }

                return (KetQuaGhi)maKetQua;
            }
        }

        private static async Task<T> TrongGiaoDichAsync<T>(int maAdmin, string vaiTroAdmin, Action kiemTraPhien,
            Func<SqlConnection, SqlTransaction, Task<T>> thaoTac, CancellationToken token, Func<T, bool> canCommit = null)
        {
            const string sql = @"
                SELECT TOP (1) 1 FROM dbo.TaiKhoan WITH (HOLDLOCK)
                WHERE MaTaiKhoan = @MaAdmin AND TrangThai = 1 AND DaXoa = 0
                  AND VaiTro COLLATE Latin1_General_100_BIN2 = @Admin
                  AND DATALENGTH(VaiTro) = DATALENGTH(@Admin);";
            using (SqlConnection ketNoi = KetNoi.TaoKetNoi())
            {
                await ketNoi.OpenAsync(token).ConfigureAwait(false);
                using (SqlTransaction giaoDich = ketNoi.BeginTransaction())
                using (var lenh = new SqlCommand(sql, ketNoi, giaoDich))
                {
                    lenh.Parameters.Add("@MaAdmin", SqlDbType.Int).Value = maAdmin;
                    lenh.Parameters.Add("@Admin", SqlDbType.VarChar, 20).Value = vaiTroAdmin;
                    if (await lenh.ExecuteScalarAsync(token).ConfigureAwait(false) == null)
                    {
                        throw new UnauthorizedAccessException("Tài khoản hiện tại không còn quyền quản trị.");
                    }

                    kiemTraPhien();
                    T ketQua = await thaoTac(ketNoi, giaoDich).ConfigureAwait(false);
                    kiemTraPhien();
                    if (canCommit == null || canCommit(ketQua))
                    {
                        giaoDich.Commit();
                    }

                    return ketQua;
                }
            }
        }

        private static LichHenHienThiDTO DocHienThi(SqlDataReader reader)
        {
            return new LichHenHienThiDTO
            {
                Ca = new LichHenDTO
                {
                    MaLichHen = reader.GetInt32(0),
                    MaBacSi = reader.GetInt32(1),
                    MaBenhNhan = reader.GetInt32(2),
                    NgayKham = reader.GetDateTime(3),
                    GioKham = reader.GetTimeSpan(4),
                    LyDoKham = DocChuoi(reader, 5),
                    GhiChu = DocChuoi(reader, 6),
                    TrangThai = DocChuoi(reader, 7),
                    NgayTao = reader.IsDBNull(8) ? (DateTime?)null : reader.GetDateTime(8)
                },
                TenBenhNhan = reader.GetString(9),
                SoDienThoaiBenhNhan = DocChuoi(reader, 10),
                TenBacSi = reader.GetString(11),
                TenChuyenKhoa = DocChuoi(reader, 12),
                BacSiDangLamViec = reader.GetBoolean(13)
            };
        }

        private static string DocChuoi(SqlDataReader reader, int cot)
        {
            return reader.IsDBNull(cot) ? null : reader.GetString(cot);
        }

        private static object GiaTri(object giaTri)
        {
            return giaTri ?? DBNull.Value;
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
