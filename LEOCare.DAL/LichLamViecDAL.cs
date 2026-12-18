using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using LEOCare.Models;

namespace LEOCare.DAL
{
    public static class LichLamViecDAL
    {
        public const int DoDaiTuKhoa = 100;

        public enum KetQuaGhi
        {
            ThanhCong = 0,
            KhongTonTai,
            DaThayDoi,
            BacSiKhongHopLe,
            QuaKhu,
            BacSiNgungLamViec,
            TrungCa,
            MatBaoPhuLichHen,
            DangBan
        }

        private const string CotCa = "MaLichLamViec, MaBacSi, NgayLam, GioBatDau, GioKetThuc";
        private const string TruyVanHienThi = @"
            SELECT l.MaLichLamViec, l.MaBacSi, l.NgayLam, l.GioBatDau, l.GioKetThuc,
                   b.HoTen, c.TenChuyenKhoa, b.TrangThaiLamViec
            FROM dbo.LichLamViec AS l
            INNER JOIN dbo.BacSi AS b ON b.MaBacSi = l.MaBacSi
            LEFT JOIN dbo.ChuyenKhoa AS c ON c.MaChuyenKhoa = b.MaChuyenKhoa";

        public static Task<DanhSachLichLamViecDTO> TaiAsync(int maAdmin, string vaiTroAdmin, string tuKhoa,
            int? maChuyenKhoa, int? maBacSi, DateTime tuNgay, DateTime denNgay, DateTime dauTuan, DateTime homNay,
            Action kiemTraPhien, CancellationToken token)
        {
            const string sql = @"
                SELECT COUNT_BIG(DISTINCT CASE WHEN NgayLam BETWEEN @DauTuan AND @CuoiTuan THEN MaBacSi END),
                       COUNT_BIG(CASE WHEN NgayLam BETWEEN @DauTuan AND @CuoiTuan THEN 1 END),
                       COUNT_BIG(CASE WHEN NgayLam = @HomNay THEN 1 END)
                FROM dbo.LichLamViec
                WHERE NgayLam BETWEEN @DauTuan AND @CuoiTuan OR NgayLam = @HomNay;
                " + TruyVanHienThi + @"
                WHERE l.NgayLam BETWEEN @TuNgay AND @DenNgay
                  AND (@ChuyenKhoa IS NULL OR b.MaChuyenKhoa = @ChuyenKhoa)
                  AND (@BacSi IS NULL OR l.MaBacSi = @BacSi)
                  AND (@Mau IS NULL OR LOWER(b.HoTen) LIKE LOWER(@Mau) ESCAPE N'~')
                ORDER BY l.NgayLam ASC, l.GioBatDau ASC, l.MaLichLamViec ASC;

                SELECT MaBacSi, MaChuyenKhoa, HoTen, TrangThaiLamViec,
                       CONVERT(bit, CASE WHEN (@ChuyenKhoa IS NULL OR MaChuyenKhoa = @ChuyenKhoa)
                          AND (@BacSi IS NULL OR MaBacSi = @BacSi)
                          AND (@Mau IS NULL OR LOWER(HoTen) LIKE LOWER(@Mau) ESCAPE N'~') THEN 1 ELSE 0 END)
                FROM dbo.BacSi ORDER BY HoTen, MaBacSi;
                SELECT MaChuyenKhoa, TenChuyenKhoa FROM dbo.ChuyenKhoa ORDER BY TenChuyenKhoa, MaChuyenKhoa;";

            return TrongGiaoDichAsync(maAdmin, vaiTroAdmin, kiemTraPhien, async (ketNoi, giaoDich) =>
            {
                using (var lenh = new SqlCommand(sql, ketNoi, giaoDich))
                {
                    string mau = tuKhoa.Length == 0 ? null : "%" +
                        tuKhoa.Replace("~", "~~").Replace("%", "~%").Replace("_", "~_").Replace("[", "~[") + "%";
                    lenh.Parameters.Add("@Mau", SqlDbType.NVarChar, 2 * DoDaiTuKhoa + 2).Value = (object)mau ?? DBNull.Value;
                    lenh.Parameters.Add("@ChuyenKhoa", SqlDbType.Int).Value = (object)maChuyenKhoa ?? DBNull.Value;
                    lenh.Parameters.Add("@BacSi", SqlDbType.Int).Value = (object)maBacSi ?? DBNull.Value;
                    lenh.Parameters.Add("@TuNgay", SqlDbType.Date).Value = tuNgay.Date;
                    lenh.Parameters.Add("@DenNgay", SqlDbType.Date).Value = denNgay.Date;
                    lenh.Parameters.Add("@DauTuan", SqlDbType.Date).Value = dauTuan.Date;
                    lenh.Parameters.Add("@CuoiTuan", SqlDbType.Date).Value = dauTuan.Date.AddDays(6);
                    lenh.Parameters.Add("@HomNay", SqlDbType.Date).Value = homNay.Date;
                    using (SqlDataReader reader = await lenh.ExecuteReaderAsync(token).ConfigureAwait(false))
                    {
                        if (!await reader.ReadAsync(token).ConfigureAwait(false))
                        {
                            throw new InvalidOperationException();
                        }

                        var ketQua = new DanhSachLichLamViecDTO
                        {
                            SoBacSiTrongTuan = reader.GetInt64(0),
                            SoCaTrongTuan = reader.GetInt64(1),
                            SoCaHomNay = reader.GetInt64(2)
                        };
                        await TapTiepTheoAsync(reader, token).ConfigureAwait(false);
                        while (await reader.ReadAsync(token).ConfigureAwait(false))
                        {
                            ketQua.DanhSach.Add(DocHienThi(reader));
                        }

                        await TapTiepTheoAsync(reader, token).ConfigureAwait(false);
                        while (await reader.ReadAsync(token).ConfigureAwait(false))
                        {
                            ketQua.BacSi.Add(new BacSiChonLichDTO
                            {
                                MaBacSi = reader.GetInt32(0), MaChuyenKhoa = reader.GetInt32(1),
                                HoTen = reader.GetString(2), DangLamViec = reader.GetBoolean(3), KhopBoLoc = reader.GetBoolean(4)
                            });
                        }

                        await TapTiepTheoAsync(reader, token).ConfigureAwait(false);
                        while (await reader.ReadAsync(token).ConfigureAwait(false))
                        {
                            ketQua.ChuyenKhoa.Add(new ChuyenKhoaDTO
                            {
                                MaChuyenKhoa = reader.GetInt32(0), TenChuyenKhoa = reader.GetString(1)
                            });
                        }

                        return ketQua;
                    }
                }
            }, token);
        }

