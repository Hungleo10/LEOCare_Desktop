using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using LEOCare.DAL;
using LEOCare.Models;
using KetQuaGhi = LEOCare.DAL.LichHenDAL.KetQuaGhi;

namespace LEOCare.BLL
{
    public static class LichHenBLL
    {
        public const int DoDaiLyDo = LichHenDAL.DoDaiLyDo;
        public const int DoDaiGhiChu = LichHenDAL.DoDaiGhiChu;
        public const int DoDaiTuKhoa = LichHenDAL.DoDaiTuKhoa;

        private const string LoiKhongTonTai = "Lịch hẹn không còn tồn tại. Hãy làm mới danh sách.";
        private const string LoiDangBan = "Đang có thao tác lịch khác. Hãy làm mới và thử lại.";
        private const string LoiDaQuaGio = "Lịch hẹn đã kết thúc, chỉ được xem.";
        private const string LoiTrangThaiHienTai = "Trạng thái lịch hẹn hiện tại không hợp lệ.";

        private enum ThaoTac
        {
            Them,
            Sua,
            DoiTrangThai
        }

        private static readonly IReadOnlyList<string> TuChoXacNhan = Array.AsReadOnly(new[]
        {
            TrangThaiLichHen.DaXacNhan, TrangThaiLichHen.DaHuy
        });

        // Admin không được tự chuyển lịch sang Hoàn thành; việc này thuộc luồng bác sĩ lập phiếu khám.
        private static readonly IReadOnlyList<string> TuDaXacNhan = Array.AsReadOnly(new[]
        {
            TrangThaiLichHen.DaHuy
        });

        public static IReadOnlyList<string> CacTrangThai => TrangThaiLichHen.TatCa;
        public static DateTime BayGio => DateTime.UtcNow.AddHours(7);
        public static DateTime HomNay => BayGio.Date;
        public static TimeSpan ThoiLuongKham => LichHenDAL.ThoiLuongKham;

        public static bool KhungGioDaKetThuc(DateTime ngayKham, TimeSpan gioKham, DateTime bayGio)
        {
            return ngayKham.Date.Add(gioKham).Add(ThoiLuongKham) <= bayGio;
        }

        public static Task<DanhSachLichHenDTO> TaiAsync(string tuKhoa, DateTime? tuNgay, DateTime? denNgay,
            int? maBacSi, string trangThai, CancellationToken token)
        {
            return ChayAsync((phien, kiemTra) =>
            {
                string tuKhoaTim = (tuKhoa ?? string.Empty).Trim();
                if (tuKhoaTim.Length > DoDaiTuKhoa || tuKhoaTim.Any(char.IsControl))
                {
                    throw new LoiLichHenException($"Từ khóa không hợp lệ hoặc vượt quá {DoDaiTuKhoa} ký tự.");
                }

                if (tuNgay.HasValue && denNgay.HasValue && tuNgay.Value.Date > denNgay.Value.Date)
                {
                    throw new LoiLichHenException("Ngày kết thúc bộ lọc phải bằng hoặc sau ngày bắt đầu.");
                }

                if (maBacSi.HasValue && maBacSi.Value <= 0)
                {
                    throw new LoiLichHenException("Bác sĩ lọc không hợp lệ.");
                }

                if (trangThai != null && !TrangThaiLichHen.TatCa.Contains(trangThai))
                {
                    throw new LoiLichHenException("Trạng thái lọc không hợp lệ.");
                }

                return LichHenDAL.TaiAsync(phien.MaTaiKhoan, TaiKhoanBLL.VaiTroAdmin, tuKhoaTim,
                    tuNgay?.Date, denNgay?.Date, maBacSi, trangThai, kiemTra, token);
            }, "Không thể tải danh sách lịch hẹn.", token);
        }

        public static Task<LichHenHienThiDTO> TaiChiTietAsync(int maLichHen, CancellationToken token)
        {
            return ChayAsync(async (phien, kiemTra) =>
            {
                if (maLichHen <= 0)
                {
                    throw new LoiLichHenException("Mã lịch hẹn không hợp lệ.");
                }

                LichHenHienThiDTO chiTiet = await LichHenDAL.TaiChiTietAsync(
                    phien.MaTaiKhoan, TaiKhoanBLL.VaiTroAdmin, maLichHen, kiemTra, token).ConfigureAwait(false);
                return chiTiet ?? throw new LoiLichHenException(LoiKhongTonTai);
            }, "Không thể tải chi tiết lịch hẹn.", token);
        }

