using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using LEOCare.Models;

namespace LEOCare.GUI
{
    partial class UcDashboardBacSi
    {
        private Panel pnlCuon;
        private TableLayoutPanel boCucDashboard;
        private TableLayoutPanel thanhCongCu;
        private Label lblTrangThai;
        private ModernButton btnLamMoi;
        private TableLayoutPanel khuThe;
        private TableLayoutPanel boCucThe;
        private ModernStatCard theLichHenHomNay;
        private ModernStatCard theDaKhamHomNay;
        private ModernStatCard theLichBayNgayToi;
        private ModernStatCard thePhieuKhamThangNay;
        private Label lblTrangThaiThe;
        private ModernSurface grpLichHen;
        private TableLayoutPanel dauLichHen;
        private Label lblTieuDeLichHen;
        private Label lblMoTaLichHen;
        private Panel pnlDanhSach;
        private ModernDataGridView dgvLichHen;
        private DataGridViewTextBoxColumn colGio;
        private DataGridViewTextBoxColumn colBenhNhan;
        private DataGridViewTextBoxColumn colSoDienThoai;
        private DataGridViewTextBoxColumn colLyDo;
        private DataGridViewTextBoxColumn colTrangThai;
        private DataGridViewButtonColumn colChiTiet;
        private TableLayoutPanel pnlLichHenTrong;
        private ModernIconBadge iconLichHenTrong;
        private Label lblTrangThaiLichHen;
        private ModernSurface grpBieuDo;
        private TableLayoutPanel dauBieuDo;
        private Label lblTieuDeBieuDo;
        private Label lblMoTaBieuDo;
        private Chart chartLuotKham;
        private TableLayoutPanel pnlBieuDoTrong;
        private ModernIconBadge iconBieuDoTrong;
        private Label lblTrangThaiBieuDo;

        private void InitializeComponent()
        {
            SuspendLayout();
            Font = new Font("Segoe UI", 9F);
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = UITheme.Background;
            ForeColor = UITheme.Text;
            Name = "UcDashboardBacSi";
            Size = new Size(940, 720);

            pnlCuon = new Panel
            {
                Dock = DockStyle.Fill, AutoScroll = true, Margin = new Padding(0), BackColor = UITheme.Background
            };

            boCucDashboard = new TableLayoutPanel
            {
                AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Dock = DockStyle.Top,
                ColumnCount = 1, RowCount = 4, Padding = new Padding(20, 12, 20, 16),
                Margin = new Padding(0), BackColor = UITheme.Background, Name = "boCucDashboard"
            };
            boCucDashboard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            for (int i = 0; i < 4; i++)
            {
                boCucDashboard.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            }

            thanhCongCu = new TableLayoutPanel
            {
                ColumnCount = 2, RowCount = 1, Dock = DockStyle.Top, Height = 48,
                Margin = new Padding(4, 0, 4, 6), BackColor = UITheme.Background
            };
            thanhCongCu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            thanhCongCu.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            thanhCongCu.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            lblTrangThai = new Label
            {
                Dock = DockStyle.Fill, ForeColor = UITheme.Muted, TextAlign = ContentAlignment.MiddleLeft,
                UseMnemonic = false, AutoEllipsis = true, Margin = new Padding(0), BackColor = UITheme.Background
            };
            btnLamMoi = GiaoDienLichLamViec.Nut("Làm mới", UIIcon.Refresh);
            btnLamMoi.Anchor = AnchorStyles.Right;
            btnLamMoi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLamMoi.Margin = new Padding(8, 0, 0, 0);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(126, 40);
            btnLamMoi.TabIndex = 0;
            btnLamMoi.Click += btnLamMoi_Click;
            thanhCongCu.Controls.Add(lblTrangThai, 0, 0);
            thanhCongCu.Controls.Add(btnLamMoi, 1, 0);

            khuThe = new TableLayoutPanel
            {
                AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Dock = DockStyle.Top,
                ColumnCount = 1, RowCount = 2, Margin = new Padding(0), BackColor = UITheme.Background,
                Name = "khuThe"
            };
            khuThe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            khuThe.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            khuThe.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));

            boCucThe = new TableLayoutPanel
            {
                AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Dock = DockStyle.Top,
                ColumnCount = 4, RowCount = 1, Margin = new Padding(0), BackColor = UITheme.Background,
                Name = "boCucThe"
            };
            for (int i = 0; i < 4; i++)
            {
                boCucThe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            }

