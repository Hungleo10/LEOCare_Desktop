using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using LEOCare.BLL;
using LEOCare.Models;

namespace LEOCare.GUI
{
    internal sealed class FrmXacNhanLichHen : Form
    {
        private FrmXacNhanLichHen(string tieuDe, string moTa, LichHenHienThiDTO muc, string ghiChu,
            string nhanNutChinh, ModernButtonTone tone)
        {
            SuspendLayout();
            var vung = GiaoDienLichLamViec.MotCot();
            vung.RowCount = 1;
            vung.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            vung.Padding = new Padding(0);

            var the = new ModernSurface
            {
                Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = UITheme.Surface, Margin = new Padding(0), Padding = new Padding(14, 10, 14, 10)
            };
            var bang = new TableLayoutPanel
            {
                Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 2, RowCount = 0, BackColor = UITheme.Surface, Margin = new Padding(0)
            };
            bang.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 108F));
            bang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            var giaTri = new List<Label>();
            ThemDong(bang, giaTri, "Bệnh nhân",
                GiaoDienLichHen.MoTaBenhNhanMotDong(muc.TenBenhNhan, muc.SoDienThoaiBenhNhan));
            string bacSi = GiaoDienLichHen.MoTaBacSiMotDong(muc.TenBacSi, muc.TenChuyenKhoa);
            if (!muc.BacSiDangLamViec)
            {
                bacSi += " · Ngừng làm việc";
            }

            ThemDong(bang, giaTri, "Bác sĩ", bacSi);
            ThemDong(bang, giaTri, "Ngày khám", GiaoDienLichLamViec.Ngay(muc.NgayKham));
            ThemDong(bang, giaTri, "Giờ khám",
                GiaoDienLichLamViec.Gio(muc.GioKham) + " – " +
                GiaoDienLichLamViec.Gio(muc.GioKham + LichHenBLL.ThoiLuongKham) + " (30 phút)");
            the.Controls.Add(bang);
            vung.Controls.Add(the);

            EventHandler capNhatRong = (sender, e) =>
            {
                int rong = the.ClientSize.Width - the.Padding.Horizontal -
                    (int)bang.ColumnStyles[0].Width - 2;
                rong = Math.Max(80, rong);
                foreach (Label nhan in giaTri)
                {
                    nhan.MaximumSize = new Size(rong, 0);
                }
            };
            the.SizeChanged += capNhatRong;
            Load += capNhatRong;

            Label lblGhiChu = GiaoDienLichLamViec.Nhan(ghiChu ?? string.Empty);
            lblGhiChu.ForeColor = UITheme.Muted;
            lblGhiChu.AutoEllipsis = true;
            var btnChinh = GiaoDienLichLamViec.Nut(nhanNutChinh, UIIcon.None, tone);
            btnChinh.DialogResult = DialogResult.OK;
            var btnQuayLai = GiaoDienLichLamViec.Nut("Quay lại");
            GiaoDienLichLamViec.TaoKhung(this, tieuDe, moTa, vung, lblGhiChu, btnChinh, btnQuayLai);
            ClientSize = new Size(560, 360);
            MinimumSize = new Size(480, 340);
            ResumeLayout(true);
        }

        internal static FrmXacNhanLichHen XacNhan(LichHenHienThiDTO muc)
        {
            return new FrmXacNhanLichHen(
                "Xác nhận lịch hẹn",
                "Lịch hẹn sẽ được kiểm tra lại trước khi xác nhận.",
                muc,
                "Sau khi xác nhận, bác sĩ sẽ hoàn thành buổi khám khi lập phiếu khám.",
                "Xác nhận", ModernButtonTone.Primary);
        }

        internal static FrmXacNhanLichHen HuyLich(LichHenHienThiDTO muc)
        {
            return new FrmXacNhanLichHen(
                "Hủy lịch hẹn",
                "Lịch hẹn sẽ chuyển sang trạng thái Đã hủy.",
                muc,
                "Không thể hoàn tác sau khi hủy lịch hẹn.",
                "Hủy lịch", ModernButtonTone.Danger);
        }

        private static void ThemDong(TableLayoutPanel bang, List<Label> giaTri, string nhan, string giaTriChu)
        {
            int hang = bang.RowCount++;
            bang.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            Label lblNhan = GiaoDienLichLamViec.Nhan(nhan);
            lblNhan.AutoSize = true;
            lblNhan.ForeColor = UITheme.Muted;
            lblNhan.Margin = new Padding(0, 6, 8, 6);
            Label lblGiaTri = GiaoDienLichLamViec.Nhan(giaTriChu);
            lblGiaTri.AutoSize = true;
            lblGiaTri.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblGiaTri.ForeColor = UITheme.Text;
            lblGiaTri.Margin = new Padding(0, 6, 0, 6);
            lblGiaTri.MaximumSize = new Size(320, 0);
            bang.Controls.Add(lblNhan, 0, hang);
            bang.Controls.Add(lblGiaTri, 1, hang);
            giaTri.Add(lblGiaTri);
        }
    }
}
