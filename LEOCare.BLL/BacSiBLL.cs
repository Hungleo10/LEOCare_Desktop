using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using LEOCare.DAL;
using LEOCare.Models;

namespace LEOCare.BLL
{
    public static class BacSiBLL
    {
        public const int DoDaiHoTen = BacSiDAL.DoDaiHoTen;
        public const int DoDaiGioiTinh = BacSiDAL.DoDaiGioiTinh;
        public const int DoDaiSoDienThoai = BacSiDAL.DoDaiSoDienThoai;
        public const int DoDaiEmail = BacSiDAL.DoDaiEmail;
        public const int DoDaiTuKhoa = BacSiDAL.DoDaiTuKhoa;
        private const string LoiKhongTonTai = "Bác sĩ không còn tồn tại. Hãy làm mới danh sách.";
        private const string MauHoTen = @"\A\p{L}\p{M}*(?:(?: +|['’-])?\p{L}\p{M}*)*\z";
        private const string MauDienThoai = @"\A0[0-9]{9}\z";
        public static IReadOnlyList<string> CacGioiTinh { get; } = Array.AsReadOnly(new[] { "Nam", "Nữ", "Khác" });

        public static async Task<DanhSachBacSiDTO> TaiAsync(string tuKhoa, int? maChuyenKhoa,
            CancellationToken token, bool? trangThaiLamViec = null)
        {
            UserSession phien = TaiKhoanBLL.YeuCauVaiTro(TaiKhoanBLL.VaiTroAdmin);
            tuKhoa = (tuKhoa ?? string.Empty).Trim();
            KiemTraDoDai(tuKhoa, DoDaiTuKhoa, "Từ khóa");
            try
            {
                token.ThrowIfCancellationRequested();
                Action kiemTraPhien = () => KiemTraPhien(phien, token);
                DanhSachBacSiDTO ketQua = await BacSiDAL.TaiAsync(phien.MaTaiKhoan, TaiKhoanBLL.VaiTroAdmin,
                    tuKhoa, maChuyenKhoa, TaiKhoanBLL.VaiTroBacSi, trangThaiLamViec, kiemTraPhien, token)
                    .ConfigureAwait(false);
                KiemTraPhien(phien, token);
                return ketQua;
            }
            catch (Exception ex) when (LaLoiDuLieu(ex))
            {
                token.ThrowIfCancellationRequested();
                throw new LoiBacSiException("Không thể tải danh sách bác sĩ.", ex);
            }
        }

        public static async Task<BacSiDTO> TaiChiTietAsync(int maBacSi, CancellationToken token)
        {
            UserSession phien = TaiKhoanBLL.YeuCauVaiTro(TaiKhoanBLL.VaiTroAdmin);
            try
            {
                token.ThrowIfCancellationRequested();
                Action kiemTraPhien = () => KiemTraPhien(phien, token);
                BacSiDTO hoSo = await BacSiDAL.TaiChiTietAsync(phien.MaTaiKhoan, TaiKhoanBLL.VaiTroAdmin, maBacSi,
                    TaiKhoanBLL.VaiTroBacSi, kiemTraPhien, token).ConfigureAwait(false);
                KiemTraPhien(phien, token);
                return hoSo;
            }
            catch (Exception ex) when (LaLoiDuLieu(ex))
            {
                token.ThrowIfCancellationRequested();
                throw new LoiBacSiException("Không thể tải chi tiết hồ sơ bác sĩ.", ex);
            }
        }

        public static async Task<List<TaiKhoanLienKetBacSiDTO>> TaiTaiKhoanChuaGanAsync(CancellationToken token)
        {
            UserSession phien = TaiKhoanBLL.YeuCauVaiTro(TaiKhoanBLL.VaiTroAdmin);
            try
            {
                token.ThrowIfCancellationRequested();
                Action kiemTraPhien = () => KiemTraPhien(phien, token);
                var ketQua = await BacSiDAL.TaiTaiKhoanChuaGanAsync(phien.MaTaiKhoan, TaiKhoanBLL.VaiTroAdmin,
                    TaiKhoanBLL.VaiTroBacSi, kiemTraPhien, token).ConfigureAwait(false);
                KiemTraPhien(phien, token);
                return ketQua;
            }
            catch (Exception ex) when (LaLoiDuLieu(ex))
            {
                token.ThrowIfCancellationRequested();
                throw new LoiBacSiException("Không thể tải tài khoản bác sĩ khả dụng.", ex);
            }
        }

