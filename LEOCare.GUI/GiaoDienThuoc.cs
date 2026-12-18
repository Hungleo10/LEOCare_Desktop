using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;
using LEOCare.Models;

namespace LEOCare.GUI
{
    internal static class GiaoDienThuoc
    {
        internal static readonly CultureInfo TiengViet = CultureInfo.GetCultureInfo("vi-VN");

        internal static string GiaVnd(decimal gia) => gia.ToString("N2", TiengViet) + " VNĐ";

        internal static (string Chu, Color Nen, Color MauChu) NhanKinhDoanh(bool dangKinhDoanh)
        {
            return dangKinhDoanh ? ("Đang kinh doanh", UITheme.TealLight, UITheme.Teal)
                : ("Ngừng kinh doanh", UITheme.NeutralButton, UITheme.Navy);
        }

        internal static (string Chu, Color Nen, Color MauChu) NhanTonKho(TinhTrangTonKho tonKho)
        {
            switch (tonKho)
            {
                case TinhTrangTonKho.HetHang: return ("Hết hàng", UITheme.DangerLight, UITheme.Danger);
                case TinhTrangTonKho.SapHetHang: return ("Sắp hết hàng", UITheme.WarningLight, UITheme.WarningInk);
                default: return ("Còn hàng", UITheme.TealLight, UITheme.Teal);
            }
        }

        internal static ModernButton Nut(string chu, UIIcon icon, ModernButtonTone tone = ModernButtonTone.Neutral)
        {
            return new ModernButton { Text = chu, Icon = icon, Tone = tone, PaintParentBackColor = true };
        }

        internal static void DatKichThuoc(ModernButton nut, int dpi)
        {
            int dem = UITheme.Scale(nut.Icon == UIIcon.None ? 34 : 64, dpi);
            nut.Size = new Size(TextRenderer.MeasureText(nut.Text, nut.Font).Width + dem, UITheme.Scale(37, dpi));
        }

        internal static Label TaoNhan(string chu = "")
        {
            return new Label
            {
                Text = chu, UseMnemonic = false, ForeColor = UITheme.Text,
                TextAlign = ContentAlignment.MiddleLeft, Margin = new Padding(0)
            };
        }

        internal static TableLayoutPanel BangMotCot()
        {
            var bang = new TableLayoutPanel { ColumnCount = 1, Dock = DockStyle.Fill, Margin = new Padding(0) };
            bang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            return bang;
        }

        internal static void TaoKhung(Form form, string tieuDe, string moTa, Size kichThuoc, Control noiDung,
            Label thongBao, ModernButton nutChinh, ModernButton nutDong, bool tieuDeNavy = false)
        {
            form.SuspendLayout();
            form.Font = new Font("Segoe UI", 9F);
            form.AutoScaleDimensions = new SizeF(7F, 15F);
            form.AutoScaleMode = AutoScaleMode.Font;
            form.Text = tieuDe;
            form.BackColor = UITheme.Surface;
            form.ClientSize = kichThuoc;
            form.MinimumSize = new Size(460, 360);
            form.StartPosition = FormStartPosition.CenterParent;
            form.MinimizeBox = form.MaximizeBox = form.ShowInTaskbar = false;

            var khung = BangMotCot();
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
                Icon = UIIcon.Medicine, Size = new Size(44, 44), Anchor = AnchorStyles.Left,
                BackColor = UITheme.Surface, Margin = new Padding(0)
            };
            var nhanTieuDe = TaoNhan(tieuDe);
            nhanTieuDe.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            if (tieuDeNavy)
            {
                nhanTieuDe.ForeColor = UITheme.Navy;
            }

            nhanTieuDe.Dock = DockStyle.Fill;
            var nhanMoTa = TaoNhan(moTa);
            nhanMoTa.ForeColor = UITheme.Muted;
            nhanMoTa.Dock = DockStyle.Fill;
            dau.Controls.Add(icon, 0, 0);
            dau.SetRowSpan(icon, 2);
            dau.Controls.Add(nhanTieuDe, 1, 0);
            dau.Controls.Add(nhanMoTa, 1, 1);

            var thanhNut = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false, Margin = new Padding(0), BackColor = UITheme.Surface
            };
            thanhNut.Controls.Add(nutChinh);
            thanhNut.Controls.Add(nutDong);
            form.AcceptButton = nutChinh;
            form.CancelButton = nutDong;
            nutDong.DialogResult = DialogResult.Cancel;
            khung.Controls.Add(dau, 0, 0);
            khung.Controls.Add(noiDung, 0, 1);
            thongBao.Dock = DockStyle.Fill;
            khung.Controls.Add(thongBao, 0, 2);
            khung.Controls.Add(thanhNut, 0, 3);
            form.Controls.Add(khung);
            EventHandler datNut = (sender, e) =>
            {
                DatKichThuoc(nutChinh, form.DeviceDpi);
                DatKichThuoc(nutDong, form.DeviceDpi);
            };
            form.HandleCreated += datNut;
            form.Load += datNut;
            form.DpiChanged += (sender, e) => datNut(sender, e);
            datNut(form, EventArgs.Empty);
            form.ResumeLayout(true);
        }

        internal static void VeNhan(Graphics g, Rectangle o, Rectangle clip, Font font, int dpi,
            (string Chu, Color Nen, Color MauChu) nhan, bool laNut = false)
        {
            int dem = UITheme.Scale(8, dpi);
            int cao = Math.Min(o.Height - 4, UITheme.Scale(laNut ? 34 : 26, dpi));
            int rong = Math.Min(o.Width - 2 * dem, TextRenderer.MeasureText(nhan.Chu, font).Width + 2 * dem +
                (laNut ? UITheme.Scale(23, dpi) : 0));
            if (cao <= 2 || rong <= 2 * dem)
            {
                return;
            }

            var vung = new Rectangle(laNut ? o.Left + (o.Width - rong) / 2 : o.Left + dem,
                o.Top + (o.Height - cao) / 2, rong, cao);
            GraphicsState state = g.Save();
            try
            {
                g.SetClip(Rectangle.Intersect(o, clip), CombineMode.Intersect);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath path = UITheme.RoundedRect(vung, laNut ? dem : cao / 2F))
                using (var brush = new SolidBrush(nhan.Nen))
                {
                    g.FillPath(brush, path);
                }

                Rectangle chu = Rectangle.Inflate(vung, -dem, 0);
                if (laNut)
                {
                    int kichThuoc = UITheme.Scale(16, dpi);
                    UITheme.DrawIcon(g, UIIcon.Eye,
                        new Rectangle(chu.Left, chu.Top + (cao - kichThuoc) / 2, kichThuoc, kichThuoc), nhan.MauChu);
                    int day = UITheme.Scale(23, dpi);
                    chu = new Rectangle(chu.Left + day, chu.Top, Math.Max(0, chu.Width - day), chu.Height);
                }

                TextRenderer.DrawText(g, nhan.Chu, font, chu, nhan.MauChu,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix |
                    TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis | TextFormatFlags.PreserveGraphicsClipping);
            }
            finally
            {
                g.Restore(state);
            }
        }
    }
}
