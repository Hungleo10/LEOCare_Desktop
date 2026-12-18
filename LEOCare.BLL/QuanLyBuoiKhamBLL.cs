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
    public static class QuanLyBuoiKhamBLL
    {
        public const int DoDaiTenBenhNhan = QuanLyBuoiKhamDAL.DoDaiTenBenhNhan;
        public const int DoDaiTrieuChung = QuanLyBuoiKhamDAL.DoDaiTrieuChung;
        public const int DoDaiChanDoan = QuanLyBuoiKhamDAL.DoDaiChanDoan;
        public const int DoDaiGhiChu = QuanLyBuoiKhamDAL.DoDaiGhiChu;

        public static IReadOnlyList<string> TrangThaiBuoiKham { get; } = Array.AsReadOnly(new[]
        {
            TrangThaiLichHen.DaXacNhan, TrangThaiLichHen.HoanThanh
        });

        public static Task<DanhSachBuoiKhamBacSiDTO> TaiAsync(string tuKhoa, DateTime? ngayKham, string trangThai,
            CancellationToken token)
        {
            return ChayAsync((phien, kiemTra) =>
            {
                string tenBenhNhan = (tuKhoa ?? string.Empty).Trim();
                if (tenBenhNhan.Length > DoDaiTenBenhNhan || tenBenhNhan.Any(char.IsControl))
                {
                    throw new LoiQuanLyBuoiKhamException(
                        $"Tên bệnh nhân không hợp lệ hoặc vượt quá {DoDaiTenBenhNhan} ký tự.");
                }

                if (ngayKham.HasValue && ngayKham.Value == DateTime.MinValue)
                {
                    throw new LoiQuanLyBuoiKhamException("Ngày khám lọc không hợp lệ.");
                }

                if (trangThai != null && !TrangThaiBuoiKham.Contains(trangThai))
                {
                    throw new LoiQuanLyBuoiKhamException("Trạng thái lọc không hợp lệ.");
                }

                return QuanLyBuoiKhamDAL.TaiAsync(phien.MaTaiKhoan, TaiKhoanBLL.VaiTroBacSi, tenBenhNhan,
                    ngayKham?.Date, trangThai, kiemTra, token);
            }, "Không thể tải danh sách buổi khám.", token);
        }

        public static Task<PhieuKhamDTO> TaiPhieuKhamAsync(int maPhieuKham, CancellationToken token)
        {
            return ChayAsync(async (phien, kiemTra) =>
            {
                if (maPhieuKham <= 0)
                {
                    throw new LoiQuanLyBuoiKhamException("Mã phiếu khám không hợp lệ.");
                }

                PhieuKhamDTO phieu = await QuanLyBuoiKhamDAL.TaiPhieuKhamAsync(phien.MaTaiKhoan,
                    TaiKhoanBLL.VaiTroBacSi, maPhieuKham, kiemTra, token).ConfigureAwait(false);
                return phieu ?? throw new LoiQuanLyBuoiKhamException(
                    "Không tìm thấy phiếu khám hoặc bạn không có quyền xem.");
            }, "Không thể tải chi tiết phiếu khám.", token);
        }

        public static Task<DieuHuongBuoiKhamBacSiDTO> TaiDieuHuongBuoiKhamAsync(int maLichHen, CancellationToken token)
        {
            return ChayAsync(async (phien, kiemTra) =>
            {
                if (maLichHen <= 0)
                {
                    throw new LoiQuanLyBuoiKhamException("Mã lịch hẹn không hợp lệ.");
                }

                DieuHuongBuoiKhamBacSiDTO ketQua = await QuanLyBuoiKhamDAL.TaiDieuHuongAsync(phien.MaTaiKhoan,
                    TaiKhoanBLL.VaiTroBacSi, maLichHen, kiemTra, token).ConfigureAwait(false);
                if (ketQua == null || ketQua.LichHen == null)
                {
                    throw new LoiQuanLyBuoiKhamException(
                        "Không tìm thấy lịch hẹn hoặc lịch hẹn không thuộc bác sĩ đang đăng nhập.");
                }

                GanTrangThaiBatDau(ketQua);
                return ketQua;
            }, "Không thể kiểm tra lịch hẹn.", token);
        }

        private static void GanTrangThaiBatDau(DieuHuongBuoiKhamBacSiDTO ketQua)
        {
            BuoiKhamBacSiDTO lich = ketQua.LichHen;
            if (lich.TrangThai == TrangThaiLichHen.DaXacNhan && !lich.MaPhieuKham.HasValue && ketQua.DaDenGio)
            {
                ketQua.CoTheBatDau = true;
                ketQua.LyDoKhongTheBatDau = null;
            }
            else
            {
                ketQua.CoTheBatDau = false;
                if (lich.TrangThai == TrangThaiLichHen.DaHuy)
                {
                    ketQua.LyDoKhongTheBatDau = "Lịch hẹn đã bị hủy, không thể bắt đầu khám.";
                }
                else if (lich.TrangThai == TrangThaiLichHen.HoanThanh)
                {
                    ketQua.LyDoKhongTheBatDau = lich.MaPhieuKham.HasValue
                        ? "Lịch hẹn đã hoàn thành. Vui lòng xem phiếu khám thay vì bắt đầu khám lại."
                        : "Lịch hẹn đã hoàn thành nhưng chưa có phiếu khám.";
                }
                else if (lich.TrangThai == TrangThaiLichHen.ChoXacNhan)
                {
                    ketQua.LyDoKhongTheBatDau = "Lịch hẹn chưa được xác nhận, không thể bắt đầu khám.";
                }
                else if (lich.TrangThai != TrangThaiLichHen.DaXacNhan)
                {
                    ketQua.LyDoKhongTheBatDau = "Trạng thái lịch hẹn không hợp lệ để bắt đầu khám.";
                }
                else if (lich.MaPhieuKham.HasValue)
                {
                    ketQua.LyDoKhongTheBatDau = "Lịch hẹn đã có phiếu khám. Không thể bắt đầu khám lại.";
                }
                else
                {
                    ketQua.LyDoKhongTheBatDau =
                        "Chưa đến giờ khám. Chỉ có thể bắt đầu khám khi đã đến ngày giờ hẹn.";
                }
            }

            lich.DuDieuKienBatDau = ketQua.CoTheBatDau;
        }

        public static async Task<PhieuKhamDTO> HoanThanhBuoiKhamAsync(BuoiKhamBacSiDTO lichDaHienThi,
            string trieuChung, string chanDoan, string ghiChu, CancellationToken token)
        {
            try
            {
                return await ChayAsync(async (phien, kiemTra) =>
                {
                    if (lichDaHienThi == null || lichDaHienThi.MaLichHen <= 0)
                    {
                        throw new LoiQuanLyBuoiKhamException("Vui lòng mở lại buổi khám.");
                    }

                    string tc = (trieuChung ?? string.Empty).Trim();
                    string cd = (chanDoan ?? string.Empty).Trim();
                    string gc = string.IsNullOrWhiteSpace(ghiChu) ? null : ghiChu.Trim();
                    if (tc.Length == 0)
                    {
                        throw new LoiQuanLyBuoiKhamException("Vui lòng nhập triệu chứng.");
                    }

                    if (tc.Length > DoDaiTrieuChung)
                    {
                        throw new LoiQuanLyBuoiKhamException(
                            $"Triệu chứng tối đa {DoDaiTrieuChung} ký tự.");
                    }

                    if (cd.Length == 0)
                    {
                        throw new LoiQuanLyBuoiKhamException("Vui lòng nhập chẩn đoán.");
                    }

                    if (cd.Length > DoDaiChanDoan)
                    {
                        throw new LoiQuanLyBuoiKhamException($"Chẩn đoán tối đa {DoDaiChanDoan} ký tự.");
                    }

                    if (gc != null && gc.Length > DoDaiGhiChu)
                    {
                        throw new LoiQuanLyBuoiKhamException($"Ghi chú tối đa {DoDaiGhiChu} ký tự.");
                    }

                    KetQuaTaoPhieuKhamDTO ketQua = await QuanLyBuoiKhamDAL.HoanThanhBuoiKhamAsync(
                        phien.MaTaiKhoan, TaiKhoanBLL.VaiTroBacSi, lichDaHienThi, tc, cd, gc, kiemTra, token)
                        .ConfigureAwait(false);
                    switch (ketQua.KetQua)
                    {
                        case KetQuaHoanThanhBuoiKham.ThanhCong:
                            return ketQua.PhieuKham;
                        case KetQuaHoanThanhBuoiKham.KhongTimThayLich:
                            throw new LoiQuanLyBuoiKhamException(
                                "Không tìm thấy lịch hẹn hoặc lịch hẹn không thuộc bác sĩ đang đăng nhập.", null, true);
                        case KetQuaHoanThanhBuoiKham.ThongTinDaThayDoi:
                            throw new LoiBuoiKhamDaThayDoiException();
                        case KetQuaHoanThanhBuoiKham.DaCoPhieuKham:
                            throw new LoiQuanLyBuoiKhamException(
                                "Lịch hẹn đã có phiếu khám. Vui lòng làm mới danh sách.", null, true);
                        case KetQuaHoanThanhBuoiKham.KhongDungTrangThai:
                            throw new LoiQuanLyBuoiKhamException(
                                "Lịch hẹn không còn ở trạng thái Đã xác nhận.", null, true);
                        case KetQuaHoanThanhBuoiKham.ChuaDenGioKham:
                            throw new LoiQuanLyBuoiKhamException(
                                "Chưa đến giờ khám. Chỉ có thể bắt đầu khám khi đã đến ngày giờ hẹn.", null, true);
                        default:
                            throw new LoiQuanLyBuoiKhamException("Không thể hoàn thành buổi khám.");
                    }
                }, "Không thể lưu kết quả khám.", token).ConfigureAwait(false);
            }
            catch (LoiQuanLyBuoiKhamException ex) when (LaLoiSql(ex, 2601, 2627))
            {
                throw new LoiQuanLyBuoiKhamException(
                    "Lịch hẹn đã có phiếu khám. Vui lòng làm mới danh sách.", ex, true);
            }
            catch (LoiQuanLyBuoiKhamException ex) when (LaLoiSql(ex, 8152, 2628))
            {
                throw new LoiQuanLyBuoiKhamException(
                    "Nội dung nhập vượt quá giới hạn lưu trữ hiện tại của cơ sở dữ liệu. Vui lòng rút gọn nội dung.",
                    ex);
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
                        throw new LoiQuanLyBuoiKhamException("Hệ thống đang bận xử lý dữ liệu khác. Hãy thử lại.", ex);
                    default:
                        throw new LoiQuanLyBuoiKhamException(loiChung, ex);
                }
            }
        }

        public sealed class LoiQuanLyBuoiKhamException : Exception
        {
            internal LoiQuanLyBuoiKhamException(string thongBao)
                : this(thongBao, null, false)
            {
            }

            internal LoiQuanLyBuoiKhamException(string thongBao, Exception innerException)
                : this(thongBao, innerException, false)
            {
            }

            internal LoiQuanLyBuoiKhamException(string thongBao, Exception innerException, bool canTaiLai)
                : base(thongBao, innerException)
            {
                CanTaiLai = canTaiLai;
            }

            public bool CanTaiLai { get; }
        }

        public sealed class LoiBuoiKhamDaThayDoiException : Exception
        {
            internal LoiBuoiKhamDaThayDoiException()
                : base("Thông tin lịch hẹn đã thay đổi. Vui lòng mở lại buổi khám.")
            {
            }
        }
    }
}
