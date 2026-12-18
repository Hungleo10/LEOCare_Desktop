using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using LEOCare.DAL;
using LEOCare.Models;

namespace LEOCare.BLL
{
    public static class LichSuKhamBacSiBLL
    {
        public const int DoDaiTuKhoa = LichSuKhamBacSiDAL.DoDaiTuKhoa;

        public static Task<DanhSachLichSuKhamBacSiDTO> TaiAsync(string tuKhoa, DateTime? tuNgay, DateTime? denNgay,
            CancellationToken token)
        {
            return ChayAsync((phien, kiemTra) =>
            {
                string tuKhoaTim = (tuKhoa ?? string.Empty).Trim();
                if (tuKhoaTim.Length > DoDaiTuKhoa || tuKhoaTim.Any(char.IsControl))
                {
                    throw new LoiLichSuKhamException(
                        $"Từ khóa không hợp lệ hoặc vượt quá {DoDaiTuKhoa} ký tự.");
                }

                if (tuNgay.HasValue && tuNgay.Value == DateTime.MinValue)
                {
                    throw new LoiLichSuKhamException("Ngày bắt đầu lọc không hợp lệ.");
                }

                if (denNgay.HasValue && (denNgay.Value == DateTime.MinValue ||
                    denNgay.Value.Date >= DateTime.MaxValue.Date))
                {
                    throw new LoiLichSuKhamException("Ngày kết thúc lọc không hợp lệ.");
                }

                if (tuNgay.HasValue && denNgay.HasValue && tuNgay.Value.Date > denNgay.Value.Date)
                {
                    throw new LoiLichSuKhamException(
                        "Khoảng thời gian không hợp lệ: Từ ngày phải nhỏ hơn hoặc bằng Đến ngày.");
                }

                DateTime bayGio = DateTime.UtcNow.AddHours(7);
                DateTime dauThang = new DateTime(bayGio.Year, bayGio.Month, 1);
                DateTime? denNgaySau = denNgay.HasValue ? (DateTime?)denNgay.Value.Date.AddDays(1) : null;
                return LichSuKhamBacSiDAL.TaiAsync(phien.MaTaiKhoan, TaiKhoanBLL.VaiTroBacSi, tuKhoaTim,
                    tuNgay?.Date, denNgaySau, dauThang, dauThang.AddMonths(1), kiemTra, token);
            }, "Không thể tải lịch sử khám.", token);
        }

        public static Task<LichSuKhamBacSiDTO> TaiChiTietAsync(int maPhieuKham, CancellationToken token)
        {
            return ChayAsync(async (phien, kiemTra) =>
            {
                if (maPhieuKham <= 0)
                {
                    throw new LoiLichSuKhamException("Mã phiếu khám không hợp lệ.");
                }

                LichSuKhamBacSiDTO chiTiet = await LichSuKhamBacSiDAL.TaiChiTietAsync(phien.MaTaiKhoan,
                    TaiKhoanBLL.VaiTroBacSi, maPhieuKham, kiemTra, token).ConfigureAwait(false);
                return chiTiet ?? throw new LoiLichSuKhamException(
                    "Không tìm thấy phiếu khám hoặc bạn không có quyền xem.");
            }, "Không thể tải chi tiết phiếu khám.", token);
        }

        public static Task<List<LichSuKhamBacSiDTO>> TaiLichSuBenhNhanAsync(int maBenhNhan, CancellationToken token)
        {
            return ChayAsync(async (phien, kiemTra) =>
            {
                if (maBenhNhan <= 0)
                {
                    throw new LoiLichSuKhamException("Mã bệnh nhân không hợp lệ.");
                }

                return await LichSuKhamBacSiDAL.TaiLichSuBenhNhanAsync(phien.MaTaiKhoan,
                    TaiKhoanBLL.VaiTroBacSi, maBenhNhan, kiemTra, token).ConfigureAwait(false);
            }, "Không thể tải lịch sử khám của bệnh nhân.", token);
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
                        throw new LoiLichSuKhamException("Hệ thống đang bận xử lý dữ liệu khác. Hãy thử lại.", ex);
                    default:
                        throw new LoiLichSuKhamException(loiChung, ex);
                }
            }
        }

        public sealed class LoiLichSuKhamException : Exception
        {
            internal LoiLichSuKhamException(string thongBao)
                : base(thongBao)
            {
            }

            internal LoiLichSuKhamException(string thongBao, Exception innerException)
                : base(thongBao, innerException)
            {
            }
        }
    }
}