        public static async Task<ThayDoiAnhBacSi> DocAnhMoiAsync(string tep, CancellationToken token)
        {
            UserSession phien = TaiKhoanBLL.YeuCauVaiTro(TaiKhoanBLL.VaiTroAdmin);
            ThayDoiAnhBacSi anh;
            try
            {
                anh = await Task.Run(() => LuuTruAnhBacSi.DocAnhMoi(tep), token).ConfigureAwait(false);
            }
            catch (InvalidDataException ex)
            {
                throw new LoiBacSiException(ex.Message, ex);
            }
            catch (Exception ex) when (LuuTruAnhBacSi.LaLoiAnh(ex))
            {
                throw new LoiBacSiException("Không thể đọc hoặc xử lý tệp ảnh đã chọn.", ex);
            }

            KiemTraPhien(phien, token);
            return anh;
        }

        public static Bitmap DocAnhDaiDien(string duongDan, int canh)
        {
            TaiKhoanBLL.YeuCauVaiTro(TaiKhoanBLL.VaiTroAdmin);
            return LuuTruAnhBacSi.DocAnhDaLuu(duongDan, canh);
        }

        public static Task ThemAsync(BacSiDTO bacSi, CancellationToken token,
            CanhBaoBacSiException xacNhan = null, ThayDoiAnhBacSi thayDoiAnh = null)
        {
            return LuuAsync(null, null, bacSi, token, xacNhan, thayDoiAnh, null);
        }

        public static Task SuaAsync(int maBacSi, int? maTaiKhoanBanDau, BacSiDTO bacSi,
            CancellationToken token, CanhBaoBacSiException xacNhan = null,
            ThayDoiAnhBacSi thayDoiAnh = null, string anhBanDau = null)
        {
            return LuuAsync(maBacSi, maTaiKhoanBanDau, bacSi, token, xacNhan, thayDoiAnh, anhBanDau);
        }

        public static async Task XoaAsync(int maBacSi, CancellationToken token)
        {
            UserSession phien = TaiKhoanBLL.YeuCauVaiTro(TaiKhoanBLL.VaiTroAdmin);
            try
            {
                token.ThrowIfCancellationRequested();
                Action kiemTraPhien = () => KiemTraPhien(phien, token);
                var (daXoa, anhCu) = await BacSiDAL.XoaAsync(phien.MaTaiKhoan, TaiKhoanBLL.VaiTroAdmin, maBacSi,
                    kiemTraPhien, token).ConfigureAwait(false);
                if (!daXoa)
                {
                    throw new LoiBacSiException(LoiKhongTonTai);
                }

                await ThuDonAnhAsync(anhCu, phien).ConfigureAwait(false);
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                throw new LoiBacSiException("Không thể xóa bác sĩ còn lịch hẹn hoặc lịch làm việc.", ex);
            }
            catch (Exception ex) when (LaLoiDuLieu(ex))
            {
                token.ThrowIfCancellationRequested();
                throw new LoiBacSiException("Không thể xóa bác sĩ.", ex);
            }
        }

