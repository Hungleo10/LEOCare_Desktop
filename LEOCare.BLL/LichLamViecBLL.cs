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
    public static class LichLamViecBLL
    {
        private const string LoiQuaKhu = "Ca trong ngày quá khứ chỉ được xem, không được thêm, sửa hoặc xóa.";
        private const string LoiKhongTonTai = "Ca làm việc không còn tồn tại. Hãy làm mới danh sách.";
        private const string LoiDangBan = "Đang có thao tác lịch khác. Hãy làm mới và thử lại.";
        public static DateTime HomNay => DateTime.UtcNow.AddHours(7).Date;

        public static DateTime DauTuan(DateTime ngay)
        {
            return ngay.Date.AddDays(-(((int)ngay.DayOfWeek + 6) % 7));
        }

        public static Task<DanhSachLichLamViecDTO> TaiAsync(string tuKhoa, int? maChuyenKhoa, int? maBacSi,
            DateTime tuNgay, DateTime denNgay, DateTime dauTuan, CancellationToken token)
        {
            return ChayAsync((phien, kiemTra) =>
            {
                string tuKhoaTim = (tuKhoa ?? string.Empty).Trim();
                if (tuKhoaTim.Length > LichLamViecDAL.DoDaiTuKhoa || tuKhoaTim.Any(char.IsControl))
                {
                    throw new LoiLichLamViecException("Từ khóa không hợp lệ hoặc vượt quá 100 ký tự.");
                }

                if (tuNgay.Date > denNgay.Date)
                {
                    throw new LoiLichLamViecException("Ngày kết thúc bộ lọc phải bằng hoặc sau ngày bắt đầu.");
                }

                if (dauTuan.DayOfWeek != DayOfWeek.Monday || dauTuan.Date > DateTime.MaxValue.Date.AddDays(-6) ||
                    maChuyenKhoa <= 0 || maBacSi <= 0)
                {
                    throw new LoiLichLamViecException("Bộ lọc lịch làm việc không hợp lệ.");
                }

                return LichLamViecDAL.TaiAsync(phien.MaTaiKhoan, TaiKhoanBLL.VaiTroAdmin, tuKhoaTim,
                    maChuyenKhoa, maBacSi, tuNgay, denNgay, dauTuan, HomNay, kiemTra, token);
            }, "Không thể tải lịch làm việc.", token);
        }

        public static Task<LichLamViecHienThiDTO> TaiChiTietAsync(int maCa, CancellationToken token)
        {
            return ChayAsync(async (phien, kiemTra) =>
            {
                if (maCa <= 0)
                {
                    throw new LoiLichLamViecException("Mã ca làm việc không hợp lệ.");
                }

                LichLamViecHienThiDTO chiTiet = await LichLamViecDAL.TaiChiTietAsync(
                    phien.MaTaiKhoan, TaiKhoanBLL.VaiTroAdmin, maCa, kiemTra, token).ConfigureAwait(false);
                return chiTiet ?? throw new LoiLichLamViecException(LoiKhongTonTai);
            }, "Không thể tải chi tiết ca làm việc.", token);
        }

        public static IReadOnlyDictionary<string, string> KiemTraNhap(LichLamViecDTO ca)
        {
            TaiKhoanBLL.YeuCauVaiTro(TaiKhoanBLL.VaiTroAdmin);
            return KiemTraCa(ca);
        }

        public static Task ThemAsync(LichLamViecDTO ca, CancellationToken token)
            => GhiAsync(null, ca, canCaDich: true, token: token);

        public static Task SuaAsync(LichLamViecDTO banGoc, LichLamViecDTO ca, CancellationToken token)
        {
            if (banGoc == null)
            {
                throw new ArgumentNullException(nameof(banGoc));
            }

            return GhiAsync(banGoc, ca, canCaDich: true, token: token);
        }

        public static Task XoaAsync(LichLamViecDTO banGoc, CancellationToken token)
        {
            if (banGoc == null)
            {
                throw new ArgumentNullException(nameof(banGoc));
            }

            return GhiAsync(banGoc, null, canCaDich: false, token: token);
        }

        private static Task GhiAsync(LichLamViecDTO banGoc, LichLamViecDTO ca, bool canCaDich, CancellationToken token)
        {
            return ChayAsync(async (phien, kiemTra) =>
            {
                if (banGoc != null)
                {
                    if (banGoc.MaLichLamViec <= 0 || banGoc.MaBacSi <= 0)
                    {
                        throw new LoiLichLamViecException(LoiKhongTonTai);
                    }

                    if (banGoc.NgayLam.Date < HomNay)
                    {
                        throw new LoiLichLamViecException(LoiQuaKhu);
                    }
                }

                if (canCaDich)
                {
                    IReadOnlyDictionary<string, string> loi = KiemTraCa(ca);
                    if (loi.Count > 0)
                    {
                        throw new LoiLichLamViecException("Kiểm tra lại các trường được đánh dấu.", loi);
                    }
                }

                var ketQua = await LichLamViecDAL.GhiAsync(phien.MaTaiKhoan, TaiKhoanBLL.VaiTroAdmin,
                    banGoc, ca, kiemTra, token).ConfigureAwait(false);
                switch (ketQua)
                {
                    case LichLamViecDAL.KetQuaGhi.ThanhCong: return ketQua;
                    case LichLamViecDAL.KetQuaGhi.KhongTonTai: throw new LoiLichLamViecException(LoiKhongTonTai);
                    case LichLamViecDAL.KetQuaGhi.DaThayDoi:
                        throw new LoiLichLamViecException("Ca đã được thay đổi ở phiên khác. Hãy đóng biểu mẫu và tải lại.");
                    case LichLamViecDAL.KetQuaGhi.BacSiKhongHopLe:
                        throw LoiTaiTruong(nameof(LichLamViecDTO.MaBacSi), "Bác sĩ không còn tồn tại.");
                    case LichLamViecDAL.KetQuaGhi.BacSiNgungLamViec:
                        throw LoiTaiTruong(nameof(LichLamViecDTO.MaBacSi), "Không thể xếp ca mới cho bác sĩ đã ngừng làm việc.");
                    case LichLamViecDAL.KetQuaGhi.QuaKhu:
                        throw LoiTaiTruong(nameof(LichLamViecDTO.NgayLam), LoiQuaKhu);
                    case LichLamViecDAL.KetQuaGhi.TrungCa:
                        throw LoiTaiTruong(nameof(LichLamViecDTO.GioBatDau), "Khoảng giờ bị chồng lấn với một ca khác của bác sĩ.");
                    case LichLamViecDAL.KetQuaGhi.MatBaoPhuLichHen:
                        throw new LoiLichLamViecException("Không thể sửa hoặc xóa: một lịch hẹn cần bảo vệ sẽ không còn ca bao phủ.");
                    case LichLamViecDAL.KetQuaGhi.DangBan: throw new LoiLichLamViecException(LoiDangBan);
                    default: throw new LoiLichLamViecException("Không thể cập nhật ca làm việc.");
                }
            }, "Không thể cập nhật ca làm việc.", token);
        }

        private static IReadOnlyDictionary<string, string> KiemTraCa(LichLamViecDTO ca)
        {
            var loi = new Dictionary<string, string>();
            if (ca == null || ca.MaBacSi <= 0)
            {
                loi.Add(nameof(LichLamViecDTO.MaBacSi), "Vui lòng chọn bác sĩ.");
            }

            if (ca == null || ca.NgayLam.Date < HomNay)
            {
                loi.Add(nameof(LichLamViecDTO.NgayLam), "Ngày làm phải từ hôm nay trở đi.");
            }
            else if (ca.NgayLam.TimeOfDay != TimeSpan.Zero)
            {
                loi.Add(nameof(LichLamViecDTO.NgayLam), "Ngày làm không được chứa phần giờ.");
            }

            if (ca == null || !GioTrongNgay(ca.GioBatDau))
            {
                loi.Add(nameof(LichLamViecDTO.GioBatDau), "Giờ bắt đầu phải nằm trong một ngày.");
            }

            if (ca == null || !GioTrongNgay(ca.GioKetThuc))
            {
                loi.Add(nameof(LichLamViecDTO.GioKetThuc), "Giờ kết thúc phải nằm trong một ngày.");
            }
            else if (GioTrongNgay(ca.GioBatDau) && ca.GioKetThuc <= ca.GioBatDau)
            {
                loi.Add(nameof(LichLamViecDTO.GioKetThuc), "Giờ kết thúc phải sau giờ bắt đầu; ca không được qua nửa đêm.");
            }

            return loi;
        }

        private static bool GioTrongNgay(TimeSpan gio) => gio >= TimeSpan.Zero && gio < TimeSpan.FromDays(1);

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
                    case -2: throw new LoiLichLamViecException(LoiDangBan);
                    default: throw new LoiLichLamViecException(loiChung);
                }
            }
        }

        private static LoiLichLamViecException LoiTaiTruong(string truong, string thongBao)
            => new LoiLichLamViecException(thongBao, new Dictionary<string, string> { { truong, thongBao } });

        public sealed class LoiLichLamViecException : Exception
        {
            internal LoiLichLamViecException(string thongBao, IReadOnlyDictionary<string, string> loiTheoTruong = null)
                : base(thongBao)
            {
                LoiTheoTruong = loiTheoTruong;
            }

            public IReadOnlyDictionary<string, string> LoiTheoTruong { get; }
        }
    }
}
