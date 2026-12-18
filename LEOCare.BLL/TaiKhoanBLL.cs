using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;
using LEOCare.DAL;
using LEOCare.Models;

namespace LEOCare.BLL
{
    public static class TaiKhoanBLL
    {
        public const string VaiTroAdmin = "Admin";
        public const string VaiTroBacSi = "BacSi";
        public const int DoDaiTenDangNhapToiDa = TaiKhoanDAL.DoDaiTenDangNhapToiDa;

        private static UserSession phienHienTai;

        public static UserSession PhienHienTai => Volatile.Read(ref phienHienTai);

        public static async Task<(PhieuXacThuc Phieu, bool LoiKetNoi)> XacThucAsync(
            string tenDangNhap, string matKhau, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            tenDangNhap = tenDangNhap?.Trim();
            if (string.IsNullOrEmpty(tenDangNhap) || tenDangNhap.Length > DoDaiTenDangNhapToiDa ||
                string.IsNullOrEmpty(matKhau))
            {
                return (null, false);
            }

            TaiKhoanDTO taiKhoan;
            try
            {
                taiKhoan = await TaiKhoanDAL.TimTheoTenDangNhapAsync(tenDangNhap, cancellationToken)
                    .ConfigureAwait(false);
            }
            catch (Exception ex) when (ex is SqlException || ex is ConfigurationErrorsException ||
                ex is InvalidOperationException || ex is ArgumentException)
            {
                cancellationToken.ThrowIfCancellationRequested();
                return (null, true);
            }

            if (taiKhoan == null || !taiKhoan.TrangThai || taiKhoan.DaXoa ||
                (taiKhoan.VaiTro != VaiTroAdmin && taiKhoan.VaiTro != VaiTroBacSi))
            {
                return (null, false);
            }

            bool matKhauDung = await Task.Run(
                () => MatKhauHasher.XacMinh(matKhau, taiKhoan.MatKhau, taiKhoan.Salt), cancellationToken)
                .ConfigureAwait(false);
            cancellationToken.ThrowIfCancellationRequested();
            if (!matKhauDung)
            {
                return (null, false);
            }

            // Xác thực chỉ trả danh tính. Chỉ màn hình đăng nhập còn hoạt động mới mở phiên.
            var nguoiDung = new UserSession(taiKhoan.MaTaiKhoan, taiKhoan.TenDangNhap, taiKhoan.VaiTro);
            return (new PhieuXacThuc(nguoiDung, cancellationToken), false);
        }

        public static UserSession BatDauPhien(PhieuXacThuc phieu)
        {
            if (phieu == null)
            {
                throw new ArgumentNullException(nameof(phieu));
            }

            UserSession phien = phieu.LayDanhTinh();
            if (Interlocked.CompareExchange(ref phienHienTai, phien, null) != null)
            {
                throw new InvalidOperationException("Đã có phiên đăng nhập.");
            }

            return phien;
        }

        public static void DangXuat()
        {
            Interlocked.Exchange(ref phienHienTai, null);
        }

        public static UserSession YeuCauVaiTro(string vaiTro)
        {
            UserSession phien = PhienHienTai;
            if (phien == null)
            {
                throw new UnauthorizedAccessException("Chưa đăng nhập hoặc phiên làm việc đã kết thúc.");
            }

            if (phien.VaiTro != vaiTro)
            {
                throw new UnauthorizedAccessException("Phiên hiện tại không có quyền truy cập khu vực này.");
            }

            return phien;
        }

        public sealed class PhieuXacThuc
        {
            private readonly CancellationToken cancellationToken;
            private UserSession nguoiDung;

            internal PhieuXacThuc(UserSession nguoiDung, CancellationToken cancellationToken)
            {
                this.nguoiDung = nguoiDung;
                this.cancellationToken = cancellationToken;
            }

            internal UserSession LayDanhTinh()
            {
                cancellationToken.ThrowIfCancellationRequested();
                return Interlocked.Exchange(ref nguoiDung, null) ??
                    throw new InvalidOperationException("Kết quả xác thực đã được sử dụng.");
            }
        }
    }
}