        public static IReadOnlyDictionary<string, string> KiemTraDuLieuNhap(BacSiDTO bacSi, bool daChonChuyenKhoa)
        {
            var loi = new Dictionary<string, string>();
            string hoTen = ValidationHelper.CatKhoangTrangHoacNull(bacSi?.HoTen);
            if (hoTen == null)
            {
                loi.Add(nameof(BacSiDTO.HoTen), "Vui lòng nhập họ tên bác sĩ.");
            }
            else if (hoTen.Length > DoDaiHoTen || !ValidationHelper.DuDoDaiToiThieu(hoTen, 2))
            {
                loi.Add(nameof(BacSiDTO.HoTen), $"Họ tên phải có từ 2 đến {DoDaiHoTen} ký tự.");
            }
            else if (!ValidationHelper.PhuHopMau(hoTen, MauHoTen))
            {
                loi.Add(nameof(BacSiDTO.HoTen), "Họ tên chỉ nhận chữ cái, dấu tiếng Việt, khoảng trắng, gạch nối và nháy đơn.");
            }

            if (bacSi?.NgaySinh?.Date > HomNay)
            {
                loi.Add(nameof(BacSiDTO.NgaySinh), "Ngày sinh không được sau ngày hiện tại.");
            }

            string gioiTinh = bacSi?.GioiTinh;
            if (!string.IsNullOrEmpty(gioiTinh) && !CacGioiTinh.Contains(gioiTinh))
            {
                loi.Add(nameof(BacSiDTO.GioiTinh), "Chọn Nam, Nữ, Khác hoặc Không cung cấp.");
            }

            string dienThoai = ValidationHelper.CatKhoangTrangHoacNull(bacSi?.SoDienThoai);
            if (dienThoai != null && !ValidationHelper.PhuHopMau(dienThoai, MauDienThoai))
            {
                loi.Add(nameof(BacSiDTO.SoDienThoai), "Số điện thoại phải có đúng 10 chữ số từ 0–9, bắt đầu bằng 0.");
            }

            string email = ValidationHelper.CatKhoangTrangHoacNull(bacSi?.Email);
            if (email != null && (email.Length > DoDaiEmail || !ValidationHelper.LaDiaChiEmailDon(email)))
            {
                loi.Add(nameof(BacSiDTO.Email), $"Nhập một địa chỉ email hợp lệ, tối đa {DoDaiEmail} ký tự.");
            }

            if (!daChonChuyenKhoa || bacSi == null || bacSi.MaChuyenKhoa <= 0)
            {
                loi.Add(nameof(BacSiDTO.MaChuyenKhoa), "Vui lòng chọn chuyên khoa.");
            }

            KiemTraDoDaiTruong(loi, nameof(BacSiDTO.HocVi), "Học vị", bacSi?.HocVi, BacSiDAL.DoDaiHocVi);
            KiemTraDoDaiTruong(loi, nameof(BacSiDTO.DiaChi), "Địa chỉ", bacSi?.DiaChi, BacSiDAL.DoDaiDiaChi);
            KiemTraDoDaiTruong(loi, nameof(BacSiDTO.SoGiayPhepHanhNghe), "Số giấy phép hành nghề",
                bacSi?.SoGiayPhepHanhNghe, BacSiDAL.DoDaiGiayPhep);
            if (bacSi?.SoNamKinhNghiem < 0)
            {
                loi.Add(nameof(BacSiDTO.SoNamKinhNghiem), "Số năm kinh nghiệm không được âm.");
            }

            return loi;
        }

        private static void KiemTraDoDaiTruong(Dictionary<string, string> loi, string truong,
            string ten, string giaTri, int doDaiToiDa)
        {
            if (NoiDungTuyChon(giaTri)?.Length > doDaiToiDa)
            {
                loi.Add(truong, $"{ten} không được vượt quá {doDaiToiDa} ký tự.");
            }
        }

        private static string NoiDungTuyChon(string giaTri)
        {
            return string.IsNullOrWhiteSpace(giaTri) ? null : giaTri;
        }

        private static DateTime HomNay => DateTime.UtcNow.AddHours(7).Date;