        public static Task<KhungGioKhaDungDTO> TaiKhungGioKhaDungAsync(int maBacSi, int maBenhNhan, DateTime ngayKham,
            int? maLichHenBoQua, CancellationToken token)
        {
            return ChayAsync((phien, kiemTra) =>
            {
                if (maBacSi <= 0)
                {
                    throw new LoiLichHenException("Vui lòng chọn bác sĩ để xem khung giờ khả dụng.");
                }

                if (maBenhNhan < 0)
                {
                    throw new LoiLichHenException("Bệnh nhân không hợp lệ.");
                }

                if (ngayKham == DateTime.MinValue || ngayKham.TimeOfDay != TimeSpan.Zero)
                {
                    throw new LoiLichHenException("Nhập ngày khám hợp lệ theo định dạng dd/MM/yyyy.");
                }

                if (ngayKham.Date < HomNay)
                {
                    throw new LoiLichHenException("Ngày khám phải từ hôm nay trở đi.");
                }

                if (maLichHenBoQua.HasValue && maLichHenBoQua.Value <= 0)
                {
                    throw new LoiLichHenException("Mã lịch hẹn không hợp lệ.");
                }

                return LichHenDAL.TaiKhungGioKhaDungAsync(phien.MaTaiKhoan, TaiKhoanBLL.VaiTroAdmin, maBacSi,
                    ngayKham.Date, maBenhNhan, maLichHenBoQua, kiemTra, token);
            }, "Không thể tải khung giờ khám.", token);
        }

        public static IReadOnlyDictionary<string, string> KiemTraNhap(LichHenDTO lichHen)
        {
            TaiKhoanBLL.YeuCauVaiTro(TaiKhoanBLL.VaiTroAdmin);
            return KiemTraLichHen(ChuanHoa(lichHen));
        }

        public static IReadOnlyList<string> TrangThaiKeTiep(string trangThaiHienTai)
        {
            if (trangThaiHienTai == TrangThaiLichHen.ChoXacNhan)
            {
                return TuChoXacNhan;
            }

            if (trangThaiHienTai == TrangThaiLichHen.DaXacNhan)
            {
                return TuDaXacNhan;
            }

            return Array.Empty<string>();
        }

        public static bool CoTheChuyenTrangThai(string trangThaiHienTai, string trangThaiMoi)
        {
            return trangThaiMoi != null && TrangThaiKeTiep(trangThaiHienTai).Contains(trangThaiMoi);
        }

        public static bool LaTrangThaiHieuLuc(string trangThai)
        {
            return trangThai != null && TrangThaiLichHen.TapHieuLuc.Contains(trangThai);
        }

        public static bool LaTrangThaiKetThuc(string trangThai)
        {
            return trangThai != null && TrangThaiLichHen.TapKetThuc.Contains(trangThai);
        }

        public static Task ThemAsync(LichHenDTO lichHen, CancellationToken token)
        {
            return ChayAsync(async (phien, kiemTra) =>
            {
                LichHenDTO duLieu = ChuanHoa(lichHen);
                IReadOnlyDictionary<string, string> loi = KiemTraLichHen(duLieu);
                if (loi.Count > 0)
                {
                    throw new LoiLichHenException("Kiểm tra lại các trường được đánh dấu.", loi);
                }

                KetQuaGhi ketQua = await LichHenDAL.ThemAsync(phien.MaTaiKhoan, TaiKhoanBLL.VaiTroAdmin, duLieu,
                    kiemTra, token).ConfigureAwait(false);
                KiemTraKetQua(ketQua, ThaoTac.Them);
            }, "Không thể thêm lịch hẹn.", token);
        }

