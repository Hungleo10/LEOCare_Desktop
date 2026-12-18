using System.Drawing;
using System.Windows.Forms;
using LEOCare.Models;

namespace LEOCare.GUI
{
    partial class UcQuanLyBuoiKham
    {
        private Panel pnlTrang;
        private TableLayoutPanel boCuc;
        private TableLayoutPanel khuThe;
        private TableLayoutPanel boCucThe;
        private ModernStatCard theChoKham;
        private ModernStatCard theDaHoanThanh;
        private ModernStatCard theTongLuotKham;
        private Label lblTrangThaiThe;
        private ModernSurface theDieuHuong;
        private TableLayoutPanel bangDieuHuong;
        private Label lblDieuHuong;
        private FlowLayoutPanel thanhDieuHuong;
        private ModernButton btnDieuHuongChinh;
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
        private Panel pnlDanhSach;
        private ModernDataGridView bangBuoiKham;
        private DataGridViewTextBoxColumn colNgay;
        private DataGridViewTextBoxColumn colGio;
        private DataGridViewTextBoxColumn colBenhNhan;
        private DataGridViewTextBoxColumn colLyDo;
        private DataGridViewTextBoxColumn colTrangThai;
        private DataGridViewButtonColumn colThaoTac;
        private TableLayoutPanel pnlRong;
        private ModernIconBadge iconRong;
        private Label lblRong;