        private static async Task LuuAsync(int? maBacSi, int? maTaiKhoanBanDau, BacSiDTO bacSi,
            CancellationToken token, CanhBaoBacSiException xacNhan, ThayDoiAnhBacSi thayDoiAnh, string anhBanDau)
        {
            UserSession phien = TaiKhoanBLL.YeuCauVaiTro(TaiKhoanBLL.VaiTroAdmin);
            IReadOnlyDictionary<string, string> loi = KiemTraDuLieuNhap(bacSi, bacSi != null && bacSi.MaChuyenKhoa > 0);
            if (loi.Count > 0)
            {
                throw new LoiBacSiException("Kiểm tra lại các trường được đánh dấu.", loiTheoTruong: loi);
            }

            var duLieu = new BacSiDTO
            {
                HoTen = bacSi.HoTen.Trim(),
                NgaySinh = bacSi.NgaySinh?.Date,
                GioiTinh = string.IsNullOrEmpty(bacSi.GioiTinh) ? null : bacSi.GioiTinh,
                SoDienThoai = ValidationHelper.CatKhoangTrangHoacNull(bacSi.SoDienThoai),
                Email = ValidationHelper.CatKhoangTrangHoacNull(bacSi.Email),
                MaChuyenKhoa = bacSi.MaChuyenKhoa,
                MaTaiKhoan = bacSi.MaTaiKhoan,
                HocVi = NoiDungTuyChon(bacSi.HocVi),
                SoNamKinhNghiem = bacSi.SoNamKinhNghiem,
                GioiThieu = NoiDungTuyChon(bacSi.GioiThieu),
                QuaTrinhCongTac = NoiDungTuyChon(bacSi.QuaTrinhCongTac),
                DiaChi = NoiDungTuyChon(bacSi.DiaChi),
                SoGiayPhepHanhNghe = NoiDungTuyChon(bacSi.SoGiayPhepHanhNghe),
                TrangThaiLamViec = bacSi.TrangThaiLamViec
            };
            int? tuoi = duLieu.NgaySinh.HasValue
                ? (int?)ValidationHelper.TinhTuoi(duLieu.NgaySinh.Value, HomNay) : null;
            bool canhBaoTuoi = tuoi < 22 || tuoi > 80;
            if (xacNhan != null && !xacNhan.KhopDuLieu(maBacSi, duLieu))
            {
                xacNhan = null;
            }

            string anhMoi = thayDoiAnh?.DuLieu == null ? null : LuuTruAnhBacSi.TaoDuongDan(thayDoiAnh);
            bool daGhiTep = false;
            bool daCommit = false;
            try
            {
                KiemTraPhien(phien, token);
                BacSiDAL.PhanHoiLuu phanHoi = await BacSiDAL.LuuAsync(
                    phien.MaTaiKhoan, TaiKhoanBLL.VaiTroAdmin, maBacSi, maTaiKhoanBanDau, duLieu,
                    TaiKhoanBLL.VaiTroBacSi, canhBaoTuoi && xacNhan?.Tuoi != tuoi, xacNhan?.TrungDienThoai,
                    xacNhan?.TrungEmail, thayDoiAnh != null, anhBanDau, anhMoi, () =>
                    {
                        KiemTraPhien(phien, token);
                        if (anhMoi == null)
                        {
                            return;
                        }

                        try
                        {
                            LuuTruAnhBacSi.GhiAnh(anhMoi, thayDoiAnh);
                            daGhiTep = true;
                        }
                        catch (Exception ex) when (LuuTruAnhBacSi.LaLoiAnh(ex))
                        {
                            throw new LoiBacSiException("Không thể ghi ảnh vào thư mục dữ liệu cục bộ.", ex);
                        }
                    }, () => KiemTraPhien(phien, token), token)
                    .ConfigureAwait(false);
                switch (phanHoi.KetQua)
                {
                    case BacSiDAL.KetQuaLuu.ThanhCong:
                        daCommit = true;
                        await ThuDonAnhAsync(phanHoi.AnhCu, phien).ConfigureAwait(false);
                        return;
                    case BacSiDAL.KetQuaLuu.CanXacNhan:
                        throw new CanhBaoBacSiException(maBacSi, duLieu, canhBaoTuoi ? tuoi : null, phanHoi);
                    case BacSiDAL.KetQuaLuu.KhongTonTai: throw new LoiBacSiException(LoiKhongTonTai);
                    case BacSiDAL.KetQuaLuu.ChuyenKhoaKhongHopLe:
                        throw LoiTaiTruong(nameof(BacSiDTO.MaChuyenKhoa), "Chuyên khoa không còn hợp lệ. Hãy chọn chuyên khoa khác.");
                    case BacSiDAL.KetQuaLuu.TaiKhoanKhongHopLe:
                        throw LoiTaiTruong(nameof(BacSiDTO.MaTaiKhoan), "Tài khoản không còn đủ điều kiện để liên kết.");
                    case BacSiDAL.KetQuaLuu.TaiKhoanDaGan:
                        throw LoiTaiTruong(nameof(BacSiDTO.MaTaiKhoan), "Tài khoản đã liên kết với một bác sĩ khác.");
                    case BacSiDAL.KetQuaLuu.KhongLayDuocKhoa:
                        throw new LoiBacSiException("Đang có thao tác lưu hồ sơ khác. Vui lòng thử lại.");
                    case BacSiDAL.KetQuaLuu.LienKetDaThayDoi:
                        throw new LoiBacSiException("Liên kết tài khoản đã thay đổi. Hãy đóng biểu mẫu và làm mới danh sách.");
                    case BacSiDAL.KetQuaLuu.EmailKhongBieuDienDuoc:
                        throw LoiTaiTruong(nameof(BacSiDTO.Email), "Email chứa ký tự không lưu được.");
                    case BacSiDAL.KetQuaLuu.GiayPhepKhongBieuDienDuoc:
                        throw LoiTaiTruong(nameof(BacSiDTO.SoGiayPhepHanhNghe), "Số giấy phép hành nghề chứa ký tự không lưu được.");
                    case BacSiDAL.KetQuaLuu.AnhDaThayDoi:
                        throw new LoiBacSiException("Ảnh đại diện đã được thay đổi. Hãy đóng biểu mẫu và làm mới danh sách.");
                    default: throw new LoiBacSiException("Không thể lưu hồ sơ bác sĩ.");
                }
            }
            catch (SqlException ex) when (ex.Number == 8152 || ex.Number == 2628)
            {
                const string loiEmail = "Email vượt quá dung lượng lưu 100 byte.";
                const string loiGiayPhep = "Số giấy phép hành nghề vượt quá dung lượng lưu 50 byte.";
                var loiVuotDungLuong = new Dictionary<string, string>();
                if (ex.Message.IndexOf(nameof(BacSiDTO.SoGiayPhepHanhNghe), StringComparison.OrdinalIgnoreCase) >= 0 ||
                    duLieu.Email == null)
                {
                    loiVuotDungLuong.Add(nameof(BacSiDTO.SoGiayPhepHanhNghe), loiGiayPhep);
                    throw new LoiBacSiException(loiGiayPhep, ex, loiVuotDungLuong);
                }

                if (ex.Message.IndexOf(nameof(BacSiDTO.Email), StringComparison.OrdinalIgnoreCase) >= 0 ||
                    duLieu.SoGiayPhepHanhNghe == null)
                {
                    loiVuotDungLuong.Add(nameof(BacSiDTO.Email), loiEmail);
                    throw new LoiBacSiException(loiEmail, ex, loiVuotDungLuong);
                }

                const string loiDungLuong = "Email hoặc số giấy phép hành nghề vượt quá dung lượng lưu theo mã hóa của cơ sở dữ liệu.";
                loiVuotDungLuong.Add(nameof(BacSiDTO.Email), loiDungLuong);
                loiVuotDungLuong.Add(nameof(BacSiDTO.SoGiayPhepHanhNghe), loiDungLuong);
                throw new LoiBacSiException(loiDungLuong, ex, loiVuotDungLuong);
            }
            catch (Exception ex) when (LaLoiDuLieu(ex))
            {
                token.ThrowIfCancellationRequested();
                throw new LoiBacSiException("Không thể lưu hồ sơ bác sĩ.", ex);
            }
            finally
            {
                if (daGhiTep && !daCommit)
                {
                    await ThuDonAnhAsync(anhMoi, phien).ConfigureAwait(false);
                }
            }
        }

