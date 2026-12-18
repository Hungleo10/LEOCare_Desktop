using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using LEOCare.DAL;
using LEOCare.Models;

namespace LEOCare.BLL
{
    public static class DonThuocBLL
    {
        public const int DoDaiTuKhoa = DonThuocDAL.DoDaiTuKhoa;

        public static Task<DanhSachDonThuocDTO> TaiAsync(string tuKhoa, DateTime? ngayKeDon, string trangThai,
            CancellationToken token)
        {
            return ChayAsync((phien, kiemTra) =>
            {
                string tuKhoaTim = (tuKhoa ?? string.Empty).Trim();
                if (tuKhoaTim.Length > DoDaiTuKhoa || tuKhoaTim.Any(char.IsControl))
                {
                    throw new LoiDonThuocException($"Từ khóa không hợp lệ hoặc vượt quá {DoDaiTuKhoa} ký tự.");
                }

                if (ngayKeDon.HasValue && ngayKeDon.Value == DateTime.MinValue)
                {
                    throw new LoiDonThuocException("Ngày kê đơn lọc không hợp lệ.");
                }

                if (trangThai != null && !TrangThaiDonThuoc.TatCa.Contains(trangThai))
                {
                    throw new LoiDonThuocException("Trạng thái lọc không hợp lệ.");
                }

                return DonThuocDAL.TaiAsync(phien.MaTaiKhoan, TaiKhoanBLL.VaiTroAdmin, tuKhoaTim,
                    ngayKeDon?.Date, trangThai, kiemTra, token);
            }, "Không thể tải danh sách đơn thuốc.", token);
        }

        public static Task<DonThuocChiTietDTO> TaiChiTietAsync(int maDonThuoc, CancellationToken token)
        {
            return ChayAsync(async (phien, kiemTra) =>
            {
                if (maDonThuoc <= 0)
                {
                    throw new LoiDonThuocException("Mã đơn thuốc không hợp lệ.");
                }

                DonThuocChiTietDTO chiTiet = await DonThuocDAL.TaiChiTietAsync(phien.MaTaiKhoan,
                    TaiKhoanBLL.VaiTroAdmin, maDonThuoc, kiemTra, token).ConfigureAwait(false);
                return chiTiet ?? throw new LoiDonThuocException("Đơn thuốc không còn tồn tại. Hãy làm mới danh sách.");
            }, "Không thể tải chi tiết đơn thuốc.", token);
        }

        private static async Task ChayAsync(Func<UserSession, Action, Task> thaoTac, string loiChung,
            CancellationToken token)
        {
            await ChayAsync<bool>(async (phien, kiemTra) =>
            {
                await thaoTac(phien, kiemTra).ConfigureAwait(false);
                return true;
            }, loiChung, token).ConfigureAwait(false);
        }

        private static async Task<T> ChayAsync<T>(Func<UserSession, Action, Task<T>> thaoTac, string loiChung,
            CancellationToken token)
        {
            UserSession phien = TaiKhoanBLL.YeuCauVaiTro(TaiKhoanBLL.VaiTroAdmin);
            Action kiemTra = () =>
            {
                token.ThrowIfCancellationRequested();
                if (!ReferenceEquals(phien, TaiKhoanBLL.PhienHienTai))
                {
                    throw new UnauthorizedAccessException("Phiên quản trị đã thay đổi.");
                }
            };

            try
            {
                kiemTra();
                await DonThuocDAL.XacMinhQuyenAdminAsync(phien.MaTaiKhoan, TaiKhoanBLL.VaiTroAdmin, kiemTra, token)
                    .ConfigureAwait(false);
                return await thaoTac(phien, kiemTra).ConfigureAwait(false);
            }
            catch (Exception ex) when (ex is SqlException || ex is ConfigurationErrorsException ||
                ex is InvalidOperationException || ex is ArgumentException)
            {
                kiemTra();
                switch ((ex as SqlException)?.Number)
                {
                    case 1205:
                    case 1222:
                    case -2:
                        throw new LoiDonThuocException("Hệ thống đang bận xử lý dữ liệu khác. Hãy thử lại.");
                    default:
                        throw new LoiDonThuocException(loiChung);
                }
            }
        }

        public sealed class LoiDonThuocException : Exception
        {
            internal LoiDonThuocException(string thongBao)
                : base(thongBao)
            {
            }
        }
    }
}
