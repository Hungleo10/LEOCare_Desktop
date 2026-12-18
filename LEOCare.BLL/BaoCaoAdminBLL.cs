using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using LEOCare.DAL;
using LEOCare.Models;

namespace LEOCare.BLL
{
    public static class BaoCaoAdminBLL
    {
        public const int SoNgayMacDinh = 30;

        public static DateTime BayGio => DateTime.UtcNow.AddHours(7);
        public static DateTime HomNay => BayGio.Date;

        public static Task<BaoCaoAdminDTO> TaiAsync(DateTime tuNgay, DateTime denNgay, int? maBacSi,
            int? maChuyenKhoa, CancellationToken token)
        {
            return ChayAsync((phien, kiemTra) =>
            {
                DateTime tu = tuNgay.Date;
                DateTime den = denNgay.Date;
                if (tu < new DateTime(1753, 1, 1) || den > new DateTime(9998, 12, 31))
                {
                    throw new LoiBaoCaoException("Khoảng thời gian báo cáo không hợp lệ.");
                }

                if (tu > den)
                {
                    throw new LoiBaoCaoException("Từ ngày phải nhỏ hơn hoặc bằng Đến ngày.");
                }

                if (maBacSi.HasValue && maBacSi.Value <= 0)
                {
                    throw new LoiBaoCaoException("Bác sĩ lọc không hợp lệ.");
                }

                if (maChuyenKhoa.HasValue && maChuyenKhoa.Value <= 0)
                {
                    throw new LoiBaoCaoException("Chuyên khoa lọc không hợp lệ.");
                }

                int soNgay = (den - tu).Days + 1;
                bool theoThang = soNgay > 31;
                DateTime denNgaySau = den.AddDays(1);
                return TaiVaDungBaoCaoAsync(phien, kiemTra, tu, den, denNgaySau, theoThang, maBacSi, maChuyenKhoa, token);
            }, "Không thể tải dữ liệu báo cáo.", token);
        }

        private static async Task<BaoCaoAdminDTO> TaiVaDungBaoCaoAsync(UserSession phien, Action kiemTra,
            DateTime tuNgay, DateTime denNgay, DateTime denNgaySau, bool theoThang, int? maBacSi,
            int? maChuyenKhoa, CancellationToken token)
        {
            BaoCaoAdminRawDTO raw = await BaoCaoAdminDAL.TaiAsync(phien.MaTaiKhoan, TaiKhoanBLL.VaiTroAdmin,
                tuNgay, denNgaySau, theoThang, maBacSi, maChuyenKhoa, kiemTra, token).ConfigureAwait(false);
            return DungBaoCao(raw, tuNgay, denNgay, theoThang);
        }

