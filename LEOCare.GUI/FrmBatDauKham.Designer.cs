using System.Drawing;
using System.Windows.Forms;

namespace LEOCare.GUI
{
    partial class FrmBatDauKham
    {
        private TableLayoutPanel khung;
        private TableLayoutPanel dau;
        private ModernIconBadge iconDau;
        private Label lblTieuDe;
        private Label lblMoTa;
        private ModernSurface theThongTin;
        private TableLayoutPanel bangThongTin;
        private Label lblBenhNhan;
        private Label lblSoDienThoai;
        private Label lblThoiGian;
        private Label lblLyDo;
        private Label lblTrangThai;
        private ModernSurface theNhap;
        private TableLayoutPanel bangNhap;
        private Label lblTieuDeNhap;
        private Label lblTrieuChung;
        private Label lblHintTrieuChung;
        private ModernTextField txtTrieuChung;
        private Label lblChanDoan;
        private Label lblHintChanDoan;
        private ModernTextField txtChanDoan;
        private Label lblGhiChu;
        private Label lblHintGhiChu;
        private ModernTextField txtGhiChu;
        private Label lblThongBao;
        private FlowLayoutPanel thanhNut;
        private ModernButton btnHuy;
        private ModernButton btnLuu;

        private void InitializeComponent()
        {
            SuspendLayout();
            Font = new Font("Segoe UI", 9F);
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Text = "Bắt đầu khám";
            BackColor = UITheme.Surface;
            ForeColor = UITheme.Text;
            ClientSize = new Size(740, 740);
            MinimumSize = new Size(640, 620);
            StartPosition = FormStartPosition.CenterParent;
            MinimizeBox = false;
            MaximizeBox = false;
            ShowInTaskbar = false;

            khung = GiaoDienLichLamViec.MotCot();
            khung.Dock = DockStyle.Fill;
            khung.Padding = new Padding(20, 16, 20, 14);
            khung.RowCount = 5;
            khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 66F));
            khung.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            khung.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));

            dau = new TableLayoutPanel
            {
                ColumnCount = 2, RowCount = 2, Dock = DockStyle.Fill, Margin = new Padding(0),
                BackColor = UITheme.Surface
            };
            dau.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 56F));
            dau.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            dau.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            dau.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            iconDau = new ModernIconBadge
            {
                Icon = UIIcon.MedicalRecord, Size = new Size(44, 44), Anchor = AnchorStyles.Left,
                BackColor = UITheme.Surface, Margin = new Padding(0)
            };
            dau.Controls.Add(iconDau, 0, 0);
            dau.SetRowSpan(iconDau, 2);
            lblTieuDe = GiaoDienLichLamViec.Nhan("Bắt đầu khám", true);
            lblTieuDe.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblTieuDe.ForeColor = UITheme.Navy;
            lblTieuDe.BackColor = UITheme.Surface;
            lblMoTa = GiaoDienLichLamViec.Nhan("Nhập kết quả khám để hoàn thành buổi khám.");
            lblMoTa.ForeColor = UITheme.Muted;
            lblMoTa.BackColor = UITheme.Surface;
            dau.Controls.Add(lblTieuDe, 1, 0);
            dau.Controls.Add(lblMoTa, 1, 1);
            khung.Controls.Add(dau, 0, 0);

            theThongTin = new ModernSurface
            {
                Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = UITheme.Background, Padding = new Padding(14, 10, 14, 10), Margin = new Padding(0, 0, 0, 8)
            };
            bangThongTin = new TableLayoutPanel
            {
                Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 4, RowCount = 0, BackColor = UITheme.Surface, Margin = new Padding(0)
            };
            bangThongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112F));
            bangThongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            bangThongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112F));
            bangThongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

            int hang = bangThongTin.RowCount++;
            bangThongTin.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            bangThongTin.Controls.Add(TaoNhanThongTin("Bệnh nhân"), 0, hang);
            lblBenhNhan = TaoGiaTriThongTin();
            bangThongTin.Controls.Add(lblBenhNhan, 1, hang);
            bangThongTin.Controls.Add(TaoNhanThongTin("Số điện thoại"), 2, hang);
            lblSoDienThoai = TaoGiaTriThongTin();
            bangThongTin.Controls.Add(lblSoDienThoai, 3, hang);

            hang = bangThongTin.RowCount++;
            bangThongTin.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            bangThongTin.Controls.Add(TaoNhanThongTin("Thời gian khám"), 0, hang);
            lblThoiGian = TaoGiaTriThongTin();
            bangThongTin.Controls.Add(lblThoiGian, 1, hang);
            bangThongTin.Controls.Add(TaoNhanThongTin("Trạng thái"), 2, hang);
            lblTrangThai = TaoGiaTriThongTin();
            bangThongTin.Controls.Add(lblTrangThai, 3, hang);

            hang = bangThongTin.RowCount++;
            bangThongTin.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            bangThongTin.Controls.Add(TaoNhanThongTin("Lý do khám"), 0, hang);
            lblLyDo = TaoGiaTriThongTin();
            bangThongTin.Controls.Add(lblLyDo, 1, hang);
            bangThongTin.SetColumnSpan(lblLyDo, 3);
            theThongTin.Controls.Add(bangThongTin);
            khung.Controls.Add(theThongTin, 0, 1);

            theNhap = new ModernSurface
            {
                Dock = DockStyle.Fill, BackColor = UITheme.Background, Padding = new Padding(16, 12, 16, 12),
                Margin = new Padding(0, 0, 0, 8)
            };
            bangNhap = GiaoDienLichLamViec.MotCot();
            bangNhap.BackColor = UITheme.Surface;
            bangNhap.RowCount = 7;
            bangNhap.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            bangNhap.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            bangNhap.RowStyles.Add(new RowStyle(SizeType.Percent, 34F));
            bangNhap.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            bangNhap.RowStyles.Add(new RowStyle(SizeType.Percent, 34F));
            bangNhap.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            bangNhap.RowStyles.Add(new RowStyle(SizeType.Percent, 32F));

            lblTieuDeNhap = new Label
            {
                Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10.5F, FontStyle.Bold), ForeColor = UITheme.Navy,
                TextAlign = ContentAlignment.MiddleLeft, UseMnemonic = false, BackColor = UITheme.Surface,
                Margin = new Padding(0, 0, 0, 4), Text = "Kết quả khám"
            };
            bangNhap.Controls.Add(lblTieuDeNhap, 0, 0);

            TableLayoutPanel hangTrieuChung = TaoHangNhan("Triệu chứng *", "Bắt buộc · tối đa 2000 ký tự");
            lblTrieuChung = (Label)hangTrieuChung.Controls[0];
            lblHintTrieuChung = (Label)hangTrieuChung.Controls[1];
            bangNhap.Controls.Add(hangTrieuChung, 0, 1);
            txtTrieuChung = TaoONhap("Triệu chứng");
            bangNhap.Controls.Add(txtTrieuChung, 0, 2);

            TableLayoutPanel hangChanDoan = TaoHangNhan("Chẩn đoán *", "Bắt buộc · tối đa 2000 ký tự");
            lblChanDoan = (Label)hangChanDoan.Controls[0];
            lblHintChanDoan = (Label)hangChanDoan.Controls[1];
            bangNhap.Controls.Add(hangChanDoan, 0, 3);
            txtChanDoan = TaoONhap("Chẩn đoán");
            bangNhap.Controls.Add(txtChanDoan, 0, 4);

            TableLayoutPanel hangGhiChu = TaoHangNhan("Ghi chú", "Không bắt buộc · tối đa 4000 ký tự");
            lblGhiChu = (Label)hangGhiChu.Controls[0];
            lblHintGhiChu = (Label)hangGhiChu.Controls[1];
            bangNhap.Controls.Add(hangGhiChu, 0, 5);
            txtGhiChu = TaoONhap("Ghi chú");
            txtGhiChu.Margin = new Padding(0);
            bangNhap.Controls.Add(txtGhiChu, 0, 6);

            theNhap.Controls.Add(bangNhap);
            khung.Controls.Add(theNhap, 0, 2);

            lblThongBao = GiaoDienLichLamViec.Nhan("");
            lblThongBao.AutoEllipsis = true;
            lblThongBao.ForeColor = UITheme.Muted;
            lblThongBao.BackColor = UITheme.Surface;
            lblThongBao.Margin = new Padding(0, 2, 0, 2);
            khung.Controls.Add(lblThongBao, 0, 3);

            thanhNut = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, WrapContents = false,
                Margin = new Padding(0), BackColor = UITheme.Surface
            };
            btnLuu = GiaoDienLichLamViec.Nut("Lưu & hoàn thành", UIIcon.Save, ModernButtonTone.Primary);
            btnLuu.Margin = new Padding(0);
            btnHuy = GiaoDienLichLamViec.Nut("Hủy");
            btnHuy.DialogResult = DialogResult.Cancel;
            btnHuy.Margin = new Padding(8, 0, 0, 0);
            thanhNut.Controls.Add(btnLuu);
            thanhNut.Controls.Add(btnHuy);
            CancelButton = btnHuy;
            khung.Controls.Add(thanhNut, 0, 4);

            Controls.Add(khung);
            ResumeLayout(false);
        }

        private static Label TaoNhanThongTin(string chu)
        {
            Label nhan = GiaoDienLichLamViec.Nhan(chu);
            nhan.AutoSize = true;
            nhan.ForeColor = UITheme.Muted;
            nhan.BackColor = UITheme.Surface;
            nhan.Margin = new Padding(0, 3, 8, 3);
            return nhan;
        }

        private static Label TaoGiaTriThongTin()
        {
            Label giaTri = GiaoDienLichLamViec.Nhan("");
            giaTri.AutoSize = true;
            giaTri.ForeColor = UITheme.Text;
            giaTri.BackColor = UITheme.Surface;
            giaTri.Margin = new Padding(0, 3, 12, 3);
            return giaTri;
        }

        private static TableLayoutPanel TaoHangNhan(string ten, string goiY)
        {
            var hang = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = new Padding(0),
                BackColor = UITheme.Surface
            };
            hang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            hang.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            hang.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            var nhan = new Label
            {
                Dock = DockStyle.Fill, Text = ten, UseMnemonic = false, Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = UITheme.Text, BackColor = UITheme.Surface, TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(0, 0, 0, 2)
            };
            var hint = new Label
            {
                AutoSize = true, Anchor = AnchorStyles.Right, Text = goiY, UseMnemonic = false,
                Font = new Font("Segoe UI", 8.25F), ForeColor = UITheme.Muted, BackColor = UITheme.Surface,
                TextAlign = ContentAlignment.MiddleRight, Margin = new Padding(8, 0, 0, 2)
            };
            hang.Controls.Add(nhan, 0, 0);
            hang.Controls.Add(hint, 1, 0);
            return hang;
        }

        private static ModernTextField TaoONhap(string accessibleName)
        {
            return new ModernTextField
            {
                Multiline = true, AccessibleName = accessibleName, Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 0, 6)
            };
        }
    }
}
