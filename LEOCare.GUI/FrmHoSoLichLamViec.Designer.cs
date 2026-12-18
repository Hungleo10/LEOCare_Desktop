using System.ComponentModel;
using System.Windows.Forms;
using LEOCare.Models;

namespace LEOCare.GUI
{
    partial class FrmHoSoLichLamViec
    {
        private IContainer components;
        private ErrorProvider loiNhap;
        private Panel pnlCuon;
        private TableLayoutPanel bangTruong;
        private ComboBox cboBacSi;
        private ModernTextField txtNgay;
        private ModernTextField txtBatDau;
        private ModernTextField txtKetThuc;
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
                ColumnCount = 2, RowCount = 6, Dock = DockStyle.Top, Margin = new Padding(0),
                AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink
            };
            bangTruong.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            bangTruong.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            for (int i = 0; i < bangTruong.RowCount; i++)
            {
                bangTruong.RowStyles.Add(new RowStyle(SizeType.Absolute, i % 2 == 0 ? 26F : 42F));
            }

            cboBacSi = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat, FormattingEnabled = true
            };
            cboBacSi.Format += (sender, e) =>
            {
                if (e.ListItem is BacSiChonLichDTO bacSi)
                {
                    e.Value = $"{bacSi.HoTen} (#{bacSi.MaBacSi})" + (bacSi.DangLamViec ? "" : " · Ngừng làm việc");
                }
            };
            txtNgay = new ModernTextField { PlaceholderText = "dd/MM/yyyy" };
            txtBatDau = new ModernTextField { PlaceholderText = "Ví dụ 08:00" };
            txtKetThuc = new ModernTextField { PlaceholderText = "Ví dụ 10:30" };
            ThemTruong("Bác sĩ *", cboBacSi, 0, 0, 2);
            ThemTruong("Ngày làm *", txtNgay, 0, 2, 2);
            ThemTruong("Giờ bắt đầu *", txtBatDau, 0, 4, 1);
            ThemTruong("Giờ kết thúc *", txtKetThuc, 1, 4, 1);
            pnlCuon.Controls.Add(bangTruong);

            lblThongBao = GiaoDienLichLamViec.Nhan("");
            btnLuu = GiaoDienLichLamViec.Nut("Lưu ca làm việc", UIIcon.Save, ModernButtonTone.Primary);
            btnHuy = GiaoDienLichLamViec.Nut("Hủy");
            btnLuu.Click += Luu_Click;
            GiaoDienLichLamViec.TaoKhung(this, banGoc == null ? "Thêm ca làm việc" : "Chỉnh sửa ca làm việc",
                "Nhập giờ theo HH:mm, HH:mm:ss hoặc HH:mm:ss.fffffff.", pnlCuon, lblThongBao, btnLuu, btnHuy);
        }

        private void ThemTruong(string ten, Control truong, int cot, int hang, int span)
        {
            Label nhan = GiaoDienLichLamViec.Nhan(ten);
            truong.AccessibleName = ten;
            truong.TabIndex = hang + cot;
            truong.Dock = DockStyle.Fill;
            truong.Margin = new Padding(0, 0, 24, 5);
            bangTruong.Controls.Add(nhan, cot, hang);
            bangTruong.Controls.Add(truong, cot, hang + 1);
            bangTruong.SetColumnSpan(nhan, span);
            bangTruong.SetColumnSpan(truong, span);
        }
    }
}
