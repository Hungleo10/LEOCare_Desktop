using System.Drawing;
using System.Windows.Forms;
using LEOCare.Models;

namespace LEOCare.GUI
{
    partial class UcThongKeBaoCaoAdmin
    {
        private Panel pnlTrang;
        private TableLayoutPanel boCuc;
        private TableLayoutPanel dau;
        private Label lblTieuDe;
        private Label lblMuiGio;
        private ModernSurface theLoc;
        private TableLayoutPanel bangLoc;
        private Label lblTuNgay;
        private Label lblDenNgay;
        private Label lblBacSi;
        private Label lblChuyenKhoa;
        private ModernTextField txtTuNgay;
        private ModernTextField txtDenNgay;
        private OLuaChonLichHen cboBacSi;
        private OLuaChonLichHen cboChuyenKhoa;
        private FlowLayoutPanel thanhLoc;
        private ModernButton btnTim;
        private ModernButton btnLamMoi;
        private Label lblTrangThai;
        private TheBieuDo theBieuDo1;
        private TheBieuDo theBieuDo2;
        private TableLayoutPanel bangBieuDo;
        private ModernSurface theBang;
        private TableLayoutPanel bangBang;
        private Label lblBangTieuDe;
        private Label lblBangMoTa;
        private Panel pnlBangNoiDung;
        private ModernDataGridView dgvThoiGian;
        private DataGridViewTextBoxColumn colThoiGian;
        private DataGridViewTextBoxColumn colLichHen;
        private DataGridViewTextBoxColumn colLuotKham;
        private Label lblBangTrangThai;

        private void InitializeComponent()
        {
            SuspendLayout();
            Font = new Font("Segoe UI", 9F);
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = UITheme.Background;
            ForeColor = UITheme.Text;
            Name = "UcThongKeBaoCaoAdmin";
            Size = new Size(920, 640);

            pnlTrang = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Margin = new Padding(0) };
            boCuc = GiaoDienLichLamViec.MotCot();
            boCuc.Dock = DockStyle.Top;
            boCuc.Padding = new Padding(18);
            boCuc.RowCount = 5;
            boCuc.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            boCuc.RowStyles.Add(new RowStyle(SizeType.Absolute, 90F));
            boCuc.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            boCuc.RowStyles.Add(new RowStyle(SizeType.Absolute, 392F));
            boCuc.RowStyles.Add(new RowStyle(SizeType.Absolute, 320F));

            dau = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = new Padding(0),
                BackColor = UITheme.Background
            };
            dau.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            dau.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            dau.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            lblTieuDe = GiaoDienLichLamViec.Nhan("Thống kê & báo cáo");
            lblTieuDe.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTieuDe.ForeColor = UITheme.Navy;
            lblMuiGio = new Label
            {
                AutoSize = true, Anchor = AnchorStyles.Right, UseMnemonic = false, TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Segoe UI", 8.25F), ForeColor = UITheme.Muted, BackColor = UITheme.Background,
                Text = "Dữ liệu theo giờ Việt Nam (UTC+7)"
            };
            dau.Controls.Add(lblTieuDe, 0, 0);
            dau.Controls.Add(lblMuiGio, 1, 0);
            boCuc.Controls.Add(dau, 0, 0);