        public static Task<LichLamViecHienThiDTO> TaiChiTietAsync(int maAdmin, string vaiTroAdmin, int maCa,
            Action kiemTraPhien, CancellationToken token)
        {
            return TrongGiaoDichAsync(maAdmin, vaiTroAdmin, kiemTraPhien, async (ketNoi, giaoDich) =>
            {
                using (var lenh = new SqlCommand(TruyVanHienThi + " WHERE l.MaLichLamViec = @Ma;", ketNoi, giaoDich))
                {
                    lenh.Parameters.Add("@Ma", SqlDbType.Int).Value = maCa;
                    using (SqlDataReader reader = await lenh.ExecuteReaderAsync(CommandBehavior.SingleRow, token).ConfigureAwait(false))
                    {
                        return await reader.ReadAsync(token).ConfigureAwait(false) ? DocHienThi(reader) : null;
                    }
                }
            }, token);
        }

        // Thêm: bản gốc null; xóa: dữ liệu đích null; sửa: có cả hai.
        public static Task<KetQuaGhi> GhiAsync(int maAdmin, string vaiTroAdmin, LichLamViecDTO banGoc,
            LichLamViecDTO dich, Action kiemTraPhien, CancellationToken token)
        {
            return TrongGiaoDichAsync(maAdmin, vaiTroAdmin, kiemTraPhien, async (ketNoi, giaoDich) =>
            {
                var phamVi = new List<(int MaBacSi, DateTime Ngay)>();
                if (banGoc != null)
                {
                    phamVi.Add((banGoc.MaBacSi, banGoc.NgayLam));
                }

                if (dich != null)
                {
                    phamVi.Add((dich.MaBacSi, dich.NgayLam));
                }

                if (phamVi.Count == 0)
                {
                    throw new ArgumentException();
                }

                if (!await KhoaLichBacSiDAL.LayAsync(ketNoi, giaoDich, phamVi, token).ConfigureAwait(false))
                {
                    return KetQuaGhi.DangBan;
                }

                kiemTraPhien();
                if (banGoc != null)
                {
                    LichLamViecDTO hienTai = await DocBanGocAsync(ketNoi, giaoDich, banGoc.MaLichLamViec, token)
                        .ConfigureAwait(false);
                    if (hienTai == null)
                    {
                        return KetQuaGhi.KhongTonTai;
                    }

                    if (!CungBacSiVaNgay(hienTai, banGoc) || hienTai.GioBatDau != banGoc.GioBatDau ||
                        hienTai.GioKetThuc != banGoc.GioKetThuc)
                    {
                        return KetQuaGhi.DaThayDoi;
                    }
                }

                bool cungNgay = CungBacSiVaNgay(banGoc, dich);
                List<LichLamViecDTO> caKhacDich = null;
                if (dich != null)
                {
                    bool? dangLamViec = await DocTrangThaiBacSiAsync(ketNoi, giaoDich, dich.MaBacSi, token).ConfigureAwait(false);
                    if (!dangLamViec.HasValue)
                    {
                        return KetQuaGhi.BacSiKhongHopLe;
                    }

                    if (!dangLamViec.Value && (banGoc == null || dich.MaBacSi != banGoc.MaBacSi))
                    {
                        return KetQuaGhi.BacSiNgungLamViec;
                    }

                    caKhacDich = await DocCaKhacAsync(ketNoi, giaoDich, dich, banGoc?.MaLichLamViec, token)
                        .ConfigureAwait(false);
                    if (caKhacDich.Any(ca => ca.GioBatDau < dich.GioKetThuc && dich.GioBatDau < ca.GioKetThuc))
                    {
                        return KetQuaGhi.TrungCa;
                    }
                }

                if (banGoc != null)
                {
                    List<LichLamViecDTO> caConLai = cungNgay ? caKhacDich :
                        await DocCaKhacAsync(ketNoi, giaoDich, banGoc, banGoc.MaLichLamViec, token).ConfigureAwait(false);
                    if (cungNgay)
                    {
                        caConLai.Add(dich);
                    }

                    if (await MatBaoPhuAsync(ketNoi, giaoDich, banGoc, caConLai, token).ConfigureAwait(false))
                    {
                        return KetQuaGhi.MatBaoPhuLichHen;
                    }
                }

                kiemTraPhien();
                return await GhiCaAsync(ketNoi, giaoDich, banGoc, dich, token).ConfigureAwait(false);
            }, token, ketQua => ketQua == KetQuaGhi.ThanhCong);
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

        private static async Task<LichLamViecDTO> DocBanGocAsync(SqlConnection ketNoi, SqlTransaction giaoDich, int ma,
            CancellationToken token)
        {
            const string sql = "SELECT " + CotCa + " FROM dbo.LichLamViec WITH (UPDLOCK, HOLDLOCK) WHERE MaLichLamViec = @Ma;";
            using (var lenh = new SqlCommand(sql, ketNoi, giaoDich))
            {
                lenh.Parameters.Add("@Ma", SqlDbType.Int).Value = ma;
                using (SqlDataReader reader = await lenh.ExecuteReaderAsync(CommandBehavior.SingleRow, token).ConfigureAwait(false))
                {
                    return await reader.ReadAsync(token).ConfigureAwait(false) ? DocCa(reader) : null;
                }
            }
        }

        private static async Task<bool?> DocTrangThaiBacSiAsync(SqlConnection ketNoi, SqlTransaction giaoDich, int ma,
            CancellationToken token)
        {
            const string sql = "SELECT TrangThaiLamViec FROM dbo.BacSi WITH (HOLDLOCK) WHERE MaBacSi = @Ma;";
            using (var lenh = new SqlCommand(sql, ketNoi, giaoDich))
            {
                lenh.Parameters.Add("@Ma", SqlDbType.Int).Value = ma;
                object giaTri = await lenh.ExecuteScalarAsync(token).ConfigureAwait(false);
                return giaTri is bool dangLamViec ? (bool?)dangLamViec : null;
            }
        }

        private static async Task<List<LichLamViecDTO>> DocCaKhacAsync(SqlConnection ketNoi, SqlTransaction giaoDich,
            LichLamViecDTO ca, int? maLoaiTru, CancellationToken token)
        {
            const string sql = "SELECT " + CotCa + @" FROM dbo.LichLamViec WITH (HOLDLOCK)
                WHERE MaBacSi = @BacSi AND NgayLam = @Ngay AND (@LoaiTru IS NULL OR MaLichLamViec <> @LoaiTru);";
            var ketQua = new List<LichLamViecDTO>();
            using (var lenh = new SqlCommand(sql, ketNoi, giaoDich))
            {
                lenh.Parameters.Add("@BacSi", SqlDbType.Int).Value = ca.MaBacSi;
                lenh.Parameters.Add("@Ngay", SqlDbType.Date).Value = ca.NgayLam.Date;
                lenh.Parameters.Add("@LoaiTru", SqlDbType.Int).Value = (object)maLoaiTru ?? DBNull.Value;
                using (SqlDataReader reader = await lenh.ExecuteReaderAsync(token).ConfigureAwait(false))
                {
                    while (await reader.ReadAsync(token).ConfigureAwait(false))
                    {
                        ketQua.Add(DocCa(reader));
                    }
                }
            }

            return ketQua;
        }

        private static async Task<bool> MatBaoPhuAsync(SqlConnection ketNoi, SqlTransaction giaoDich,
            LichLamViecDTO banGoc, List<LichLamViecDTO> caConLai, CancellationToken token)
        {
            const string sql = @"
                SELECT GioKham, TrangThai
                FROM dbo.LichHen WITH (HOLDLOCK)
                WHERE MaBacSi = @BacSi AND NgayKham = @Ngay AND GioKham >= @BatDau AND GioKham < @KetThuc;";
            using (var lenh = new SqlCommand(sql, ketNoi, giaoDich))
            {
                lenh.Parameters.Add("@BacSi", SqlDbType.Int).Value = banGoc.MaBacSi;
                lenh.Parameters.Add("@Ngay", SqlDbType.Date).Value = banGoc.NgayLam.Date;
                GanGio(lenh, "@BatDau", banGoc.GioBatDau);
                GanGio(lenh, "@KetThuc", banGoc.GioKetThuc);
                using (SqlDataReader reader = await lenh.ExecuteReaderAsync(token).ConfigureAwait(false))
                {
                    while (await reader.ReadAsync(token).ConfigureAwait(false))
                    {
                        string trangThai = reader.IsDBNull(1) ? null : reader.GetString(1);
                        if (trangThai == TrangThaiLichHen.HoanThanh || trangThai == TrangThaiLichHen.DaHuy)
                        {
                            continue;
                        }

                        TimeSpan gio = reader.GetTimeSpan(0);
                        if (!caConLai.Any(ca => ca.GioBatDau <= gio && gio < ca.GioKetThuc))
                        {
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        private static async Task<KetQuaGhi> GhiCaAsync(SqlConnection ketNoi, SqlTransaction giaoDich,
            LichLamViecDTO banGoc, LichLamViecDTO dich, CancellationToken token)
        {
            const string kiemTraNgay = @"
                SET NOCOUNT ON;
                DECLARE @HomNay date = CONVERT(date, DATEADD(hour, 7, SYSUTCDATETIME()));
                IF @NgayGoc < @HomNay OR @Ngay < @HomNay BEGIN SELECT 4; RETURN; END;";
            const string them = @"
                INSERT INTO dbo.LichLamViec (MaBacSi, NgayLam, GioBatDau, GioKetThuc)
                VALUES (@BacSi, @Ngay, @BatDau, @KetThuc);";
            const string sua = @"
                UPDATE dbo.LichLamViec SET MaBacSi = @BacSi, NgayLam = @Ngay,
                    GioBatDau = @BatDau, GioKetThuc = @KetThuc WHERE MaLichLamViec = @Ma;";
            const string xoa = " DELETE FROM dbo.LichLamViec WHERE MaLichLamViec = @Ma;";
            string sql = kiemTraNgay + (banGoc == null ? them : dich == null ? xoa : sua) + " SELECT 0;";
            using (var lenh = new SqlCommand(sql, ketNoi, giaoDich))
            {
                lenh.Parameters.Add("@NgayGoc", SqlDbType.Date).Value = (object)banGoc?.NgayLam.Date ?? DBNull.Value;
                lenh.Parameters.Add("@Ngay", SqlDbType.Date).Value = (object)dich?.NgayLam.Date ?? DBNull.Value;
                if (banGoc != null)
                {
                    lenh.Parameters.Add("@Ma", SqlDbType.Int).Value = banGoc.MaLichLamViec;
                }

                if (dich != null)
                {
                    lenh.Parameters.Add("@BacSi", SqlDbType.Int).Value = dich.MaBacSi;
                    GanGio(lenh, "@BatDau", dich.GioBatDau);
                    GanGio(lenh, "@KetThuc", dich.GioKetThuc);
                }

                return (KetQuaGhi)(int)await lenh.ExecuteScalarAsync(token).ConfigureAwait(false);
            }
        }

        private static bool CungBacSiVaNgay(LichLamViecDTO a, LichLamViecDTO b)
        {
            return a != null && b != null && a.MaBacSi == b.MaBacSi && a.NgayLam.Date == b.NgayLam.Date;
        }

        private static void GanGio(SqlCommand lenh, string ten, TimeSpan gio)
        {
            SqlParameter thamSo = lenh.Parameters.Add(ten, SqlDbType.Time);
            thamSo.Scale = 7;
            thamSo.Value = gio;
        }

        private static LichLamViecDTO DocCa(SqlDataReader reader) => new LichLamViecDTO
        {
            MaLichLamViec = reader.GetInt32(0), MaBacSi = reader.GetInt32(1), NgayLam = reader.GetDateTime(2),
            GioBatDau = reader.GetTimeSpan(3), GioKetThuc = reader.GetTimeSpan(4)
        };

        private static LichLamViecHienThiDTO DocHienThi(SqlDataReader reader) => new LichLamViecHienThiDTO
        {
            Ca = DocCa(reader), TenBacSi = reader.GetString(5),
            TenChuyenKhoa = reader.IsDBNull(6) ? null : reader.GetString(6),
            BacSiDangLamViec = reader.GetBoolean(7)
        };

        private static async Task TapTiepTheoAsync(SqlDataReader reader, CancellationToken token)
        {
            if (!await reader.NextResultAsync(token).ConfigureAwait(false))
            {
                throw new InvalidOperationException();
            }
        }
    }
}
