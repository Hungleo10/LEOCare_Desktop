using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace LEOCare.GUI
{
    internal static class GiaoDienTaiKhoan
    {
        internal static (string Chu, Color Nen, Color MauChu) NhanVaiTro(string vaiTro)
        {
            switch (vaiTro)
            {
                case "Admin": return ("Quản trị viên", UITheme.DetailButton, UITheme.Navy);
                case "BacSi": return ("Bác sĩ", UITheme.TealLight, UITheme.Teal);
                case "BenhNhan": return ("Bệnh nhân", UITheme.WarningLight, UITheme.WarningInk);
                default: return (vaiTro, UITheme.NeutralButton, UITheme.Muted);
            }
        }

        internal static (string Chu, Color Nen, Color MauChu) NhanTrangThai(bool hoatDong)
        {
            return hoatDong ? ("Đang hoạt động", UITheme.TealLight, UITheme.Teal)
                : ("Bị khóa", UITheme.DangerLight, UITheme.Danger);
        }

        internal static void VeNhan(Graphics graphics, Rectangle bounds, Font font,
            (string Chu, Color Nen, Color MauChu) nhan, int dpi)
        {
            int dem = UITheme.Scale(9, dpi);
            int cao = UITheme.Scale(26, dpi);
            int rong = TextRenderer.MeasureText(nhan.Chu, font).Width + 2 * dem;
            var vungNhan = new Rectangle(bounds.Left + dem, bounds.Top + (bounds.Height - cao) / 2,
                System.Math.Min(rong, bounds.Width - 2 * dem), cao);
            if (vungNhan.Width <= 2 * dem || bounds.Height < cao)
            {
                return;
            }

            GraphicsState trangThai = graphics.Save();
            try
            {
                graphics.SetClip(bounds, CombineMode.Intersect);
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath vien = UITheme.RoundedRect(vungNhan, cao / 2F))
                using (var nen = new SolidBrush(nhan.Nen))
                {
                    graphics.FillPath(nen, vien);
                }

                TextRenderer.DrawText(graphics, nhan.Chu, font, Rectangle.Inflate(vungNhan, -dem, 0), nhan.MauChu,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
                    TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.PreserveGraphicsClipping);
            }
            finally
            {
                graphics.Restore(trangThai);
            }
        }

        internal static ModernButton Nut(string chu, UIIcon icon, ModernButtonTone tone)
        {
            return new ModernButton { Text = chu, Icon = icon, Tone = tone, PaintParentBackColor = true };
        }

        internal static Label Nhan(string chu, bool noiBat = false)
        {
            var nhan = new Label
            {
                Text = chu, Dock = DockStyle.Fill, AutoEllipsis = true, UseMnemonic = false,
                TextAlign = ContentAlignment.MiddleLeft, ForeColor = noiBat ? UITheme.Text : UITheme.Muted,
                Margin = new Padding(0)
            };
            if (noiBat)
            {
                nhan.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            }

            return nhan;
        }

        internal static TableLayoutPanel BangMotCot()
        {
            var bang = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, Margin = new Padding(0) };
            bang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            return bang;
        }

        internal static void TaoKhung(Form form, string tieuDe, string moTa, Control noiDung,
            Label thongBao, ModernButton nutChinh, ModernButton nutDong, Size kichThuoc, bool tieuDeNavy = false)
        {
            form.SuspendLayout();
            form.Text = tieuDe;
            form.Font = new Font("Segoe UI", 9F);
            form.AutoScaleDimensions = new SizeF(7F, 15F);
            form.AutoScaleMode = AutoScaleMode.Font;
            form.BackColor = UITheme.Surface;
            form.ForeColor = UITheme.Text;
            form.ClientSize = kichThuoc;
            form.MinimumSize = new Size(460, 360);
            form.StartPosition = FormStartPosition.CenterParent;
            form.ShowInTaskbar = false;
            form.MinimizeBox = false;
            form.MaximizeBox = false;

            var khung = BangMotCot();
            khung.Padding = new Padding(22, 16, 22, 16);
            khung.RowCount = 4;
            khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            khung.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            khung.RowStyles.Add(new RowStyle(SizeType.Absolute, thongBao == null ? 0F : 46F));
            khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));

            var dau = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2, Margin = new Padding(0) };
            dau.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 58F));
            dau.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            dau.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            dau.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            var icon = new ModernIconBadge
            {
                Icon = UIIcon.Account, Size = new Size(44, 44), Anchor = AnchorStyles.Left,
                BackColor = UITheme.Surface, Margin = new Padding(0)
            };
            var tieuDeForm = Nhan(tieuDe, true);
            tieuDeForm.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            if (tieuDeNavy)
            {
                tieuDeForm.ForeColor = UITheme.Navy;
            }

            dau.Controls.Add(icon, 0, 0);
            dau.SetRowSpan(icon, 2);
            dau.Controls.Add(tieuDeForm, 1, 0);
            dau.Controls.Add(Nhan(moTa), 1, 1);

            var thanhNut = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false, Margin = new Padding(0)
            };
            nutDong.Size = new Size(90, 39);
            nutDong.DialogResult = DialogResult.Cancel;
            if (nutChinh != null)
            {
                nutChinh.Size = new Size(142, 39);
                thanhNut.Controls.Add(nutChinh);
                form.AcceptButton = nutChinh;
            }

            thanhNut.Controls.Add(nutDong);
            form.CancelButton = nutDong;
            khung.Controls.Add(dau, 0, 0);
            khung.Controls.Add(noiDung, 0, 1);
            if (thongBao != null)
            {
                khung.Controls.Add(thongBao, 0, 2);
            }

            khung.Controls.Add(thanhNut, 0, 3);
            form.Controls.Add(khung);
            form.ResumeLayout(true);
        }

        internal static void ThemTruong(TableLayoutPanel bang, string ten, Control truong)
        {
            int hang = bang.RowCount;
            bang.RowCount += 2;
            bang.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            bang.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            bang.Controls.Add(Nhan(ten, true), 0, hang);
            truong.AccessibleName = ten;
            truong.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            truong.Margin = new Padding(0, 0, 24, 4);
            bang.Controls.Add(truong, 0, hang + 1);
        }

        internal static TextBox OMatKhau()
        {
            return new TextBox { UseSystemPasswordChar = true, MaxLength = 0 };
        }

        internal static void HienThiLoi(ErrorProvider loiNhap, Label thongBao, string loiChung,
            IReadOnlyDictionary<string, string> loi, params (string Ten, Control Truong)[] cacTruong)
        {
            loiNhap.Clear();
            Control truongDau = null;
            string loiDau = null;
            foreach (var (ten, truong) in cacTruong)
            {
                if (loi != null && loi.TryGetValue(ten, out string chu))
                {
                    loiNhap.SetError(truong, chu);
                    if (truongDau == null)
                    {
                        truongDau = truong;
                        loiDau = chu;
                    }
                }
            }

            thongBao.ForeColor = UITheme.Danger;
            thongBao.Text = loiDau ?? loiChung;
            if (truongDau is ModernTextField oNhap)
            {
                oNhap.FocusInput();
            }
            else
            {
                truongDau?.Focus();
            }
        }
    }
}
