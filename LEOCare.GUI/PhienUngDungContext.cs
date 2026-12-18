using System;
using System.Windows.Forms;
using LEOCare.BLL;

namespace LEOCare.GUI
{
    internal sealed class PhienUngDungContext : ApplicationContext
    {
        internal PhienUngDungContext()
        {
            MainForm = TaoManHinhDangNhap();
        }

        private FrmDangNhap TaoManHinhDangNhap()
        {
            var manHinh = new FrmDangNhap();
            manHinh.XacThucThanhCong += MoManHinhTheoVaiTro;
            return manHinh;
        }

        private void MoManHinhTheoVaiTro(TaiKhoanBLL.PhieuXacThuc phieu)
        {
            UserSession taiKhoan = TaiKhoanBLL.BatDauPhien(phieu);
            try
            {
                switch (taiKhoan.VaiTro)
                {
                    case TaiKhoanBLL.VaiTroAdmin:
                        var admin = new FrmAdmin();
                        admin.NapPhien();
                        admin.DangXuat += DangXuat;
                        DoiManHinh(admin);
                        break;
                    case TaiKhoanBLL.VaiTroBacSi:
                        var bacSi = new FrmBacSi();
                        bacSi.NapPhien();
                        bacSi.DangXuat += DangXuat;
                        DoiManHinh(bacSi);
                        break;
                    default:
                        throw new UnauthorizedAccessException("Vai trò không được phép truy cập ứng dụng.");
                }
            }
            catch
            {
                TaiKhoanBLL.DangXuat();
                throw;
            }
        }

        private void DangXuat(object sender, EventArgs e)
        {
            TaiKhoanBLL.DangXuat();
            DoiManHinh(TaoManHinhDangNhap());
        }

        private void DoiManHinh(Form manHinhMoi)
        {
            Form manHinhCu = MainForm;
            MainForm = manHinhMoi;
            manHinhMoi.Show();
            manHinhCu?.Close();
        }

        protected override void OnMainFormClosed(object sender, EventArgs e)
        {
            TaiKhoanBLL.DangXuat();
            base.OnMainFormClosed(sender, e);
        }
    }
}
