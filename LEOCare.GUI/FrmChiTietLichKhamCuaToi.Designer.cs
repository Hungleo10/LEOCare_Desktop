using System.Drawing;
using System.Windows.Forms;

namespace LEOCare.GUI
{
    partial class FrmChiTietLichKhamCuaToi
    {
        private Panel pnlCuon;
        private TableLayoutPanel khungNoiDung;
        private ModernSurface theThongTin;
        private ModernSurface theNoiDung;
        private Label lblMaLichHen;
        private Label lblBenhNhan;
        private Label lblSoDienThoai;
        private Label lblBacSi;
        private Label lblNgayKham;
        private Label lblGioKham;
        private Panel pnlTrangThai;
        private Label lblLyDo;
        private Label lblGhiChu;
        private Label lblThongBao;
        private ModernButton btnDong;
        private ModernButton btnHanhDong;

        private void InitializeComponent()
        {
            pnlCuon = new Panel
            {
                Dock = DockStyle.Fill, AutoScroll = true, Margin = new Padding(0),
                BackColor = UITheme.Background, Visible = false
            };
            khungNoiDung = GiaoDienLichLamViec.MotCot();
            khungNoiDung.Dock = DockStyle.Top;
            khungNoiDung.AutoSize = true;
            khungNoiDung.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            khungNoiDung.Padding = new Padding(14, 12, 14, 12);
            khungNoiDung.BackColor = UITheme.Background;
            khungNoiDung.RowCount = 2;
            khungNoiDung.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            khungNoiDung.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            theThongTin = TaoThe();
            TableLayoutPanel bangThongTin = TaoBangThongTin();
            int hang = bangThongTin.RowCount++;
            bangThongTin.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            Label tieuDeThongTin = TaoTieuDeMuc("Thông tin lịch hẹn");
            bangThongTin.Controls.Add(tieuDeThongTin, 0, hang);
            bangThongTin.SetColumnSpan(tieuDeThongTin, 2);
            lblMaLichHen = ThemDong(bangThongTin, "Mã lịch hẹn");
            lblBenhNhan = ThemDong(bangThongTin, "Bệnh nhân");
            lblSoDienThoai = ThemDong(bangThongTin, "Số điện thoại");
            lblBacSi = ThemDong(bangThongTin, "Bác sĩ");
            lblNgayKham = ThemDong(bangThongTin, "Ngày khám");
            lblGioKham = ThemDong(bangThongTin, "Giờ khám");
            pnlTrangThai = ThemOTrangThai(bangThongTin, "Trạng thái");
            theThongTin.Controls.Add(bangThongTin);
            khungNoiDung.Controls.Add(theThongTin, 0, 0);

            theNoiDung = TaoThe();
            theNoiDung.Margin = new Padding(0);
            var bangNoiDung = new TableLayoutPanel
            {
                Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 1, RowCount = 0, BackColor = UITheme.Surface, Margin = new Padding(0)
            };
            bangNoiDung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            int hangNd = bangNoiDung.RowCount++;
            bangNoiDung.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            Label tieuDeNoiDung = TaoTieuDeMuc("Nội dung khám");
            bangNoiDung.Controls.Add(tieuDeNoiDung, 0, hangNd);
            ThemMucNoiDung(bangNoiDung, "Lý do khám", out lblLyDo);
            ThemMucNoiDung(bangNoiDung, "Ghi chú", out lblGhiChu);
            lblGhiChu.Margin = new Padding(0);
            theNoiDung.Controls.Add(bangNoiDung);
            khungNoiDung.Controls.Add(theNoiDung, 0, 1);
            pnlCuon.Controls.Add(khungNoiDung);

            pnlCuon.SizeChanged += (sender, e) => CapNhatRongNoiDung();
            Load += (sender, e) => CapNhatRongNoiDung();

            lblThongBao = GiaoDienLichLamViec.Nhan("");
            lblThongBao.AutoEllipsis = true;
            btnDong = GiaoDienLichLamViec.Nut("Đóng");
            btnHanhDong = GiaoDienLichLamViec.Nut("Bắt đầu khám", UIIcon.MedicalRecord, ModernButtonTone.Primary);
            btnHanhDong.Visible = false;
            btnHanhDong.Enabled = false;
            btnHanhDong.Click += btnHanhDong_Click;
            GiaoDienLichKham.TaoKhungDoc(this, "Chi tiết lịch hẹn",
                "Lịch khám được phân công cho bác sĩ. Có thể bắt đầu khám khi lịch đủ điều kiện.",
                pnlCuon, lblThongBao, btnDong, btnHanhDong);
            ClientSize = new Size(660, 660);
            MinimumSize = new Size(560, 500);
        }