            boCucThe.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            theLichHenHomNay = TaoThe("Lịch hẹn hôm nay", UIIcon.Appointment, "theLichHenHomNay");
            theDaKhamHomNay = TaoThe("Đã khám hôm nay", UIIcon.MedicalRecord, "theDaKhamHomNay");
            theLichBayNgayToi = TaoThe("Lịch 7 ngày tới", UIIcon.Schedule, "theLichBayNgayToi");
            thePhieuKhamThangNay = TaoThe("Phiếu khám tháng này", UIIcon.Prescription, "thePhieuKhamThangNay");
            boCucThe.Controls.Add(theLichHenHomNay, 0, 0);
            boCucThe.Controls.Add(theDaKhamHomNay, 1, 0);
            boCucThe.Controls.Add(theLichBayNgayToi, 2, 0);
            boCucThe.Controls.Add(thePhieuKhamThangNay, 3, 0);

            lblTrangThaiThe = new Label
            {
                Dock = DockStyle.Fill, ForeColor = UITheme.Muted, Font = new Font("Segoe UI", 8.25F),
                TextAlign = ContentAlignment.MiddleLeft, UseMnemonic = false, AutoEllipsis = true,
                Margin = new Padding(6, 0, 4, 4), BackColor = UITheme.Background
            };
            khuThe.Controls.Add(boCucThe, 0, 0);
            khuThe.Controls.Add(lblTrangThaiThe, 0, 1);

            grpLichHen = new ModernSurface
            {
                Dock = DockStyle.Top, Height = 300, Margin = new Padding(4, 0, 4, 14),
                Padding = new Padding(18, 12, 18, 14), Name = "grpLichHen", TabStop = false, TabIndex = 2
            };
            dauLichHen = new TableLayoutPanel
            {
                Dock = DockStyle.Top, Height = 36, ColumnCount = 2, RowCount = 1,
                Margin = new Padding(0), BackColor = UITheme.Surface
            };
            dauLichHen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            dauLichHen.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            dauLichHen.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            lblTieuDeLichHen = new Label
            {
                Dock = DockStyle.Fill, Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = UITheme.Text,
                TextAlign = ContentAlignment.MiddleLeft, UseMnemonic = false, BackColor = UITheme.Surface,
                Margin = new Padding(0), Text = "Lịch khám hôm nay"
            };
            lblMoTaLichHen = new Label
            {
                AutoSize = true, Anchor = AnchorStyles.Right, ForeColor = UITheme.Muted,
                TextAlign = ContentAlignment.MiddleRight, UseMnemonic = false, BackColor = UITheme.Surface,
                Margin = new Padding(12, 0, 0, 0)
            };
            dauLichHen.Controls.Add(lblTieuDeLichHen, 0, 0);
            dauLichHen.Controls.Add(lblMoTaLichHen, 1, 0);

