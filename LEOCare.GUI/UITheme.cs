using System.Drawing;
using System.Drawing.Drawing2D;
using LEOCare.Models;

namespace LEOCare.GUI
{
    public enum UIIcon
    {
        None, Dashboard, Specialty, Doctor, Patients, Account, Medicine, Schedule,
        Appointment, MedicalRecord, Prescription, Report, Logout, Refresh,
        Search, Add, Edit, Delete, Save, Eye, Print
    }

    internal static class UITheme
    {
        internal static readonly Color Navy = Color.FromArgb(16, 39, 70);
        internal static readonly Color NavyHover = Color.FromArgb(32, 62, 93);
        internal static readonly Color Teal = Color.FromArgb(10, 113, 103);
        internal static readonly Color TealHover = Color.FromArgb(8, 91, 85);
        internal static readonly Color TealLight = Color.FromArgb(221, 247, 240);
        internal static readonly Color Surface = Color.White;
        internal static readonly Color Background = Color.FromArgb(241, 245, 249);
        internal static readonly Color Line = Color.FromArgb(224, 232, 241);
        internal static readonly Color Text = Color.FromArgb(21, 49, 77);
        internal static readonly Color Muted = Color.FromArgb(77, 99, 122);
        internal static readonly Color SidebarText = Color.FromArgb(219, 233, 247);
        internal static readonly Color NeutralButton = Color.FromArgb(232, 239, 246);
        internal static readonly Color NeutralButtonHover = Color.FromArgb(219, 230, 241);
        internal static readonly Color Danger = Color.FromArgb(169, 39, 57);
        internal static readonly Color DangerHover = Color.FromArgb(135, 30, 45);
        internal static readonly Color DangerLight = Color.FromArgb(253, 230, 235);
        internal static readonly Color WarningLight = Color.FromArgb(255, 242, 212);
        internal static readonly Color WarningInk = Color.FromArgb(119, 74, 15);
        internal static readonly Color FieldBorder = Color.FromArgb(170, 188, 207);
        internal static readonly Color DetailButton = Color.FromArgb(229, 240, 254);
        internal static readonly Color DetailButtonHover = Color.FromArgb(205, 224, 251);

        internal static (string Chu, Color Nen, Color MauChu) NhanTrangThaiBacSi(TrangThaiLienKetBacSi trangThai)
        {
            switch (trangThai)
            {
                case TrangThaiLienKetBacSi.HoatDong: return ("Đang hoạt động", TealLight, Teal);
                case TrangThaiLienKetBacSi.BiKhoa: return ("Bị khóa", WarningLight, WarningInk);
                case TrangThaiLienKetBacSi.DaXoa: return ("Đã xóa mềm", DangerLight, Danger);
                case TrangThaiLienKetBacSi.SaiVaiTro: return ("Sai vai trò", WarningLight, WarningInk);
                case TrangThaiLienKetBacSi.KhongTonTai: return ("Không còn tồn tại", DangerLight, Danger);
                default: return ("Chưa liên kết", NeutralButton, Navy);
            }
        }

        internal static (string Chu, Color Nen, Color MauChu) NhanTrangThaiLamViec(bool dangLamViec)
        {
            return dangLamViec ? ("Đang làm việc", TealLight, Teal)
                : ("Ngừng làm việc", NeutralButton, Muted);
        }

        internal static int Scale(int pixels, int dpi)
        {
            return (pixels * dpi + 48) / 96;
        }

        internal static GraphicsPath RoundedRect(RectangleF bounds, float radius)
        {
            var path = new GraphicsPath();
            float diameter = System.Math.Min(radius * 2, System.Math.Min(bounds.Width, bounds.Height));
            if (diameter <= 0)
            {
                path.AddRectangle(bounds);
                return path;
            }

            path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }

