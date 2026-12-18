using System.Drawing;
using System.Windows.Forms;

namespace LEOCare.GUI
{
    partial class FrmChiTietDonThuoc
    {
        private Panel pnlCuon;
        private TableLayoutPanel khungNoiDung;
        private ModernSurface theThongTin;
        private ModernSurface theThuoc;
        private Label lblMaDon;
        private Label lblMaPhieuKham;
        private Label lblBenhNhan;
        private Label lblBacSi;
        private Label lblNgayKeDon;
        private Panel pnlTrangThai;
        private Label lblGhiChu;
        private TableLayoutPanel bangThuoc;
        private Label lblTongTien;
        private Label lblThongBao;
        private ModernButton btnDong;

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
            Label tieuDeThongTin = TaoTieuDeMuc("Thông tin đơn thuốc");
            bangThongTin.Controls.Add(tieuDeThongTin, 0, hang);
            bangThongTin.SetColumnSpan(tieuDeThongTin, 2);
            lblMaDon = ThemDong(bangThongTin, "Mã đơn thuốc");
            lblMaPhieuKham = ThemDong(bangThongTin, "Mã phiếu khám");
            lblBenhNhan = ThemDong(bangThongTin, "Bệnh nhân");
            lblBacSi = ThemDong(bangThongTin, "Bác sĩ");
            lblNgayKeDon = ThemDong(bangThongTin, "Ngày kê đơn");
            pnlTrangThai = ThemOTrangThai(bangThongTin, "Trạng thái");
            lblGhiChu = ThemDong(bangThongTin, "Ghi chú");
            theThongTin.Controls.Add(bangThongTin);
            khungNoiDung.Controls.Add(theThongTin, 0, 0);

            theThuoc = TaoThe();
            theThuoc.Margin = new Padding(0);
            var bangNoiDungThuoc = new TableLayoutPanel
            {
                Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 1, RowCount = 0, BackColor = UITheme.Surface, Margin = new Padding(0)
            };
            bangNoiDungThuoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            int hangThuoc = bangNoiDungThuoc.RowCount++;
            bangNoiDungThuoc.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            Label tieuDeThuoc = TaoTieuDeMuc("Danh sách thuốc");
            bangNoiDungThuoc.Controls.Add(tieuDeThuoc, 0, hangThuoc);

            hangThuoc = bangNoiDungThuoc.RowCount++;
            bangNoiDungThuoc.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            bangThuoc = new TableLayoutPanel
            {
                Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 5, RowCount = 0, BackColor = UITheme.Surface, Margin = new Padding(0)
            };
            bangNoiDungThuoc.Controls.Add(bangThuoc, 0, hangThuoc);

            hangThuoc = bangNoiDungThuoc.RowCount++;
            bangNoiDungThuoc.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            lblTongTien = new Label
            {
                Dock = DockStyle.Top, Height = 30, AutoEllipsis = true, UseMnemonic = false,
                TextAlign = ContentAlignment.MiddleRight, Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = UITheme.Navy, BackColor = UITheme.Surface, Margin = new Padding(0, 10, 0, 0)
            };
            bangNoiDungThuoc.Controls.Add(lblTongTien, 0, hangThuoc);
            theThuoc.Controls.Add(bangNoiDungThuoc);
            khungNoiDung.Controls.Add(theThuoc, 0, 1);
            pnlCuon.Controls.Add(khungNoiDung);

            pnlCuon.SizeChanged += (sender, e) => CapNhatRongNoiDung();
            Load += (sender, e) => CapNhatRongNoiDung();

            lblThongBao = GiaoDienLichLamViec.Nhan("");
            lblThongBao.AutoEllipsis = true;
            btnDong = GiaoDienLichLamViec.Nut("Đóng");
            GiaoDienDonThuoc.TaoKhungDoc(this, "Chi tiết đơn thuốc",
                "Đơn thuốc do bác sĩ kê. Quản trị viên chỉ tra cứu.", pnlCuon, lblThongBao, btnDong);
            ClientSize = new Size(720, 660);
            MinimumSize = new Size(580, 500);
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
    }
}
