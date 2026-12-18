using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace LEOCare.GUI
{
    public enum ModernButtonTone
    {
        Primary,
        Neutral,
        Danger
    }

    public class ModernButton : Button
    {
        private UIIcon icon;
        private bool sidebarItem;
        private bool paintParentBackColor;
        private bool active;
        private bool hovered;
        private ModernButtonTone tone;

        public ModernButton()
        {
            FlatStyle = FlatStyle.Flat;
            SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor, true);
            DoubleBuffered = true;
            BackColor = Color.Transparent;
        }

        [DefaultValue(UIIcon.None)]
        public UIIcon Icon
        {
            get => icon;
            set
            {
                if (icon == value)
                {
                    return;
                }

                icon = value;
                Invalidate();
            }
        }

        [DefaultValue(false)]
        public bool SidebarItem
        {
            get => sidebarItem;
            set
            {
                if (sidebarItem == value)
                {
                    return;
                }

                sidebarItem = value;
                Invalidate();
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Active
        {
            get => active;
            set
            {
                if (active == value)
                {
                    return;
                }

                active = value;
                AccessibleDescription = value ? "Mục đang mở" : string.Empty;
                Invalidate();
            }
        }

        [DefaultValue(false)]
        public bool PaintParentBackColor
        {
            get => paintParentBackColor;
            set
            {
                if (paintParentBackColor == value)
                {
                    return;
                }

                paintParentBackColor = value;
                Invalidate();
            }
        }

        [DefaultValue(ModernButtonTone.Primary)]
        public ModernButtonTone Tone
        {
            get => tone;
            set
            {
                if (tone != value)
                {
                    tone = value;
                    Invalidate();
                }
            }
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            SetHovered(true);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            SetHovered(false);
        }

        private void SetHovered(bool value)
        {
            if (hovered == value)
            {
                return;
            }

            hovered = value;
            Invalidate();
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (!SidebarItem && !PaintParentBackColor)
            {
                base.OnPaintBackground(e);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Color parentBackground = Color.Empty;
            if (SidebarItem || PaintParentBackColor)
            {
                // Tô nền trong cùng lượt vẽ vì Button có thể bỏ qua OnPaintBackground.
                parentBackground = Parent?.BackColor ?? (SidebarItem ? UITheme.Navy : UITheme.Background);
                using (var brush = new SolidBrush(parentBackground))
                {
                    e.Graphics.FillRectangle(brush, e.ClipRectangle);
                }
            }

            if (Width < 2 || Height < 2)
            {
                return;
            }

            Color background = SidebarItem
                ? (Active ? UITheme.Teal : Enabled && hovered ? UITheme.NavyHover : parentBackground)
                : Enabled ? (hovered ? UITheme.TealHover : UITheme.Teal) : UITheme.Line;
            Color ink = SidebarItem ? (Active ? Color.White : UITheme.SidebarText)
                : Enabled ? Color.White : UITheme.Muted;
            if (!SidebarItem && Enabled)
            {
                switch (Tone)
                {
                    case ModernButtonTone.Neutral:
                        background = hovered ? UITheme.NeutralButtonHover : UITheme.NeutralButton;
                        ink = UITheme.Navy;
                        break;
                    case ModernButtonTone.Danger:
                        background = hovered ? UITheme.DangerHover : UITheme.Danger;
                        break;
                }
            }

            Rectangle bounds = new Rectangle(0, 0, Width - 1, Height - 1);

            if (!SidebarItem || background != parentBackground)
            {
                GraphicsState state = e.Graphics.Save();
                try
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    int radius = UITheme.Scale(SidebarItem ? 7 : 10, DeviceDpi);
                    using (GraphicsPath shape = UITheme.RoundedRect(bounds, radius))
                    using (var brush = new SolidBrush(background))
                    {
                        e.Graphics.FillPath(brush, shape);
                    }
                }
                finally
                {
                    e.Graphics.Restore(state);
                }
            }

            DrawContent(e.Graphics, ink);
            if (Focused && ShowFocusCues)
            {
                int inset = SidebarItem ? UITheme.Scale(4, DeviceDpi) : 4;
                Rectangle focus = Rectangle.Inflate(bounds, -inset, -inset);
                if (focus.Width > 0 && focus.Height > 0)
                {
                    ControlPaint.DrawFocusRectangle(e.Graphics, focus, ink, background);
                }
            }
        }

        private void DrawContent(Graphics graphics, Color ink)
        {
            int padding = UITheme.Scale(SidebarItem ? 12 : 13, DeviceDpi);
            int iconSize = UITheme.Scale(SidebarItem ? 18 : 19, DeviceDpi);
            int iconWidth = Icon == UIIcon.None ? 0 : iconSize + UITheme.Scale(10, DeviceDpi);
            var flags = TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
                TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding;
            int x = padding;
            if (!SidebarItem)
            {
                int textWidth = TextRenderer.MeasureText(graphics, Text, Font,
                    new Size(int.MaxValue, int.MaxValue), flags & ~TextFormatFlags.EndEllipsis).Width;
                x = Math.Max(padding, (Width - iconWidth - textWidth) / 2);
            }

            if (Icon != UIIcon.None)
            {
                UITheme.DrawIcon(graphics, Icon, new Rectangle(x, (Height - iconSize) / 2, iconSize, iconSize), ink);
            }

            x += iconWidth;
            if (Width - x > padding)
            {
                TextRenderer.DrawText(graphics, Text, Font, new Rectangle(x, 0, Width - x - padding, Height),
                    ink, flags | TextFormatFlags.PreserveGraphicsClipping);
            }
        }
    }

    [DefaultEvent(nameof(TextChanged))]
    [DefaultProperty(nameof(Text))]
    public class ModernTextField : Panel
    {
        private readonly TextBox input;
        private readonly Label cue;
        private UIIcon icon;

        public ModernTextField()
        {
            SetStyle(ControlStyles.ResizeRedraw, true);
            DoubleBuffered = true;
            BackColor = UITheme.Surface;
            TabStop = false;
            input = new TextBox { BorderStyle = BorderStyle.None, BackColor = UITheme.Surface };
            cue = new Label
            {
                AutoEllipsis = true,
                ForeColor = UITheme.Muted,
                UseMnemonic = false,
                TextAlign = ContentAlignment.TopLeft,
                Visible = false
            };
            input.TextChanged += (sender, e) =>
            {
                UpdateCue();
                OnTextChanged(e);
            };
            input.KeyDown += (sender, e) => OnKeyDown(e);
            input.GotFocus += (sender, e) => UpdateCue();
            input.LostFocus += (sender, e) => UpdateCue();
            cue.MouseDown += (sender, e) => input.Focus();
            Controls.Add(input);
            Controls.Add(cue);
            cue.BringToFront();
            Size = new Size(180, 36);
        }

        [Browsable(true)]
        [EditorBrowsable(EditorBrowsableState.Always)]
        [Bindable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue("")]
        public override string Text
        {
            get => input == null ? base.Text : input.Text;
            set
            {
                if (input == null)
                {
                    base.Text = value;
                    return;
                }

                input.Text = value;
            }
        }

        [Browsable(true)]
        [EditorBrowsable(EditorBrowsableState.Always)]
        public new event EventHandler TextChanged
        {
            add => base.TextChanged += value;
            remove => base.TextChanged -= value;
        }

        [DefaultValue("")]
        public string PlaceholderText
        {
            get => cue.Text;
            set
            {
                cue.Text = value;
                UpdateCue();
            }
        }

        [DefaultValue(UIIcon.None)]
        public UIIcon Icon
        {
            get => icon;
            set
            {
                if (icon != value)
                {
                    icon = value;
                    PerformLayout();
                    Invalidate();
                }
            }
        }

        [DefaultValue(false)]
        public bool Multiline
        {
            get => input.Multiline;
            set
            {
                input.Multiline = value;
                input.AcceptsReturn = value;
                input.ScrollBars = value ? ScrollBars.Vertical : ScrollBars.None;
                PerformLayout();
            }
        }

        [DefaultValue(32767)]
        public int MaxLength
        {
            get => input.MaxLength;
            set => input.MaxLength = value;
        }

        public bool FocusInput()
        {
            return input.Focus();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            input.AccessibleName = AccessibleName;
            PerformLayout();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            if (input != null)
            {
                UpdateCue();
            }
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            PerformLayout();
        }

        protected override void OnDpiChangedAfterParent(EventArgs e)
        {
            base.OnDpiChangedAfterParent(e);
            PerformLayout();
            Invalidate();
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            if (input == null || cue == null)
            {
                return;
            }

            int inset = UITheme.Scale(10, DeviceDpi);
            int iconSpace = Icon == UIIcon.None ? 0 : UITheme.Scale(24, DeviceDpi);
            int x = inset + iconSpace;
            int width = Math.Max(0, ClientSize.Width - x - inset);
            int lineHeight = input.PreferredHeight;
            int y = Multiline ? inset : Math.Max(0, (ClientSize.Height - lineHeight) / 2);
            int height = Multiline ? Math.Max(0, ClientSize.Height - inset * 2) : lineHeight;
            input.SetBounds(x, y, width, height);
            cue.SetBounds(x, y, width, lineHeight);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left)
            {
                input.Focus();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (ClientSize.Width < 2 || ClientSize.Height < 2)
            {
                return;
            }

            Color border = input.Focused ? UITheme.Teal : UITheme.FieldBorder;
            ControlPaint.DrawBorder(e.Graphics, ClientRectangle, border, ButtonBorderStyle.Solid);
            int size = UITheme.Scale(16, DeviceDpi);
            int inset = UITheme.Scale(10, DeviceDpi);
            UITheme.DrawIcon(e.Graphics, Icon, new Rectangle(inset, (ClientSize.Height - size) / 2, size, size), UITheme.Muted);
        }

        private void UpdateCue()
        {
            cue.Visible = Enabled && !input.Focused && input.TextLength == 0 && cue.Text.Length > 0;
            Invalidate();
        }
    }

    public class ModernSurface : Panel
    {
        public ModernSurface()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.ResizeRedraw, true);
            DoubleBuffered = true;
            BackColor = Color.Transparent;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            base.OnPaintBackground(e);
            if (Width < 2 || Height < 2)
            {
                return;
            }

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath shape = UITheme.RoundedRect(new RectangleF(0.5F, 0.5F, Width - 1, Height - 1),
                UITheme.Scale(16, DeviceDpi)))
            using (var fill = new SolidBrush(UITheme.Surface))
            using (var border = new Pen(UITheme.Line))
            {
                e.Graphics.FillPath(fill, shape);
                e.Graphics.DrawPath(border, shape);
            }
        }
    }

    public class ModernStatCard : ModernSurface
    {
        private string title = string.Empty;
        private string valueText = "—";
        private UIIcon icon;

        [DefaultValue("")]
        public string Title
        {
            get => title;
            set
            {
                title = value ?? string.Empty;
                AccessibleName = title;
                Invalidate();
            }
        }

        [DefaultValue(UIIcon.None)]
        public UIIcon Icon
        {
            get => icon;
            set { icon = value; Invalidate(); }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string ValueText
        {
            get => valueText;
            set
            {
                valueText = value ?? string.Empty;
                AccessibleDescription = valueText;
                Invalidate();
            }
        }

        public ModernStatCard()
        {
            AccessibleRole = AccessibleRole.StaticText;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            int padding = UITheme.Scale(14, DeviceDpi);
            int iconSize = UITheme.Scale(36, DeviceDpi);
            if (Width <= padding * 2 || Height < iconSize)
            {
                return;
            }

            Color badgeColor;
            Color iconColor;
            switch (Icon)
            {
                case UIIcon.Doctor:
                    badgeColor = Color.FromArgb(228, 239, 255);
                    iconColor = Color.FromArgb(34, 80, 149);
                    break;
                case UIIcon.Appointment:
                    badgeColor = Color.FromArgb(237, 233, 254);
                    iconColor = Color.FromArgb(91, 55, 147);
                    break;
                case UIIcon.MedicalRecord:
                    badgeColor = Color.FromArgb(226, 245, 251);
                    iconColor = Color.FromArgb(21, 94, 117);
                    break;
                default:
                    badgeColor = UITheme.TealLight;
                    iconColor = UITheme.Teal;
                    break;
            }

            UITheme.DrawBadge(e.Graphics, Icon, new Rectangle(padding, padding, iconSize, iconSize), badgeColor, iconColor);

            var flags = TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix |
                TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis;
            int y = padding + iconSize + UITheme.Scale(7, DeviceDpi);
            int width = Width - padding * 2;
            int titleHeight = UITheme.Scale(20, DeviceDpi);
            TextRenderer.DrawText(e.Graphics, Title, Font, new Rectangle(padding, y, width, titleHeight), UITheme.Muted, flags);
            using (var numberFont = new Font(Font.FontFamily, 24F, FontStyle.Bold))
            {
                int numberY = y + titleHeight;
                TextRenderer.DrawText(e.Graphics, ValueText, numberFont,
                    new Rectangle(padding, numberY, width, Math.Max(0, Height - numberY)), UITheme.Text, flags);
            }
        }
    }

    public class ModernIconBadge : Control
    {
        private UIIcon icon;

        public ModernIconBadge()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.ResizeRedraw, true);
            DoubleBuffered = true;
            BackColor = Color.Transparent;
            TabStop = false;
        }

        [DefaultValue(UIIcon.None)]
        public UIIcon Icon
        {
            get => icon;
            set { icon = value; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            int size = Math.Min(ClientSize.Width, ClientSize.Height);
            UITheme.DrawBadge(e.Graphics, Icon,
                new Rectangle((Width - size) / 2, (Height - size) / 2, size, size), UITheme.TealLight, UITheme.Teal);
        }
    }

    public class ModernAvatar : Control
    {
        private Image anh;

        public ModernAvatar()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.ResizeRedraw, true);
            TabStop = false;
            Size = new Size(100, 100);
        }

        internal void DatAnh(Image anhMoi)
        {
            anh?.Dispose();
            anh = anhMoi;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            int canh = Math.Min(ClientSize.Width, ClientSize.Height);
            VeAnh(e.Graphics, new Rectangle((Width - canh) / 2, (Height - canh) / 2, canh, canh), anh);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                anh?.Dispose();
                anh = null;
            }

            base.Dispose(disposing);
        }

        internal static void VeAnh(Graphics graphics, Rectangle bounds, Image avatar)
        {
            if (bounds.Width <= 0 || bounds.Height <= 0)
            {
                return;
            }

            GraphicsState state = graphics.Save();
            try
            {
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var nen = new SolidBrush(UITheme.TealLight))
                {
                    graphics.FillEllipse(nen, bounds);
                }

                if (avatar == null)
                {
                    int dem = bounds.Width / 5;
                    UITheme.DrawIcon(graphics, UIIcon.Account, Rectangle.Inflate(bounds, -dem, -dem), UITheme.Teal);
                    return;
                }

                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                float tyLe = Math.Max(bounds.Width / (float)avatar.Width, bounds.Height / (float)avatar.Height);
                float x = bounds.Left + (bounds.Width - avatar.Width * tyLe) / 2;
                float y = bounds.Top + (bounds.Height - avatar.Height * tyLe) / 2;
                using (var brush = new TextureBrush(avatar, WrapMode.Clamp))
                {
                    brush.ScaleTransform(tyLe, tyLe);
                    brush.TranslateTransform(x, y, MatrixOrder.Append);
                    graphics.FillEllipse(brush, bounds);
                }
            }
            finally
            {
                graphics.Restore(state);
            }
        }
    }

    public class ModernDataGridView : DataGridView
    {
        public ModernDataGridView()
        {
            DoubleBuffered = true;
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            RowTemplate.Height = UITheme.Scale(46, DeviceDpi);
            ColumnHeadersHeight = UITheme.Scale(44, DeviceDpi);
        }
    }
}
