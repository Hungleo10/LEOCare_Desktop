using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace LEOCare.DAL
{
    internal static class KhoaLichBacSiDAL
    {
        // Luồng sửa ca và luồng ghi lịch hẹn phải lấy cùng khóa trước khi kiểm tra dữ liệu.
        // Khi trả false, bên gọi phải kết thúc giao dịch để giải phóng cả những khóa đã lấy.
        internal static async Task<bool> LayAsync(SqlConnection ketNoi, SqlTransaction giaoDich,
            IEnumerable<(int MaBacSi, DateTime Ngay)> phamVi, CancellationToken token)
        {
            const string sql = @"
                DECLARE @KetQua int;
                EXEC @KetQua = sys.sp_getapplock @Resource = @TenKhoa, @LockMode = N'Exclusive',
                    @LockOwner = N'Transaction', @LockTimeout = 5000, @DbPrincipal = N'public';
                SELECT @KetQua;";
            using (var lenh = new SqlCommand(sql, ketNoi, giaoDich))
            {
                SqlParameter tenKhoa = lenh.Parameters.Add("@TenKhoa", SqlDbType.NVarChar, 255);
                var cacKhoa = phamVi.Select(muc => (MaBacSi: muc.MaBacSi, Ngay: muc.Ngay.Date))
                    .Distinct().OrderBy(muc => muc.MaBacSi).ThenBy(muc => muc.Ngay);
                foreach (var muc in cacKhoa)
                {
                    tenKhoa.Value = "LEOCare.Desktop.LichBacSi:" + muc.MaBacSi.ToString(CultureInfo.InvariantCulture) +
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
    }
}
