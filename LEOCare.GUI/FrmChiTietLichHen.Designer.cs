using System.Drawing;
using System.Windows.Forms;

namespace LEOCare.GUI
{
    partial class FrmChiTietLichHen
    {
        private Panel pnlCuon;
        private Label lblMa;
        private Panel pnlTrangThai;
        private Label lblBenhNhan;
        private Label lblBacSi;
        private Label lblChuyenKhoa;
        private Label lblNgayKham;
        private Label lblGioKham;
        private Label lblLyDoKham;
        private Label lblGhiChu;
        private Label lblNgayTao;
        private Label lblThongBao;
        private ModernButton btnSua;
        private ModernButton btnDong;

        private void InitializeComponent()
        {
            pnlCuon = new Panel
            {
                Dock = DockStyle.Fill, AutoScroll = true, Margin = new Padding(0),
                BackColor = UITheme.Background, Visible = false
            };
            var the = new ModernSurface
            {
                Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = UITheme.Background, Padding = new Padding(14)
            };
            var bang = new TableLayoutPanel
            {
                Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 2, BackColor = UITheme.Surface, Margin = new Padding(0)
            };
            bang.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 144F));
            bang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            lblMa = ThemDong(bang, "Mã lịch hẹn");
            pnlTrangThai = ThemOTrangThai(bang, "Trạng thái");
            lblBenhNhan = ThemDong(bang, "Bệnh nhân");
            lblBacSi = ThemDong(bang, "Bác sĩ");
            lblChuyenKhoa = ThemDong(bang, "Chuyên khoa");
            lblNgayKham = ThemDong(bang, "Ngày khám");
            lblGioKham = ThemDong(bang, "Giờ khám");
            lblLyDoKham = ThemDong(bang, "Lý do khám");
            lblGhiChu = ThemDong(bang, "Ghi chú");
            lblNgayTao = ThemDong(bang, "Ngày tạo");
            the.Controls.Add(bang);
            pnlCuon.Controls.Add(the);
            pnlCuon.SizeChanged += (sender, e) =>
            {
                int rong = pnlCuon.ClientSize.Width - the.Padding.Horizontal -
                    UITheme.Scale(152, DeviceDpi) - SystemInformation.VerticalScrollBarWidth;
                foreach (Label nhan in new[] { lblBenhNhan, lblBacSi, lblChuyenKhoa, lblLyDoKham, lblGhiChu })
                {
                    nhan.MaximumSize = new Size(System.Math.Max(1, rong), 0);
                }
            };

            lblThongBao = GiaoDienLichLamViec.Nhan("");
            btnSua = GiaoDienLichLamViec.Nut("Chỉnh sửa", UIIcon.Edit, ModernButtonTone.Primary);
            btnSua.Enabled = false;
            btnSua.Click += Sua_Click;
            btnDong = GiaoDienLichLamViec.Nut("Đóng");
            GiaoDienLichLamViec.TaoKhung(this, "Chi tiết lịch hẹn",
                "Thông tin lịch hẹn, bệnh nhân và bác sĩ được phân công.", pnlCuon, lblThongBao, btnSua, btnDong);
        }

        private Panel ThemOTrangThai(TableLayoutPanel bang, string ten)
        {
            int hang = bang.RowCount++;
            bang.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            Label nhan = GiaoDienLichLamViec.Nhan(ten);
            nhan.AutoSize = true;
            nhan.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            nhan.ForeColor = UITheme.Muted;
            nhan.Margin = new Padding(0, 7, 8, 7);
            var o = new Panel
            {
                Height = 26, Width = 120, BackColor = UITheme.Surface, Margin = new Padding(0, 5, 0, 5),
                Anchor = AnchorStyles.Left, AccessibleRole = AccessibleRole.StaticText
            };
            o.Paint += TrangThai_Paint;
            bang.Controls.Add(nhan, 0, hang);
            bang.Controls.Add(o, 1, hang);
            return o;
        }

        private static Label ThemDong(TableLayoutPanel bang, string ten)
        {
            int hang = bang.RowCount++;
            bang.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            Label nhan = GiaoDienLichLamViec.Nhan(ten);
            nhan.AutoSize = true;
            nhan.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            nhan.ForeColor = UITheme.Muted;
            nhan.Margin = new Padding(0, 7, 8, 7);
            Label giaTri = GiaoDienLichLamViec.Nhan("");
            giaTri.AutoSize = true;
            giaTri.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            giaTri.ForeColor = UITheme.Text;
            giaTri.Margin = new Padding(0, 7, 0, 7);
            giaTri.MaximumSize = new Size(320, 0);
            bang.Controls.Add(nhan, 0, hang);
            bang.Controls.Add(giaTri, 1, hang);
            return giaTri;
        }
    }
}
