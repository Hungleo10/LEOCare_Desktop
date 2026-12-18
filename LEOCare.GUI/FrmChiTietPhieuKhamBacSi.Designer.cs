using System.Drawing;
using System.Windows.Forms;

namespace LEOCare.GUI
{
    partial class FrmChiTietPhieuKhamBacSi
    {
        private Panel pnlCuon;
        private TableLayoutPanel khungNoiDung;
        private ModernSurface theThongTin;
        private ModernSurface theKetQua;
        private Label lblMaPhieuKham;
        private Label lblMaLichHen;
        private Label lblBenhNhan;
        private Label lblSoDienThoai;
        private Label lblBacSi;
        private Label lblNgayKham;
        private Label lblTrieuChung;
        private Label lblChanDoan;
        private Label lblGhiChu;
        private Label lblThongBao;
        private ModernButton btnDong;
        private ModernButton btnKeDonThuoc;
        private ModernButton btnPhieuKham;
        private ContextMenuStrip menuPhieuKham;
        private ToolStripMenuItem mnuXemTruoc;
        private ToolStripMenuItem mnuXuatPdf;
        private ToolStripMenuItem mnuInTrucTiep;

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
            Label tieuDeThongTin = TaoTieuDeMuc("Thông tin chung");
            bangThongTin.Controls.Add(tieuDeThongTin, 0, hang);
            bangThongTin.SetColumnSpan(tieuDeThongTin, 2);
            lblMaPhieuKham = ThemDong(bangThongTin, "Mã phiếu khám");
            lblMaLichHen = ThemDong(bangThongTin, "Mã lịch hẹn");
            lblBenhNhan = ThemDong(bangThongTin, "Bệnh nhân");
            lblSoDienThoai = ThemDong(bangThongTin, "Số điện thoại");
            lblBacSi = ThemDong(bangThongTin, "Bác sĩ");
            lblNgayKham = ThemDong(bangThongTin, "Ngày khám");
            theThongTin.Controls.Add(bangThongTin);
            khungNoiDung.Controls.Add(theThongTin, 0, 0);

            theKetQua = TaoThe();
            theKetQua.Margin = new Padding(0);
            var bangKetQua = new TableLayoutPanel
            {
                Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 1, RowCount = 0, BackColor = UITheme.Surface, Margin = new Padding(0)
            };
            bangKetQua.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            int hangKetQua = bangKetQua.RowCount++;
            bangKetQua.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            Label tieuDeKetQua = TaoTieuDeMuc("Kết quả khám bệnh");
            bangKetQua.Controls.Add(tieuDeKetQua, 0, hangKetQua);
            ThemMucKetQua(bangKetQua, "Triệu chứng", out lblTrieuChung);
            ThemMucKetQua(bangKetQua, "Chẩn đoán", out lblChanDoan);
            ThemMucKetQua(bangKetQua, "Ghi chú", out lblGhiChu);
            lblGhiChu.Margin = new Padding(0);
            theKetQua.Controls.Add(bangKetQua);
            khungNoiDung.Controls.Add(theKetQua, 0, 1);
            pnlCuon.Controls.Add(khungNoiDung);

            pnlCuon.SizeChanged += (sender, e) => CapNhatRongNoiDung();
            Load += (sender, e) => CapNhatRongNoiDung();

            lblThongBao = GiaoDienLichLamViec.Nhan("");
            lblThongBao.AutoEllipsis = true;
            btnDong = GiaoDienLichLamViec.Nut("Đóng");
            btnKeDonThuoc = GiaoDienLichLamViec.Nut("Kê đơn thuốc", UIIcon.Prescription, ModernButtonTone.Primary);
            btnPhieuKham = GiaoDienLichLamViec.Nut("Phiếu khám", UIIcon.Print);
            menuPhieuKham = new ContextMenuStrip { ShowImageMargin = false };
            mnuXemTruoc = new ToolStripMenuItem("Xem trước bản in");
            mnuXuatPdf = new ToolStripMenuItem("Xuất PDF");
            mnuInTrucTiep = new ToolStripMenuItem("In trực tiếp");
            menuPhieuKham.Items.AddRange(new ToolStripItem[] { mnuXemTruoc, mnuXuatPdf, mnuInTrucTiep });
            GiaoDienLichKham.TaoKhungDoc(this, "Chi tiết phiếu khám",
                "Kết quả khám đã lập cho buổi khám của bác sĩ. Chọn 'Kê đơn thuốc' để lập đơn cho phiếu khám này.",
                pnlCuon, lblThongBao, btnDong, btnKeDonThuoc, btnPhieuKham);
            ClientSize = new Size(680, 700);
            MinimumSize = new Size(560, 520);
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

        private static void ThemMucKetQua(TableLayoutPanel bang, string ten, out Label giaTri)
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