        private static async Task ThuDonAnhAsync(string anh, UserSession phien)
        {
            if (!LuuTruAnhBacSi.LaAnhDoUngDungTao(anh))
            {
                return;
            }

            Action kiemTraPhien = () =>
            {
                if (!ReferenceEquals(phien, TaiKhoanBLL.PhienHienTai))
                {
                    throw new UnauthorizedAccessException("Phiên quản trị đã thay đổi.");
                }
            };
            try
            {
                if (!await BacSiDAL.AnhConDuocThamChieuAsync(phien.MaTaiKhoan, TaiKhoanBLL.VaiTroAdmin, anh,
                        kiemTraPhien, CancellationToken.None).ConfigureAwait(false))
                {
                    LuuTruAnhBacSi.XoaAnhDaLuu(anh);
                }
            }
            catch (Exception ex) when (LaLoiDuLieu(ex) || LuuTruAnhBacSi.LaLoiAnh(ex) ||
                ex is UnauthorizedAccessException)
            {
                // Nếu chưa xác minh được trạng thái commit, giữ tệp để không làm mất ảnh đang dùng.
            }
        }

        private static LoiBacSiException LoiTaiTruong(string truong, string thongBao)
        {
            return new LoiBacSiException(thongBao, loiTheoTruong: new Dictionary<string, string> { { truong, thongBao } });
        }

