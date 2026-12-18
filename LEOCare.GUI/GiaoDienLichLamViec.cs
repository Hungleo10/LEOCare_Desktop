using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;

namespace LEOCare.GUI
{
    internal static class GiaoDienLichLamViec
    {
        private static readonly string[] MauGio = { @"hh\:mm", @"hh\:mm\:ss", @"hh\:mm\:ss\.f", @"hh\:mm\:ss\.ff",
            @"hh\:mm\:ss\.fff", @"hh\:mm\:ss\.ffff", @"hh\:mm\:ss\.fffff", @"hh\:mm\:ss\.ffffff", @"hh\:mm\:ss\.fffffff" };
        internal static readonly CultureInfo TiengViet = CultureInfo.GetCultureInfo("vi-VN");

        internal static string Ngay(DateTime ngay) => ngay.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

        internal static bool DocNgay(string chu, out DateTime ngay)
            => DateTime.TryParseExact(chu.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out ngay);

        internal static string Gio(TimeSpan gio)
        {
            string mau = gio.Ticks % TimeSpan.TicksPerMinute == 0 ? @"hh\:mm"
                : gio.Ticks % TimeSpan.TicksPerSecond == 0 ? @"hh\:mm\:ss" : @"hh\:mm\:ss\.FFFFFFF";
            return gio.ToString(mau, CultureInfo.InvariantCulture);
        }

        internal static bool DocGio(string chu, out TimeSpan gio)
        {
            chu = chu.Trim();
            return TimeSpan.TryParseExact(chu, MauGio, CultureInfo.InvariantCulture, out gio);
        }

        internal static Label Nhan(string chu, bool dam = false)
        {
            var nhan = new Label
            {
                Text = chu, Dock = DockStyle.Fill, UseMnemonic = false, ForeColor = dam ? UITheme.Navy : UITheme.Text,
                TextAlign = ContentAlignment.MiddleLeft, Margin = new Padding(0)
            };
            if (dam)
            {
                nhan.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            }

            return nhan;
        }

        internal static ModernButton Nut(string chu, UIIcon icon = UIIcon.None, ModernButtonTone tone = ModernButtonTone.Neutral)
        {
            return new ModernButton { Text = chu, Icon = icon, Tone = tone, PaintParentBackColor = true };
        }

        internal static void DatRongNut(ModernButton nut, int dpi)
        {
            nut.Size = new Size(TextRenderer.MeasureText(nut.Text, nut.Font).Width +
                UITheme.Scale(nut.Icon == UIIcon.None ? 34 : 62, dpi), UITheme.Scale(36, dpi));
        }

        internal static void VeNut(Graphics g, Rectangle khung, Font font, string chu, Color nen, Color mau,
            UIIcon icon = UIIcon.None)
        {
            if (khung.Width <= 2 || khung.Height <= 2)
            {
                return;
            }

            var state = g.Save();
            try
            {
                g.SetClip(khung, CombineMode.Intersect);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath vien = UITheme.RoundedRect(khung, khung.Height / 4F))
                using (var mauNen = new SolidBrush(nen))
                {
                    g.FillPath(mauNen, vien);
                }

                if (icon != UIIcon.None)
                {
                    int kichThuoc = Math.Min(khung.Height / 2, 22);
                    int rongChu = TextRenderer.MeasureText(chu, font).Width;
                    int x = khung.Left + Math.Max(3, (khung.Width - rongChu - kichThuoc - 6) / 2);
                    UITheme.DrawIcon(g, icon, new Rectangle(x, khung.Top + (khung.Height - kichThuoc) / 2,
                        kichThuoc, kichThuoc), mau);
                    int le = x + kichThuoc + 6;
                    khung = Rectangle.FromLTRB(le, khung.Top, khung.Right, khung.Bottom);
                }

                TextRenderer.DrawText(g, chu, font, khung, mau, TextFormatFlags.VerticalCenter |
                    (icon == UIIcon.None ? TextFormatFlags.HorizontalCenter : TextFormatFlags.Left) |
                    TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix |
                    TextFormatFlags.PreserveGraphicsClipping);
            }
            finally
            {
                g.Restore(state);
            }
        }

        internal static TableLayoutPanel MotCot()
        {
            var bang = new TableLayoutPanel { ColumnCount = 1, Dock = DockStyle.Fill, Margin = new Padding(0) };
            bang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            return bang;
        }

        internal static void TaoKhung(Form form, string tieuDe, string moTa, Control noiDung,
            Label thongBao, ModernButton nutChinh, ModernButton nutDong, ModernButton nutPhu = null)
        {
            form.SuspendLayout();
            form.Font = new Font("Segoe UI", 9F);
            form.AutoScaleDimensions = new SizeF(7F, 15F);
            form.AutoScaleMode = AutoScaleMode.Font;
            form.Text = tieuDe;
            form.BackColor = UITheme.Surface;
            form.ClientSize = new Size(590, 460);
            form.MinimumSize = new Size(440, 385);
            form.StartPosition = FormStartPosition.CenterParent;
            form.MinimizeBox = form.MaximizeBox = form.ShowInTaskbar = false;

            var khung = MotCot();
            khung.Padding = new Padding(20, 16, 20, 14);
            khung.RowCount = 4;
            khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
            khung.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            var dau = new TableLayoutPanel { ColumnCount = 2, RowCount = 2, Dock = DockStyle.Fill, Margin = new Padding(0) };
            dau.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 56F));
            dau.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            dau.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            dau.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            var icon = new ModernIconBadge
            {
                Icon = UIIcon.Schedule, Size = new Size(44, 44), Anchor = AnchorStyles.Left, BackColor = UITheme.Surface
            };
            dau.Controls.Add(icon, 0, 0);
            dau.SetRowSpan(icon, 2);
            Label nhanTieuDe = Nhan(tieuDe, true);
            nhanTieuDe.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            dau.Controls.Add(nhanTieuDe, 1, 0);
            Label nhanMoTa = Nhan(moTa);
            nhanMoTa.ForeColor = UITheme.Muted;
            dau.Controls.Add(nhanMoTa, 1, 1);

            var nut = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, WrapContents = false,
                Margin = new Padding(0), BackColor = UITheme.Surface
            };
            nut.Controls.Add(nutChinh);
            nut.Controls.Add(nutDong);
            if (nutPhu != null)
            {
                nut.Controls.Add(nutPhu);
            }
            nutDong.DialogResult = DialogResult.Cancel;
            form.AcceptButton = nutChinh;
            form.CancelButton = nutDong;
            khung.Controls.Add(dau, 0, 0);
            khung.Controls.Add(noiDung, 0, 1);
            khung.Controls.Add(thongBao, 0, 2);
            khung.Controls.Add(nut, 0, 3);
            form.Controls.Add(khung);
            EventHandler datNut = (sender, e) =>
            {
                DatRongNut(nutChinh, form.DeviceDpi);
                DatRongNut(nutDong, form.DeviceDpi);
                if (nutPhu != null)
                {
                    DatRongNut(nutPhu, form.DeviceDpi);
                }
            };
            form.Load += (sender, e) =>
            {
                datNut(sender, e);
                Rectangle vungLamViec = Screen.FromControl(form.Owner ?? form).WorkingArea;
                if (form.Height > vungLamViec.Height)
                {
                    form.Height = vungLamViec.Height;
                    form.Top = vungLamViec.Top;
                }
            };
            form.DpiChanged += (sender, e) => datNut(sender, e);
            datNut(form, EventArgs.Empty);
            form.ResumeLayout(true);
        }
    }
}
