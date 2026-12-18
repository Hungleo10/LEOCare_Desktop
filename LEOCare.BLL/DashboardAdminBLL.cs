using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using LEOCare.DAL;
using LEOCare.Models;

namespace LEOCare.BLL
{
    public static class DashboardAdminBLL
    {
        private const string MuiGioVietNam = "SE Asia Standard Time";
        private const int SoNgayThongKe = 7;

        public static async Task<DashboardAdminDTO> TaiAsync(CancellationToken cancellationToken)
        {
            UserSession phien = TaiKhoanBLL.YeuCauVaiTro(TaiKhoanBLL.VaiTroAdmin);
            cancellationToken.ThrowIfCancellationRequested();
            Action kiemTraPhien = () =>
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (!ReferenceEquals(phien, TaiKhoanBLL.PhienHienTai))
                {
                    throw new UnauthorizedAccessException("Phiên quản trị đã thay đổi.");
                }
            };

            DashboardAdminDTO dashboard;
            DateTime dauKy;
            try
            {
                kiemTraPhien();
                TimeZoneInfo muiGio = TimeZoneInfo.FindSystemTimeZoneById(MuiGioVietNam);
                DateTime homNay = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, muiGio).Date;
                dauKy = homNay.AddDays(1 - SoNgayThongKe);
                dashboard = await DashboardAdminDAL.TaiAsync(phien.MaTaiKhoan, TaiKhoanBLL.VaiTroAdmin, homNay, dauKy,
                    homNay.AddDays(1), kiemTraPhien, cancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex) when (ex is SqlException || ex is ConfigurationErrorsException ||
                ex is InvalidOperationException || ex is ArgumentException ||
                ex is TimeZoneNotFoundException || ex is InvalidTimeZoneException)
            {
                cancellationToken.ThrowIfCancellationRequested();
                throw new LoiTaiDashboardException(ex);
            }

            kiemTraPhien();

            var soLuotTheoNgay = dashboard.LuotKhamBayNgay.ToDictionary(muc => muc.Ngay.Date, muc => muc.SoLuot);
            dashboard.LuotKhamBayNgay.Clear();
            for (int i = 0; i < SoNgayThongKe; i++)
            {
                DateTime ngay = dauKy.AddDays(i);
                soLuotTheoNgay.TryGetValue(ngay, out long soLuot);
                dashboard.LuotKhamBayNgay.Add(new LuotKhamTheoNgayDTO { Ngay = ngay, SoLuot = soLuot });
            }

            dashboard.LuotKhamHomNay = dashboard.LuotKhamBayNgay[SoNgayThongKe - 1].SoLuot;
            return dashboard;
        }

        public sealed class LoiTaiDashboardException : Exception
        {
            internal LoiTaiDashboardException(Exception innerException)
                : base("Không thể tải dữ liệu tổng quan.", innerException)
            {
            }
        }
    }
}
