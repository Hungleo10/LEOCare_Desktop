using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;
using LEOCare.Models;

namespace LEOCare.DAL
{
    public static class ThuocDAL
    {
        public const int DoDaiTenThuoc = 200;
        public const int DoDaiDonViTinh = 50;
        public const int DoDaiMoTa = 500;
        public const int DoDaiHoatChat = 200;
        public const int DoDaiHamLuong = 100;
        public const int DoDaiDangBaoChe = 100;
        public const int DoDaiNhaSanXuat = 200;
        public const int DoDaiTuKhoa = DoDaiTenThuoc;
        public const decimal GiaToiDa = 9999999999999999.99m;

        public enum KetQuaGhi
        {
            ThanhCong,
            KhongTonTai,
            DaThayDoi,
            DaKeDon
        }

        private const string CotThuoc = @"MaThuoc, TenThuoc, DonViTinh, Gia, SoLuongTon,
            MoTa, HoatChat, HamLuong, DangBaoChe, NhaSanXuat, TrangThai";

        public static Task<DanhSachThuocDTO> TaiAsync(int maAdmin, string vaiTroAdmin, string tuKhoa,
            bool? trangThai, TinhTrangTonKho? tonKho, Action kiemTraPhien, CancellationToken token)
        {
            const string sql = @"
                SELECT COUNT_BIG(*), COUNT_BIG(CASE WHEN TrangThai = 1 THEN 1 END),
                       COUNT_BIG(CASE WHEN TrangThai = 1 AND SoLuongTon BETWEEN 1 AND @Nguong THEN 1 END),
                       COUNT_BIG(CASE WHEN TrangThai = 1 AND SoLuongTon = 0 THEN 1 END)
                FROM dbo.Thuoc WITH (HOLDLOCK);

                SELECT " + CotThuoc + @"
                FROM dbo.Thuoc
                WHERE (@TrangThai IS NULL OR TrangThai = @TrangThai)
                  AND (@TonKho IS NULL OR (@TonKho = 0 AND SoLuongTon = 0)
                       OR (@TonKho = 1 AND SoLuongTon BETWEEN 1 AND @Nguong)
                       OR (@TonKho = 2 AND SoLuongTon > @Nguong))
                  AND (@Mau IS NULL OR LOWER(TenThuoc) LIKE LOWER(@Mau) ESCAPE N'~'
                                    OR LOWER(HoatChat) LIKE LOWER(@Mau) ESCAPE N'~')
                ORDER BY MaThuoc ASC;";

            return XuLyAsync(maAdmin, vaiTroAdmin, kiemTraPhien, async (ketNoi, giaoDich) =>
            {
                using (var lenh = new SqlCommand(sql, ketNoi, giaoDich))
                {
                    string mau = tuKhoa.Length == 0 ? null : "%" +
                        tuKhoa.Replace("~", "~~").Replace("%", "~%").Replace("_", "~_").Replace("[", "~[") + "%";
                    lenh.Parameters.Add("@Mau", SqlDbType.NVarChar, 2 * DoDaiTuKhoa + 2).Value = (object)mau ?? DBNull.Value;
                    lenh.Parameters.Add("@TrangThai", SqlDbType.Bit).Value = (object)trangThai ?? DBNull.Value;
                    lenh.Parameters.Add("@TonKho", SqlDbType.Int).Value = tonKho.HasValue ? (object)(int)tonKho.Value : DBNull.Value;
                    lenh.Parameters.Add("@Nguong", SqlDbType.Int).Value = ThuocDTO.NguongSapHet;
                    using (SqlDataReader reader = await lenh.ExecuteReaderAsync(token).ConfigureAwait(false))
                    {
                        if (!await reader.ReadAsync(token).ConfigureAwait(false))
                        {
                            throw new InvalidOperationException();
                        }

                        var ketQua = new DanhSachThuocDTO
                        {
                            TongSo = reader.GetInt64(0),
                            DangKinhDoanh = reader.GetInt64(1),
                            SapHetHang = reader.GetInt64(2),
                            HetHang = reader.GetInt64(3)
                        };
                        if (!await reader.NextResultAsync(token).ConfigureAwait(false))
                        {
                            throw new InvalidOperationException();
                        }

                        while (await reader.ReadAsync(token).ConfigureAwait(false))
                        {
                            ketQua.DanhSach.Add(DocThuoc(reader));
                        }

                        return ketQua;
                    }
                }
            }, token);
        }

