using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace LEOCare.GUI
{
    partial class FrmDatLaiMatKhau
    {
        private IContainer components;
        private ErrorProvider loiNhap;
        private TableLayoutPanel bangTruong;
        private TextBox txtMatKhau;
        private TextBox txtXacNhan;
        private Label lblThongBao;
        private ModernButton btnLuu;
        private ModernButton btnHuy;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                XoaMatKhau();
                components?.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new Container();
            loiNhap = new ErrorProvider(components) { ContainerControl = this, BlinkStyle = ErrorBlinkStyle.NeverBlink };
            bangTruong = GiaoDienTaiKhoan.BangMotCot();
            bangTruong.AutoSize = true;
            bangTruong.Dock = DockStyle.Top;
            var cuon = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Margin = new Padding(0) };
            cuon.Controls.Add(bangTruong);

            txtMatKhau = GiaoDienTaiKhoan.OMatKhau();
            txtXacNhan = GiaoDienTaiKhoan.OMatKhau();
            GiaoDienTaiKhoan.ThemTruong(bangTruong, "Mật khẩu mới", txtMatKhau);
            GiaoDienTaiKhoan.ThemTruong(bangTruong, "Xác nhận mật khẩu mới", txtXacNhan);
            lblThongBao = GiaoDienTaiKhoan.Nhan(string.Empty);
            btnLuu = GiaoDienTaiKhoan.Nut("Đặt lại mật khẩu", UIIcon.Save, ModernButtonTone.Primary);
            btnHuy = GiaoDienTaiKhoan.Nut("Hủy", UIIcon.None, ModernButtonTone.Neutral);
            btnLuu.Click += Luu_Click;

            string moTa = taiKhoan == null ? "Thiết lập mật khẩu mới cho tài khoản."
                : $"Tài khoản: {taiKhoan.TenDangNhap} (mã {taiKhoan.MaTaiKhoan})";
            GiaoDienTaiKhoan.TaoKhung(this, "Đặt lại mật khẩu", moTa, cuon, lblThongBao, btnLuu, btnHuy, new Size(560, 350));
        }
    }
}
