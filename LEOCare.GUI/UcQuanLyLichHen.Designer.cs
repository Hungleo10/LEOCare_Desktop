using System.Drawing;
using System.Windows.Forms;
using LEOCare.Models;

namespace LEOCare.GUI
{
    partial class UcQuanLyLichHen
    {
        private Panel pnlTrang;
        private TableLayoutPanel boCuc;
        private ModernSurface theThongKe;
        private TableLayoutPanel bangThe;
        private OKpiLichHen[] cacThe;
        private ModernSurface theDanhSach;
        private TableLayoutPanel noiDung;
        private TableLayoutPanel dau;
        private Label lblTieuDe;
        private Panel khungLoc;
        private TableLayoutPanel bangLoc;
        private Label lblLocTuKhoa;
        private Label lblLocBacSi;
        private Label lblLocTrangThai;
        private Label lblLocTuNgay;
        private Label lblLocDenNgay;
        private ModernTextField txtTuKhoa;
        private ModernTextField txtTuNgay;
        private ModernTextField txtDenNgay;
        private OLuaChonLichHen cboBacSi;
        private OLuaChonLichHen cboTrangThai;
        private FlowLayoutPanel thanhLoc;
        private FlowLayoutPanel thanhNut;
        private ModernButton btnTim;
        private ModernButton btnLamMoi;
        private ModernButton btnThem;
        private ModernButton btnSua;
        private ModernButton btnHuyLich;
        private Label lblTrangThai;
        private Label lblRong;
        private TableLayoutPanel pnlRong;
        private ModernIconBadge iconRong;
        private ModernDataGridView bangLichHen;
        private DataGridViewTextBoxColumn colMa;
        private DataGridViewTextBoxColumn colNgay;
        private DataGridViewTextBoxColumn colGio;
        private DataGridViewTextBoxColumn colBenhNhan;
        private DataGridViewTextBoxColumn colBacSi;
        private DataGridViewTextBoxColumn colLyDo;
        private DataGridViewTextBoxColumn colTrangThai;
        private DataGridViewButtonColumn colChiTiet;

        private void InitializeComponent()
        {
            SuspendLayout();
            Font = new Font("Segoe UI", 9F);
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = UITheme.Background;
            ForeColor = UITheme.Text;
            Name = "UcQuanLyLichHen";
            Size = new Size(920, 640);

            pnlTrang = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Margin = new Padding(0) };
            boCuc = GiaoDienLichLamViec.MotCot();
            boCuc.Dock = DockStyle.Top;
            boCuc.Height = 640;
            boCuc.Padding = new Padding(18);
            boCuc.RowCount = 2;
            boCuc.RowStyles.Add(new RowStyle(SizeType.Absolute, 92F));
            boCuc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // Thanh tổng quan gọn: 5 chỉ số trên một dải trắng, không icon, không màu nền.
            theThongKe = new ModernSurface
            {
                Dock = DockStyle.Fill, BackColor = UITheme.Background, Margin = new Padding(0, 0, 0, 14),
                Padding = new Padding(6)
            };
            bangThe = new TableLayoutPanel { Dock = DockStyle.Fill, Margin = new Padding(0), BackColor = UITheme.Surface };
            cacThe = new[]
            {
                TaoThe("Tổng lịch hẹn", false),
                TaoThe("Chờ xác nhận", true),
                TaoThe("Đã xác nhận", false),
                TaoThe("Hoàn thành", false),
                TaoThe("Đã hủy", false)
            };
            theThongKe.Controls.Add(bangThe);
            boCuc.Controls.Add(theThongKe, 0, 0);

            theDanhSach = new ModernSurface
            {
                Dock = DockStyle.Fill, BackColor = UITheme.Background, Margin = new Padding(0), Padding = new Padding(16)
            };
            noiDung = GiaoDienLichLamViec.MotCot();
            noiDung.BackColor = UITheme.Surface;
            noiDung.RowCount = 5;
            noiDung.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            noiDung.RowStyles.Add(new RowStyle(SizeType.Absolute, 140F));
            noiDung.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            noiDung.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            noiDung.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            dau = GiaoDienLichLamViec.MotCot();
            dau.RowCount = 1;
            dau.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            lblTieuDe = GiaoDienLichLamViec.Nhan("Danh sách lịch hẹn");
            lblTieuDe.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTieuDe.ForeColor = UITheme.Navy;
            dau.Controls.Add(lblTieuDe, 0, 0);
            noiDung.Controls.Add(dau, 0, 0);