            theLoc = new ModernSurface
            {
                Dock = DockStyle.Fill, BackColor = UITheme.Background, Margin = new Padding(0, 0, 0, 12),
                Padding = new Padding(14, 10, 14, 10)
            };
            bangLoc = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, Margin = new Padding(0), ColumnCount = 5, RowCount = 2, BackColor = UITheme.Surface
            };
            bangLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14F));
            bangLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14F));
            bangLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
            bangLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
            bangLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
            bangLoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 18F));
            bangLoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            lblTuNgay = TaoNhanLoc("Từ ngày");
            lblDenNgay = TaoNhanLoc("Đến ngày");
            lblBacSi = TaoNhanLoc("Bác sĩ");
            lblChuyenKhoa = TaoNhanLoc("Chuyên khoa");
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
                if (e.ListItem is BacSiLocBaoCaoDTO bacSi)
                {
                    e.Value = GiaoDienBaoCao.MoTaBacSi(bacSi);
                }
            };
            cboChuyenKhoa = TaoBoLoc("Lọc theo chuyên khoa");
            cboChuyenKhoa.Format += (sender, e) =>
            {
                if (e.ListItem is ChuyenKhoaBaoCaoDTO chuyenKhoa)
                {
                    e.Value = chuyenKhoa.TenChuyenKhoa ?? string.Empty;
                }
            };
            btnTim = GiaoDienLichLamViec.Nut("Tìm", UIIcon.Search);
            btnLamMoi = GiaoDienLichLamViec.Nut("Làm mới", UIIcon.Refresh);
            thanhLoc = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, WrapContents = false,
                Margin = new Padding(0, 2, 0, 0), BackColor = UITheme.Surface
            };
            btnLamMoi.Margin = new Padding(8, 0, 0, 0);
            btnTim.Margin = new Padding(0);
            thanhLoc.Controls.Add(btnLamMoi);
            thanhLoc.Controls.Add(btnTim);

            bangLoc.Controls.Add(lblTuNgay, 0, 0);
            bangLoc.Controls.Add(txtTuNgay, 0, 1);
            bangLoc.Controls.Add(lblDenNgay, 1, 0);
            bangLoc.Controls.Add(txtDenNgay, 1, 1);
            bangLoc.Controls.Add(lblBacSi, 2, 0);
            bangLoc.Controls.Add(cboBacSi, 2, 1);
            bangLoc.Controls.Add(lblChuyenKhoa, 3, 0);
            bangLoc.Controls.Add(cboChuyenKhoa, 3, 1);
            bangLoc.Controls.Add(thanhLoc, 4, 1);
            theLoc.Controls.Add(bangLoc);
            boCuc.Controls.Add(theLoc, 0, 1);

            lblTrangThai = GiaoDienLichLamViec.Nhan("");
            lblTrangThai.AutoEllipsis = true;
            boCuc.Controls.Add(lblTrangThai, 0, 2);

            theBieuDo1 = TaoThe(
                "Tình hình khám bệnh theo thời gian",
                "Lịch hẹn tính theo ngày khám dự kiến (LichHen.NgayKham); lượt khám hoàn thành tính theo ngày khám thực tế (PhieuKham.NgayKham) của lịch có trạng thái Hoàn thành.");
            theBieuDo1.Margin = new Padding(0, 0, 12, 12);
            theBieuDo2 = TaoThe(
                "Trạng thái lịch hẹn",
                "Theo ngày khám dự kiến; trạng thái cũ/không hợp lệ được cảnh báo riêng.");
            theBieuDo2.Margin = new Padding(0, 0, 0, 12);
            bangBieuDo = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, Margin = new Padding(0), ColumnCount = 2, RowCount = 1,
                BackColor = UITheme.Background
            };
            bangBieuDo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            bangBieuDo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            bangBieuDo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            bangBieuDo.Controls.Add(theBieuDo1, 0, 0);
            bangBieuDo.Controls.Add(theBieuDo2, 1, 0);
            boCuc.Controls.Add(bangBieuDo, 0, 3);

            theBang = new ModernSurface
            {
                Dock = DockStyle.Fill, BackColor = UITheme.Background, Margin = new Padding(0), Padding = new Padding(16, 12, 16, 12)
            };
            bangBang = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Margin = new Padding(0), BackColor = UITheme.Surface
            };
            bangBang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            bangBang.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            bangBang.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            bangBang.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            lblBangTieuDe = GiaoDienLichLamViec.Nhan("Bảng số liệu theo thời gian");
            lblBangTieuDe.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblBangTieuDe.ForeColor = UITheme.Navy;
            lblBangMoTa = GiaoDienLichLamViec.Nhan(
                "Lịch hẹn (ngày khám dự kiến) và lượt khám hoàn thành (ngày khám thực tế) theo từng mốc thời gian.");
            lblBangMoTa.Font = new Font("Segoe UI", 8.25F);
            lblBangMoTa.ForeColor = UITheme.Muted;
            lblBangMoTa.AutoEllipsis = true;

            pnlBangNoiDung = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0), BackColor = UITheme.Surface };
            dgvThoiGian = TaoBangThoiGian();
            lblBangTrangThai = new Label
            {
                Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, UseMnemonic = false,
                ForeColor = UITheme.Muted, BackColor = UITheme.Surface, AutoEllipsis = true,
                Text = "Đang tải dữ liệu…", Visible = true
            };
            pnlBangNoiDung.Controls.Add(dgvThoiGian);
            pnlBangNoiDung.Controls.Add(lblBangTrangThai);
            bangBang.Controls.Add(lblBangTieuDe, 0, 0);
            bangBang.Controls.Add(lblBangMoTa, 0, 1);
            bangBang.Controls.Add(pnlBangNoiDung, 0, 2);
            theBang.Controls.Add(bangBang);
            boCuc.Controls.Add(theBang, 0, 4);

            pnlTrang.Controls.Add(boCuc);
            Controls.Add(pnlTrang);

            pnlTrang.SizeChanged += (sender, e) => SapXepTrang();
            txtTuNgay.KeyDown += Ngay_KeyDown;
            txtDenNgay.KeyDown += Ngay_KeyDown;
            cboBacSi.SelectionChangeCommitted += Loc_SelectionChangeCommitted;
            cboChuyenKhoa.SelectionChangeCommitted += Loc_SelectionChangeCommitted;
            btnTim.Click += Tim_Click;
            btnLamMoi.Click += LamMoi_Click;
            ResumeLayout(false);
        }

        private static Label TaoNhanLoc(string chu)
        {
            return new Label
            {
                Text = chu, UseMnemonic = false, ForeColor = UITheme.Muted, BackColor = UITheme.Surface,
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

        private static TheBieuDo TaoThe(string tieuDe, string moTa)
        {
            return new TheBieuDo { TieuDe = tieuDe, MoTa = moTa, Dock = DockStyle.Fill };
        }

        private ModernDataGridView TaoBangThoiGian()
        {
            var bang = new ModernDataGridView
            {
                AccessibleName = "Bảng số liệu theo thời gian", Dock = DockStyle.Fill, ReadOnly = true, MultiSelect = false,
                RowHeadersVisible = false, AutoGenerateColumns = false, AllowUserToAddRows = false,
                AllowUserToDeleteRows = false, AllowUserToResizeRows = false, EnableHeadersVisualStyles = false,
                BorderStyle = BorderStyle.None, CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None, BackgroundColor = UITheme.Surface,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, GridColor = UITheme.Line,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 46, RowTemplate = { Height = 32 }, Visible = false
            };
            bang.ColumnHeadersDefaultCellStyle.BackColor = bang.ColumnHeadersDefaultCellStyle.SelectionBackColor = UITheme.Background;
            bang.ColumnHeadersDefaultCellStyle.ForeColor = bang.ColumnHeadersDefaultCellStyle.SelectionForeColor = UITheme.Navy;
            bang.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            bang.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            bang.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            bang.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            bang.DefaultCellStyle.BackColor = UITheme.Surface;
            bang.DefaultCellStyle.SelectionBackColor = UITheme.NeutralButtonHover;
            bang.DefaultCellStyle.SelectionForeColor = UITheme.Navy;
            bang.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            bang.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            bang.AlternatingRowsDefaultCellStyle.BackColor = UITheme.Surface;

            colThoiGian = new DataGridViewTextBoxColumn
            {
                HeaderText = "Thời gian", DataPropertyName = nameof(DiemBaoCaoThoiGianDTO.Nhan),
                FillWeight = 18F, SortMode = DataGridViewColumnSortMode.NotSortable
            };
            colThoiGian.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            colLichHen = new DataGridViewTextBoxColumn
            {
                HeaderText = "Lịch hẹn (ngày khám dự kiến)", DataPropertyName = nameof(DiemBaoCaoThoiGianDTO.LichHen),
                FillWeight = 41F, SortMode = DataGridViewColumnSortMode.NotSortable
            };
            colLichHen.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colLichHen.DefaultCellStyle.Format = "N0";
            colLichHen.DefaultCellStyle.FormatProvider = GiaoDienLichLamViec.TiengViet;
            colLuotKham = new DataGridViewTextBoxColumn
            {
                HeaderText = "Lượt khám hoàn thành (ngày khám thực tế)", DataPropertyName = nameof(DiemBaoCaoThoiGianDTO.LuotKham),
                FillWeight = 41F, SortMode = DataGridViewColumnSortMode.NotSortable
            };
            colLuotKham.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colLuotKham.DefaultCellStyle.Format = "N0";
            colLuotKham.DefaultCellStyle.FormatProvider = GiaoDienLichLamViec.TiengViet;
            bang.Columns.AddRange(colThoiGian, colLichHen, colLuotKham);
            return bang;
        }
    }
}
