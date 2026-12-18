using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace LEOCare.GUI
{
    partial class FrmHoSoThuoc
    {
        private IContainer components;
        private ErrorProvider loiNhap;
        private Panel pnlCuon;
        private TableLayoutPanel bangTruong;
        private ModernTextField txtTen;
        private ModernTextField txtDonVi;
        private ModernTextField txtGia;
        private ModernTextField txtSoLuong;
        private ModernTextField txtHoatChat;
        private ModernTextField txtHamLuong;
        private ModernTextField txtDangBaoChe;
        private ModernTextField txtNhaSanXuat;
        private ModernTextField txtMoTa;
        private ComboBox cboTrangThai;
        private Label lblThongBao;
        private ModernButton btnLuu;
        private ModernButton btnHuy;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                components?.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new Container();
            loiNhap = new ErrorProvider(components) { ContainerControl = this, BlinkStyle = ErrorBlinkStyle.NeverBlink };
            pnlCuon = new Panel { AutoScroll = true, Dock = DockStyle.Fill, Margin = new Padding(0) };
            bangTruong = new TableLayoutPanel
            {
                ColumnCount = 2, RowCount = 12, Dock = DockStyle.Top, Margin = new Padding(0),
                AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink
            };
            bangTruong.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            bangTruong.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            for (int i = 0; i < bangTruong.RowCount; i++)
            {
                bangTruong.RowStyles.Add(new RowStyle(SizeType.Absolute, i == 11 ? 84F : i % 2 == 0 ? 25F : 40F));
            }

            txtTen = new ModernTextField();
            txtDonVi = new ModernTextField { PlaceholderText = "Ví dụ: viên, hộp" };
            txtGia = new ModernTextField { PlaceholderText = "Ví dụ: 12500,50" };
            txtSoLuong = new ModernTextField();
            txtHoatChat = new ModernTextField();
            txtHamLuong = new ModernTextField();
            txtDangBaoChe = new ModernTextField();
            txtNhaSanXuat = new ModernTextField();
            txtMoTa = new ModernTextField { Multiline = true };
            cboTrangThai = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };
            cboTrangThai.Items.AddRange(new object[] { "Đang kinh doanh", "Ngừng kinh doanh" });

            ThemTruong("Tên thuốc *", txtTen, 0, 0, 2);
            ThemTruong("Đơn vị tính *", txtDonVi, 0, 2);
            ThemTruong("Giá (VNĐ) *", txtGia, 1, 2);
            ThemTruong("Số lượng tồn *", txtSoLuong, 0, 4);
            ThemTruong("Trạng thái kinh doanh", cboTrangThai, 1, 4);
            ThemTruong("Hoạt chất", txtHoatChat, 0, 6);
            ThemTruong("Hàm lượng", txtHamLuong, 1, 6);
            ThemTruong("Dạng bào chế", txtDangBaoChe, 0, 8);
            ThemTruong("Nhà sản xuất", txtNhaSanXuat, 1, 8);
            ThemTruong("Mô tả", txtMoTa, 0, 10, 2);
            pnlCuon.Controls.Add(bangTruong);

            lblThongBao = GiaoDienThuoc.TaoNhan();
            btnLuu = GiaoDienThuoc.Nut("Lưu thuốc", UIIcon.Save, ModernButtonTone.Primary);
            btnHuy = GiaoDienThuoc.Nut("Hủy", UIIcon.None);
            btnLuu.Click += Luu_Click;
            GiaoDienThuoc.TaoKhung(this, banDau == null ? "Thêm thuốc" : "Chỉnh sửa thuốc",
                "Nhập giá VNĐ không phân nhóm hàng nghìn. Dùng dấu phẩy cho phần thập phân.",
                new Size(660, 650), pnlCuon, lblThongBao, btnLuu, btnHuy);
        }

        private void ThemTruong(string ten, Control truong, int cot, int hang, int soCot = 1)
        {
            Label nhan = GiaoDienThuoc.TaoNhan(ten);
            nhan.Dock = DockStyle.Fill;
            truong.AccessibleName = ten;
            truong.TabIndex = hang + cot;
            truong.Margin = new Padding(0, 0, 24, 5);
            truong.Dock = DockStyle.Fill;
            bangTruong.Controls.Add(nhan, cot, hang);
            bangTruong.Controls.Add(truong, cot, hang + 1);
            bangTruong.SetColumnSpan(nhan, soCot);
            bangTruong.SetColumnSpan(truong, soCot);
        }
    }
}