            pnlDanhSach = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0), BackColor = UITheme.Surface };
            dgvLichHen = TaoBangLichHen();

            pnlLichHenTrong = GiaoDienLichLamViec.MotCot();
            pnlLichHenTrong.RowCount = 4;
            pnlLichHenTrong.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlLichHenTrong.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            pnlLichHenTrong.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            pnlLichHenTrong.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlLichHenTrong.BackColor = UITheme.Surface;
            pnlLichHenTrong.Margin = new Padding(0);
            pnlLichHenTrong.Padding = new Padding(12, 0, 12, 0);
            pnlLichHenTrong.Visible = false;
            iconLichHenTrong = new ModernIconBadge
            {
                Icon = UIIcon.Appointment, Anchor = AnchorStyles.None, Size = new Size(40, 40),
                Margin = new Padding(0), BackColor = UITheme.Surface
            };
            lblTrangThaiLichHen = new Label
            {
                Dock = DockStyle.Fill, ForeColor = UITheme.Muted, TextAlign = ContentAlignment.MiddleCenter,
                UseMnemonic = false, BackColor = UITheme.Surface, Margin = new Padding(0)
            };
            pnlLichHenTrong.Controls.Add(iconLichHenTrong, 0, 1);
            pnlLichHenTrong.Controls.Add(lblTrangThaiLichHen, 0, 2);
            pnlDanhSach.Controls.Add(dgvLichHen);
            pnlDanhSach.Controls.Add(pnlLichHenTrong);
            grpLichHen.Controls.Add(pnlDanhSach);
            grpLichHen.Controls.Add(dauLichHen);

            grpBieuDo = new ModernSurface
            {
                Dock = DockStyle.Top, Height = 286, Margin = new Padding(4, 0, 4, 0),
                Padding = new Padding(18, 12, 18, 14), Name = "grpBieuDo", TabStop = false, TabIndex = 3
            };
            dauBieuDo = new TableLayoutPanel
            {
                Dock = DockStyle.Top, Height = 36, ColumnCount = 2, RowCount = 1,
                Margin = new Padding(0), BackColor = UITheme.Surface
            };
            dauBieuDo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            dauBieuDo.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            dauBieuDo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            lblTieuDeBieuDo = new Label
            {
                Dock = DockStyle.Fill, Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = UITheme.Text,
                TextAlign = ContentAlignment.MiddleLeft, UseMnemonic = false, BackColor = UITheme.Surface,
                Margin = new Padding(0), Text = "Lượt khám hoàn thành trong 7 ngày gần nhất"
            };
            lblMoTaBieuDo = new Label
            {
                AutoSize = true, Anchor = AnchorStyles.Right, ForeColor = UITheme.Muted,
                TextAlign = ContentAlignment.MiddleRight, UseMnemonic = false, BackColor = UITheme.Surface,
                Margin = new Padding(12, 0, 0, 0)
            };
            dauBieuDo.Controls.Add(lblTieuDeBieuDo, 0, 0);
            dauBieuDo.Controls.Add(lblMoTaBieuDo, 1, 0);

            chartLuotKham = new Chart
            {
                BackColor = Color.White, Dock = DockStyle.Fill, Name = "chartLuotKham", TabStop = false
            };
            ((System.ComponentModel.ISupportInitialize)(chartLuotKham)).BeginInit();
            var chartArea = new ChartArea("BieuDo");
            chartArea.AxisX.Interval = 1;
            chartArea.AxisX.LineColor = Color.FromArgb(224, 232, 241);
            chartArea.AxisX.MajorGrid.Enabled = false;
            chartArea.AxisX.MajorTickMark.Enabled = false;
            chartArea.AxisX.LabelStyle.Font = new Font("Segoe UI", 9F);
            chartArea.AxisX.LabelStyle.ForeColor = Color.FromArgb(77, 99, 122);
            chartArea.AxisY.Minimum = 0;
            chartArea.AxisY.LineColor = Color.FromArgb(224, 232, 241);
            chartArea.AxisY.MajorTickMark.Enabled = false;
            chartArea.AxisY.LabelStyle.Font = new Font("Segoe UI", 9F);
            chartArea.AxisY.LabelStyle.ForeColor = Color.FromArgb(77, 99, 122);
            chartArea.AxisY.LabelStyle.Format = "0";
            chartArea.AxisY.MajorGrid.LineColor = Color.FromArgb(224, 232, 241);
            chartArea.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dash;
            chartLuotKham.ChartAreas.Add(chartArea);
            var series = new Series("LuotKham")
            {
                ChartArea = "BieuDo", ChartType = SeriesChartType.Column,
                Color = Color.FromArgb(23, 159, 146), CustomProperties = "PointWidth=0.51"
            };
            chartLuotKham.Series.Add(series);
            ((System.ComponentModel.ISupportInitialize)(chartLuotKham)).EndInit();

            pnlBieuDoTrong = GiaoDienLichLamViec.MotCot();
            pnlBieuDoTrong.RowCount = 4;
            pnlBieuDoTrong.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlBieuDoTrong.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            pnlBieuDoTrong.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            pnlBieuDoTrong.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlBieuDoTrong.BackColor = UITheme.Surface;
            pnlBieuDoTrong.Margin = new Padding(0);
            pnlBieuDoTrong.Padding = new Padding(12, 0, 12, 0);
            pnlBieuDoTrong.Visible = false;
            iconBieuDoTrong = new ModernIconBadge
            {
                Icon = UIIcon.Report, Anchor = AnchorStyles.None, Size = new Size(44, 44),
                Margin = new Padding(0), BackColor = UITheme.Surface
            };
            lblTrangThaiBieuDo = new Label
            {
                Dock = DockStyle.Fill, ForeColor = Color.FromArgb(77, 99, 122), TextAlign = ContentAlignment.MiddleCenter,
                UseMnemonic = false, BackColor = UITheme.Surface, Margin = new Padding(0)
            };
            pnlBieuDoTrong.Controls.Add(iconBieuDoTrong, 0, 1);
            pnlBieuDoTrong.Controls.Add(lblTrangThaiBieuDo, 0, 2);
            grpBieuDo.Controls.Add(chartLuotKham);
            grpBieuDo.Controls.Add(pnlBieuDoTrong);
            grpBieuDo.Controls.Add(dauBieuDo);

            boCucDashboard.Controls.Add(thanhCongCu, 0, 0);
            boCucDashboard.Controls.Add(khuThe, 0, 1);
            boCucDashboard.Controls.Add(grpLichHen, 0, 2);
            boCucDashboard.Controls.Add(grpBieuDo, 0, 3);
            pnlCuon.Controls.Add(boCucDashboard);
            Controls.Add(pnlCuon);
            ResumeLayout(false);
        }

        private static ModernStatCard TaoThe(string tieuDe, UIIcon icon, string name)
        {
            return new ModernStatCard
            {
                Dock = DockStyle.Top, Height = 124, Title = tieuDe, Icon = icon, Name = name,
                Margin = new Padding(4, 0, 4, 10), TabStop = false
            };
        }

        private ModernDataGridView TaoBangLichHen()
        {
            var bang = new ModernDataGridView
            {
                AccessibleName = "Danh sách lịch khám hôm nay", Dock = DockStyle.Fill, ReadOnly = true,
                MultiSelect = false, RowHeadersVisible = false, AutoGenerateColumns = false,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false, AllowUserToResizeRows = false,
                EnableHeadersVisualStyles = false, BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                BackgroundColor = UITheme.Surface,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, GridColor = UITheme.Line,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 42, RowTemplate = { Height = 46 }, ShowCellToolTips = true,
                Name = "dgvLichHen"
            };
            bang.ColumnHeadersDefaultCellStyle.BackColor = bang.ColumnHeadersDefaultCellStyle.SelectionBackColor =
                UITheme.Background;
            bang.ColumnHeadersDefaultCellStyle.ForeColor = bang.ColumnHeadersDefaultCellStyle.SelectionForeColor =
                UITheme.Navy;
            bang.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            bang.ColumnHeadersDefaultCellStyle.Padding = new Padding(9, 0, 9, 0);
            bang.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            bang.DefaultCellStyle.BackColor = UITheme.Surface;
            bang.DefaultCellStyle.ForeColor = UITheme.Text;
            bang.DefaultCellStyle.SelectionBackColor = Color.FromArgb(221, 247, 240);
            bang.DefaultCellStyle.SelectionForeColor = UITheme.Navy;
            bang.DefaultCellStyle.Padding = new Padding(9, 0, 9, 0);
            bang.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            bang.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 250, 253);

            colGio = TaoCot("Giờ khám", nameof(LichKhamBacSiDTO.GioKham), 90F);
            colGio.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colGio.Width = 90;
            colGio.MinimumWidth = 84;

            colBenhNhan = TaoCot("Bệnh nhân", nameof(LichKhamBacSiDTO.TenBenhNhan), 100F);
            colBenhNhan.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colBenhNhan.MinimumWidth = 64;

            colSoDienThoai = TaoCot("Số điện thoại", nameof(LichKhamBacSiDTO.SoDienThoaiBenhNhan), 100F);
            colSoDienThoai.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colSoDienThoai.Width = 104;
            colSoDienThoai.MinimumWidth = 96;

            colLyDo = TaoCot("Lý do khám", nameof(LichKhamBacSiDTO.LyDoKham), 115F);
            colLyDo.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colLyDo.DefaultCellStyle.ForeColor = UITheme.Muted;
            colLyDo.MinimumWidth = 72;

            colTrangThai = TaoCot("Trạng thái", nameof(LichKhamBacSiDTO.TrangThai), 110F);
            colTrangThai.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colTrangThai.Width = 114;
            colTrangThai.MinimumWidth = 110;

            colChiTiet = new DataGridViewButtonColumn
            {
                HeaderText = "Thao tác", Text = "Chi tiết", UseColumnTextForButtonValue = true,
                FlatStyle = FlatStyle.Flat, SortMode = DataGridViewColumnSortMode.NotSortable,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None, Width = 80, MinimumWidth = 76,
                Resizable = DataGridViewTriState.False, Name = "colChiTiet"
            };
            bang.Columns.AddRange(colGio, colBenhNhan, colSoDienThoai, colLyDo, colTrangThai, colChiTiet);

            bang.CellContentClick += Bang_CellContentClick;
            bang.CellFormatting += Bang_CellFormatting;
            bang.CellPainting += Bang_CellPainting;
            bang.CellToolTipTextNeeded += Bang_CellToolTipTextNeeded;
            bang.CellMouseEnter += (sender, e) =>
            {
                if (e.ColumnIndex == colChiTiet.Index)
                {
                    DatHover(e.RowIndex);
                }
            };
            bang.CellMouseLeave += (sender, e) =>
            {
                if (e.ColumnIndex == colChiTiet.Index && e.RowIndex == dongHover)
                {
                    DatHover(-1);
                }
            };
            bang.Scroll += (sender, e) => DatHover(-1);
            return bang;
        }

        private static DataGridViewTextBoxColumn TaoCot(string ten, string truong, float fillWeight)
        {
            return new DataGridViewTextBoxColumn
            {
                HeaderText = ten, DataPropertyName = truong, SortMode = DataGridViewColumnSortMode.NotSortable,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None, FillWeight = fillWeight, ReadOnly = true
            };
        }
    }
}
