using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace LEOCare.GUI
{
    partial class FrmHoSoTaiKhoan
    {
        private IContainer components;
        private ErrorProvider loiNhap;
        private TableLayoutPanel bangTruong;
        private ModernTextField txtTen;
        private ComboBox cboVaiTro;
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

            txtTen = new ModernTextField { PlaceholderText = "Ví dụ: bacsi.nguyen", Height = 34 };
            cboVaiTro = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, FormattingEnabled = true };
            cboVaiTro.Format += (sender, e) =>
            {
                if (e.ListItem is string vaiTro)
                {
                    e.Value = GiaoDienTaiKhoan.NhanVaiTro(vaiTro).Chu;
                }
            };
            GiaoDienTaiKhoan.ThemTruong(bangTruong, "Tên đăng nhập", txtTen);
            GiaoDienTaiKhoan.ThemTruong(bangTruong, "Vai trò", cboVaiTro);
            if (banDau == null)
            {
                txtMatKhau = GiaoDienTaiKhoan.OMatKhau();
                txtXacNhan = GiaoDienTaiKhoan.OMatKhau();
                GiaoDienTaiKhoan.ThemTruong(bangTruong, "Mật khẩu", txtMatKhau);
                GiaoDienTaiKhoan.ThemTruong(bangTruong, "Xác nhận mật khẩu", txtXacNhan);
            }

            lblThongBao = GiaoDienTaiKhoan.Nhan(string.Empty);
            btnLuu = GiaoDienTaiKhoan.Nut("Lưu tài khoản", UIIcon.Save, ModernButtonTone.Primary);
            btnHuy = GiaoDienTaiKhoan.Nut("Hủy", UIIcon.None, ModernButtonTone.Neutral);
            btnLuu.Click += Luu_Click;
            string tieuDe = banDau == null ? "Thêm tài khoản" : "Chỉnh sửa tài khoản";
            string moTa = banDau == null ? "Tài khoản mới sẽ ở trạng thái hoạt động."
                : "Cập nhật tên đăng nhập và vai trò. Mật khẩu được đặt lại ở hộp thoại riêng.";
            GiaoDienTaiKhoan.TaoKhung(this, tieuDe, moTa, cuon, lblThongBao, btnLuu, btnHuy,
                new Size(560, banDau == null ? 480 : 340));
        }
    }
}
