using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;
using LEOCare.Models;

namespace LEOCare.DAL
{
    public static class ChuyenKhoaDAL
    {
        public const int DoDaiTenToiDa = 100;
        public const int DoDaiMoTaToiDa = 500;

        private const string SqlXacMinhAdmin = @"
            SELECT TOP (1) 1 FROM dbo.TaiKhoan WITH (HOLDLOCK)
            WHERE MaTaiKhoan = @MaAdmin AND TrangThai = 1 AND DaXoa = 0
              AND VaiTro COLLATE Latin1_General_100_BIN2 = @Admin
              AND DATALENGTH(VaiTro) = DATALENGTH(@Admin);";

        public static Task<List<ChuyenKhoaDTO>> TaiDanhSachAsync(int maAdmin, string vaiTroAdmin,
            string tuKhoa, Action kiemTraPhien, CancellationToken cancellationToken)
        {
            const string sql = @"
                SELECT MaChuyenKhoa, TenChuyenKhoa, MoTa
                FROM dbo.ChuyenKhoa
                WHERE @Mau IS NULL OR TenChuyenKhoa LIKE @Mau ESCAPE N'~'
                ORDER BY MaChuyenKhoa ASC;";

            return TrongGiaoDichAsync(maAdmin, vaiTroAdmin, kiemTraPhien, async (ketNoi, giaoDich) =>
            {
                var danhSach = new List<ChuyenKhoaDTO>();
                using (var lenh = new SqlCommand(sql, ketNoi, giaoDich))
                {
                    // ']' là ký tự thường khi '[' không mở một nhóm LIKE.
                    lenh.Parameters.Add("@Mau", SqlDbType.NVarChar, DoDaiTenToiDa * 2 + 2).Value =
                        tuKhoa.Length == 0 ? (object)DBNull.Value :
                        "%" + tuKhoa.Replace("~", "~~").Replace("%", "~%").Replace("_", "~_").Replace("[", "~[") + "%";
                    using (SqlDataReader reader = await lenh.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                    {
                        while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                        {
                            danhSach.Add(new ChuyenKhoaDTO
                            {
                                MaChuyenKhoa = reader.GetInt32(0),
                                TenChuyenKhoa = reader.GetString(1),
                                MoTa = reader.IsDBNull(2) ? null : reader.GetString(2)
                            });
                        }
                    }
                }

                return danhSach;
            }, cancellationToken);
        }

        public static async Task<bool> TrungTenAsync(int maAdmin, string vaiTroAdmin, string ten, int? maBoQua,
            Action kiemTraPhien, CancellationToken cancellationToken)
        {
            const string sql = @"
                SELECT CASE WHEN EXISTS (
                    SELECT 1 FROM dbo.ChuyenKhoa
                    WHERE TenChuyenKhoa = @Ten AND (@Ma IS NULL OR MaChuyenKhoa <> @Ma)
                ) THEN 1 ELSE 0 END;";
            return await DocSoAsync(maAdmin, vaiTroAdmin, sql, kiemTraPhien, cancellationToken,
                ThamSoTen(ten), ThamSoMa(maBoQua)).ConfigureAwait(false) != 0;
        }

        public static async Task<bool> CoBacSiThamChieuAsync(int maAdmin, string vaiTroAdmin, int ma,
            Action kiemTraPhien, CancellationToken cancellationToken)
        {
            const string sql = @"
                SELECT CASE WHEN EXISTS (
                    SELECT 1 FROM dbo.BacSi WHERE MaChuyenKhoa = @Ma
                ) THEN 1 ELSE 0 END;";
            return await DocSoAsync(maAdmin, vaiTroAdmin, sql, kiemTraPhien, cancellationToken, ThamSoMa(ma))
                .ConfigureAwait(false) != 0;
        }

        public static Task<int> LuuAsync(int maAdmin, string vaiTroAdmin, int? ma, string ten, string moTa,
            Action kiemTraPhien, CancellationToken cancellationToken)
        {
            const string them = @"
                INSERT INTO dbo.ChuyenKhoa (TenChuyenKhoa, MoTa) VALUES (@Ten, @MoTa);
                SELECT @@ROWCOUNT;";
            const string sua = @"
                UPDATE dbo.ChuyenKhoa SET TenChuyenKhoa = @Ten, MoTa = @MoTa WHERE MaChuyenKhoa = @Ma;
                SELECT @@ROWCOUNT;";

            var thamSoMoTa = new SqlParameter("@MoTa", SqlDbType.NVarChar, DoDaiMoTaToiDa)
            {
                Value = (object)moTa ?? DBNull.Value
            };
            return ma.HasValue
                ? DocSoAsync(maAdmin, vaiTroAdmin, sua, kiemTraPhien, cancellationToken, ThamSoMa(ma), ThamSoTen(ten),
                    thamSoMoTa)
                : DocSoAsync(maAdmin, vaiTroAdmin, them, kiemTraPhien, cancellationToken, ThamSoTen(ten), thamSoMoTa);
        }

        public static Task<int> XoaAsync(int maAdmin, string vaiTroAdmin, int ma, Action kiemTraPhien,
            CancellationToken cancellationToken)
        {
            const string sql = @"
                DELETE FROM dbo.ChuyenKhoa WHERE MaChuyenKhoa = @Ma;
                SELECT @@ROWCOUNT;";
            return DocSoAsync(maAdmin, vaiTroAdmin, sql, kiemTraPhien, cancellationToken, ThamSoMa(ma));
        }

        private static SqlParameter ThamSoMa(int? ma)
        {
            return new SqlParameter("@Ma", SqlDbType.Int) { Value = (object)ma ?? DBNull.Value };
        }

        private static SqlParameter ThamSoTen(string ten)
        {
            return new SqlParameter("@Ten", SqlDbType.NVarChar, DoDaiTenToiDa) { Value = ten };
        }

        private static Task<int> DocSoAsync(int maAdmin, string vaiTroAdmin, string sql, Action kiemTraPhien,
            CancellationToken cancellationToken, params SqlParameter[] thamSo)
        {
            return TrongGiaoDichAsync(maAdmin, vaiTroAdmin, kiemTraPhien, async (ketNoi, giaoDich) =>
            {
                using (var lenh = new SqlCommand(sql, ketNoi, giaoDich))
                {
                    lenh.Parameters.AddRange(thamSo);
                    return (int)await lenh.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false);
                }
            }, cancellationToken);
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
    }
}
