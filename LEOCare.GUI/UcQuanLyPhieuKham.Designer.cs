using System.Drawing;
using System.Windows.Forms;
using LEOCare.Models;

namespace LEOCare.GUI
{
    partial class UcQuanLyPhieuKham
    {
        private Panel pnlTrang;
        private TableLayoutPanel boCuc;
        private ModernSurface theThongKe;
        private TableLayoutPanel bangThe;
        private OKpiPhieuKham[] cacThe;
        private ModernSurface theDanhSach;
        private TableLayoutPanel noiDung;
        private TableLayoutPanel dau;
        private Label lblTieuDe;
        private Panel khungLoc;
        private TableLayoutPanel bangLoc;
        private Label lblLocTuKhoa;
        private Label lblLocBacSi;
        private Label lblLocNgay;
        private ModernTextField txtTuKhoa;
        private OLuaChonLichHen cboBacSi;
        private ModernTextField txtNgay;
        private FlowLayoutPanel thanhLoc;
        private ModernButton btnTim;
        private ModernButton btnLamMoi;
        private Label lblTrangThai;
        private Label lblRong;
        private TableLayoutPanel pnlRong;
        private ModernIconBadge iconRong;
        private ModernDataGridView bangPhieuKham;
        private DataGridViewTextBoxColumn colMaPhieu;
        private DataGridViewTextBoxColumn colMaLichHen;
        private DataGridViewTextBoxColumn colNgay;
        private DataGridViewTextBoxColumn colBenhNhan;
        private DataGridViewTextBoxColumn colBacSi;
        private DataGridViewTextBoxColumn colChanDoan;
        private DataGridViewButtonColumn colChiTiet;

        private void InitializeComponent()
        {
            SuspendLayout();
            Font = new Font("Segoe UI", 9F);
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = UITheme.Background;
            ForeColor = UITheme.Text;
            Name = "UcQuanLyPhieuKham";
            Size = new Size(920, 640);

            pnlTrang = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Margin = new Padding(0) };
            boCuc = GiaoDienLichLamViec.MotCot();
            boCuc.Dock = DockStyle.Top;
            boCuc.Height = 640;
            boCuc.Padding = new Padding(18);
            boCuc.RowCount = 2;
            boCuc.RowStyles.Add(new RowStyle(SizeType.Absolute, 92F));
            boCuc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // Dải thống kê gọn: 3 chỉ số trên nền trắng, chỉ nhấn nhẹ chỉ số hôm nay.
            theThongKe = new ModernSurface
            {
                Dock = DockStyle.Fill, BackColor = UITheme.Background, Margin = new Padding(0, 0, 0, 14),
                Padding = new Padding(6)
            };
            bangThe = new TableLayoutPanel { Dock = DockStyle.Fill, Margin = new Padding(0), BackColor = UITheme.Surface };
            cacThe = new[]
            {
                TaoThe("Tổng số phiếu", false),
                TaoThe("Phiếu hôm nay", true),
                TaoThe("Phiếu trong tháng", false)
            };
            theThongKe.Controls.Add(bangThe);
            boCuc.Controls.Add(theThongKe, 0, 0);

            theDanhSach = new ModernSurface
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

            dau = GiaoDienLichLamViec.MotCot();
            dau.RowCount = 1;
            dau.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            lblTieuDe = GiaoDienLichLamViec.Nhan("Danh sách phiếu khám");
            lblTieuDe.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTieuDe.ForeColor = UITheme.Navy;
            dau.Controls.Add(lblTieuDe, 0, 0);
            noiDung.Controls.Add(dau, 0, 0);