        internal static void DrawBadge(Graphics graphics, UIIcon icon, Rectangle bounds, Color background, Color ink)
        {
            if (bounds.Width <= 0 || bounds.Height <= 0)
            {
                return;
            }

            GraphicsState state = graphics.Save();
            try
            {
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath shape = RoundedRect(bounds, bounds.Height * 0.27F))
                using (var brush = new SolidBrush(background))
                {
                    graphics.FillPath(brush, shape);
                }

                int size = bounds.Height * 5 / 9;
                DrawIcon(graphics, icon, new Rectangle(bounds.X + (bounds.Width - size) / 2,
                    bounds.Y + (bounds.Height - size) / 2, size, size), ink);
            }
            finally
            {
                graphics.Restore(state);
            }
        }

        internal static void DrawIcon(Graphics graphics, UIIcon icon, Rectangle bounds, Color color)
        {
            if (icon == UIIcon.None || bounds.Width <= 0 || bounds.Height <= 0)
            {
                return;
            }

            GraphicsState state = graphics.Save();
            try
            {
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.TranslateTransform(bounds.X, bounds.Y);
                graphics.ScaleTransform(bounds.Width / 24F, bounds.Height / 24F);
                using (var pen = new Pen(color, 1.75F))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    pen.LineJoin = LineJoin.Round;
                    DrawGlyph(graphics, pen, icon);
                }
            }
            finally
            {
                graphics.Restore(state);
            }
        }

        private static void DrawGlyph(Graphics g, Pen p, UIIcon icon)
        {
            switch (icon)
            {
                case UIIcon.Dashboard:
                    g.DrawRectangle(p, 3, 3, 7, 7);
                    g.DrawRectangle(p, 14, 3, 7, 7);
                    g.DrawRectangle(p, 3, 14, 7, 7);
                    g.DrawRectangle(p, 14, 14, 7, 7);
                    break;
                case UIIcon.Specialty:
                    g.DrawRectangle(p, 3, 6, 18, 14);
                    g.DrawRectangle(p, 9, 3, 6, 3);
                    g.DrawLine(p, 9, 13, 15, 13);
                    g.DrawLine(p, 12, 10, 12, 16);
                    break;
                case UIIcon.Doctor:
                    g.DrawLine(p, 4, 3, 4, 8);
                    g.DrawLine(p, 14, 3, 14, 8);
                    g.DrawArc(p, 4, 3, 10, 10, 0, 180);
                    g.DrawLine(p, 9, 13, 9, 16);
                    g.DrawArc(p, 9, 11, 10, 10, 0, 180);
                    g.DrawEllipse(p, 16, 8, 6, 6);
                    break;
                case UIIcon.Patients:
                    g.DrawEllipse(p, 5, 4, 7, 7);
                    g.DrawArc(p, 2, 13, 13, 10, 180, 180);
                    g.DrawArc(p, 13, 4, 6, 7, -90, 180);
                    g.DrawArc(p, 13, 13, 9, 10, 270, 90);
                    break;
                case UIIcon.Account:
                    g.DrawEllipse(p, 3, 3, 18, 18);
                    g.DrawEllipse(p, 9, 6, 6, 6);
                    g.DrawArc(p, 6, 14, 12, 9, 190, 160);
                    break;
                case UIIcon.Medicine:
                    g.RotateTransform(-45);
                    using (GraphicsPath capsule = RoundedRect(new RectangleF(-9, 12, 18, 10), 5))
                    {
                        g.DrawPath(p, capsule);
                    }

                    g.DrawLine(p, 0, 12, 0, 22);
                    break;
                case UIIcon.Schedule:
                case UIIcon.Appointment:
                    g.DrawRectangle(p, 3, 5, 18, 16);
                    g.DrawLine(p, 7, 3, 7, 7);
                    g.DrawLine(p, 17, 3, 17, 7);
                    g.DrawLine(p, 3, 9, 21, 9);
                    if (icon == UIIcon.Schedule)
                    {
                        g.DrawEllipse(p, 8, 11, 8, 8);
                        g.DrawLines(p, new[] { new Point(12, 13), new Point(12, 15), new Point(14, 16) });
                    }
                    else
                    {
                        g.DrawLines(p, new[] { new Point(8, 15), new Point(11, 18), new Point(16, 13) });
                    }

                    break;
                case UIIcon.MedicalRecord:
                case UIIcon.Prescription:
                    g.DrawRectangle(p, 5, 4, 14, 17);
                    g.DrawRectangle(p, 9, 2, 6, 4);
                    if (icon == UIIcon.MedicalRecord)
                    {
                        g.DrawLine(p, 9, 13, 15, 13);
                        g.DrawLine(p, 12, 10, 12, 16);
                    }
                    else
                    {
                        g.DrawLine(p, 9, 10, 15, 10);
                        g.DrawLine(p, 9, 13, 15, 13);
                        g.DrawLine(p, 9, 16, 13, 16);
                    }

                    break;
                case UIIcon.Report:
                    g.DrawLine(p, 3, 20, 21, 20);
                    g.DrawLine(p, 6, 17, 6, 12);
                    g.DrawLine(p, 12, 17, 12, 8);
                    g.DrawLine(p, 18, 17, 18, 4);
                    break;
                case UIIcon.Logout:
                    g.DrawLines(p, new[] { new Point(11, 4), new Point(4, 4), new Point(4, 20), new Point(11, 20) });
                    g.DrawLine(p, 9, 12, 21, 12);
                    g.DrawLines(p, new[] { new Point(17, 8), new Point(21, 12), new Point(17, 16) });
                    break;
                case UIIcon.Refresh:
                    g.DrawArc(p, 4, 4, 16, 16, 30, 310);
                    g.DrawLines(p, new[] { new Point(20, 4), new Point(20, 10), new Point(14, 10) });
                    break;
                case UIIcon.Search:
                    g.DrawEllipse(p, 4, 4, 11, 11);
                    g.DrawLine(p, 13, 13, 20, 20);
                    break;
                case UIIcon.Add:
                    g.DrawLine(p, 12, 5, 12, 19);
                    g.DrawLine(p, 5, 12, 19, 12);
                    break;
                case UIIcon.Edit:
                    g.DrawPolygon(p, new[] { new Point(4, 20), new Point(5, 15), new Point(16, 4),
                        new Point(20, 8), new Point(9, 19) });
                    g.DrawLine(p, 14, 6, 18, 10);
                    break;
                case UIIcon.Delete:
                    g.DrawLine(p, 4, 6, 20, 6);
                    g.DrawLines(p, new[] { new Point(9, 6), new Point(9, 3), new Point(15, 3), new Point(15, 6) });
                    g.DrawLines(p, new[] { new Point(6, 6), new Point(7, 21), new Point(17, 21), new Point(18, 6) });
                    g.DrawLine(p, 10, 10, 10, 17);
                    g.DrawLine(p, 14, 10, 14, 17);
                    break;
                case UIIcon.Save:
                    g.DrawLines(p, new[] { new Point(5, 12), new Point(10, 17), new Point(19, 7) });
                    break;
                case UIIcon.Print:
                    g.DrawLines(p, new[] { new Point(7, 8), new Point(7, 3), new Point(17, 3), new Point(17, 8) });
                    g.DrawLines(p, new[] { new Point(7, 16), new Point(3, 16), new Point(3, 8),
                        new Point(21, 8), new Point(21, 16), new Point(17, 16) });
                    g.DrawRectangle(p, 7, 13, 10, 8);
                    g.DrawLine(p, 17, 11, 18, 11);
                    break;
                case UIIcon.Eye:
                    using (var vienMat = new GraphicsPath())
                    {
                        vienMat.AddBezier(2, 12, 8, 4, 16, 4, 22, 12);
                        vienMat.AddBezier(22, 12, 16, 20, 8, 20, 2, 12);
                        vienMat.CloseFigure();
                        g.DrawPath(p, vienMat);
                    }

                    g.DrawEllipse(p, 9, 9, 6, 6);
                    break;
            }
        }
    }
}
