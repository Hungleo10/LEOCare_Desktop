using System.Drawing;
using System.Windows.Forms;
using LEOCare.Models;

namespace LEOCare.GUI
{
    partial class UcLichKhamCuaToi
    {
        private Panel pnlTrang;
        private TableLayoutPanel boCuc;
        private ModernSurface theNoiDung;
        private TableLayoutPanel noiDung;
        private TableLayoutPanel dau;
        private Label lblTieuDe;
        private Label lblBacSi;
        private Panel khungLoc;
        private TableLayoutPanel bangLoc;
        private Label lblLocTuKhoa;
        private Label lblLocNgay;
        private Label lblLocTrangThai;
        private ModernTextField txtTuKhoa;
        private ModernTextField txtNgay;
        private OLuaChonLichHen cboTrangThai;
        private FlowLayoutPanel thanhLoc;
        private ModernButton btnTim;
        private ModernButton btnLamMoi;
        private Label lblTrangThai;
        private Label lblRong;
        private TableLayoutPanel pnlRong;
        private ModernIconBadge iconRong;
        private ModernDataGridView bangLichKham;
        private DataGridViewTextBoxColumn colNgay;
        private DataGridViewTextBoxColumn colGio;
        private DataGridViewTextBoxColumn colBenhNhan;
        private DataGridViewTextBoxColumn colLyDo;
        private DataGridViewTextBoxColumn colTrangThai;
        private DataGridViewButtonColumn colBatDau;
        private DataGridViewButtonColumn colChiTiet;

        private void InitializeComponent()
        {
            SuspendLayout();
            Font = new Font("Segoe UI", 9F);
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = UITheme.Background;
            ForeColor = UITheme.Text;
            Name = "UcLichKhamCuaToi";
            Size = new Size(920, 640);

            pnlTrang = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Margin = new Padding(0) };
            boCuc = GiaoDienLichLamViec.MotCot();
            boCuc.Dock = DockStyle.Top;
            boCuc.Padding = new Padding(18);
            boCuc.RowCount = 1;
            boCuc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            theNoiDung = new ModernSurface
            {
                Dock = DockStyle.Fill, BackColor = UITheme.Background, Margin = new Padding(0), Padding = new Padding(16)
            };
            noiDung = GiaoDienLichLamViec.MotCot();
            noiDung.BackColor = UITheme.Surface;
            noiDung.RowCount = 4;
            noiDung.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            noiDung.RowStyles.Add(new RowStyle(SizeType.Absolute, 86F));
            noiDung.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            noiDung.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            dau = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = new Padding(0), BackColor = UITheme.Surface
            };
            dau.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            dau.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            dau.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            lblTieuDe = GiaoDienLichLamViec.Nhan("Danh sách lịch khám");
            lblTieuDe.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTieuDe.ForeColor = UITheme.Navy;
            lblBacSi = new Label
            {
                AutoSize = true, Anchor = AnchorStyles.Right, UseMnemonic = false, TextAlign = ContentAlignment.MiddleRight,
                ForeColor = UITheme.Muted, BackColor = UITheme.Surface, Margin = new Padding(12, 0, 0, 0), Text = ""
            };
            dau.Controls.Add(lblTieuDe, 0, 0);
            dau.Controls.Add(lblBacSi, 1, 0);
            noiDung.Controls.Add(dau, 0, 0);

