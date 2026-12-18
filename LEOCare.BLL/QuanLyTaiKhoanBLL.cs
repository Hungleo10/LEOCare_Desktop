using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using LEOCare.DAL;
using LEOCare.Models;
using KetQuaGhi = LEOCare.DAL.QuanLyTaiKhoanDAL.KetQuaGhi;
using ThaoTac = LEOCare.DAL.QuanLyTaiKhoanDAL.ThaoTac;

namespace LEOCare.BLL
{
    public static class QuanLyTaiKhoanBLL
    {
        // Vai trò cũ chỉ còn dùng để DAL bảo vệ liên kết hồ sơ bệnh nhân cũ; không còn trong CacVaiTro.
        private const string VaiTroBenhNhan = "BenhNhan";
        private const string MauTenDangNhap = @"\A[A-Za-z0-9._]{4,50}\z";
        private const string LoiDangBan = "Đang có thao tác dữ liệu khác. Hãy làm mới và thử lại.";
        private const string LoiMatQuyen = "Tài khoản hiện tại không còn quyền quản trị.";
        private const int DoDaiMatKhauToiDa = 32767; // Giới hạn ô nhập của màn hình đăng nhập hiện tại.

        public static IReadOnlyList<string> CacVaiTro { get; } = Array.AsReadOnly(
            new[] { TaiKhoanBLL.VaiTroAdmin, TaiKhoanBLL.VaiTroBacSi });

        public static Task<DanhSachTaiKhoanDTO> TaiAsync(string tuKhoa, string vaiTro, bool? trangThai, CancellationToken token)
        {
            return DocAsync(phien =>
            {
                string tuKhoaLoc = (tuKhoa ?? string.Empty).Trim();
                if (tuKhoaLoc.Length > QuanLyTaiKhoanDAL.DoDaiTuKhoa || tuKhoaLoc.Any(char.IsControl))
                {
                    throw new LoiQuanLyTaiKhoanException("Từ khóa không hợp lệ hoặc vượt quá 50 ký tự.");
                }

                if (vaiTro != null && !CacVaiTro.Contains(vaiTro))
                {
                    throw new LoiQuanLyTaiKhoanException("Vai trò lọc không hợp lệ.");
                }

                return QuanLyTaiKhoanDAL.TaiAsync(phien.MaTaiKhoan, TaiKhoanBLL.VaiTroAdmin,
                    TaiKhoanBLL.VaiTroBacSi, tuKhoaLoc, vaiTro, trangThai, token);
            }, "Không thể tải danh sách tài khoản.", token);
        }

        public static Task<ChiTietTaiKhoanDTO> TaiChiTietAsync(int ma, CancellationToken token)
        {
            return DocAsync(async phien =>
            {
                ChiTietTaiKhoanDTO chiTiet = await QuanLyTaiKhoanDAL.TaiChiTietAsync(
                    phien.MaTaiKhoan, TaiKhoanBLL.VaiTroAdmin, TaiKhoanBLL.VaiTroBacSi, ma, token).ConfigureAwait(false);
                if (chiTiet == null)
                {
                    throw new LoiQuanLyTaiKhoanException("Tài khoản không còn trong danh sách. Hãy làm mới.");
                }

                return chiTiet;
            }, "Không thể tải chi tiết tài khoản.", token);
        }

        public static IReadOnlyDictionary<string, string> KiemTraThongTin(string tenDangNhap, string vaiTro)
        {
            TaiKhoanBLL.YeuCauVaiTro(TaiKhoanBLL.VaiTroAdmin);
            var loi = new Dictionary<string, string>();
            KiemTraThongTin(tenDangNhap, vaiTro, loi);
            return loi;
        }

        public static IReadOnlyDictionary<string, string> KiemTraMatKhau(string matKhau, string xacNhan)
        {
            TaiKhoanBLL.YeuCauVaiTro(TaiKhoanBLL.VaiTroAdmin);
            var loi = new Dictionary<string, string>();
            KiemTraMatKhau(matKhau, xacNhan, loi);
            return loi;
        }

        private static void KiemTraThongTin(string tenDangNhap, string vaiTro, Dictionary<string, string> loi)
        {
            if (tenDangNhap == null || tenDangNhap.Length > TaiKhoanBLL.DoDaiTenDangNhapToiDa ||
                !ValidationHelper.PhuHopMau(tenDangNhap, MauTenDangNhap))
            {
                loi.Add(nameof(QuanLyTaiKhoanDTO.TenDangNhap),
                    "Tên đăng nhập phải có 4–50 ký tự: chữ cái ASCII, chữ số, dấu chấm hoặc gạch dưới.");
            }

            if (!CacVaiTro.Contains(vaiTro))
            {
                loi.Add(nameof(QuanLyTaiKhoanDTO.VaiTro), "Chọn vai trò hợp lệ.");
            }
        }