        public static Task<ThuocDTO> TaiChiTietAsync(int maAdmin, string vaiTroAdmin, int ma,
            Action kiemTraPhien, CancellationToken token)
        {
            return XuLyAsync(maAdmin, vaiTroAdmin, kiemTraPhien,
                (ketNoi, giaoDich) => DocTheoMaAsync(ketNoi, giaoDich, ma, false, token), token);
        }

        public static Task<KetQuaGhi> LuuAsync(int maAdmin, string vaiTroAdmin, ThuocDTO banDau, ThuocDTO duLieu,
            Action kiemTraPhien, CancellationToken token)
        {
            const string sqlThem = @"
                INSERT INTO dbo.Thuoc (TenThuoc, DonViTinh, Gia, SoLuongTon, MoTa, HoatChat, HamLuong,
                    DangBaoChe, NhaSanXuat, TrangThai)
                VALUES (@Ten, @DonVi, @Gia, @Ton, @MoTa, @HoatChat, @HamLuong, @DangBaoChe, @NhaSanXuat, @TrangThai);";
            const string sqlSua = @"
                UPDATE dbo.Thuoc SET TenThuoc = @Ten, DonViTinh = @DonVi, Gia = @Gia, SoLuongTon = @Ton,
                    MoTa = @MoTa, HoatChat = @HoatChat, HamLuong = @HamLuong, DangBaoChe = @DangBaoChe,
                    NhaSanXuat = @NhaSanXuat, TrangThai = @TrangThai
                WHERE MaThuoc = @Ma;";

            return XuLyAsync(maAdmin, vaiTroAdmin, kiemTraPhien, async (ketNoi, giaoDich) =>
            {
                if (banDau != null)
                {
                    ThuocDTO hienTai = await DocTheoMaAsync(ketNoi, giaoDich, banDau.MaThuoc, true, token).ConfigureAwait(false);
                    if (hienTai == null)
                    {
                        return KetQuaGhi.KhongTonTai;
                    }

                    if (!KhopBanGoc(banDau, hienTai))
                    {
                        return KetQuaGhi.DaThayDoi;
                    }
                }

                using (var lenh = new SqlCommand(banDau == null ? sqlThem : sqlSua, ketNoi, giaoDich))
                {
                    if (banDau != null)
                    {
                        lenh.Parameters.Add("@Ma", SqlDbType.Int).Value = banDau.MaThuoc;
                    }

                    GanChuoi(lenh, "@Ten", DoDaiTenThuoc, duLieu.TenThuoc);
                    GanChuoi(lenh, "@DonVi", DoDaiDonViTinh, duLieu.DonViTinh);
                    var gia = lenh.Parameters.Add("@Gia", SqlDbType.Decimal);
                    gia.Precision = 18;
                    gia.Scale = 2;
                    gia.Value = duLieu.Gia;
                    lenh.Parameters.Add("@Ton", SqlDbType.Int).Value = duLieu.SoLuongTon;
                    GanChuoi(lenh, "@MoTa", DoDaiMoTa, duLieu.MoTa);
                    GanChuoi(lenh, "@HoatChat", DoDaiHoatChat, duLieu.HoatChat);
                    GanChuoi(lenh, "@HamLuong", DoDaiHamLuong, duLieu.HamLuong);
                    GanChuoi(lenh, "@DangBaoChe", DoDaiDangBaoChe, duLieu.DangBaoChe);
                    GanChuoi(lenh, "@NhaSanXuat", DoDaiNhaSanXuat, duLieu.NhaSanXuat);
                    lenh.Parameters.Add("@TrangThai", SqlDbType.Bit).Value = duLieu.TrangThai;
                    await lenh.ExecuteNonQueryAsync(token).ConfigureAwait(false);
                    return KetQuaGhi.ThanhCong;
                }
            }, token);
        }

