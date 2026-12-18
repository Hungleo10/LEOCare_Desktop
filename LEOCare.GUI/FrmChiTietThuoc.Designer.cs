using System.Drawing;
using System.Windows.Forms;

namespace LEOCare.GUI
{
    partial class FrmChiTietThuoc
    {
        private Panel pnlCuon;
        private ModernSurface theThongTin;
        private Label lblMa;
        private Label lblTen;
        private Label lblDonVi;
        private Label lblGia;
        private Label lblSoLuong;
        private Label lblKinhDoanh;
        private Label lblTonKho;
        private Label lblHoatChat;
        private Label lblHamLuong;
        private Label lblDangBaoChe;
        private Label lblNhaSanXuat;
        private Label lblMoTa;
        private Label lblThongBao;
        private Label[] cacGiaTri;
        private ModernButton btnSua;

        private void InitializeComponent()
        {
            pnlCuon = new Panel
            {
                AutoScroll = true, Dock = DockStyle.Fill, Margin = new Padding(0),
                BackColor = UITheme.Background, Visible = false
            };
            theThongTin = new ModernSurface
            {
                AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Dock = DockStyle.Top,
                BackColor = UITheme.Background, Padding = new Padding(16), Margin = new Padding(0)
            };
            var bang = new TableLayoutPanel
            {
                ColumnCount = 2, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Dock = DockStyle.Top, BackColor = UITheme.Surface, Margin = new Padding(0)
            };
            bang.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 144F));
            bang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            ThemNhom(bang, "Thông tin kinh doanh");
            lblMa = ThemDong(bang, "Mã thuốc");
            lblTen = ThemDong(bang, "Tên thuốc");
            lblDonVi = ThemDong(bang, "Đơn vị tính");
            lblGia = ThemDong(bang, "Giá bán");
            lblSoLuong = ThemDong(bang, "Số lượng tồn");
            lblKinhDoanh = ThemDong(bang, "Kinh doanh");
            lblTonKho = ThemDong(bang, "Tình trạng tồn kho");
            ThemNhom(bang, "Thông tin thuốc");
            lblHoatChat = ThemDong(bang, "Hoạt chất");
            lblHamLuong = ThemDong(bang, "Hàm lượng");
            lblDangBaoChe = ThemDong(bang, "Dạng bào chế");
            lblNhaSanXuat = ThemDong(bang, "Nhà sản xuất");
            lblMoTa = ThemDong(bang, "Mô tả");
            cacGiaTri = new[] { lblMa, lblTen, lblDonVi, lblGia, lblSoLuong, lblKinhDoanh, lblTonKho,
                lblHoatChat, lblHamLuong, lblDangBaoChe, lblNhaSanXuat, lblMoTa };
            theThongTin.Controls.Add(bang);
            pnlCuon.Controls.Add(theThongTin);
            pnlCuon.SizeChanged += (sender, e) => DatChieuRongVanBan();
            DpiChanged += (sender, e) => DatChieuRongVanBan();

            lblThongBao = GiaoDienThuoc.TaoNhan();
            btnSua = GiaoDienThuoc.Nut("Chỉnh sửa", UIIcon.Edit, ModernButtonTone.Primary);
            btnSua.Enabled = false;
            btnSua.Click += Sua_Click;
            var btnDong = GiaoDienThuoc.Nut("Đóng", UIIcon.None);
            GiaoDienThuoc.TaoKhung(this, "Chi tiết thuốc", "Thông tin danh mục, giá và tồn kho hiện tại.",
                new Size(655, 690), pnlCuon, lblThongBao, btnSua, btnDong, tieuDeNavy: true);
        }

        private static void ThemNhom(TableLayoutPanel bang, string tieuDe)
        {
            int hang = bang.RowCount++;
            bang.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            Label nhan = GiaoDienThuoc.TaoNhan(tieuDe);
            nhan.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            nhan.ForeColor = UITheme.Navy;
            nhan.Dock = DockStyle.Fill;
            bang.Controls.Add(nhan, 0, hang);
            bang.SetColumnSpan(nhan, 2);
        }

        private static Label ThemDong(TableLayoutPanel bang, string ten)
        {
            int hang = bang.RowCount++;
            bang.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            Label nhan = GiaoDienThuoc.TaoNhan(ten);
            nhan.Anchor = AnchorStyles.Left;
            nhan.AutoSize = true;
            nhan.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            nhan.ForeColor = UITheme.Muted;
            nhan.Margin = new Padding(0, 6, 6, 6);
            Label giaTri = GiaoDienThuoc.TaoNhan();
            giaTri.AutoSize = true;
            giaTri.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            giaTri.ForeColor = UITheme.Text;
            giaTri.Margin = new Padding(0, 6, 0, 6);
            giaTri.MaximumSize = new Size(360, 0);
            bang.Controls.Add(nhan, 0, hang);
            bang.Controls.Add(giaTri, 1, hang);
            return giaTri;
        }
    }
}
