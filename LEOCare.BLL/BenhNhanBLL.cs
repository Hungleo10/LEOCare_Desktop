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
    public static class BenhNhanBLL
    {
        private const string VaiTroBenhNhan = "BenhNhan";
        private const string MauHoTen = @"\A\p{L}\p{M}*(?:(?: +|['’-])?\p{L}\p{M}*)*\z";
        private const string MauDienThoai = @"\A0[0-9]{9}\z";
        private const string LoiKhongTonTai = "Hồ sơ bệnh nhân không còn tồn tại. Hãy làm mới danh sách.";
        private const string LoiConLichHen = "Không thể xóa bệnh nhân đã có lịch hẹn.";
        private const string LoiDangBan = "Đang có thao tác dữ liệu khác. Vui lòng thử lại.";

        public static IReadOnlyList<string> CacGioiTinh { get; } = Array.AsReadOnly(new[] { "Nam", "Nữ", "Khác" });
        public static DateTime HomNay => DateTime.UtcNow.AddHours(7).Date;

        public static Task<DanhSachBenhNhanDTO> TaiAsync(string tuKhoa, bool? daLienKet, CancellationToken token)
        {
            return DocDuLieuAsync((phien, kiemTraPhien) =>
            {
                string tuKhoaDaChuanHoa = (tuKhoa ?? string.Empty).Trim();
                if (tuKhoaDaChuanHoa.Length > BenhNhanDAL.DoDaiTuKhoa)
                {
                    throw new LoiBenhNhanException($"Từ khóa không được vượt quá {BenhNhanDAL.DoDaiTuKhoa} ký tự.");
                }

                if (tuKhoaDaChuanHoa.Any(char.IsControl))
                {
                    throw new LoiBenhNhanException("Từ khóa chứa ký tự không hợp lệ.");
                }

                return BenhNhanDAL.TaiAsync(phien.MaTaiKhoan, TaiKhoanBLL.VaiTroAdmin, tuKhoaDaChuanHoa, daLienKet,
                    VaiTroBenhNhan, kiemTraPhien, token);
            }, "Không thể tải danh sách bệnh nhân.", token);
        }

        public static Task<BenhNhanDTO> TaiChiTietAsync(int ma, CancellationToken token)
        {
            return DocDuLieuAsync((phien, kiemTraPhien) => BenhNhanDAL.TaiChiTietAsync(
                    phien.MaTaiKhoan, TaiKhoanBLL.VaiTroAdmin, ma, VaiTroBenhNhan, kiemTraPhien, token),
                "Không thể tải chi tiết hồ sơ bệnh nhân.", token);
        }

        private static async Task<T> DocDuLieuAsync<T>(Func<UserSession, Action, Task<T>> doc, string thongBao,
            CancellationToken token)
        {
            UserSession phien = TaiKhoanBLL.YeuCauVaiTro(TaiKhoanBLL.VaiTroAdmin);
            Action kiemTraPhien = () => KiemTraPhien(phien, token);
            try
            {
                token.ThrowIfCancellationRequested();
                T duLieu = await doc(phien, kiemTraPhien).ConfigureAwait(false);
                KiemTraPhien(phien, token);
                return duLieu;
            }
            catch (Exception ex) when (LaLoiDuLieu(ex))
            {
                KiemTraPhien(phien, token);
                throw new LoiBenhNhanException(thongBao, ex);
            }
        }

        public static IReadOnlyDictionary<string, string> KiemTraDuLieuNhap(BenhNhanDTO hoSo)
        {
            TaiKhoanBLL.YeuCauVaiTro(TaiKhoanBLL.VaiTroAdmin);
            return KiemTraHoSo(hoSo);
        }

        private static IReadOnlyDictionary<string, string> KiemTraHoSo(BenhNhanDTO hoSo)
        {
            var loi = new Dictionary<string, string>();
            string hoTen = ValidationHelper.CatKhoangTrangHoacNull(hoSo?.HoTen);
            if (hoTen == null)
            {
                loi.Add(nameof(BenhNhanDTO.HoTen), "Vui lòng nhập họ tên bệnh nhân.");
            }
            else if (hoTen.Length > BenhNhanDAL.DoDaiHoTen || !ValidationHelper.DuDoDaiToiThieu(hoTen, 2))
            {
                loi.Add(nameof(BenhNhanDTO.HoTen), $"Họ tên phải có từ 2 đến {BenhNhanDAL.DoDaiHoTen} ký tự.");
            }
            else if (!ValidationHelper.PhuHopMau(hoTen, MauHoTen))
            {
                loi.Add(nameof(BenhNhanDTO.HoTen), "Họ tên chỉ nhận chữ cái, dấu tiếng Việt, khoảng trắng, gạch nối và nháy đơn.");
            }

            if (hoSo?.NgaySinh?.Date > HomNay)
            {
                loi.Add(nameof(BenhNhanDTO.NgaySinh), "Ngày sinh không được sau ngày hiện tại.");
            }

            if (!string.IsNullOrEmpty(hoSo?.GioiTinh) && !CacGioiTinh.Contains(hoSo.GioiTinh))
            {
                loi.Add(nameof(BenhNhanDTO.GioiTinh), "Chọn Nam, Nữ, Khác hoặc Không cung cấp.");
            }

            string dienThoai = ValidationHelper.CatKhoangTrangHoacNull(hoSo?.SoDienThoai);
            if (dienThoai != null && !ValidationHelper.PhuHopMau(dienThoai, MauDienThoai))
            {
                loi.Add(nameof(BenhNhanDTO.SoDienThoai), "Điện thoại phải có đúng 10 chữ số từ 0–9, bắt đầu bằng 0.");
            }

            string email = ValidationHelper.CatKhoangTrangHoacNull(hoSo?.Email);
            if (email != null && (email.Length > BenhNhanDAL.DoDaiEmail || email.Any(char.IsControl) ||
                !ValidationHelper.LaDiaChiEmailDon(email)))
            {
                loi.Add(nameof(BenhNhanDTO.Email), $"Nhập một email hợp lệ, tối đa {BenhNhanDAL.DoDaiEmail} ký tự.");
            }

            string diaChi = hoSo?.DiaChi;
            if (!string.IsNullOrWhiteSpace(diaChi))
            {
                if (diaChi.Length > BenhNhanDAL.DoDaiDiaChi)
                {
                    loi.Add(nameof(BenhNhanDTO.DiaChi), $"Địa chỉ không được vượt quá {BenhNhanDAL.DoDaiDiaChi} ký tự.");
                }
                else if (diaChi.Any(c => char.IsControl(c) && c != '\r' && c != '\n' && c != '\t'))
                {
                    loi.Add(nameof(BenhNhanDTO.DiaChi), "Địa chỉ chứa ký tự không hợp lệ.");
                }
            }

            return loi;
        }

        public static Task ThemAsync(BenhNhanDTO hoSo, CancellationToken token,
            CanhBaoLienHeException xacNhan = null)
        {
            return LuuAsync(null, hoSo, token, xacNhan);
        }

        public static Task SuaAsync(BenhNhanDTO hoSoBanDau, BenhNhanDTO hoSo, CancellationToken token,
            CanhBaoLienHeException xacNhan = null)
        {
            if (hoSoBanDau == null)
            {
                throw new ArgumentNullException(nameof(hoSoBanDau));
            }

            return LuuAsync(hoSoBanDau, hoSo, token, xacNhan);
        }

        private static async Task LuuAsync(BenhNhanDTO hoSoBanDau, BenhNhanDTO hoSo,
            CancellationToken token, CanhBaoLienHeException xacNhan)
        {
            UserSession phien = TaiKhoanBLL.YeuCauVaiTro(TaiKhoanBLL.VaiTroAdmin);
            IReadOnlyDictionary<string, string> loi = KiemTraHoSo(hoSo);
            if (loi.Count > 0)
            {
                throw new LoiBenhNhanException("Kiểm tra lại các trường được đánh dấu.", loiTheoTruong: loi);
            }

            var duLieu = new BenhNhanDTO
            {
                HoTen = hoSo.HoTen.Trim(),
                NgaySinh = hoSo.NgaySinh?.Date,
                GioiTinh = string.IsNullOrEmpty(hoSo.GioiTinh) ? null : hoSo.GioiTinh,
                SoDienThoai = ValidationHelper.CatKhoangTrangHoacNull(hoSo.SoDienThoai),
                Email = ValidationHelper.CatKhoangTrangHoacNull(hoSo.Email),
                DiaChi = string.IsNullOrWhiteSpace(hoSo.DiaChi) ? null : hoSo.DiaChi,
                // Giữ nguyên liên kết tài khoản cũ khi sửa; hồ sơ mới luôn không liên kết.
                MaTaiKhoan = hoSoBanDau?.MaTaiKhoan
            };
            int? ma = hoSoBanDau?.MaBenhNhan;
            if (xacNhan != null && !xacNhan.KhopDuLieu(phien, ma, duLieu))
            {
                xacNhan = null;
            }

            try
            {
                KiemTraPhien(phien, token);
                BenhNhanDAL.PhanHoiLuu phanHoi = await BenhNhanDAL.LuuAsync(phien.MaTaiKhoan, TaiKhoanBLL.VaiTroAdmin,
                    hoSoBanDau, duLieu, VaiTroBenhNhan, xacNhan?.TrungDienThoai, xacNhan?.TrungEmail,
                    () => KiemTraPhien(phien, token), token).ConfigureAwait(false);
                if (phanHoi.KetQua != BenhNhanDAL.KetQuaGhi.ThanhCong)
                {
                    KiemTraPhien(phien, token);
                }

                switch (phanHoi.KetQua)
                {
                    case BenhNhanDAL.KetQuaGhi.ThanhCong: return;
                    case BenhNhanDAL.KetQuaGhi.KhongTonTai: throw new LoiBenhNhanException(LoiKhongTonTai);
                    case BenhNhanDAL.KetQuaGhi.LienKetDaThayDoi:
                        throw new LoiBenhNhanException("Liên kết đã thay đổi. Hãy đóng biểu mẫu và làm mới danh sách.");
                    case BenhNhanDAL.KetQuaGhi.HoSoDaThayDoi:
                        throw new LoiBenhNhanException("Hồ sơ đã được cập nhật ở phiên khác. Hãy mở lại hồ sơ để xem dữ liệu mới nhất.");
                    case BenhNhanDAL.KetQuaGhi.TaiKhoanKhongHopLe:
                        throw LoiTaiTruong(nameof(BenhNhanDTO.MaTaiKhoan), "Tài khoản không còn đủ điều kiện liên kết.");
                    case BenhNhanDAL.KetQuaGhi.TaiKhoanDaGan:
                        throw LoiTaiTruong(nameof(BenhNhanDTO.MaTaiKhoan), "Tài khoản đã được gán cho hồ sơ khác.");
                    case BenhNhanDAL.KetQuaGhi.DangCoThaoTacKhac: throw new LoiBenhNhanException(LoiDangBan);
                    case BenhNhanDAL.KetQuaGhi.CanXacNhanLienHe: throw new CanhBaoLienHeException(phien, ma, duLieu, phanHoi);
                    case BenhNhanDAL.KetQuaGhi.EmailKhongBieuDienDuoc:
                        throw LoiTaiTruong(nameof(BenhNhanDTO.Email), "Email chứa ký tự không lưu được.");
                    default: throw new LoiBenhNhanException("Không thể lưu hồ sơ bệnh nhân.");
                }
            }
            catch (Exception ex) when (LaLoiDuLieu(ex))
            {
                KiemTraPhien(phien, token);
                switch ((ex as SqlException)?.Number)
                {
                    case 8152:
                    case 2628:
                        throw new LoiBenhNhanException("Có trường vượt quá dung lượng lưu trữ. Hãy kiểm tra độ dài dữ liệu.", ex);
                    case 1205:
                    case 1222:
                        throw new LoiBenhNhanException(LoiDangBan, ex);
                    case 2601:
                    case 2627:
                        throw new LoiBenhNhanException("Dữ liệu bị trùng theo ràng buộc lưu trữ. Hãy làm mới và kiểm tra lại hồ sơ.", ex);
                    default:
                        throw new LoiBenhNhanException("Không thể lưu hồ sơ bệnh nhân.", ex);
                }
            }
        }

        public static async Task XoaAsync(int ma, CancellationToken token)
        {
            UserSession phien = TaiKhoanBLL.YeuCauVaiTro(TaiKhoanBLL.VaiTroAdmin);
            try
            {
                token.ThrowIfCancellationRequested();
                BenhNhanDAL.KetQuaGhi ketQua = await BenhNhanDAL.XoaAsync(phien.MaTaiKhoan, TaiKhoanBLL.VaiTroAdmin,
                    ma, () => KiemTraPhien(phien, token), token).ConfigureAwait(false);
                if (ketQua != BenhNhanDAL.KetQuaGhi.ThanhCong)
                {
                    KiemTraPhien(phien, token);
                }

                switch (ketQua)
                {
                    case BenhNhanDAL.KetQuaGhi.ThanhCong: return;
                    case BenhNhanDAL.KetQuaGhi.KhongTonTai: throw new LoiBenhNhanException(LoiKhongTonTai);
                    case BenhNhanDAL.KetQuaGhi.ConLichHen: throw new LoiBenhNhanException(LoiConLichHen);
                    default: throw new LoiBenhNhanException("Không thể xóa hồ sơ bệnh nhân.");
                }
            }
            catch (Exception ex) when (LaLoiDuLieu(ex))
            {
                KiemTraPhien(phien, token);
                switch ((ex as SqlException)?.Number)
                {
                    case 547:
                        throw new LoiBenhNhanException("Không thể xóa hồ sơ vì dữ liệu khác đang tham chiếu đến bệnh nhân.", ex);
                    case 1205:
                    case 1222:
                        throw new LoiBenhNhanException(LoiDangBan, ex);
                    default:
                        throw new LoiBenhNhanException("Không thể xóa hồ sơ bệnh nhân.", ex);
                }
            }
        }

        private static LoiBenhNhanException LoiTaiTruong(string truong, string thongBao, Exception ex = null)
        {
            return new LoiBenhNhanException(thongBao, ex, new Dictionary<string, string> { { truong, thongBao } });
        }

        private static void KiemTraPhien(UserSession phien, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            if (!ReferenceEquals(phien, TaiKhoanBLL.PhienHienTai))
            {
                throw new UnauthorizedAccessException("Phiên quản trị đã thay đổi.");
            }
        }

        private static bool LaLoiDuLieu(Exception ex)
        {
            return ex is SqlException || ex is ConfigurationErrorsException ||
                ex is InvalidOperationException || ex is ArgumentException;
        }

        public sealed class LoiBenhNhanException : Exception
        {
            internal LoiBenhNhanException(string thongBao, Exception ex = null,
                IReadOnlyDictionary<string, string> loiTheoTruong = null) : base(thongBao, ex)
            {
                LoiTheoTruong = loiTheoTruong;
            }

            public IReadOnlyDictionary<string, string> LoiTheoTruong { get; }
        }

        public sealed class CanhBaoLienHeException : Exception
        {
            private readonly UserSession phien;
            private readonly int? ma;
            private readonly string dienThoai;
            private readonly string email;

            internal CanhBaoLienHeException(UserSession phien, int? ma, BenhNhanDTO hoSo, BenhNhanDAL.PhanHoiLuu phanHoi)
                : base(TaoThongBao(phanHoi))
            {
                this.phien = phien;
                this.ma = ma;
                dienThoai = hoSo.SoDienThoai;
                email = hoSo.Email;
                TrungDienThoai = phanHoi.TrungDienThoai;
                TrungEmail = phanHoi.TrungEmail;
            }

            internal string TrungDienThoai { get; }
            internal string TrungEmail { get; }

            internal bool KhopDuLieu(UserSession phienHienTai, int? maHoSo, BenhNhanDTO hoSo)
            {
                return ReferenceEquals(phien, phienHienTai) && ma == maHoSo &&
                    dienThoai == hoSo.SoDienThoai && email == hoSo.Email;
            }

            private static string TaoThongBao(BenhNhanDAL.PhanHoiLuu phanHoi)
            {
                var loi = new List<string>();
                if (!string.IsNullOrEmpty(phanHoi.TrungDienThoai))
                {
                    loi.Add($"Số điện thoại trùng với {phanHoi.TrungDienThoai.Count(c => c == ',')} hồ sơ bệnh nhân khác.");
                }

                if (!string.IsNullOrEmpty(phanHoi.TrungEmail))
                {
                    loi.Add($"Email trùng với {phanHoi.TrungEmail.Count(c => c == ',')} hồ sơ bệnh nhân khác.");
                }

                return string.Join(Environment.NewLine, loi);
            }
        }
    }
}
