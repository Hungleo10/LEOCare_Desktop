using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace LEOCare.GUI
{
    // ComboBox DropDownList tùy biến để các trường chọn đồng bộ với ModernTextField:
    // cùng chiều cao, có viền, trạng thái focus/lỗi rõ ràng và hiển thị được thông báo khi chưa có lựa chọn.
    internal sealed class OLuaChonLichHen : ComboBox
    {
        private const int WM_PAINT = 0x000F;
        private static readonly Color VienHover = Color.FromArgb(120, 144, 170);

        private string placeholderText = string.Empty;
        private bool coLoi;
        private bool hovered;

        public OLuaChonLichHen()
        {
            DropDownStyle = ComboBoxStyle.DropDownList;
            FlatStyle = FlatStyle.Flat;
            DrawMode = DrawMode.OwnerDrawFixed;
            FormattingEnabled = true;
            IntegralHeight = false;
            MaxDropDownItems = 8;
            Font = new Font("Segoe UI", 9F);
            ItemHeight = UITheme.Scale(30, DeviceDpi);
        }

        [DefaultValue("")]
        public string PlaceholderText
        {
            get => placeholderText;
            set
            {
                string moi = value ?? string.Empty;
                if (placeholderText == moi)
                {
                    return;
                }

                placeholderText = moi;
                Invalidate();
            }
        }

        [DefaultValue(false)]
        public bool CoLoi
        {
            get => coLoi;
            set
            {
                if (coLoi == value)
                {
                    return;
                }

                coLoi = value;
                Invalidate();
            }
        }

        protected override void OnDpiChangedAfterParent(EventArgs e)
        {
            base.OnDpiChangedAfterParent(e);
            ItemHeight = UITheme.Scale(30, DeviceDpi);
            Invalidate();
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            Invalidate();
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            hovered = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            hovered = false;
            Invalidate();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            Invalidate();
        }

        protected override void OnDropDown(EventArgs e)
        {
            int rong = Width;
            int dpi = DeviceDpi;
            foreach (object muc in Items)
            {
                rong = Math.Max(rong, TextRenderer.MeasureText(GetItemText(muc), Font).Width + UITheme.Scale(44, dpi));
            }

            DropDownWidth = Math.Min(UITheme.Scale(640, dpi), Math.Max(Width, rong));
            base.OnDropDown(e);
        }

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            if (e.Index < -1 || e.Index >= Items.Count)
            {
                return;
            }

            // Với DropDownList, Windows có thể gọi DrawItem cho phần đang chọn với e.Index = chỉ số mục
            // và cờ ComboBoxEdit; cần phân biệt với danh sách xổ xuống để nền trường luôn đồng nhất.
            bool oNhap = e.Index < 0 || (e.State & DrawItemState.ComboBoxEdit) != 0;
            bool trongDanhSach = !oNhap;
            Color nen;
            Color mauChu;
            if (trongDanhSach)
            {
                bool chon = (e.State & DrawItemState.Selected) != 0;
                nen = chon ? UITheme.TealLight : UITheme.Surface;
                mauChu = Enabled ? UITheme.Text : UITheme.Muted;
            }
            else
            {
                nen = UITheme.Surface;
                mauChu = SelectedIndex >= 0 && Enabled ? UITheme.Text : UITheme.Muted;
            }

            using (var brush = new SolidBrush(nen))
            {
                e.Graphics.FillRectangle(brush, e.Bounds);
            }

            string chu = trongDanhSach
                ? GetItemText(Items[e.Index])
                : SelectedIndex >= 0 ? GetItemText(SelectedItem) : placeholderText;
            if (string.IsNullOrEmpty(chu))
            {
                return;
            }

            int dpi = DeviceDpi;
            int le = UITheme.Scale(12, dpi);
            int phai = trongDanhSach ? UITheme.Scale(12, dpi) : UITheme.Scale(28, dpi);
            var vung = new Rectangle(e.Bounds.Left + le, e.Bounds.Top,
                Math.Max(0, e.Bounds.Width - le - phai), e.Bounds.Height);
            if (vung.Width <= 0)
            {
                return;
            }

            TextRenderer.DrawText(e.Graphics, chu, Font, vung, mauChu,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
                TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding |
                TextFormatFlags.PreserveGraphicsClipping);
        }

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            if (m.Msg != WM_PAINT || !IsHandleCreated)
            {
                return;
            }

            Color mauVien = !Enabled ? UITheme.Line
                : coLoi ? UITheme.Danger
                : Focused ? UITheme.Teal
                : hovered ? VienHover
                : UITheme.FieldBorder;
            using (Graphics g = Graphics.FromHwnd(Handle))
            using (var pen = new Pen(mauVien, 1F))
            {
                g.DrawRectangle(pen, 0, 0, Math.Max(0, Width - 1), Math.Max(0, Height - 1));
            }
        }
    }
}
