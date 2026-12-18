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
    public static class KeDonThuocBacSiBLL
    {
        public const int DoDaiTuKhoa = KeDonThuocBacSiDAL.DoDaiTuKhoa;
        public const int DoDaiCachDung = KeDonThuocBacSiDAL.DoDaiCachDung;

        public static Task<DanhSachDonThuocBacSiDTO> TaiDanhSachAsync(string tuKhoa, DateTime? ngayKeDon,
            string trangThai, CancellationToken token)
        {
            return ChayAsync((phien, kiemTra) =>
            {
                string tuKhoaTim = (tuKhoa ?? string.Empty).Trim();
                if (tuKhoaTim.Length > DoDaiTuKhoa || tuKhoaTim.Any(char.IsControl))
                {
                    throw new LoiKeDonThuocBacSiException(
                        $"Từ khóa không hợp lệ hoặc vượt quá {DoDaiTuKhoa} ký tự.");
                }

                if (ngayKeDon.HasValue && (ngayKeDon.Value.Date < new DateTime(1753, 1, 1) ||
                    ngayKeDon.Value.Date >= DateTime.MaxValue.Date))
                {
                    throw new LoiKeDonThuocBacSiException("Ngày kê đơn lọc không hợp lệ.");
                }

                if (trangThai != null && !TrangThaiDonThuoc.TatCa.Contains(trangThai))
                {
                    throw new LoiKeDonThuocBacSiException("Trạng thái lọc không hợp lệ.");
                }

                return KeDonThuocBacSiDAL.TaiDanhSachAsync(phien.MaTaiKhoan, TaiKhoanBLL.VaiTroBacSi,
                    tuKhoaTim, ngayKeDon?.Date, trangThai, kiemTra, token);
            }, "Không thể tải danh sách đơn thuốc.", token);
        }

        public static Task<List<PhieuKhamChoKeDonBacSiDTO>> TaiPhieuKhamChoKeDonAsync(CancellationToken token)
        {
            return ChayAsync((phien, kiemTra) => KeDonThuocBacSiDAL.TaiPhieuKhamChoKeDonAsync(
                phien.MaTaiKhoan, TaiKhoanBLL.VaiTroBacSi, kiemTra, token),
                "Không thể tải phiếu khám đủ điều kiện kê đơn.", token);
        }

        public static async Task<int> TaoDonThuocAsync(int maPhieuKham, CancellationToken token)
        {
            if (maPhieuKham <= 0)
            {
                throw new LoiKeDonThuocBacSiException("Mã phiếu khám không hợp lệ.");
            }

            try
            {
                return await ChayAsync((phien, kiemTra) => KeDonThuocBacSiDAL.TaoDonThuocAsync(
                    phien.MaTaiKhoan, TaiKhoanBLL.VaiTroBacSi, maPhieuKham, kiemTra, token),
                    "Không thể tạo đơn thuốc.", token).ConfigureAwait(false);
            }
            catch (LoiKeDonThuocBacSiException ex) when (LaLoiSql(ex, 2601, 2627))
            {
                throw new LoiKeDonThuocBacSiException(
                    "Phiếu khám đã có đơn thuốc. Mỗi phiếu khám chỉ được kê tối đa một đơn.", ex);
            }
        }

        public static Task<DieuHuongKeDonBacSiDTO> TaiDieuHuongKeDonAsync(int maPhieuKham, CancellationToken token)
        {
            if (maPhieuKham <= 0)
            {
                throw new LoiKeDonThuocBacSiException("Mã phiếu khám không hợp lệ.");
            }

            return ChayAsync((phien, kiemTra) => KeDonThuocBacSiDAL.TaiDieuHuongKeDonAsync(
                phien.MaTaiKhoan, TaiKhoanBLL.VaiTroBacSi, maPhieuKham, kiemTra, token),
                "Không thể kiểm tra phiếu khám để kê đơn.", token);
        }

        public static Task<DonThuocBacSiChiTietDTO> TaiChiTietDonAsync(int maDonThuoc, CancellationToken token)
        {
            if (maDonThuoc <= 0)
            {
                throw new LoiKeDonThuocBacSiException("Mã đơn thuốc không hợp lệ.");
            }

            return ChayAsync(async (phien, kiemTra) =>
            {
                DonThuocBacSiChiTietDTO chiTiet = await KeDonThuocBacSiDAL.TaiChiTietDonAsync(
                    phien.MaTaiKhoan, TaiKhoanBLL.VaiTroBacSi, maDonThuoc, kiemTra, token).ConfigureAwait(false);
                return chiTiet ?? throw new LoiKeDonThuocBacSiException(
                    "Không tìm thấy đơn thuốc hoặc bạn không có quyền xem.");
            }, "Không thể tải chi tiết đơn thuốc.", token);
        }

        public static Task<List<ThuocDTO>> TaiDanhSachThuocAsync(CancellationToken token)
        {
            return ChayAsync((phien, kiemTra) => KeDonThuocBacSiDAL.TaiDanhSachThuocAsync(
                phien.MaTaiKhoan, TaiKhoanBLL.VaiTroBacSi, kiemTra, token),
                "Không thể tải danh sách thuốc.", token);
        }

        public static async Task ThemDongThuocAsync(int maDonThuoc, int maThuoc, int soLuong, string cachDung,
            CancellationToken token)
        {
            KiemTraDongThuoc(maDonThuoc, maThuoc, soLuong, cachDung, out string cachDungChuan);
            try
            {
                await ChayAsync((phien, kiemTra) => KeDonThuocBacSiDAL.ThemDongThuocAsync(
                    phien.MaTaiKhoan, TaiKhoanBLL.VaiTroBacSi, maDonThuoc, maThuoc, soLuong, cachDungChuan,
                    kiemTra, token), "Không thể thêm thuốc vào đơn.", token).ConfigureAwait(false);
            }
            catch (LoiKeDonThuocBacSiException ex) when (LaLoiSql(ex, 8152, 2628))
            {
                throw new LoiKeDonThuocBacSiException(
                    "Cách dùng vượt quá giới hạn lưu trữ hiện tại của cơ sở dữ liệu.", ex);
            }
        }

        public static async Task CapNhatDongThuocAsync(int maDonThuoc, int maChiTiet, int maThuocMoi,
            int soLuongMoi, string cachDung, int maThuocLucMo, CancellationToken token)
        {
            if (maChiTiet <= 0)
            {
                throw new LoiKeDonThuocBacSiException("Mã dòng thuốc không hợp lệ.");
            }

            if (maThuocLucMo <= 0)
            {
                throw new LoiKeDonThuocBacSiException("Loại thuốc ban đầu của dòng thuốc không hợp lệ.");
            }

            KiemTraDongThuoc(maDonThuoc, maThuocMoi, soLuongMoi, cachDung, out string cachDungChuan);
            try
            {
                await ChayAsync((phien, kiemTra) => KeDonThuocBacSiDAL.CapNhatDongThuocAsync(
                    phien.MaTaiKhoan, TaiKhoanBLL.VaiTroBacSi, maDonThuoc, maChiTiet, maThuocMoi, soLuongMoi,
                    cachDungChuan, maThuocLucMo, kiemTra, token), "Không thể cập nhật dòng thuốc.", token)
                    .ConfigureAwait(false);
            }
            catch (LoiKeDonThuocBacSiException ex) when (LaLoiSql(ex, 8152, 2628))
            {
                throw new LoiKeDonThuocBacSiException(
                    "Cách dùng vượt quá giới hạn lưu trữ hiện tại của cơ sở dữ liệu.", ex);
            }
        }

        public static Task XoaDongThuocAsync(int maDonThuoc, int maChiTiet, CancellationToken token)
        {
            if (maDonThuoc <= 0 || maChiTiet <= 0)
            {
                throw new LoiKeDonThuocBacSiException("Thông tin dòng thuốc cần xóa không hợp lệ.");
            }

            return ChayAsync((phien, kiemTra) => KeDonThuocBacSiDAL.XoaDongThuocAsync(
                phien.MaTaiKhoan, TaiKhoanBLL.VaiTroBacSi, maDonThuoc, maChiTiet, kiemTra, token),
                "Không thể xóa dòng thuốc.", token);
        }

        public static Task ChotDonThuocAsync(int maDonThuoc, CancellationToken token)
        {
            if (maDonThuoc <= 0)
            {
                throw new LoiKeDonThuocBacSiException("Mã đơn thuốc không hợp lệ.");
            }

            return ChayAsync((phien, kiemTra) => KeDonThuocBacSiDAL.ChotDonThuocAsync(
                phien.MaTaiKhoan, TaiKhoanBLL.VaiTroBacSi, maDonThuoc, kiemTra, token),
                "Không thể chốt đơn thuốc.", token);
        }

        public static Task MoLaiDonThuocAsync(int maDonThuoc, CancellationToken token)
        {
            if (maDonThuoc <= 0)
            {
                throw new LoiKeDonThuocBacSiException("Mã đơn thuốc không hợp lệ.");
            }

            return ChayAsync((phien, kiemTra) => KeDonThuocBacSiDAL.MoLaiDonThuocAsync(
                phien.MaTaiKhoan, TaiKhoanBLL.VaiTroBacSi, maDonThuoc, kiemTra, token),
                "Không thể mở lại đơn thuốc.", token);
        }

        private static void KiemTraDongThuoc(int maDonThuoc, int maThuoc, int soLuong, string cachDung,
            out string cachDungChuan)
        {
            if (maDonThuoc <= 0)
            {
                throw new LoiKeDonThuocBacSiException("Mã đơn thuốc không hợp lệ.");
            }

            if (maThuoc <= 0)
            {
                throw new LoiKeDonThuocBacSiException("Vui lòng chọn thuốc.");
            }

            if (soLuong <= 0)
            {
                throw new LoiKeDonThuocBacSiException("Số lượng thuốc phải là số nguyên lớn hơn 0.");
            }

            cachDungChuan = string.IsNullOrWhiteSpace(cachDung) ? null : cachDung.Trim();
            if (cachDungChuan != null && cachDungChuan.Length > DoDaiCachDung)
            {
                throw new LoiKeDonThuocBacSiException($"Cách dùng tối đa {DoDaiCachDung} ký tự.");
            }
        }

        private static bool LaLoiSql(Exception ex, params int[] maLoi)
        {
            SqlException sql = ex == null ? null : ex.InnerException as SqlException;
            return sql != null && Array.IndexOf(maLoi, sql.Number) >= 0;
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
                        throw new LoiKeDonThuocBacSiException("Hệ thống đang bận xử lý dữ liệu khác. Hãy thử lại.", ex);
                    default:
                        throw new LoiKeDonThuocBacSiException(loiChung, ex);
                }
            }
        }
    }
}