        private static BaoCaoAdminDTO DungBaoCao(BaoCaoAdminRawDTO raw, DateTime tuNgay, DateTime denNgay,
            bool theoThang)
        {
            var ketQua = new BaoCaoAdminDTO
            {
                TuNgay = tuNgay,
                DenNgay = denNgay,
                NhomTheoThang = theoThang
            };

            var lichHenTheoMoc = new Dictionary<DateTime, long>();
            foreach (DiemDemBaoCaoDTO muc in raw.LichHenTheoMoc)
            {
                DateTime moc = ChuanHoaMoc(muc.Moc, theoThang);
                long hienTai;
                lichHenTheoMoc.TryGetValue(moc, out hienTai);
                lichHenTheoMoc[moc] = hienTai + muc.SoLuong;
            }

            var phieuKhamTheoMoc = new Dictionary<DateTime, long>();
            foreach (DiemDemBaoCaoDTO muc in raw.PhieuKhamTheoMoc)
            {
                DateTime moc = ChuanHoaMoc(muc.Moc, theoThang);
                long hienTai;
                phieuKhamTheoMoc.TryGetValue(moc, out hienTai);
                phieuKhamTheoMoc[moc] = hienTai + muc.SoLuong;
            }

            if (theoThang)
            {
                DateTime mocDau = new DateTime(tuNgay.Year, tuNgay.Month, 1);
                DateTime mocCuoi = new DateTime(denNgay.Year, denNgay.Month, 1);
                for (DateTime moc = mocDau; moc <= mocCuoi; moc = moc.AddMonths(1))
                {
                    long lichHen;
                    long luotKham;
                    lichHenTheoMoc.TryGetValue(moc, out lichHen);
                    phieuKhamTheoMoc.TryGetValue(moc, out luotKham);
                    ketQua.BieuDoThoiGian.Add(new DiemBaoCaoThoiGianDTO
                    {
                        Moc = moc,
                        Nhan = moc.ToString("MM/yyyy", CultureInfo.InvariantCulture),
                        LichHen = lichHen,
                        LuotKham = luotKham
                    });
                }
            }
            else
            {
                for (DateTime ngay = tuNgay; ngay <= denNgay; ngay = ngay.AddDays(1))
                {
                    long lichHen;
                    long luotKham;
                    lichHenTheoMoc.TryGetValue(ngay, out lichHen);
                    phieuKhamTheoMoc.TryGetValue(ngay, out luotKham);
                    ketQua.BieuDoThoiGian.Add(new DiemBaoCaoThoiGianDTO
                    {
                        Moc = ngay,
                        Nhan = ngay.ToString("dd/MM", CultureInfo.InvariantCulture),
                        LichHen = lichHen,
                        LuotKham = luotKham
                    });
                }
            }

            var demTrangThai = new Dictionary<string, long>(StringComparer.Ordinal);
            foreach (TrangThaiBaoCaoDTO muc in raw.TrangThaiLichHen)
            {
                string khoa = muc.TrangThai ?? string.Empty;
                long hienTai;
                demTrangThai.TryGetValue(khoa, out hienTai);
                demTrangThai[khoa] = hienTai + muc.SoLuong;
            }

            foreach (string trangThai in TrangThaiLichHen.TatCa)
            {
                long soLuong;
                demTrangThai.TryGetValue(trangThai, out soLuong);
                ketQua.TrangThaiLichHen.Add(new TrangThaiBaoCaoDTO
                {
                    TrangThai = trangThai,
                    SoLuong = soLuong
                });
            }

            var hopLe = new HashSet<string>(TrangThaiLichHen.TatCa, StringComparer.Ordinal);
            foreach (var cap in demTrangThai)
            {
                if (hopLe.Contains(cap.Key))
                {
                    continue;
                }

                ketQua.TrangThaiKhongHopLe.Add(new TrangThaiBaoCaoDTO
                {
                    TrangThai = string.IsNullOrWhiteSpace(cap.Key) ? "(Không xác định)" : cap.Key,
                    SoLuong = cap.Value
                });
            }

            ketQua.TrangThaiKhongHopLe.Sort((a, b) =>
            {
                int soSanh = b.SoLuong.CompareTo(a.SoLuong);
                return soSanh != 0 ? soSanh : string.Compare(a.TrangThai, b.TrangThai, StringComparison.Ordinal);
            });

            ketQua.BacSi.AddRange(raw.BacSi);
            ketQua.ChuyenKhoa.AddRange(raw.ChuyenKhoa);
            return ketQua;
        }

        private static DateTime ChuanHoaMoc(DateTime moc, bool theoThang)
        {
            return theoThang ? new DateTime(moc.Year, moc.Month, 1) : moc.Date;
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
                await BaoCaoAdminDAL.XacMinhQuyenAdminAsync(phien.MaTaiKhoan, TaiKhoanBLL.VaiTroAdmin, kiemTra, token)
                    .ConfigureAwait(false);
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
                        throw new LoiBaoCaoException("Hệ thống đang bận xử lý dữ liệu khác. Hãy thử lại.");
                    default:
                        throw new LoiBaoCaoException(loiChung);
                }
            }
        }

        public sealed class LoiBaoCaoException : Exception
        {
            internal LoiBaoCaoException(string thongBao)
                : base(thongBao)
            {
            }
        }
    }
}