        private static void KiemTraMatKhau(string matKhau, string xacNhan, Dictionary<string, string> loi)
        {
            if (matKhau != null && matKhau.Length > DoDaiMatKhauToiDa)
            {
                loi.Add(nameof(matKhau), "Mật khẩu vượt quá độ dài màn hình đăng nhập hỗ trợ.");
            }
            else if (matKhau == null || matKhau.Length < 8 || !matKhau.Any(char.IsUpper) ||
                !matKhau.Any(char.IsLower) || !matKhau.Any(char.IsDigit))
            {
                loi.Add(nameof(matKhau), "Mật khẩu cần ít nhất 8 ký tự, có chữ hoa, chữ thường và chữ số.");
            }

            if (string.IsNullOrEmpty(xacNhan) || !string.Equals(matKhau, xacNhan, StringComparison.Ordinal))
            {
                loi.Add(nameof(xacNhan), "Xác nhận mật khẩu phải khớp với mật khẩu.");
            }
        }

        public static Task ThemAsync(string tenDangNhap, string vaiTro, string matKhau, string xacNhan, CancellationToken token)
        {
            return GhiAsync(ThaoTac.Them, null, tenDangNhap, vaiTro, matKhau, xacNhan, token);
        }

        public static Task SuaAsync(QuanLyTaiKhoanDTO banDau, string tenDangNhap, string vaiTro, CancellationToken token)
        {
            return GhiAsync(ThaoTac.Sua, banDau, tenDangNhap, vaiTro, null, null, token);
        }

        public static Task DatLaiMatKhauAsync(QuanLyTaiKhoanDTO banDau, string matKhau, string xacNhan, CancellationToken token)
        {
            return GhiAsync(ThaoTac.DatLaiMatKhau, banDau, null, null, matKhau, xacNhan, token);
        }

        public static Task DoiTrangThaiAsync(QuanLyTaiKhoanDTO banDau, CancellationToken token)
        {
            return GhiAsync(ThaoTac.DoiTrangThai, banDau, null, null, null, null, token);
        }

        public static Task XoaMemAsync(QuanLyTaiKhoanDTO banDau, CancellationToken token)
        {
            return GhiAsync(ThaoTac.XoaMem, banDau, null, null, null, null, token);
        }

        private static async Task<T> DocAsync<T>(Func<UserSession, Task<T>> doc, string thongBao, CancellationToken token)
        {
            UserSession phien = TaiKhoanBLL.YeuCauVaiTro(TaiKhoanBLL.VaiTroAdmin);
            try
            {
                KiemTraPhien(phien, token);
                T duLieu = await doc(phien).ConfigureAwait(false);
                KiemTraPhien(phien, token);
                return duLieu;
            }
            catch (Exception ex) when (LaLoiDuLieu(ex))
            {
                KiemTraPhien(phien, token);
                throw new LoiQuanLyTaiKhoanException(thongBao);
            }
        }