        public static Task SuaAsync(LichHenDTO banGoc, LichHenDTO lichHen, CancellationToken token)
        {
            if (banGoc == null)
            {
                throw new ArgumentNullException(nameof(banGoc));
            }

            return ChayAsync(async (phien, kiemTra) =>
            {
                if (banGoc.MaLichHen <= 0 || banGoc.MaBacSi <= 0)
                {
                    throw new LoiLichHenException(LoiKhongTonTai);
                }

                if (LaTrangThaiKetThuc(banGoc.TrangThai))
                {
                    throw new LoiLichHenException($"Lịch hẹn đã ở trạng thái “{banGoc.TrangThai}”, không thể sửa nội dung.");
                }

                if (!LaTrangThaiHieuLuc(banGoc.TrangThai))
                {
                    throw new LoiLichHenException(LoiTrangThaiHienTai);
                }

                if (KhungGioDaKetThuc(banGoc.NgayKham, banGoc.GioKham, BayGio))
                {
                    throw new LoiLichHenException(LoiDaQuaGio);
                }

                LichHenDTO duLieu = ChuanHoa(lichHen);
                IReadOnlyDictionary<string, string> loi = KiemTraLichHen(duLieu);
                if (loi.Count > 0)
                {
                    throw new LoiLichHenException("Kiểm tra lại các trường được đánh dấu.", loi);
                }

                KetQuaGhi ketQua = await LichHenDAL.SuaAsync(phien.MaTaiKhoan, TaiKhoanBLL.VaiTroAdmin, banGoc, duLieu,
                    kiemTra, token).ConfigureAwait(false);
                KiemTraKetQua(ketQua, ThaoTac.Sua);
            }, "Không thể cập nhật lịch hẹn.", token);
        }

