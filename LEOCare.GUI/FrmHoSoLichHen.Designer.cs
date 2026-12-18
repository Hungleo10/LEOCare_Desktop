using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using LEOCare.BLL;
using LEOCare.Models;

namespace LEOCare.GUI
{
    partial class FrmHoSoLichHen
    {
        private IContainer components;
        private ErrorProvider loiNhap;
        private ToolTip goiY;
        private Panel pnlCuon;
        private TableLayoutPanel bangTruong;
        private OLuaChonLichHen cboBacSi;
        private OLuaChonLichHen cboBenhNhan;
        private ModernTextField txtNgay;
        private OLuaChonLichHen cboGio;
        private ModernTextField txtLyDo;
        private ModernTextField txtGhiChu;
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
            goiY = new ToolTip(components) { AutoPopDelay = 9000, InitialDelay = 250, ReshowDelay = 100 };
            pnlCuon = new Panel { AutoScroll = true, Dock = DockStyle.Fill, Margin = new Padding(0) };
            bangTruong = new TableLayoutPanel
            {
                ColumnCount = 2, RowCount = 10, Dock = DockStyle.Top, Margin = new Padding(0),
                AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink
            };
            bangTruong.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            bangTruong.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            float[] caoHang = { 26F, 42F, 26F, 42F, 26F, 42F, 26F, 42F, 26F, 96F };
            foreach (float cao in caoHang)
            {
                bangTruong.RowStyles.Add(new RowStyle(SizeType.Absolute, cao));
            }

            cboBacSi = new OLuaChonLichHen { PlaceholderText = "Chọn bác sĩ" };
            cboBacSi.Format += (sender, e) =>
            {
                if (e.ListItem is BacSiChonLichHenDTO bacSi)
                {
                    e.Value = GiaoDienLichHen.MoTaBacSi(bacSi);
                }
            };
            cboBenhNhan = new OLuaChonLichHen { PlaceholderText = "Chọn bệnh nhân" };
            cboBenhNhan.Format += (sender, e) =>
            {
                if (e.ListItem is BenhNhanChonLichHenDTO benhNhan)
                {
                    e.Value = GiaoDienLichHen.MoTaBenhNhan(benhNhan);
                }
            };
            txtNgay = new ModernTextField { PlaceholderText = "dd/MM/yyyy", MaxLength = 10 };
            cboGio = new OLuaChonLichHen { PlaceholderText = "Chọn bác sĩ và ngày khám" };
            cboGio.Format += (sender, e) =>
            {
                if (e.ListItem is TimeSpan gio)
                {
                    e.Value = GiaoDienLichLamViec.Gio(gio);
                }
            };
            txtLyDo = new ModernTextField
            {
                PlaceholderText = "Ví dụ: Khám răng định kỳ (không bắt buộc)", MaxLength = LichHenBLL.DoDaiLyDo
            };
            txtGhiChu = new ModernTextField
            {
                PlaceholderText = "Ghi chú thêm (không bắt buộc)", Multiline = true, MaxLength = LichHenBLL.DoDaiGhiChu
            };
            ThemTruong("Bác sĩ *", cboBacSi, 0, 0, 2);
            ThemTruong("Bệnh nhân *", cboBenhNhan, 0, 2, 2);
            ThemTruong("Ngày khám *", txtNgay, 0, 4, 1);
            ThemTruong("Giờ khám *", cboGio, 1, 4, 1);
            ThemTruong("Lý do khám", txtLyDo, 0, 6, 2);
            ThemTruong("Ghi chú", txtGhiChu, 0, 8, 2);
            pnlCuon.Controls.Add(bangTruong);

            lblThongBao = GiaoDienLichLamViec.Nhan("");
            lblThongBao.AutoEllipsis = true;
            lblThongBao.ForeColor = UITheme.Muted;
            btnLuu = GiaoDienLichLamViec.Nut(banGoc == null ? "Thêm lịch hẹn" : "Lưu thay đổi", UIIcon.Save,
                ModernButtonTone.Primary);
            btnHuy = GiaoDienLichLamViec.Nut("Hủy");
            btnLuu.Click += Luu_Click;
            GiaoDienLichLamViec.TaoKhung(this, banGoc == null ? "Thêm lịch hẹn" : "Chỉnh sửa lịch hẹn",
                "Mỗi lượt khám 30 phút; chọn giờ còn trống trong ca làm việc của bác sĩ.", pnlCuon,
                lblThongBao, btnLuu, btnHuy);
            ClientSize = new Size(640, 610);
            MinimumSize = new Size(500, 480);
        }

        private void ThemTruong(string ten, Control truong, int cot, int hang, int span)
        {
            Label nhan = GiaoDienLichLamViec.Nhan(ten);
            truong.AccessibleName = ten;
            truong.TabIndex = (hang / 2) * 2 + cot + 1;
            truong.Dock = DockStyle.Fill;
            truong.Margin = new Padding(0, 0, cot == 0 && span == 1 ? 12 : 0, 5);
            bangTruong.Controls.Add(nhan, cot, hang);
            bangTruong.Controls.Add(truong, cot, hang + 1);
            bangTruong.SetColumnSpan(nhan, span);
            bangTruong.SetColumnSpan(truong, span);
        }
    }
}