            // Khu vực tìm kiếm và bộ lọc: một khối thống nhất, nhãn nhỏ phía trên từng trường.
            khungLoc = new Panel
            {
                Dock = DockStyle.Fill, BackColor = UITheme.Background, Margin = new Padding(0, 0, 0, 6),
                Padding = new Padding(14, 8, 14, 8)
            };
            bangLoc = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, Margin = new Padding(0), ColumnCount = 4, RowCount = 4, BackColor = UITheme.Background
            };
            bangLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            bangLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
            bangLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24F));
            bangLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24F));
            for (int i = 0; i < 2; i++)
            {
                bangLoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
                bangLoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            }

            lblLocTuKhoa = TaoNhanLoc("Từ khóa");
            lblLocBacSi = TaoNhanLoc("Bác sĩ");
            lblLocTrangThai = TaoNhanLoc("Trạng thái");
            lblLocTuNgay = TaoNhanLoc("Từ ngày");
            lblLocDenNgay = TaoNhanLoc("Đến ngày");
            txtTuKhoa = new ModernTextField
            {
                AccessibleName = "Tìm theo tên bệnh nhân, số điện thoại hoặc tên bác sĩ",
                PlaceholderText = "Tên bệnh nhân, số điện thoại hoặc bác sĩ…", Icon = UIIcon.Search,
                Dock = DockStyle.Fill, Margin = new Padding(0, 0, 14, 0)
            };
            txtTuNgay = new ModernTextField
            {
                AccessibleName = "Từ ngày (dd/MM/yyyy)", PlaceholderText = "dd/MM/yyyy",
                Dock = DockStyle.Fill, Margin = new Padding(0, 0, 14, 0), MaxLength = 10
            };
            txtDenNgay = new ModernTextField
            {
                AccessibleName = "Đến ngày (dd/MM/yyyy)", PlaceholderText = "dd/MM/yyyy",
                Dock = DockStyle.Fill, Margin = new Padding(0, 0, 14, 0), MaxLength = 10
            };
            cboBacSi = TaoBoLoc("Lọc theo bác sĩ");
            cboBacSi.Format += (sender, e) =>
            {
                if (e.ListItem is BacSiChonLichHenDTO bacSi)
                {
                    e.Value = GiaoDienLichHen.MoTaBacSi(bacSi);
                }
            };
            cboTrangThai = TaoBoLoc("Lọc theo trạng thái lịch hẹn");
            btnTim = GiaoDienLichLamViec.Nut("Tìm", UIIcon.Search);
            btnLamMoi = GiaoDienLichLamViec.Nut("Làm mới", UIIcon.Refresh);
            thanhLoc = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, WrapContents = false,
                Margin = new Padding(0, 1, 0, 0), BackColor = UITheme.Background
            };
            btnLamMoi.Margin = new Padding(8, 0, 0, 0);
            btnTim.Margin = new Padding(0);
            thanhLoc.Controls.Add(btnLamMoi);
            thanhLoc.Controls.Add(btnTim);

            bangLoc.Controls.Add(lblLocTuKhoa, 0, 0);
            bangLoc.Controls.Add(txtTuKhoa, 0, 1);
            bangLoc.SetColumnSpan(lblLocTuKhoa, 2);
            bangLoc.SetColumnSpan(txtTuKhoa, 2);
            bangLoc.Controls.Add(lblLocBacSi, 2, 0);
            bangLoc.Controls.Add(cboBacSi, 2, 1);
            bangLoc.Controls.Add(lblLocTrangThai, 3, 0);
            bangLoc.Controls.Add(cboTrangThai, 3, 1);
            bangLoc.Controls.Add(lblLocTuNgay, 0, 2);
            bangLoc.Controls.Add(txtTuNgay, 0, 3);
            bangLoc.Controls.Add(lblLocDenNgay, 1, 2);
            bangLoc.Controls.Add(txtDenNgay, 1, 3);
            bangLoc.Controls.Add(thanhLoc, 2, 3);
            bangLoc.SetColumnSpan(thanhLoc, 2);
            khungLoc.Controls.Add(bangLoc);
            noiDung.Controls.Add(khungLoc, 0, 1);

            // Nhóm thao tác: thêm mới (nhấn) -> chỉnh sửa / hủy lịch.
            // "Xác nhận" là hành động trực tiếp trên dòng Chờ xác nhận, không có nút đổi trạng thái chung.
            thanhNut = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill, WrapContents = true, Margin = new Padding(0, 2, 0, 2), BackColor = UITheme.Surface
            };
            btnThem = GiaoDienLichLamViec.Nut("Thêm lịch hẹn", UIIcon.Add, ModernButtonTone.Primary);
            btnSua = GiaoDienLichLamViec.Nut("Chỉnh sửa");
            btnHuyLich = GiaoDienLichLamViec.Nut("Hủy lịch");
            btnThem.Margin = new Padding(0, 0, 14, 0);
            btnSua.Margin = new Padding(0, 0, 8, 0);
            btnHuyLich.Margin = new Padding(0);
            thanhNut.Controls.AddRange(new Control[] { btnThem, btnSua, btnHuyLich });
            noiDung.Controls.Add(thanhNut, 0, 2);

            lblTrangThai = GiaoDienLichLamViec.Nhan("");
            lblTrangThai.AutoEllipsis = true;
            noiDung.Controls.Add(lblTrangThai, 0, 3);

            var pnlDanhSach = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0) };
            bangLichHen = TaoBangLichHen();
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
            pnlDanhSach.Controls.Add(bangLichHen);
            pnlDanhSach.Controls.Add(pnlRong);
            noiDung.Controls.Add(pnlDanhSach, 0, 4);

            theDanhSach.Controls.Add(noiDung);
            boCuc.Controls.Add(theDanhSach, 0, 1);
            pnlTrang.Controls.Add(boCuc);
            Controls.Add(pnlTrang);
            DatTheThongKe(5);
            soCotThe = 5;

            pnlTrang.SizeChanged += (sender, e) => SapXepTrang();
            txtTuKhoa.KeyDown += TuKhoa_KeyDown;
            txtTuNgay.KeyDown += TuKhoa_KeyDown;
            txtDenNgay.KeyDown += TuKhoa_KeyDown;
            cboBacSi.SelectionChangeCommitted += Loc_SelectionChangeCommitted;
            cboTrangThai.SelectionChangeCommitted += Loc_SelectionChangeCommitted;
            btnTim.Click += Tim_Click;
            btnLamMoi.Click += LamMoi_Click;
            btnThem.Click += Them_Click;
            btnSua.Click += Sua_Click;
            btnHuyLich.Click += HuyLich_Click;
            bangLichHen.CellFormatting += Bang_CellFormatting;
            bangLichHen.CellPainting += Bang_CellPainting;
            bangLichHen.CellContentClick += Bang_CellContentClick;
            bangLichHen.CellMouseMove += Bang_CellMouseMove;
            bangLichHen.CellToolTipTextNeeded += Bang_CellToolTipTextNeeded;
            bangLichHen.SelectionChanged += (sender, e) =>
            {
                if (ConHienThi)
                {
                    CapNhatNut();
                }
            };
            bangLichHen.CellMouseLeave += (sender, e) =>
            {
                if (e.ColumnIndex == colChiTiet.Index)
                {
                    DatHover(-1);
                }
            };
            bangLichHen.Scroll += (sender, e) => DatHover(-1);
            ResumeLayout(false);
        }

        private static OKpiLichHen TaoThe(string ten, bool nhanManh)
        {
            return new OKpiLichHen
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

        private ModernDataGridView TaoBangLichHen()
        {
            var bang = new ModernDataGridView
            {
                AccessibleName = "Danh sách lịch hẹn", Dock = DockStyle.Fill, ReadOnly = true, MultiSelect = false,
                RowHeadersVisible = false, AutoGenerateColumns = false, AllowUserToAddRows = false,
                AllowUserToDeleteRows = false, AllowUserToResizeRows = false, EnableHeadersVisualStyles = false,
                BorderStyle = BorderStyle.None, CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None, BackgroundColor = UITheme.Surface,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, GridColor = UITheme.Line,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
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

            colMa = TaoCot("Mã", nameof(LichHenHienThiDTO.MaLichHen));
            colMa.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colMa.DefaultCellStyle.ForeColor = UITheme.Muted;
            colNgay = TaoCot("Ngày khám", nameof(LichHenHienThiDTO.NgayKham));
            colGio = TaoCot("Giờ khám", nameof(LichHenHienThiDTO.GioKham));
            colBenhNhan = TaoCot("Bệnh nhân", nameof(LichHenHienThiDTO.TenBenhNhan));
            colBenhNhan.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colBenhNhan.FillWeight = 100F;
            colBenhNhan.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            colBacSi = TaoCot("Bác sĩ", nameof(LichHenHienThiDTO.TenBacSi));
            colBacSi.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colBacSi.FillWeight = 100F;
            colBacSi.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            colLyDo = TaoCot("Lý do khám", nameof(LichHenHienThiDTO.LyDoKham));
            colLyDo.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colLyDo.FillWeight = 92F;
            colLyDo.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            colLyDo.DefaultCellStyle.ForeColor = UITheme.Muted;
            colTrangThai = TaoCot("Trạng thái", nameof(LichHenHienThiDTO.TrangThai));
            colChiTiet = new DataGridViewButtonColumn
            {
                HeaderText = "Thao tác", Text = "Chi tiết", UseColumnTextForButtonValue = true,
                FlatStyle = FlatStyle.Flat, SortMode = DataGridViewColumnSortMode.NotSortable,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None, Resizable = DataGridViewTriState.False
            };
            bang.Columns.AddRange(colMa, colNgay, colGio, colBenhNhan, colBacSi, colLyDo, colTrangThai, colChiTiet);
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