        public static Task<KetQuaGhi> XoaAsync(int maAdmin, string vaiTroAdmin, int ma,
            Action kiemTraPhien, CancellationToken token)
        {
            const string sql = @"
                SET NOCOUNT ON;
                IF NOT EXISTS (SELECT 1 FROM dbo.Thuoc WITH (UPDLOCK, HOLDLOCK) WHERE MaThuoc = @Ma)
                BEGIN SELECT 1; RETURN; END;
                IF EXISTS (SELECT 1 FROM dbo.ChiTietDonThuoc WITH (HOLDLOCK) WHERE MaThuoc = @Ma)
                BEGIN SELECT 3; RETURN; END;
                DELETE FROM dbo.Thuoc WHERE MaThuoc = @Ma;
                SELECT 0;";

            return XuLyAsync(maAdmin, vaiTroAdmin, kiemTraPhien, async (ketNoi, giaoDich) =>
            {
                using (var lenh = new SqlCommand(sql, ketNoi, giaoDich))
                {
                    lenh.Parameters.Add("@Ma", SqlDbType.Int).Value = ma;
                    return (KetQuaGhi)(int)await lenh.ExecuteScalarAsync(token).ConfigureAwait(false);
                }
            }, token);
        }

        private static async Task<T> XuLyAsync<T>(int maAdmin, string vaiTroAdmin, Action kiemTraPhien,
            Func<SqlConnection, SqlTransaction, Task<T>> thaoTac, CancellationToken token)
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
                    giaoDich.Commit();
                    return ketQua;
                }
            }
        }

        private static async Task<ThuocDTO> DocTheoMaAsync(SqlConnection ketNoi, SqlTransaction giaoDich,
            int ma, bool khoaDeSua, CancellationToken token)
        {
            const string sql = "SELECT " + CotThuoc + " FROM dbo.Thuoc";
            string truyVan = sql + (khoaDeSua ? " WITH (UPDLOCK, HOLDLOCK)" : string.Empty) + " WHERE MaThuoc = @Ma;";
            using (var lenh = new SqlCommand(truyVan, ketNoi, giaoDich))
            {
                lenh.Parameters.Add("@Ma", SqlDbType.Int).Value = ma;
                using (SqlDataReader reader = await lenh.ExecuteReaderAsync(CommandBehavior.SingleRow, token).ConfigureAwait(false))
                {
                    return await reader.ReadAsync(token).ConfigureAwait(false) ? DocThuoc(reader) : null;
                }
            }
        }

        private static bool KhopBanGoc(ThuocDTO a, ThuocDTO b)
        {
            return a.TenThuoc == b.TenThuoc && a.DonViTinh == b.DonViTinh && a.Gia == b.Gia &&
                a.SoLuongTon == b.SoLuongTon && a.MoTa == b.MoTa && a.HoatChat == b.HoatChat &&
                a.HamLuong == b.HamLuong && a.DangBaoChe == b.DangBaoChe && a.NhaSanXuat == b.NhaSanXuat &&
                a.TrangThai == b.TrangThai;
        }

        private static ThuocDTO DocThuoc(SqlDataReader reader)
        {
            return new ThuocDTO
            {
                MaThuoc = reader.GetInt32(0),
                TenThuoc = reader.GetString(1),
                DonViTinh = reader.GetString(2),
                Gia = reader.GetDecimal(3),
                SoLuongTon = reader.GetInt32(4),
                MoTa = DocChuoi(reader, 5),
                HoatChat = DocChuoi(reader, 6),
                HamLuong = DocChuoi(reader, 7),
                DangBaoChe = DocChuoi(reader, 8),
                NhaSanXuat = DocChuoi(reader, 9),
                TrangThai = reader.GetBoolean(10)
            };
        }

        private static string DocChuoi(SqlDataReader reader, int cot)
        {
            return reader.IsDBNull(cot) ? null : reader.GetString(cot);
        }

        private static void GanChuoi(SqlCommand lenh, string ten, int doDai, string giaTri)
        {
            lenh.Parameters.Add(ten, SqlDbType.NVarChar, doDai).Value = (object)giaTri ?? DBNull.Value;
        }
    }
}