            // Bộ lọc: từ khóa (bệnh nhân/bác sĩ), bác sĩ, ngày khám và nhóm nút thao tác.
            khungLoc = new Panel
            {
                Dock = DockStyle.Fill, BackColor = UITheme.Background, Margin = new Padding(0, 0, 0, 6),
                Padding = new Padding(14, 8, 14, 8)
            };
            bangLoc = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, Margin = new Padding(0), ColumnCount = 4, RowCount = 2, BackColor = UITheme.Background
            };
            bangLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
            bangLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 21F));
            bangLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            bangLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 31F));
            bangLoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 18F));
            bangLoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));

            lblLocTuKhoa = TaoNhanLoc("Từ khóa");
            lblLocBacSi = TaoNhanLoc("Bác sĩ");
            lblLocNgay = TaoNhanLoc("Ngày khám");
            txtTuKhoa = new ModernTextField
            {
                AccessibleName = "Tìm theo tên bệnh nhân hoặc bác sĩ",
                PlaceholderText = "Tên bệnh nhân hoặc bác sĩ…", Icon = UIIcon.Search,
                Dock = DockStyle.Fill, Margin = new Padding(0, 0, 14, 0)
            };
            cboBacSi = TaoBoLoc("Lọc theo bác sĩ");
            cboBacSi.Format += (sender, e) =>
            {
                if (e.ListItem is BacSiLocPhieuKhamDTO bacSi)
                {
                    e.Value = GiaoDienPhieuKham.MoTaBacSi(bacSi);
                }
            };
            txtNgay = new ModernTextField
            {
                AccessibleName = "Ngày khám (dd/MM/yyyy)", PlaceholderText = "dd/MM/yyyy",
                Dock = DockStyle.Fill, Margin = new Padding(0, 0, 14, 0), MaxLength = 10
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
            bangLoc.Controls.Add(lblLocBacSi, 1, 0);
            bangLoc.Controls.Add(cboBacSi, 1, 1);
            bangLoc.Controls.Add(lblLocNgay, 2, 0);
            bangLoc.Controls.Add(txtNgay, 2, 1);
            bangLoc.Controls.Add(thanhLoc, 3, 1);
            khungLoc.Controls.Add(bangLoc);
            noiDung.Controls.Add(khungLoc, 0, 1);

            lblTrangThai = GiaoDienLichLamViec.Nhan("");
            lblTrangThai.AutoEllipsis = true;
            noiDung.Controls.Add(lblTrangThai, 0, 2);

            var pnlDanhSach = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0) };
            bangPhieuKham = TaoBangPhieuKham();
            pnlRong = GiaoDienLichLamViec.MotCot();
            pnlRong.RowCount = 4;
            pnlRong.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlRong.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            pnlRong.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            pnlRong.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            iconRong = new ModernIconBadge
            {
                Icon = UIIcon.MedicalRecord, Anchor = AnchorStyles.None, BackColor = UITheme.Surface,
                Size = new Size(40, 40), Margin = new Padding(0)
            };
            lblRong = GiaoDienLichLamViec.Nhan("");
            lblRong.Dock = DockStyle.Fill;
            lblRong.TextAlign = ContentAlignment.MiddleCenter;
            pnlRong.Controls.Add(iconRong, 0, 1);
            pnlRong.Controls.Add(lblRong, 0, 2);
            pnlRong.Visible = false;
            pnlDanhSach.Controls.Add(bangPhieuKham);
            pnlDanhSach.Controls.Add(pnlRong);
            noiDung.Controls.Add(pnlDanhSach, 0, 3);

            theDanhSach.Controls.Add(noiDung);
            boCuc.Controls.Add(theDanhSach, 0, 1);
            pnlTrang.Controls.Add(boCuc);
            Controls.Add(pnlTrang);
            DatTheThongKe(3);
            soCotThe = 3;

            pnlTrang.SizeChanged += (sender, e) => SapXepTrang();
            txtTuKhoa.KeyDown += TuKhoa_KeyDown;
            txtNgay.KeyDown += TuKhoa_KeyDown;
            cboBacSi.SelectionChangeCommitted += Loc_SelectionChangeCommitted;
            btnTim.Click += Tim_Click;
            btnLamMoi.Click += LamMoi_Click;
            bangPhieuKham.CellContentClick += Bang_CellContentClick;
            bangPhieuKham.CellFormatting += Bang_CellFormatting;
            bangPhieuKham.CellPainting += Bang_CellPainting;
            bangPhieuKham.CellToolTipTextNeeded += Bang_CellToolTipTextNeeded;
            bangPhieuKham.CellMouseEnter += (sender, e) =>
            {
                if (e.ColumnIndex == colChiTiet.Index)
                {
                    DatHover(e.RowIndex);
                }
            };
            bangPhieuKham.CellMouseLeave += (sender, e) =>
            {
                if (e.ColumnIndex == colChiTiet.Index && e.RowIndex == dongHover)
                {
                    DatHover(-1);
                }
            };
            bangPhieuKham.Scroll += (sender, e) => DatHover(-1);
            ResumeLayout(false);
        }

        private static OKpiPhieuKham TaoThe(string ten, bool nhanManh)
        {
            return new OKpiPhieuKham
            {
                TieuDe = ten, NhanManh = nhanManh, Dock = DockStyle.Fill, BackColor = UITheme.Surface, Margin = new Padding(0)
            };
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

        private static OLuaChonLichHen TaoBoLoc(string ten)
        {
            return new OLuaChonLichHen
            {
                AccessibleName = ten, Dock = DockStyle.Top, Margin = new Padding(0, 2, 14, 0)
            };
        }

        private ModernDataGridView TaoBangPhieuKham()
        {
            var bang = new ModernDataGridView
            {
                AccessibleName = "Danh sách phiếu khám", Dock = DockStyle.Fill, ReadOnly = true, MultiSelect = false,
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

            colMaPhieu = TaoCot("Mã phiếu", nameof(PhieuKhamDTO.MaPhieuKham));
            colMaPhieu.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colMaPhieu.DefaultCellStyle.ForeColor = UITheme.Muted;
            colMaLichHen = TaoCot("Mã lịch hẹn", nameof(PhieuKhamDTO.MaLichHen));
            colMaLichHen.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colMaLichHen.DefaultCellStyle.ForeColor = UITheme.Muted;
            colNgay = TaoCot("Ngày khám", nameof(PhieuKhamDTO.NgayKham));
            colBenhNhan = TaoCot("Bệnh nhân", nameof(PhieuKhamDTO.TenBenhNhan));
            colBenhNhan.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colBenhNhan.FillWeight = 100F;
            colBenhNhan.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            colBacSi = TaoCot("Bác sĩ", nameof(PhieuKhamDTO.TenBacSi));
            colBacSi.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colBacSi.FillWeight = 105F;
            colBacSi.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            colChanDoan = TaoCot("Chẩn đoán", nameof(PhieuKhamDTO.ChanDoan));
            colChanDoan.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colChanDoan.FillWeight = 130F;
            colChanDoan.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            colChanDoan.DefaultCellStyle.ForeColor = UITheme.Muted;
            colChiTiet = new DataGridViewButtonColumn
            {
                HeaderText = "Thao tác", Text = "Chi tiết", UseColumnTextForButtonValue = true,
                FlatStyle = FlatStyle.Flat, SortMode = DataGridViewColumnSortMode.NotSortable,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None, Resizable = DataGridViewTriState.False
            };
            bang.Columns.AddRange(colMaPhieu, colMaLichHen, colNgay, colBenhNhan, colBacSi, colChanDoan, colChiTiet);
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