        private void InitializeComponent()
        {
            SuspendLayout();
            Font = new Font("Segoe UI", 9F);
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = UITheme.Background;
            ForeColor = UITheme.Text;
            Name = "UcQuanLyBuoiKham";
            Size = new Size(920, 680);

            pnlTrang = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Margin = new Padding(0) };
            boCuc = GiaoDienLichLamViec.MotCot();
            boCuc.Dock = DockStyle.Top;
            boCuc.Padding = new Padding(18);
            boCuc.RowCount = 3;
            boCuc.RowStyles.Add(new RowStyle(SizeType.Absolute, 164F));
            boCuc.RowStyles.Add(new RowStyle(SizeType.Absolute, 0F));
            boCuc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            khuThe = new TableLayoutPanel
            {
                AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Dock = DockStyle.Top,
                ColumnCount = 1, RowCount = 2, Margin = new Padding(0, 0, 0, 6), BackColor = UITheme.Background,
                Name = "khuThe"
            };
            khuThe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            khuThe.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            khuThe.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));

            boCucThe = new TableLayoutPanel
            {
                AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Dock = DockStyle.Top,
                ColumnCount = 3, RowCount = 1, Margin = new Padding(0), BackColor = UITheme.Background,
                Name = "boCucThe"
            };
            for (int i = 0; i < 3; i++)
            {
                boCucThe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / 3));
            }

            boCucThe.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            theChoKham = TaoThe("Chờ khám", UIIcon.Appointment, "theChoKham");
            theDaHoanThanh = TaoThe("Đã hoàn thành", UIIcon.MedicalRecord, "theDaHoanThanh");
            theTongLuotKham = TaoThe("Tổng lượt khám", UIIcon.Prescription, "theTongLuotKham");
            boCucThe.Controls.Add(theChoKham, 0, 0);
            boCucThe.Controls.Add(theDaHoanThanh, 1, 0);
            boCucThe.Controls.Add(theTongLuotKham, 2, 0);

            lblTrangThaiThe = new Label
            {
                Dock = DockStyle.Fill, ForeColor = UITheme.Muted, Font = new Font("Segoe UI", 8.25F),
                TextAlign = ContentAlignment.MiddleLeft, UseMnemonic = false, AutoEllipsis = true,
                Margin = new Padding(6, 0, 4, 4), BackColor = UITheme.Background
            };
            khuThe.Controls.Add(boCucThe, 0, 0);
            khuThe.Controls.Add(lblTrangThaiThe, 0, 1);
            boCuc.Controls.Add(khuThe, 0, 0);

            theDieuHuong = new ModernSurface
            {
                Dock = DockStyle.Fill, BackColor = UITheme.Background, Margin = new Padding(0, 0, 0, 10),
                Padding = new Padding(14, 8, 14, 8), Visible = false, Name = "theDieuHuong"
            };
            bangDieuHuong = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, Margin = new Padding(0), ColumnCount = 2, RowCount = 1,
                BackColor = UITheme.Surface
            };
            bangDieuHuong.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            bangDieuHuong.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            bangDieuHuong.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            lblDieuHuong = new Label
            {
                Dock = DockStyle.Fill, ForeColor = UITheme.Navy, BackColor = UITheme.Surface,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft,
                UseMnemonic = false, AutoEllipsis = true, Margin = new Padding(0, 0, 12, 0)
            };
            thanhDieuHuong = new FlowLayoutPanel
            {
                AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false, Anchor = AnchorStyles.Right, Margin = new Padding(0), BackColor = UITheme.Surface
            };
            btnDieuHuongChinh = GiaoDienLichLamViec.Nut("Bắt đầu khám", UIIcon.MedicalRecord,
                ModernButtonTone.Primary);
            btnDieuHuongChinh.Margin = new Padding(0);
            thanhDieuHuong.Controls.Add(btnDieuHuongChinh);
            bangDieuHuong.Controls.Add(lblDieuHuong, 0, 0);
            bangDieuHuong.Controls.Add(thanhDieuHuong, 1, 0);
            theDieuHuong.Controls.Add(bangDieuHuong);
            boCuc.Controls.Add(theDieuHuong, 0, 1);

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
            lblTieuDe = GiaoDienLichLamViec.Nhan("Danh sách buổi khám");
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
                AccessibleName = "Tìm theo tên bệnh nhân", PlaceholderText = "Nhập tên bệnh nhân…",
                Icon = UIIcon.Search, Dock = DockStyle.Fill, Margin = new Padding(0, 0, 14, 0)
            };
            txtNgay = new ModernTextField
            {
                AccessibleName = "Ngày khám (dd/MM/yyyy)", PlaceholderText = "dd/MM/yyyy",
                Dock = DockStyle.Fill, Margin = new Padding(0, 0, 14, 0), MaxLength = 10
            };
            cboTrangThai = new OLuaChonLichHen
            {
                AccessibleName = "Lọc theo trạng thái buổi khám", Dock = DockStyle.Top, Margin = new Padding(0, 2, 14, 0)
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

            pnlDanhSach = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0) };
            bangBuoiKham = TaoBangBuoiKham();
            pnlRong = GiaoDienLichLamViec.MotCot();
            pnlRong.RowCount = 4;
            pnlRong.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlRong.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            pnlRong.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            pnlRong.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlRong.Padding = new Padding(12, 0, 12, 0);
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
            pnlDanhSach.Controls.Add(bangBuoiKham);
            pnlDanhSach.Controls.Add(pnlRong);
            noiDung.Controls.Add(pnlDanhSach, 0, 3);

            theNoiDung.Controls.Add(noiDung);
            boCuc.Controls.Add(theNoiDung, 0, 2);
            pnlTrang.Controls.Add(boCuc);
            Controls.Add(pnlTrang);

            pnlTrang.SizeChanged += (sender, e) => SapXepTrang();
            txtTuKhoa.KeyDown += TuKhoa_KeyDown;
            txtNgay.KeyDown += TuKhoa_KeyDown;
            cboTrangThai.SelectionChangeCommitted += Loc_SelectionChangeCommitted;
            btnTim.Click += Tim_Click;
            btnLamMoi.Click += LamMoi_Click;
            btnDieuHuongChinh.Click += btnDieuHuongChinh_Click;
            bangBuoiKham.CellContentClick += Bang_CellContentClick;
            bangBuoiKham.CellFormatting += Bang_CellFormatting;
            bangBuoiKham.CellPainting += Bang_CellPainting;
            bangBuoiKham.CellToolTipTextNeeded += Bang_CellToolTipTextNeeded;
            bangBuoiKham.CellMouseEnter += (sender, e) =>
            {
                if (e.ColumnIndex == colThaoTac.Index)
                {
                    DatHover(e.RowIndex);
                }
            };
            bangBuoiKham.CellMouseLeave += (sender, e) =>
            {
                if (e.ColumnIndex == colThaoTac.Index && e.RowIndex == dongHover)
                {
                    DatHover(-1);
                }
            };
            bangBuoiKham.Scroll += (sender, e) => DatHover(-1);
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

        private static Label TaoNhanLoc(string chu)
        {
            return new Label
            {
                Text = chu, UseMnemonic = false, ForeColor = UITheme.Muted, BackColor = UITheme.Background,
                Font = new Font("Segoe UI", 8.25F, FontStyle.Bold), Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.BottomLeft, Margin = new Padding(0, 0, 14, 2), AutoEllipsis = true
            };
        }

        private ModernDataGridView TaoBangBuoiKham()
        {
            var bang = new ModernDataGridView
            {
                AccessibleName = "Danh sách buổi khám của tôi", Dock = DockStyle.Fill, ReadOnly = true,
                MultiSelect = false, RowHeadersVisible = false, AutoGenerateColumns = false,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false, AllowUserToResizeRows = false,
                EnableHeadersVisualStyles = false, BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                BackgroundColor = UITheme.Surface,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, GridColor = UITheme.Line,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ShowCellToolTips = true
            };
            bang.ColumnHeadersDefaultCellStyle.BackColor = bang.ColumnHeadersDefaultCellStyle.SelectionBackColor =
                UITheme.Background;
            bang.ColumnHeadersDefaultCellStyle.ForeColor = bang.ColumnHeadersDefaultCellStyle.SelectionForeColor =
                UITheme.Navy;
            bang.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            bang.DefaultCellStyle.BackColor = UITheme.Surface;
            bang.DefaultCellStyle.SelectionBackColor = UITheme.NeutralButtonHover;
            bang.DefaultCellStyle.SelectionForeColor = UITheme.Navy;
            bang.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            bang.AlternatingRowsDefaultCellStyle.BackColor = UITheme.Surface;
            bang.RowTemplate.Height = UITheme.Scale(54, 96);

            colNgay = TaoCot("Ngày khám", nameof(BuoiKhamBacSiDTO.NgayKham));
            colGio = TaoCot("Giờ khám", nameof(BuoiKhamBacSiDTO.GioKham));
            colBenhNhan = TaoCot("Bệnh nhân", nameof(BuoiKhamBacSiDTO.TenBenhNhan));
            colBenhNhan.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colBenhNhan.FillWeight = 100F;
            colBenhNhan.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            colLyDo = TaoCot("Lý do khám", nameof(BuoiKhamBacSiDTO.LyDoKham));
            colLyDo.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colLyDo.FillWeight = 105F;
            colLyDo.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            colLyDo.DefaultCellStyle.ForeColor = UITheme.Muted;
            colTrangThai = TaoCot("Trạng thái", nameof(BuoiKhamBacSiDTO.TrangThai));
            colThaoTac = new DataGridViewButtonColumn
            {
                HeaderText = "Thao tác", Text = string.Empty, UseColumnTextForButtonValue = false,
                FlatStyle = FlatStyle.Flat, SortMode = DataGridViewColumnSortMode.NotSortable,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None, Resizable = DataGridViewTriState.False,
                Name = "colThaoTac"
            };
            bang.Columns.AddRange(colNgay, colGio, colBenhNhan, colLyDo, colTrangThai, colThaoTac);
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
