using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace LEOCare.DAL
{
    public static class KetNoi
    {
        public static SqlConnection TaoKetNoi()
        {
            // ConfigurationManager đọc cấu hình của ứng dụng GUI đang chạy.
            var cauHinh = ConfigurationManager.ConnectionStrings["LEOCareDb"];
            if (cauHinh == null || string.IsNullOrWhiteSpace(cauHinh.ConnectionString))
            {
                throw new InvalidOperationException("Thiếu cấu hình kết nối LEOCareDb.");
            }

            return new SqlConnection(cauHinh.ConnectionString);
        }

        public static async Task<bool> KiemTraKetNoiAsync()
        {
            try
            {
                // Chỉ mở kết nối và luôn giải phóng nó sau khi kiểm tra.
                using (SqlConnection ketNoi = TaoKetNoi())
                {
                    await ketNoi.OpenAsync().ConfigureAwait(false);
                    return true;
                }
            }
            catch (ConfigurationErrorsException)
            {
                return false;
            }
            catch (ArgumentException)
            {
                return false;
            }
            catch (InvalidOperationException)
            {
                return false;
            }
            catch (SqlException)
            {
                return false;
            }
        }
    }
}
