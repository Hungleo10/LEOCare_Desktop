using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;
using LEOCare.DAL;
using LEOCare.Models;

namespace LEOCare.BLL
{
    public static class ChuyenKhoaBLL
    {
        public const int DoDaiTenToiDa = ChuyenKhoaDAL.DoDaiTenToiDa;
        public const int DoDaiMoTaToiDa = ChuyenKhoaDAL.DoDaiMoTaToiDa;
        private const string LoiTrungTen = "Tên chuyên khoa đã tồn tại.";
        private const string LoiConBacSi = "Không thể xóa chuyên khoa đang được bác sĩ tham chiếu.";
        private const string LoiKhongTonTai = "Chuyên khoa không còn tồn tại. Hãy làm mới danh sách.";

        public static async Task<List<ChuyenKhoaDTO>> TaiDanhSachAsync(
            string tuKhoa, CancellationToken cancellationToken)
        {
            UserSession phien = TaiKhoanBLL.YeuCauVaiTro(TaiKhoanBLL.VaiTroAdmin);
            tuKhoa = (tuKhoa ?? string.Empty).Trim();
            if (tuKhoa.Length > DoDaiTenToiDa)
            {
                throw new LoiChuyenKhoaException($"Từ khóa không được vượt quá {DoDaiTenToiDa} ký tự.");
            }

            try
            {
                Action kiemTraPhien = () => KiemTraPhien(phien, cancellationToken);
                List<ChuyenKhoaDTO> danhSach = await ChuyenKhoaDAL.TaiDanhSachAsync(
                    phien.MaTaiKhoan, TaiKhoanBLL.VaiTroAdmin, tuKhoa, kiemTraPhien, cancellationToken)
                    .ConfigureAwait(false);
                KiemTraPhien(phien, cancellationToken);
                return danhSach;
            }
            catch (Exception ex) when (LaLoiNguonDuLieu(ex))
            {
                cancellationToken.ThrowIfCancellationRequested();
                throw new LoiChuyenKhoaException("Không thể tải danh sách chuyên khoa.", ex);
            }
        }

        public static Task ThemAsync(string ten, string moTa, CancellationToken cancellationToken)
        {
            return LuuAsync(null, ten, moTa, cancellationToken);
        }

        public static Task SuaAsync(int ma, string ten, string moTa, CancellationToken cancellationToken)
        {
            return LuuAsync(ma, ten, moTa, cancellationToken);
        }

        public static async Task XoaAsync(int ma, CancellationToken cancellationToken)
        {
            UserSession phien = TaiKhoanBLL.YeuCauVaiTro(TaiKhoanBLL.VaiTroAdmin);
            try
            {
                Action kiemTraPhien = () => KiemTraPhien(phien, cancellationToken);
                bool coBacSi = await ChuyenKhoaDAL.CoBacSiThamChieuAsync(
                    phien.MaTaiKhoan, TaiKhoanBLL.VaiTroAdmin, ma, kiemTraPhien, cancellationToken)
                    .ConfigureAwait(false);
                KiemTraPhien(phien, cancellationToken);
                if (coBacSi)
                {
                    throw new LoiChuyenKhoaException(LoiConBacSi);
                }

                if (await ChuyenKhoaDAL.XoaAsync(phien.MaTaiKhoan, TaiKhoanBLL.VaiTroAdmin, ma, kiemTraPhien,
                    cancellationToken).ConfigureAwait(false) == 0)
                {
                    throw new LoiChuyenKhoaException(LoiKhongTonTai);
                }
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                // FK NO ACTION vẫn bảo vệ thao tác xóa nếu có tham chiếu mới sau bước kiểm tra.
                throw new LoiChuyenKhoaException(LoiConBacSi, ex);
            }
            catch (Exception ex) when (LaLoiNguonDuLieu(ex))
            {
                cancellationToken.ThrowIfCancellationRequested();
                throw new LoiChuyenKhoaException("Không thể xóa chuyên khoa.", ex);
            }
        }

        private static async Task LuuAsync(int? ma, string ten, string moTa, CancellationToken cancellationToken)
        {
            UserSession phien = TaiKhoanBLL.YeuCauVaiTro(TaiKhoanBLL.VaiTroAdmin);
            ten = (ten ?? string.Empty).Trim();
            if (ten.Length == 0)
            {
                throw new LoiChuyenKhoaException("Vui lòng nhập tên chuyên khoa.");
            }

            if (ten.Length > DoDaiTenToiDa)
            {
                throw new LoiChuyenKhoaException($"Tên chuyên khoa không được vượt quá {DoDaiTenToiDa} ký tự.");
            }

            moTa = ValidationHelper.CatKhoangTrangHoacNull(moTa);
            if (moTa != null && moTa.Length > DoDaiMoTaToiDa)
            {
                throw new LoiChuyenKhoaException($"Mô tả không được vượt quá {DoDaiMoTaToiDa} ký tự.");
            }

            try
            {
                Action kiemTraPhien = () => KiemTraPhien(phien, cancellationToken);
                bool trungTen = await ChuyenKhoaDAL.TrungTenAsync(
                    phien.MaTaiKhoan, TaiKhoanBLL.VaiTroAdmin, ten, ma, kiemTraPhien, cancellationToken)
                    .ConfigureAwait(false);
                KiemTraPhien(phien, cancellationToken);
                if (trungTen)
                {
                    throw new LoiChuyenKhoaException(LoiTrungTen);
                }

                if (await ChuyenKhoaDAL.LuuAsync(phien.MaTaiKhoan, TaiKhoanBLL.VaiTroAdmin, ma, ten,
                    moTa, kiemTraPhien, cancellationToken)
                    .ConfigureAwait(false) == 0)
                {
                    throw new LoiChuyenKhoaException(ma.HasValue ? LoiKhongTonTai : "Không thể thêm chuyên khoa.");
                }
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                // UNIQUE là bước kiểm tra cuối khi có thao tác ghi đồng thời.
                throw new LoiChuyenKhoaException(LoiTrungTen, ex);
            }
            catch (Exception ex) when (LaLoiNguonDuLieu(ex))
            {
                cancellationToken.ThrowIfCancellationRequested();
                throw new LoiChuyenKhoaException("Không thể lưu chuyên khoa.", ex);
            }
        }

        private static void KiemTraPhien(UserSession phien, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (!ReferenceEquals(phien, TaiKhoanBLL.PhienHienTai))
            {
                throw new UnauthorizedAccessException("Phiên quản trị đã thay đổi.");
            }
        }

        private static bool LaLoiNguonDuLieu(Exception ex)
        {
            return ex is SqlException || ex is ConfigurationErrorsException ||
                ex is InvalidOperationException || ex is ArgumentException;
        }

        public sealed class LoiChuyenKhoaException : Exception
        {
            internal LoiChuyenKhoaException(string message, Exception innerException = null)
                : base(message, innerException)
            {
            }
        }
    }
}
