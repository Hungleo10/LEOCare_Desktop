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
    public static class DashboardBacSiBLL
    {
        private const int SoNgayThongKe = 7;

        public static async Task<DashboardBacSiDTO> TaiAsync(CancellationToken token)
        {
            UserSession phien = TaiKhoanBLL.YeuCauVaiTro(TaiKhoanBLL.VaiTroBacSi);
            token.ThrowIfCancellationRequested();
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
                await LichKhamBacSiDAL.XacMinhQuyenBacSiAsync(phien.MaTaiKhoan, TaiKhoanBLL.VaiTroBacSi,
                    kiemTra, token).ConfigureAwait(false);
                DateTime homNay = DateTime.UtcNow.AddHours(7).Date;
                DashboardBacSiDTO dashboard = await DashboardBacSiDAL.TaiAsync(phien.MaTaiKhoan,
                    TaiKhoanBLL.VaiTroBacSi, homNay, kiemTra, token).ConfigureAwait(false);
                kiemTra();

                var soLuotTheoNgay = new Dictionary<DateTime, long>();
                foreach (LuotKhamBacSiTheoNgayDTO muc in dashboard.LuotKhamBayNgay)
                {
                    DateTime ngay = muc.Ngay.Date;
                    long soLuot;
                    soLuotTheoNgay.TryGetValue(ngay, out soLuot);
                    soLuotTheoNgay[ngay] = soLuot + muc.SoLuot;
                }

                dashboard.LuotKhamBayNgay.Clear();
                DateTime dauKy = homNay.AddDays(1 - SoNgayThongKe);
                for (int i = 0; i < SoNgayThongKe; i++)
                {
                    DateTime ngay = dauKy.AddDays(i);
                    long soLuot;
                    soLuotTheoNgay.TryGetValue(ngay, out soLuot);
                    dashboard.LuotKhamBayNgay.Add(new LuotKhamBacSiTheoNgayDTO
                    {
                        Ngay = ngay,
                        SoLuot = soLuot
                    });
                }

                dashboard.HomNay = homNay;
                return dashboard;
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
                        throw new LoiDashboardBacSiException("Hệ thống đang bận xử lý dữ liệu khác. Hãy thử lại.", ex);
                    default:
                        throw new LoiDashboardBacSiException("Không thể tải dữ liệu tổng quan.", ex);
                }
            }
        }

        public sealed class LoiDashboardBacSiException : Exception
        {
            internal LoiDashboardBacSiException(string thongBao)
                : base(thongBao)
            {
            }

            internal LoiDashboardBacSiException(string thongBao, Exception innerException)
                : base(thongBao, innerException)
            {
            }
        }
    }
}