        public static Task DoiTrangThaiAsync(LichHenDTO banGoc, string trangThaiMoi, CancellationToken token)
        {
            if (banGoc == null)
            {
                throw new ArgumentNullException(nameof(banGoc));
            }

            return ChayAsync(async (phien, kiemTra) =>
            {
                if (banGoc.MaLichHen <= 0 || banGoc.MaBacSi <= 0)
                {
                    throw new LoiLichHenException(LoiKhongTonTai);
                }

                if (trangThaiMoi == null || !TrangThaiLichHen.TatCa.Contains(trangThaiMoi))
                {
                    throw new LoiLichHenException("Trạng thái lịch hẹn không hợp lệ.");
                }

                if (!CoTheChuyenTrangThai(banGoc.TrangThai, trangThaiMoi))
                {
                    if (LaTrangThaiKetThuc(banGoc.TrangThai))
                    {
                        throw new LoiLichHenException($"Lịch hẹn đã ở trạng thái “{banGoc.TrangThai}”, không thể thay đổi trạng thái.");
                    }

                    if (trangThaiMoi == TrangThaiLichHen.HoanThanh)
                    {
                        throw new LoiLichHenException("Chỉ bác sĩ thực hiện buổi khám mới có thể chuyển lịch sang Hoàn thành.");
                    }

                    if (!LaTrangThaiHieuLuc(banGoc.TrangThai))
                    {
                        throw new LoiLichHenException(LoiTrangThaiHienTai);
                    }

                    throw new LoiLichHenException($"Không thể chuyển lịch hẹn từ “{banGoc.TrangThai}” sang “{trangThaiMoi}”.");
                }

                KetQuaGhi ketQua = await LichHenDAL.DoiTrangThaiAsync(phien.MaTaiKhoan, TaiKhoanBLL.VaiTroAdmin, banGoc,
                    trangThaiMoi, kiemTra, token).ConfigureAwait(false);
                KiemTraKetQua(ketQua, ThaoTac.DoiTrangThai);
            }, "Không thể cập nhật trạng thái lịch hẹn.", token);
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
                        throw new LoiLichHenException(LoiDangBan);
                    case 547:
                        throw new LoiLichHenException("Bệnh nhân hoặc bác sĩ của lịch hẹn không còn tồn tại. Hãy làm mới và thử lại.");
                    case 2601:
                    case 2627:
                        throw new LoiLichHenException("Khung giờ này đã có lịch hẹn. Hãy làm mới và thử lại.");
                    case 8152:
                    case 2628:
                        throw new LoiLichHenException("Dữ liệu lịch hẹn vượt quá dung lượng lưu trữ.");
                    case 241:
                    case 242:
                        throw new LoiLichHenException("Ngày hoặc giờ khám không hợp lệ.");
                    default:
                        throw new LoiLichHenException(loiChung);
                }
            }
        }

        private static void KiemTraKetQua(KetQuaGhi ketQua, ThaoTac thaoTac)
        {
            bool laXacNhan = thaoTac == ThaoTac.DoiTrangThai;
            switch (ketQua)
            {
                case KetQuaGhi.ThanhCong: return;
                case KetQuaGhi.KhongTonTai: throw new LoiLichHenException(LoiKhongTonTai);
                case KetQuaGhi.DaThayDoi:
                    throw new LoiLichHenException("Lịch hẹn đã được thay đổi ở phiên khác. Hãy làm mới dữ liệu rồi thử lại.");
                case KetQuaGhi.BenhNhanKhongHopLe:
                    if (laXacNhan)
                    {
                        throw new LoiLichHenException("Không thể xác nhận vì bệnh nhân không còn tồn tại.");
                    }

                    throw LoiTaiTruong(nameof(LichHenDTO.MaBenhNhan), "Bệnh nhân không còn tồn tại.");
                case KetQuaGhi.BacSiKhongHopLe:
                    if (laXacNhan)
                    {
                        throw new LoiLichHenException("Không thể xác nhận vì bác sĩ không còn tồn tại.");
                    }

                    throw LoiTaiTruong(nameof(LichHenDTO.MaBacSi), "Bác sĩ không còn tồn tại.");
                case KetQuaGhi.BacSiNgungLamViec:
                    if (laXacNhan)
                    {
                        throw new LoiLichHenException("Không thể xác nhận vì bác sĩ đã ngừng làm việc.");
                    }

                    throw LoiTaiTruong(nameof(LichHenDTO.MaBacSi), "Không thể xếp lịch cho bác sĩ đã ngừng làm việc.");
                case KetQuaGhi.BacSiKhongCoCa:
                    if (laXacNhan)
                    {
                        throw new LoiLichHenException("Không thể xác nhận vì bác sĩ không có lịch làm việc trong ngày khám.");
                    }

                    throw LoiTaiTruong(nameof(LichHenDTO.NgayKham),
                        "Bác sĩ không có lịch làm việc trong ngày khám đã chọn.");
                case KetQuaGhi.NgoaiGioLamViec:
                    if (laXacNhan)
                    {
                        throw new LoiLichHenException("Không thể xác nhận vì giờ khám không còn thuộc ca làm việc của bác sĩ.");
                    }

                    throw LoiTaiTruong(nameof(LichHenDTO.GioKham),
                        "Giờ khám phải bắt đầu đúng khung 30 phút trong ca làm việc và kết thúc không quá giờ kết thúc ca.");
                case KetQuaGhi.TrungLichBacSi:
                    if (laXacNhan)
                    {
                        throw new LoiLichHenException("Không thể xác nhận vì bác sĩ đã có lịch hẹn khác trùng khung giờ này.");
                    }

                    throw LoiTaiTruong(nameof(LichHenDTO.GioKham),
                        "Bác sĩ đã có lịch hẹn khác trùng khung giờ này.");
                case KetQuaGhi.TrungLichBenhNhan:
                    if (laXacNhan)
                    {
                        throw new LoiLichHenException("Không thể xác nhận vì bệnh nhân đã có lịch hẹn khác trùng khung giờ này.");
                    }

                    throw LoiTaiTruong(nameof(LichHenDTO.GioKham),
                        "Bệnh nhân đã có lịch hẹn khác trùng khung giờ này.");
                case KetQuaGhi.QuaKhu:
                    if (laXacNhan)
                    {
                        throw new LoiLichHenException("Không thể xác nhận lịch hẹn đã kết thúc.");
                    }

                    throw LoiTaiTruong(nameof(LichHenDTO.GioKham),
                        "Khung giờ khám đã kết thúc. Vui lòng chọn khung giờ khác.");
                case KetQuaGhi.TrangThaiKhongHopLe:
                    throw new LoiLichHenException(
                        "Trạng thái lịch hẹn đã thay đổi hoặc không thể chuyển sang trạng thái đã chọn. Hãy làm mới danh sách.");
                case KetQuaGhi.CoPhieuKham:
                    throw new LoiLichHenException(thaoTac == ThaoTac.Sua
                        ? "Không thể sửa lịch hẹn đã có phiếu khám."
                        : "Không thể cập nhật lịch hẹn đã có phiếu khám.");
                case KetQuaGhi.DangBan:
                    throw new LoiLichHenException(LoiDangBan);
                default:
                    throw new LoiLichHenException("Không thể cập nhật lịch hẹn.");
            }
        }

        private static LichHenDTO ChuanHoa(LichHenDTO lichHen)
        {
            return new LichHenDTO
            {
                MaLichHen = lichHen?.MaLichHen ?? 0,
                MaBacSi = lichHen?.MaBacSi ?? 0,
                MaBenhNhan = lichHen?.MaBenhNhan ?? 0,
                NgayKham = lichHen?.NgayKham ?? default(DateTime),
                GioKham = lichHen?.GioKham ?? default(TimeSpan),
                LyDoKham = ValidationHelper.CatKhoangTrangHoacNull(lichHen?.LyDoKham),
                GhiChu = ValidationHelper.CatKhoangTrangHoacNull(lichHen?.GhiChu),
                TrangThai = lichHen?.TrangThai,
                NgayTao = lichHen?.NgayTao
            };
        }

        private static IReadOnlyDictionary<string, string> KiemTraLichHen(LichHenDTO lichHen)
        {
            var loi = new Dictionary<string, string>();
            if (lichHen == null || lichHen.MaBacSi <= 0)
            {
                loi.Add(nameof(LichHenDTO.MaBacSi), "Vui lòng chọn bác sĩ.");
            }

            if (lichHen == null || lichHen.MaBenhNhan <= 0)
            {
                loi.Add(nameof(LichHenDTO.MaBenhNhan), "Vui lòng chọn bệnh nhân.");
            }

            bool ngayHopLe = lichHen != null && lichHen.NgayKham.Date >= HomNay;
            if (lichHen == null || lichHen.NgayKham.Date < HomNay)
            {
                loi.Add(nameof(LichHenDTO.NgayKham), "Ngày khám phải từ hôm nay trở đi.");
            }
            else if (lichHen.NgayKham.TimeOfDay != TimeSpan.Zero)
            {
                loi.Add(nameof(LichHenDTO.NgayKham), "Ngày khám không được chứa phần giờ.");
            }

            if (lichHen == null || !GioTrongNgay(lichHen.GioKham))
            {
                loi.Add(nameof(LichHenDTO.GioKham), "Giờ khám phải nằm trong một ngày.");
            }
            else if (ngayHopLe && KhungGioDaKetThuc(lichHen.NgayKham, lichHen.GioKham, BayGio))
            {
                loi.Add(nameof(LichHenDTO.GioKham),
                    "Khung giờ khám đã kết thúc. Vui lòng chọn khung giờ khác.");
            }

            KiemTraChuoi(loi, nameof(LichHenDTO.LyDoKham), "Lý do khám", lichHen?.LyDoKham, DoDaiLyDo,
                choPhepXuongDong: false);
            KiemTraChuoi(loi, nameof(LichHenDTO.GhiChu), "Ghi chú", lichHen?.GhiChu, DoDaiGhiChu,
                choPhepXuongDong: true);
            return loi;
        }

        private static void KiemTraChuoi(Dictionary<string, string> loi, string truong, string nhan,
            string giaTri, int gioiHan, bool choPhepXuongDong)
        {
            if (giaTri == null)
            {
                return;
            }

            if (giaTri.Length > gioiHan)
            {
                loi.Add(truong, $"{nhan} không được vượt quá {gioiHan} ký tự.");
            }
            else if (giaTri.Any(c => char.IsControl(c) && (!choPhepXuongDong || (c != '\r' && c != '\n' && c != '\t'))))
            {
                loi.Add(truong, $"{nhan} chứa ký tự không hợp lệ.");
            }
        }

        private static bool GioTrongNgay(TimeSpan gio)
        {
            return gio >= TimeSpan.Zero && gio < TimeSpan.FromDays(1) - LichHenDAL.ThoiLuongKham;
        }

        private static LoiLichHenException LoiTaiTruong(string truong, string thongBao)
        {
            return new LoiLichHenException(thongBao, new Dictionary<string, string> { { truong, thongBao } });
        }

        public sealed class LoiLichHenException : Exception
        {
            internal LoiLichHenException(string thongBao, IReadOnlyDictionary<string, string> loiTheoTruong = null)
                : base(thongBao)
            {
                LoiTheoTruong = loiTheoTruong;
            }

            public IReadOnlyDictionary<string, string> LoiTheoTruong { get; }
        }
    }
}
