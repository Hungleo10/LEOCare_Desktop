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
    public static class PhieuKhamBLL
    {
        public const int DoDaiTuKhoa = PhieuKhamDAL.DoDaiTuKhoa;

        public static DateTime BayGio => DateTime.UtcNow.AddHours(7);
        public static DateTime HomNay => BayGio.Date;

        public static Task<DanhSachPhieuKhamDTO> TaiAsync(string tuKhoa, int? maBacSi, DateTime? ngayKham,
            CancellationToken token)
        {
            return ChayAsync((phien, kiemTra) =>
            {
                string tuKhoaTim = (tuKhoa ?? string.Empty).Trim();
                if (tuKhoaTim.Length > DoDaiTuKhoa || tuKhoaTim.Any(char.IsControl))
                {
                    throw new LoiPhieuKhamException($"Từ khóa không hợp lệ hoặc vượt quá {DoDaiTuKhoa} ký tự.");
                }

                if (maBacSi.HasValue && maBacSi.Value <= 0)
                {
                    throw new LoiPhieuKhamException("Bác sĩ lọc không hợp lệ.");
                }

                if (ngayKham.HasValue && ngayKham.Value == DateTime.MinValue)
                {
                    throw new LoiPhieuKhamException("Ngày khám lọc không hợp lệ.");
                }

                DateTime homNay = HomNay;
                DateTime dauThang = new DateTime(homNay.Year, homNay.Month, 1);
                return PhieuKhamDAL.TaiAsync(phien.MaTaiKhoan, TaiKhoanBLL.VaiTroAdmin, tuKhoaTim,
                    maBacSi, ngayKham?.Date, homNay, dauThang, dauThang.AddMonths(1), kiemTra, token);
            }, "Không thể tải danh sách phiếu khám.", token);
        }

        public static Task<PhieuKhamDTO> TaiChiTietAsync(int maPhieuKham, CancellationToken token)
        {
            return ChayAsync(async (phien, kiemTra) =>
            {
                if (maPhieuKham <= 0)
                {
                    throw new LoiPhieuKhamException("Mã phiếu khám không hợp lệ.");
                }

                PhieuKhamDTO chiTiet = await PhieuKhamDAL.TaiChiTietAsync(phien.MaTaiKhoan, TaiKhoanBLL.VaiTroAdmin,
                    maPhieuKham, kiemTra, token).ConfigureAwait(false);
                return chiTiet ?? throw new LoiPhieuKhamException("Phiếu khám không còn tồn tại. Hãy làm mới danh sách.");
            }, "Không thể tải chi tiết phiếu khám.", token);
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
                await PhieuKhamDAL.XacMinhQuyenAdminAsync(phien.MaTaiKhoan, TaiKhoanBLL.VaiTroAdmin, kiemTra, token)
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
                        throw new LoiPhieuKhamException("Hệ thống đang bận xử lý dữ liệu khác. Hãy thử lại.");
                    default:
                        throw new LoiPhieuKhamException(loiChung);
                }
            }
        }

        public sealed class LoiPhieuKhamException : Exception
        {
            internal LoiPhieuKhamException(string thongBao)
                : base(thongBao)
            {
            }
        }
    }
}
