using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LEOCare.Models;

namespace LEOCare.GUI
{
    public partial class FrmChiTietTaiKhoan : Form
    {
        public FrmChiTietTaiKhoan() : this(null)
        {
        }

        internal FrmChiTietTaiKhoan(ChiTietTaiKhoanDTO chiTiet)
        {
            InitializeComponent();
            if (chiTiet == null)
            {
                return;
            }

            QuanLyTaiKhoanDTO taiKhoan = chiTiet.TaiKhoan;
            DatGiaTri(lblMa, taiKhoan.MaTaiKhoan.ToString());
            DatGiaTri(lblTen, taiKhoan.TenDangNhap);
            DatNhan(pnlVaiTro, GiaoDienTaiKhoan.NhanVaiTro(taiKhoan.VaiTro));
            DatNhan(pnlTrangThai, GiaoDienTaiKhoan.NhanTrangThai(taiKhoan.TrangThai));
            bool coLienKet = chiTiet.HoSoLienKet.Count > 0;
            lblChuaLienKet.Visible = !coLienKet;
            bangLienKet.Visible = coLienKet;
            bangLienKet.DataSource = chiTiet.HoSoLienKet.Select(hoSo => new
            {
                LoaiHoSo = hoSo.LaBacSi ? "Bác sĩ" : "Bệnh nhân",
                hoSo.MaHoSo,
                hoSo.HoTen
            }).ToList();
            bangLienKet.ClearSelection();
        }

        private static void DatGiaTri(Label nhan, string giaTri)
        {
            bool coGiaTri = !string.IsNullOrWhiteSpace(giaTri);
            nhan.Text = coGiaTri ? giaTri.Trim() : "Không có thông tin";
            nhan.ForeColor = coGiaTri ? UITheme.Text : UITheme.Muted;
        }

        private void DatNhan(Panel panel, (string Chu, Color Nen, Color MauChu) nhan)
        {
            panel.AccessibleName = nhan.Chu;
            panel.AccessibleRole = AccessibleRole.StaticText;
            panel.Paint += (sender, e) => GiaoDienTaiKhoan.VeNhan(
                e.Graphics, panel.ClientRectangle, panel.Font, nhan, panel.DeviceDpi);
            panel.Invalidate();
        }
    }
}
