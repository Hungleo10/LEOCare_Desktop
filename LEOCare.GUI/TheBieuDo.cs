using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace LEOCare.GUI
{
    internal sealed class TheBieuDo : ModernSurface
    {
        private readonly TableLayoutPanel bang;
        private readonly Label lblTieuDe;
        private readonly Label lblMoTa;
        private readonly Label lblCanhBao;
        private readonly Panel pnlNoiDung;
        private readonly TableLayoutPanel pnlTrangThai;
        private readonly ModernIconBadge iconTrangThai;
        private readonly Label lblTrangThai;
        private readonly Chart chart;
        private readonly ToolTip goiY;

        public TheBieuDo()
        {
            BackColor = UITheme.Background;
            Padding = new Padding(16, 12, 16, 12);
            Margin = new Padding(0);
            DoubleBuffered = true;

            bang = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, BackColor = UITheme.Surface,
                Margin = new Padding(0)
            };
            bang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            bang.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            bang.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            bang.RowStyles.Add(new RowStyle(SizeType.Absolute, 0F));
            bang.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            lblTieuDe = new Label
            {
                Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, UseMnemonic = false,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold), ForeColor = UITheme.Navy,
                BackColor = UITheme.Surface, AutoEllipsis = true, Margin = new Padding(0)
            };
            lblMoTa = new Label
            {
                Dock = DockStyle.Fill, TextAlign = ContentAlignment.TopLeft, UseMnemonic = false,
                Font = new Font("Segoe UI", 8.25F), ForeColor = UITheme.Muted, BackColor = UITheme.Surface,
                AutoEllipsis = true, Margin = new Padding(0)
            };
            lblCanhBao = new Label
            {
                Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, UseMnemonic = false,
                Font = new Font("Segoe UI", 8.25F, FontStyle.Bold), ForeColor = UITheme.WarningInk,
                BackColor = UITheme.Surface, AutoEllipsis = true, Margin = new Padding(0), Visible = false
            };

            pnlNoiDung = new Panel
            {
                Dock = DockStyle.Fill, Margin = new Padding(0), BackColor = UITheme.Surface
            };
            chart = new Chart
            {
                Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(0), Visible = false,
                BorderlineColor = Color.Transparent, BorderlineDashStyle = ChartDashStyle.Solid, BorderlineWidth = 0,
                Palette = ChartColorPalette.None, AntiAliasing = AntiAliasingStyles.All,
                TextAntiAliasingQuality = TextAntiAliasingQuality.High
            };
            var vung = new ChartArea("BieuDo")
            {
                BackColor = Color.White
            };
            vung.AxisX.LineColor = UITheme.Line;
            vung.AxisX.MajorGrid.Enabled = false;
            vung.AxisX.MajorTickMark.Enabled = false;
            vung.AxisX.LabelStyle.Font = new Font("Segoe UI", 8.5F);
            vung.AxisX.LabelStyle.ForeColor = UITheme.Muted;
            vung.AxisX.TitleFont = new Font("Segoe UI", 8.5F);
            vung.AxisX.TitleForeColor = UITheme.Muted;
            vung.AxisY.Minimum = 0;
            vung.AxisY.LineColor = UITheme.Line;
            vung.AxisY.MajorTickMark.Enabled = false;
            vung.AxisY.LabelStyle.Font = new Font("Segoe UI", 8.5F);
            vung.AxisY.LabelStyle.ForeColor = UITheme.Muted;
            vung.AxisY.LabelStyle.Format = "0";
            vung.AxisY.TitleFont = new Font("Segoe UI", 8.5F);
            vung.AxisY.TitleForeColor = UITheme.Muted;
            vung.AxisY.MajorGrid.LineColor = UITheme.Line;
            vung.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dash;
            chart.ChartAreas.Add(vung);

            pnlTrangThai = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, BackColor = UITheme.Surface,
                Margin = new Padding(0), Visible = true
            };
            pnlTrangThai.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pnlTrangThai.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlTrangThai.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            pnlTrangThai.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            pnlTrangThai.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            iconTrangThai = new ModernIconBadge
            {
                Icon = UIIcon.Report, Anchor = AnchorStyles.None, BackColor = UITheme.Surface,
                Size = new Size(36, 36), Margin = new Padding(0)
            };
            lblTrangThai = new Label
            {
                Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, UseMnemonic = false,
                Font = new Font("Segoe UI", 9F), ForeColor = UITheme.Muted, BackColor = UITheme.Surface,
                AutoEllipsis = true, Margin = new Padding(0)
            };
            pnlTrangThai.Controls.Add(iconTrangThai, 0, 1);
            pnlTrangThai.Controls.Add(lblTrangThai, 0, 2);

            pnlNoiDung.Controls.Add(chart);
            pnlNoiDung.Controls.Add(pnlTrangThai);

            bang.Controls.Add(lblTieuDe, 0, 0);
            bang.Controls.Add(lblMoTa, 0, 1);
            bang.Controls.Add(lblCanhBao, 0, 2);
            bang.Controls.Add(pnlNoiDung, 0, 3);
            Controls.Add(bang);

            goiY = new ToolTip { AutoPopDelay = 10000, InitialDelay = 250, ReshowDelay = 100 };
            HienDangTai();
        }

        public string TieuDe
        {
            get => lblTieuDe.Text;
            set
            {
                lblTieuDe.Text = value ?? string.Empty;
                lblTieuDe.AccessibleName = lblTieuDe.Text;
            }
        }

        public string MoTa
        {
            get => lblMoTa.Text;
            set
            {
                lblMoTa.Text = value ?? string.Empty;
                goiY.SetToolTip(lblMoTa, lblMoTa.Text);
            }
        }

        public Chart BieuDo => chart;

        public void DatCanhBao(string thongBao)
        {
            string chu = thongBao ?? string.Empty;
            lblCanhBao.Text = chu;
            bool co = chu.Length > 0;
            lblCanhBao.Visible = co;
            bang.RowStyles[2].Height = co ? 24F : 0F;
            goiY.SetToolTip(lblCanhBao, chu);
        }

        public void XoaCanhBao()
        {
            DatCanhBao(string.Empty);
        }

        public void HienDangTai()
        {
            chart.Series.Clear();
            chart.Visible = false;
            pnlTrangThai.Visible = true;
            iconTrangThai.Visible = true;
            iconTrangThai.Icon = UIIcon.Report;
            lblTrangThai.ForeColor = UITheme.Muted;
            lblTrangThai.Text = "Đang tải dữ liệu…";
            goiY.SetToolTip(lblTrangThai, lblTrangThai.Text);
        }

        public void HienRong(string thongBao)
        {
            chart.Series.Clear();
            chart.Visible = false;
            pnlTrangThai.Visible = true;
            iconTrangThai.Visible = true;
            iconTrangThai.Icon = UIIcon.Report;
            lblTrangThai.ForeColor = UITheme.Muted;
            lblTrangThai.Text = thongBao ?? string.Empty;
            goiY.SetToolTip(lblTrangThai, lblTrangThai.Text);
        }

        public void HienLoi(string thongBao)
        {
            chart.Series.Clear();
            chart.Visible = false;
            pnlTrangThai.Visible = true;
            iconTrangThai.Visible = true;
            iconTrangThai.Icon = UIIcon.Report;
            lblTrangThai.ForeColor = UITheme.Danger;
            lblTrangThai.Text = thongBao ?? string.Empty;
            goiY.SetToolTip(lblTrangThai, lblTrangThai.Text);
        }

        public void HienBieuDo()
        {
            pnlTrangThai.Visible = false;
            chart.Visible = true;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                goiY?.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