        private static async Task GhiAsync(ThaoTac thaoTac, QuanLyTaiKhoanDTO banDau, string tenDangNhap,
            string vaiTro, string matKhau, string xacNhan, CancellationToken token)
        {
            UserSession phien = TaiKhoanBLL.YeuCauVaiTro(TaiKhoanBLL.VaiTroAdmin);
            KiemTraPhien(phien, token);
            if (thaoTac != ThaoTac.Them && (banDau == null ||
                banDau.TenDangNhap == null || banDau.VaiTro == null))
            {
                throw new LoiQuanLyTaiKhoanException("Không có thông tin tài khoản để thực hiện thao tác.");
            }

            var loi = new Dictionary<string, string>();
            if (thaoTac == ThaoTac.Them || thaoTac == ThaoTac.Sua)
            {
                KiemTraThongTin(tenDangNhap, vaiTro, loi);
            }

            bool ghiMatKhau = thaoTac == ThaoTac.Them || thaoTac == ThaoTac.DatLaiMatKhau;
            if (ghiMatKhau)
            {
                KiemTraMatKhau(matKhau, xacNhan, loi);
            }

            if (loi.Count > 0)
            {
                throw new LoiQuanLyTaiKhoanException("Kiểm tra lại các trường được đánh dấu.", loi);
            }

            if (banDau?.MaTaiKhoan == phien.MaTaiKhoan &&
                (thaoTac == ThaoTac.XoaMem || (thaoTac == ThaoTac.DoiTrangThai && banDau.TrangThai) ||
                 (thaoTac == ThaoTac.Sua && vaiTro != TaiKhoanBLL.VaiTroAdmin)))
            {
                throw LoiTuVoHieuHoa();
            }

            try
            {
                string hash = null;
                string salt = null;
                if (ghiMatKhau)
                {
                    (hash, salt) = await Task.Run(() => MatKhauHasher.TaoHash(matKhau), token).ConfigureAwait(false);
                }

                KiemTraPhien(phien, token);
                KetQuaGhi ketQua = await QuanLyTaiKhoanDAL.GhiAsync(thaoTac, phien.MaTaiKhoan,
                    TaiKhoanBLL.VaiTroAdmin, TaiKhoanBLL.VaiTroBacSi, VaiTroBenhNhan, banDau, tenDangNhap, vaiTro,
                    hash, salt, () => KiemTraPhien(phien, token), token).ConfigureAwait(false);
                if (ketQua != KetQuaGhi.ThanhCong)
                {
                    KiemTraPhien(phien, token);
                }

                switch (ketQua)
                {
                    case KetQuaGhi.ThanhCong: return;
                    case KetQuaGhi.MatQuyen: throw new UnauthorizedAccessException(LoiMatQuyen);
                    case KetQuaGhi.KhongTonTai:
                        throw new LoiQuanLyTaiKhoanException("Tài khoản không còn trong danh sách. Hãy làm mới.");
                    case KetQuaGhi.DaThayDoi:
                        throw new LoiQuanLyTaiKhoanException("Tài khoản đã thay đổi. Hãy đóng hộp thoại và tải lại thông tin.");
                    case KetQuaGhi.TrungTenDangNhap: throw LoiTrungTen();
                    case KetQuaGhi.TuVoHieuHoa: throw LoiTuVoHieuHoa();
                    case KetQuaGhi.AdminCuoiCung:
                        throw new LoiQuanLyTaiKhoanException("Hệ thống phải còn ít nhất một Admin đang hoạt động.");
                    case KetQuaGhi.LienKetKhongTuongThich:
                        throw LoiTaiTruong(nameof(QuanLyTaiKhoanDTO.VaiTro), "Vai trò không tương thích với hồ sơ đang liên kết.");
                    case KetQuaGhi.DangBan: throw new LoiQuanLyTaiKhoanException(LoiDangBan);
                    default: throw new LoiQuanLyTaiKhoanException("Không thể cập nhật tài khoản.");
                }
            }
            catch (Exception ex) when (LaLoiDuLieu(ex) || ex is System.Security.Cryptography.CryptographicException)
            {
                KiemTraPhien(phien, token);
                switch ((ex as SqlException)?.Number)
                {
                    case 1205:
                    case 1222:
                        throw new LoiQuanLyTaiKhoanException(LoiDangBan);
                    case 2601 when thaoTac == ThaoTac.Them || thaoTac == ThaoTac.Sua:
                    case 2627 when thaoTac == ThaoTac.Them || thaoTac == ThaoTac.Sua:
                        throw LoiTrungTen();
                    default:
                        throw new LoiQuanLyTaiKhoanException("Không thể cập nhật tài khoản.");
                }
            }
        }

        private static void KiemTraPhien(UserSession phien, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            if (!ReferenceEquals(phien, TaiKhoanBLL.PhienHienTai))
            {
                throw new UnauthorizedAccessException(LoiMatQuyen);
            }
        }

        private static bool LaLoiDuLieu(Exception ex)
        {
            return ex is SqlException || ex is ConfigurationErrorsException ||
                ex is InvalidOperationException || ex is ArgumentException;
        }

        private static LoiQuanLyTaiKhoanException LoiTuVoHieuHoa()
        {
            return new LoiQuanLyTaiKhoanException("Không thể tự khóa, tự xóa mềm hoặc tự hạ quyền tài khoản đang đăng nhập.");
        }

        private static LoiQuanLyTaiKhoanException LoiTrungTen()
        {
            return LoiTaiTruong(nameof(QuanLyTaiKhoanDTO.TenDangNhap),
                "Tên đăng nhập đã được sử dụng, kể cả bởi tài khoản đã xóa mềm.");
        }

        private static LoiQuanLyTaiKhoanException LoiTaiTruong(string truong, string thongBao)
        {
            return new LoiQuanLyTaiKhoanException(thongBao, new Dictionary<string, string> { { truong, thongBao } });
        }

        public sealed class LoiQuanLyTaiKhoanException : Exception
        {
            internal LoiQuanLyTaiKhoanException(string thongBao, IReadOnlyDictionary<string, string> loiTheoTruong = null)
                : base(thongBao)
            {
                LoiTheoTruong = loiTheoTruong;
            }

            public IReadOnlyDictionary<string, string> LoiTheoTruong { get; }
        }
    }
}