        private static ModernSurface TaoThe()
        {
            return new ModernSurface
            {
                Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = UITheme.Background, Padding = new Padding(14, 12, 14, 12), Margin = new Padding(0, 0, 0, 10)
            };
        }

        private static TableLayoutPanel TaoBangThongTin()
        {
            var bang = new TableLayoutPanel
            {
                Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 2, RowCount = 0, BackColor = UITheme.Surface, Margin = new Padding(0)
            };
            bang.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 138F));
            bang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            return bang;
        }

        private static Label TaoTieuDeMuc(string chu)
        {
            Label nhan = GiaoDienLichLamViec.Nhan(chu);
            nhan.AutoSize = true;
            nhan.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            nhan.ForeColor = UITheme.Navy;
            nhan.Margin = new Padding(0, 0, 0, 6);
            return nhan;
        }

        private static Label ThemDong(TableLayoutPanel bang, string ten)
        {
            int hang = bang.RowCount++;
            bang.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            Label nhan = GiaoDienLichLamViec.Nhan(ten);
            nhan.AutoSize = true;
            nhan.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            nhan.ForeColor = UITheme.Muted;
            nhan.Margin = new Padding(0, 5, 8, 5);
            Label giaTri = GiaoDienLichLamViec.Nhan("");
            giaTri.AutoSize = true;
            giaTri.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            giaTri.ForeColor = UITheme.Text;
            giaTri.Margin = new Padding(0, 5, 0, 5);
            giaTri.MaximumSize = new Size(320, 0);
            bang.Controls.Add(nhan, 0, hang);
            bang.Controls.Add(giaTri, 1, hang);
            return giaTri;
        }

        private Panel ThemOTrangThai(TableLayoutPanel bang, string ten)
        {
            int hang = bang.RowCount++;
            bang.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            Label nhan = GiaoDienLichLamViec.Nhan(ten);
            nhan.AutoSize = true;
            nhan.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            nhan.ForeColor = UITheme.Muted;
            nhan.Margin = new Padding(0, 5, 8, 5);
            var o = new Panel
            {
                Height = 26, Width = 110, BackColor = UITheme.Surface, Margin = new Padding(0, 4, 0, 4),
                Anchor = AnchorStyles.Left, AccessibleRole = AccessibleRole.StaticText
            };
            o.Paint += TrangThai_Paint;
            bang.Controls.Add(nhan, 0, hang);
            bang.Controls.Add(o, 1, hang);
            return o;
        }

        private static void ThemMucNoiDung(TableLayoutPanel bang, string ten, out Label giaTri)
        {
            int hang = bang.RowCount++;
            bang.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            Label nhan = GiaoDienLichLamViec.Nhan(ten);
            nhan.AutoSize = true;
            nhan.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            nhan.ForeColor = UITheme.Muted;
            nhan.Margin = new Padding(0, 0, 0, 4);
            bang.Controls.Add(nhan, 0, hang);

            hang = bang.RowCount++;
            bang.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            var hop = new Label
            {
                AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                BackColor = Color.FromArgb(248, 250, 252), ForeColor = UITheme.Text,
                BorderStyle = BorderStyle.None, Padding = new Padding(10, 7, 10, 7),
                Margin = new Padding(0, 0, 0, 8), MaximumSize = new Size(360, 0), Dock = DockStyle.Top
            };
            hop.Paint += (sender, e) =>
            {
                ControlPaint.DrawBorder(e.Graphics, hop.ClientRectangle, UITheme.Line, ButtonBorderStyle.Solid);
            };
            bang.Controls.Add(hop, 0, hang);
            giaTri = hop;
        }
    }
}
