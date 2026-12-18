using System.Data;
using System.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;
using LEOCare.Models;

namespace LEOCare.DAL
{
    public static class TaiKhoanDAL
    {
        public const int DoDaiTenDangNhapToiDa = 50;

        public static async Task<TaiKhoanDTO> TimTheoTenDangNhapAsync(
            string tenDangNhap, CancellationToken cancellationToken)
        {
            const string sql = @"
                SELECT MaTaiKhoan, TenDangNhap, MatKhau, VaiTro, TrangThai, Salt, DaXoa
                FROM dbo.TaiKhoan
                WHERE TenDangNhap = @TenDangNhap;";

            using (SqlConnection ketNoi = KetNoi.TaoKetNoi())
            using (SqlCommand lenh = new SqlCommand(sql, ketNoi))
            {
                lenh.Parameters.Add("@TenDangNhap", SqlDbType.VarChar, DoDaiTenDangNhapToiDa)
                    .Value = tenDangNhap;
                await ketNoi.OpenAsync(cancellationToken).ConfigureAwait(false);

                using (SqlDataReader reader = await lenh.ExecuteReaderAsync(
                    CommandBehavior.SingleRow, cancellationToken).ConfigureAwait(false))
                {
                    if (!await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                    {
                        return null;
                    }

                    return new TaiKhoanDTO
                    {
                        MaTaiKhoan = reader.GetInt32(0),
                        TenDangNhap = reader.GetString(1),
                        MatKhau = reader.GetString(2),
                        VaiTro = reader.GetString(3),
                        TrangThai = reader.GetBoolean(4),
                        Salt = reader.IsDBNull(5) ? null : reader.GetString(5),
                        DaXoa = reader.GetBoolean(6)
                    };
                }
            }
        }
    }
}
