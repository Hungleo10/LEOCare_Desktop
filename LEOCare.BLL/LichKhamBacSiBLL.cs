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
    public static class LichKhamBacSiBLL
    {
        public const int DoDaiTuKhoa = LichKhamBacSiDAL.DoDaiTuKhoa;

        public static Task<BacSiLichKhamDTO> TaiHoSoBacSiAsync(CancellationToken token)
        {
            return ChayAsync((phien, kiemTra) => LichKhamBacSiDAL.TaiHoSoBacSiAsync(phien.MaTaiKhoan,
                TaiKhoanBLL.VaiTroBacSi, kiemTra, token), "Không thể tải hồ sơ bác sĩ.", token);
        }

        public static Task<DanhSachLichKhamBacSiDTO> TaiAsync(string tuKhoa, DateTime? ngayKham, string trangThai,
            CancellationToken token)
        {
            return ChayAsync((phien, kiemTra) =>
            {
                string tenBenhNhan = (tuKhoa ?? string.Empty).Trim();
                if (tenBenhNhan.Length > DoDaiTuKhoa || tenBenhNhan.Any(char.IsControl))
                {
                    throw new LoiLichKhamException(
                        $"Tên bệnh nhân tìm kiếm không hợp lệ hoặc vượt quá {DoDaiTuKhoa} ký tự.");
                }

                if (ngayKham.HasValue && ngayKham.Value == DateTime.MinValue)
                {
                    throw new LoiLichKhamException("Ngày khám lọc không hợp lệ.");
                }

                if (trangThai != null && !TrangThaiLichHen.TatCa.Contains(trangThai))
                {
                    throw new LoiLichKhamException("Trạng thái lọc không hợp lệ.");
                }

                // Giờ Việt Nam (UTC+7) dùng để xếp lịch sắp tới lên trước, lịch cũ phía sau.
                DateTime bayGio = DateTime.UtcNow.AddHours(7);
                return LichKhamBacSiDAL.TaiAsync(phien.MaTaiKhoan, TaiKhoanBLL.VaiTroBacSi, tenBenhNhan,
                    ngayKham?.Date, trangThai, bayGio, kiemTra, token);
            }, "Không thể tải lịch khám.", token);
        }

        public static Task<LichKhamBacSiDTO> TaiChiTietAsync(int maLichHen, CancellationToken token)
        {
            return ChayAsync(async (phien, kiemTra) =>
            {
                if (maLichHen <= 0)
                {
                    throw new LoiLichKhamException("Mã lịch hẹn không hợp lệ.");
                }

                LichKhamBacSiDTO chiTiet = await LichKhamBacSiDAL.TaiChiTietAsync(phien.MaTaiKhoan,
                    TaiKhoanBLL.VaiTroBacSi, maLichHen, kiemTra, token).ConfigureAwait(false);
                return chiTiet ?? throw new LoiLichKhamException(
                    "Không tìm thấy lịch hẹn hoặc bạn không có quyền xem.");
            }, "Không thể tải chi tiết lịch hẹn.", token);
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
            UserSession phien = TaiKhoanBLL.YeuCauVaiTro(TaiKhoanBLL.VaiTroBacSi);
            Action kiemTra = () =>
            {
                token.ThrowIfCancellationRequested();
                if (!ReferenceEquals(phien, TaiKhoanBLL.PhienHienTai))
                {
                    throw new UnauthorizedAccessException("Phiên đăng nhập đã thay đổi.");
                }
            };

            try
            {
                kiemTra();
                await LichKhamBacSiDAL.XacMinhQuyenBacSiAsync(phien.MaTaiKhoan, TaiKhoanBLL.VaiTroBacSi, kiemTra,
                    token).ConfigureAwait(false);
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
                        throw new LoiLichKhamException("Hệ thống đang bận xử lý dữ liệu khác. Hãy thử lại.", ex);
                    default:
                        throw new LoiLichKhamException(loiChung, ex);
                }
            }
        }

        public sealed class LoiLichKhamException : Exception
        {
            internal LoiLichKhamException(string thongBao)
                : base(thongBao)
            {
            }

            internal LoiLichKhamException(string thongBao, Exception innerException)
                : base(thongBao, innerException)
            {
            }
        }
    }
}