        private static void KiemTraDoDai(string giaTri, int toiDa, string tenTruong)
        {
            if (giaTri != null && giaTri.Length > toiDa)
            {
                throw new LoiBacSiException($"{tenTruong} không được vượt quá {toiDa} ký tự.");
            }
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

        public sealed class LoiBacSiException : Exception
        {
            internal LoiBacSiException(string thongBao, Exception innerException = null,
                IReadOnlyDictionary<string, string> loiTheoTruong = null)
                : base(thongBao, innerException)
            {
                LoiTheoTruong = loiTheoTruong;
            }

            public IReadOnlyDictionary<string, string> LoiTheoTruong { get; }
        }

        public sealed class CanhBaoBacSiException : Exception
        {
            private readonly int? maBacSi;
            private readonly BacSiDTO duLieu;

            internal CanhBaoBacSiException(int? maBacSi, BacSiDTO duLieu, int? tuoi, BacSiDAL.PhanHoiLuu phanHoi)
                : base(TaoThongBao(tuoi, phanHoi))
            {
                this.maBacSi = maBacSi;
                this.duLieu = duLieu;
                Tuoi = tuoi;
                TrungDienThoai = phanHoi.TrungDienThoai;
                TrungEmail = phanHoi.TrungEmail;
            }

            internal int? Tuoi { get; }
            internal string TrungDienThoai { get; }
            internal string TrungEmail { get; }

            internal bool KhopDuLieu(int? ma, BacSiDTO hoSo)
            {
                return ma == maBacSi && hoSo.NgaySinh == duLieu.NgaySinh &&
                    hoSo.SoDienThoai == duLieu.SoDienThoai && hoSo.Email == duLieu.Email;
            }

            private static string TaoThongBao(int? tuoi, BacSiDAL.PhanHoiLuu phanHoi)
            {
                var canhBao = new List<string>();
                if (tuoi.HasValue)
                {
                    canhBao.Add($"Tuổi {tuoi.Value} nằm ngoài khoảng 22–80.");
                }

                if (!string.IsNullOrEmpty(phanHoi.TrungDienThoai))
                {
                    int soHoSo = phanHoi.TrungDienThoai.Count(kyTu => kyTu == ',');
                    canhBao.Add($"Số điện thoại trùng với {soHoSo} hồ sơ bác sĩ khác.");
                }

                if (!string.IsNullOrEmpty(phanHoi.TrungEmail))
                {
                    int soHoSo = phanHoi.TrungEmail.Count(kyTu => kyTu == ',');
                    canhBao.Add($"Email trùng với {soHoSo} hồ sơ bác sĩ khác.");
                }

                return string.Join(Environment.NewLine, canhBao);
            }
        }
    }
}