            khungLoc = new Panel
            {
                Dock = DockStyle.Fill, BackColor = UITheme.Background, Margin = new Padding(0, 0, 0, 6),
                Padding = new Padding(14, 8, 14, 8)
            };
            bangLoc = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, Margin = new Padding(0), ColumnCount = 4, RowCount = 2, BackColor = UITheme.Background
            };
            bangLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            bangLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            bangLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
            bangLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 29F));
            bangLoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 18F));
            bangLoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            lblLocTuKhoa = TaoNhanLoc("Tên bệnh nhân");
            lblLocNgay = TaoNhanLoc("Ngày khám");
            lblLocTrangThai = TaoNhanLoc("Trạng thái");
            txtTuKhoa = new ModernTextField
            {
                AccessibleName = "Tìm theo tên bệnh nhân",
                PlaceholderText = "Nhập tên bệnh nhân…", Icon = UIIcon.Search,
                Dock = DockStyle.Fill, Margin = new Padding(0, 0, 14, 0)
            };
            txtNgay = new ModernTextField
            {
                AccessibleName = "Ngày khám (dd/MM/yyyy)", PlaceholderText = "dd/MM/yyyy",
                Dock = DockStyle.Fill, Margin = new Padding(0, 0, 14, 0), MaxLength = 10
            };
            cboTrangThai = new OLuaChonLichHen
            {
                AccessibleName = "Lọc theo trạng thái lịch hẹn", Dock = DockStyle.Top, Margin = new Padding(0, 2, 14, 0)
            };
            btnTim = GiaoDienLichLamViec.Nut("Tìm", UIIcon.Search);
            btnLamMoi = GiaoDienLichLamViec.Nut("Làm mới", UIIcon.Refresh);
            thanhLoc = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, WrapContents = false,
                Margin = new Padding(0, 2, 0, 0), BackColor = UITheme.Background
            };
            btnLamMoi.Margin = new Padding(8, 0, 0, 0);
            btnTim.Margin = new Padding(0);
            thanhLoc.Controls.Add(btnLamMoi);
            thanhLoc.Controls.Add(btnTim);

            bangLoc.Controls.Add(lblLocTuKhoa, 0, 0);
            bangLoc.Controls.Add(txtTuKhoa, 0, 1);
            bangLoc.Controls.Add(lblLocNgay, 1, 0);
            bangLoc.Controls.Add(txtNgay, 1, 1);
            bangLoc.Controls.Add(lblLocTrangThai, 2, 0);
            bangLoc.Controls.Add(cboTrangThai, 2, 1);
            bangLoc.Controls.Add(thanhLoc, 3, 1);
            khungLoc.Controls.Add(bangLoc);
            noiDung.Controls.Add(khungLoc, 0, 1);

            lblTrangThai = GiaoDienLichLamViec.Nhan("");
            lblTrangThai.AutoEllipsis = true;
            noiDung.Controls.Add(lblTrangThai, 0, 2);

            var pnlDanhSach = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0) };
            bangLichKham = TaoBangLichKham();
            pnlRong = GiaoDienLichLamViec.MotCot();
            pnlRong.RowCount = 4;
            pnlRong.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlRong.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            pnlRong.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            pnlRong.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            iconRong = new ModernIconBadge
            {
                Icon = UIIcon.Appointment, Anchor = AnchorStyles.None, BackColor = UITheme.Surface,
                Size = new Size(40, 40), Margin = new Padding(0)
            };
            lblRong = GiaoDienLichLamViec.Nhan("");
            lblRong.Dock = DockStyle.Fill;
            lblRong.TextAlign = ContentAlignment.MiddleCenter;
            pnlRong.Controls.Add(iconRong, 0, 1);
            pnlRong.Controls.Add(lblRong, 0, 2);
            pnlRong.Visible = false;
            pnlDanhSach.Controls.Add(bangLichKham);
            pnlDanhSach.Controls.Add(pnlRong);
            noiDung.Controls.Add(pnlDanhSach, 0, 3);

            theNoiDung.Controls.Add(noiDung);
            boCuc.Controls.Add(theNoiDung, 0, 0);
            pnlTrang.Controls.Add(boCuc);
            Controls.Add(pnlTrang);

            pnlTrang.SizeChanged += (sender, e) => SapXepTrang();
            txtTuKhoa.KeyDown += TuKhoa_KeyDown;
            txtNgay.KeyDown += TuKhoa_KeyDown;
            cboTrangThai.SelectionChangeCommitted += Loc_SelectionChangeCommitted;
            btnTim.Click += Tim_Click;
            btnLamMoi.Click += LamMoi_Click;
            bangLichKham.CellContentClick += Bang_CellContentClick;
            bangLichKham.CellFormatting += Bang_CellFormatting;
            bangLichKham.CellPainting += Bang_CellPainting;
            bangLichKham.CellToolTipTextNeeded += Bang_CellToolTipTextNeeded;
            bangLichKham.CellMouseEnter += (sender, e) =>
            {
                if (e.ColumnIndex == colBatDau.Index || e.ColumnIndex == colChiTiet.Index)
                {
                    DatHover(e.RowIndex);
                }
            };
            bangLichKham.CellMouseLeave += (sender, e) =>
            {
                if ((e.ColumnIndex == colBatDau.Index || e.ColumnIndex == colChiTiet.Index) && e.RowIndex == dongHover)
                {
                    DatHover(-1);
                }
            };
            bangLichKham.Scroll += (sender, e) => DatHover(-1);
            ResumeLayout(false);
        }

        private static Label TaoNhanLoc(string chu)
        {
            return new Label
            {
                Text = chu, UseMnemonic = false, ForeColor = UITheme.Muted, BackColor = UITheme.Background,
                Font = new Font("Segoe UI", 8.25F, FontStyle.Bold), Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.BottomLeft, Margin = new Padding(0, 0, 14, 2), AutoEllipsis = true
            };
        }

        private ModernDataGridView TaoBangLichKham()
        {
            var bang = new ModernDataGridView
            {
                AccessibleName = "Danh sách lịch khám của tôi", Dock = DockStyle.Fill, ReadOnly = true, MultiSelect = false,
                RowHeadersVisible = false, AutoGenerateColumns = false, AllowUserToAddRows = false,
                AllowUserToDeleteRows = false, AllowUserToResizeRows = false, EnableHeadersVisualStyles = false,
                BorderStyle = BorderStyle.None, CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None, BackgroundColor = UITheme.Surface,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, GridColor = UITheme.Line,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ShowCellToolTips = true
            };
            bang.ColumnHeadersDefaultCellStyle.BackColor = bang.ColumnHeadersDefaultCellStyle.SelectionBackColor = UITheme.Background;
            bang.ColumnHeadersDefaultCellStyle.ForeColor = bang.ColumnHeadersDefaultCellStyle.SelectionForeColor = UITheme.Navy;
            bang.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            bang.DefaultCellStyle.BackColor = UITheme.Surface;
            bang.DefaultCellStyle.SelectionBackColor = UITheme.NeutralButtonHover;
            bang.DefaultCellStyle.SelectionForeColor = UITheme.Navy;
            bang.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            bang.AlternatingRowsDefaultCellStyle.BackColor = UITheme.Surface;
            bang.RowTemplate.Height = UITheme.Scale(54, 96);

            colNgay = TaoCot("Ngày khám", nameof(LichKhamBacSiDTO.NgayKham));
            colGio = TaoCot("Giờ khám", nameof(LichKhamBacSiDTO.GioKham));
            colBenhNhan = TaoCot("Bệnh nhân", nameof(LichKhamBacSiDTO.TenBenhNhan));
            colBenhNhan.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colBenhNhan.FillWeight = 100F;
            colBenhNhan.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            colLyDo = TaoCot("Lý do khám", nameof(LichKhamBacSiDTO.LyDoKham));
            colLyDo.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colLyDo.FillWeight = 115F;
            colLyDo.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            colLyDo.DefaultCellStyle.ForeColor = UITheme.Muted;
            colTrangThai = TaoCot("Trạng thái", nameof(LichKhamBacSiDTO.TrangThai));
            colBatDau = new DataGridViewButtonColumn
            {
                HeaderText = "Thao tác nhanh", Text = "Bắt đầu khám", UseColumnTextForButtonValue = false,
                FlatStyle = FlatStyle.Flat, SortMode = DataGridViewColumnSortMode.NotSortable,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None, Resizable = DataGridViewTriState.False,
                Name = "colBatDau"
            };
            colChiTiet = new DataGridViewButtonColumn
            {
                HeaderText = "Thao tác", Text = "Chi tiết", UseColumnTextForButtonValue = true,
                FlatStyle = FlatStyle.Flat, SortMode = DataGridViewColumnSortMode.NotSortable,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None, Resizable = DataGridViewTriState.False
            };
            bang.Columns.AddRange(colNgay, colGio, colBenhNhan, colLyDo, colTrangThai, colBatDau, colChiTiet);
            return bang;
        }

        private static DataGridViewTextBoxColumn TaoCot(string ten, string truong)
        {
            return new DataGridViewTextBoxColumn
            {
                HeaderText = ten, DataPropertyName = truong, SortMode = DataGridViewColumnSortMode.NotSortable,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None
            };
        }
    }
}
