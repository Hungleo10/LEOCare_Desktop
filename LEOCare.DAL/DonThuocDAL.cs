using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;
using LEOCare.Models;

namespace LEOCare.DAL
{
    public static class DonThuocDAL
    {
        public const int DoDaiTuKhoa = 100;

        private const string SqlXacMinhAdmin = @"
            SELECT TOP (1) 1 FROM dbo.TaiKhoan WITH (HOLDLOCK)
            WHERE MaTaiKhoan = @MaAdmin AND TrangThai = 1 AND DaXoa = 0
              AND VaiTro COLLATE Latin1_General_100_BIN2 = @Admin
              AND DATALENGTH(VaiTro) = DATALENGTH(@Admin);";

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

        public static Task XacMinhQuyenAdminAsync(int maAdmin, string vaiTroAdmin, Action kiemTraPhien,
            CancellationToken token)
        {
            return TrongGiaoDichAsync(maAdmin, vaiTroAdmin, kiemTraPhien,
                (ketNoi, giaoDich) => Task.FromResult(true), token);
        }

        public static Task<DanhSachDonThuocDTO> TaiAsync(int maAdmin, string vaiTroAdmin, string tuKhoa,
            DateTime? ngayKeDon, string trangThai, Action kiemTraPhien, CancellationToken token)
        {
            const string sql = @"
                SELECT COUNT_BIG(*),
                       COUNT_BIG(CASE WHEN TrangThai COLLATE Latin1_General_100_BIN2 = @BanNhap THEN 1 END),
                       COUNT_BIG(CASE WHEN TrangThai COLLATE Latin1_General_100_BIN2 = @HoanTat THEN 1 END)
                FROM dbo.DonThuoc;

                SELECT " + CotDonThuoc + BangDonThuoc + @"
                WHERE (@TuKhoa IS NULL
                       OR LOWER(bn.HoTen) LIKE LOWER(@TuKhoa) ESCAPE N'~'
                       OR LOWER(bs.HoTen) LIKE LOWER(@TuKhoa) ESCAPE N'~')
                  AND (@Ngay IS NULL OR (dt.NgayKeDon >= @Ngay AND dt.NgayKeDon < DATEADD(day, 1, @Ngay)))
                  AND (@TrangThai IS NULL OR dt.TrangThai COLLATE Latin1_General_100_BIN2 = @TrangThai)
                ORDER BY dt.NgayKeDon DESC, dt.MaDonThuoc DESC;";

            return TrongGiaoDichAsync(maAdmin, vaiTroAdmin, kiemTraPhien, async (ketNoi, giaoDich) =>
            {
                using (var lenh = new SqlCommand(sql, ketNoi, giaoDich))
                {
                    string tim = string.IsNullOrEmpty(tuKhoa) ? null : "%" +
                        tuKhoa.Replace("~", "~~").Replace("%", "~%").Replace("_", "~_").Replace("[", "~[") + "%";
                    lenh.Parameters.Add("@TuKhoa", SqlDbType.NVarChar, 2 * DoDaiTuKhoa + 2).Value =
                        (object)tim ?? DBNull.Value;
                    lenh.Parameters.Add("@Ngay", SqlDbType.DateTime).Value =
                        ngayKeDon.HasValue ? (object)ngayKeDon.Value.Date : DBNull.Value;
                    lenh.Parameters.Add("@TrangThai", SqlDbType.NVarChar, 20).Value =
                        (object)trangThai ?? DBNull.Value;
                    lenh.Parameters.Add("@BanNhap", SqlDbType.NVarChar, 20).Value = TrangThaiDonThuoc.BanNhap;
                    lenh.Parameters.Add("@HoanTat", SqlDbType.NVarChar, 20).Value = TrangThaiDonThuoc.HoanTat;
                    using (SqlDataReader reader = await lenh.ExecuteReaderAsync(token).ConfigureAwait(false))
                    {
                        if (!await reader.ReadAsync(token).ConfigureAwait(false))
                        {
                            throw new InvalidOperationException();
                        }

                        var ketQua = new DanhSachDonThuocDTO
                        {
                            TongSo = reader.GetInt64(0),
                            BanNhap = reader.GetInt64(1),
                            HoanTat = reader.GetInt64(2)
                        };
                        await TapTiepTheoAsync(reader, token).ConfigureAwait(false);
                        while (await reader.ReadAsync(token).ConfigureAwait(false))
                        {
                            ketQua.DanhSach.Add(DocDonThuoc(reader));
                        }

                        return ketQua;
                    }
                }
            }, token);
        }

        public static Task<DonThuocChiTietDTO> TaiChiTietAsync(int maAdmin, string vaiTroAdmin, int maDonThuoc,
            Action kiemTraPhien, CancellationToken token)
        {
            const string sql = @"
                SELECT " + CotDonThuoc + BangDonThuoc + @"
                WHERE dt.MaDonThuoc = @Ma;

                SELECT ct.MaChiTiet, ct.MaDonThuoc, ct.MaThuoc, t.TenThuoc, t.DonViTinh,
                       ct.DonGia, ct.SoLuong, ct.CachDung
                FROM dbo.ChiTietDonThuoc AS ct
                INNER JOIN dbo.Thuoc AS t ON t.MaThuoc = ct.MaThuoc
                WHERE ct.MaDonThuoc = @Ma
                ORDER BY ct.MaChiTiet;";

            return TrongGiaoDichAsync(maAdmin, vaiTroAdmin, kiemTraPhien, async (ketNoi, giaoDich) =>
            {
                using (var lenh = new SqlCommand(sql, ketNoi, giaoDich))
                {
                    lenh.Parameters.Add("@Ma", SqlDbType.Int).Value = maDonThuoc;
                    using (SqlDataReader reader = await lenh.ExecuteReaderAsync(token).ConfigureAwait(false))
                    {
                        if (!await reader.ReadAsync(token).ConfigureAwait(false))
                        {
                            return null;
                        }

                        var ketQua = new DonThuocChiTietDTO
                        {
                            DonThuoc = DocDonThuoc(reader)
                        };
                        await TapTiepTheoAsync(reader, token).ConfigureAwait(false);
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

        private static async Task<T> TrongGiaoDichAsync<T>(int maAdmin, string vaiTroAdmin, Action kiemTraPhien,
            Func<SqlConnection, SqlTransaction, Task<T>> thaoTac, CancellationToken token)
        {
            using (SqlConnection ketNoi = KetNoi.TaoKetNoi())
            {
                await ketNoi.OpenAsync(token).ConfigureAwait(false);
                using (SqlTransaction giaoDich = ketNoi.BeginTransaction())
                using (var lenh = new SqlCommand(SqlXacMinhAdmin, ketNoi, giaoDich))
                {
                    lenh.Parameters.Add("@MaAdmin", SqlDbType.Int).Value = maAdmin;
                    lenh.Parameters.Add("@Admin", SqlDbType.VarChar, 20).Value = vaiTroAdmin ?? string.Empty;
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
                TrangThai = DocChuoi(reader, 10)
            };
        }

        private static string DocChuoi(SqlDataReader reader, int cot)
        {
            return reader.IsDBNull(cot) ? null : reader.GetString(cot);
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
