using System.Drawing;
using System.Windows.Forms;
using LEOCare.Models;

namespace LEOCare.GUI
{
    partial class UcLichSuKhamBacSi
    {
        private Panel pnlTrang;
        private TableLayoutPanel boCuc;
        private TableLayoutPanel khuThe;
        private TableLayoutPanel boCucThe;
        private ModernStatCard theTongLuotKham;
        private ModernStatCard theSoBenhNhan;
        private ModernStatCard theLuotKhamThang;
        private Label lblTrangThaiThe;
        private ModernSurface theNoiDung;
        private TableLayoutPanel noiDung;
        private TableLayoutPanel dau;
        private Label lblTieuDe;
        private Label lblBacSi;
        private Panel khungLoc;
        private TableLayoutPanel bangLoc;
        private Label lblLocTuKhoa;
        private Label lblLocTuNgay;
        private Label lblLocDenNgay;
        private ModernTextField txtTuKhoa;
        private ModernTextField txtTuNgay;
        private ModernTextField txtDenNgay;
        private FlowLayoutPanel thanhLoc;
        private ModernButton btnTim;
        private ModernButton btnLamMoi;
        private Label lblTrangThai;
        private Panel pnlDanhSach;
        private ModernDataGridView bangLichSu;
        private DataGridViewTextBoxColumn colBenhNhan;
        private DataGridViewTextBoxColumn colSoDienThoai;
        private DataGridViewTextBoxColumn colNgayGioHen;
        private DataGridViewTextBoxColumn colThoiDiemLap;
        private DataGridViewTextBoxColumn colLyDo;
        private DataGridViewTextBoxColumn colChanDoan;
        private DataGridViewButtonColumn colPhieuKham;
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
            Name = "UcLichSuKhamBacSi";
            Size = new Size(920, 680);

            pnlTrang = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Margin = new Padding(0) };
            boCuc = GiaoDienLichLamViec.MotCot();
            boCuc.Dock = DockStyle.Top;
            boCuc.Padding = new Padding(18);
            boCuc.RowCount = 2;
            boCuc.RowStyles.Add(new RowStyle(SizeType.Absolute, 164F));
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
            theTongLuotKham = TaoThe("Tổng lượt khám", UIIcon.MedicalRecord, "theTongLuotKham");
            theSoBenhNhan = TaoThe("Số bệnh nhân", UIIcon.Patients, "theSoBenhNhan");
            theLuotKhamThang = TaoThe("Lượt khám trong tháng", UIIcon.Schedule, "theLuotKhamThang");
            boCucThe.Controls.Add(theTongLuotKham, 0, 0);
            boCucThe.Controls.Add(theSoBenhNhan, 1, 0);
            boCucThe.Controls.Add(theLuotKhamThang, 2, 0);

            lblTrangThaiThe = new Label
            {
                Dock = DockStyle.Fill, ForeColor = UITheme.Muted, Font = new Font("Segoe UI", 8.25F),
                TextAlign = ContentAlignment.MiddleLeft, UseMnemonic = false, AutoEllipsis = true,
                Margin = new Padding(6, 0, 4, 4), BackColor = UITheme.Background
            };
            khuThe.Controls.Add(boCucThe, 0, 0);
            khuThe.Controls.Add(lblTrangThaiThe, 0, 1);
            boCuc.Controls.Add(khuThe, 0, 0);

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
            lblTieuDe = GiaoDienLichLamViec.Nhan("Lịch sử khám bệnh");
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
            bangLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 31F));
            bangLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            bangLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            bangLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 39F));
            bangLoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 18F));
            bangLoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            lblLocTuKhoa = TaoNhanLoc("Bệnh nhân / Số điện thoại");
            lblLocTuNgay = TaoNhanLoc("Từ ngày");
            lblLocDenNgay = TaoNhanLoc("Đến ngày");
            txtTuKhoa = new ModernTextField
            {
                AccessibleName = "Tìm theo tên bệnh nhân hoặc số điện thoại",
                PlaceholderText = "Tên bệnh nhân hoặc số điện thoại…", Icon = UIIcon.Search,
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
            bangLoc.Controls.Add(lblLocTuNgay, 1, 0);
            bangLoc.Controls.Add(txtTuNgay, 1, 1);
            bangLoc.Controls.Add(lblLocDenNgay, 2, 0);
            bangLoc.Controls.Add(txtDenNgay, 2, 1);
            bangLoc.Controls.Add(thanhLoc, 3, 1);
            khungLoc.Controls.Add(bangLoc);
            noiDung.Controls.Add(khungLoc, 0, 1);

            lblTrangThai = GiaoDienLichLamViec.Nhan("");
            lblTrangThai.AutoEllipsis = true;
            noiDung.Controls.Add(lblTrangThai, 0, 2);

            pnlDanhSach = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0) };
            bangLichSu = TaoBangLichSu();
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
            pnlDanhSach.Controls.Add(bangLichSu);
            pnlDanhSach.Controls.Add(pnlRong);
            noiDung.Controls.Add(pnlDanhSach, 0, 3);

            theNoiDung.Controls.Add(noiDung);
            boCuc.Controls.Add(theNoiDung, 0, 1);
            pnlTrang.Controls.Add(boCuc);
            Controls.Add(pnlTrang);

            pnlTrang.SizeChanged += (sender, e) => SapXepTrang();
            txtTuKhoa.KeyDown += TuKhoa_KeyDown;
            txtTuNgay.KeyDown += TuKhoa_KeyDown;
            txtDenNgay.KeyDown += TuKhoa_KeyDown;
            btnTim.Click += Tim_Click;
            btnLamMoi.Click += LamMoi_Click;
            bangLichSu.CellContentClick += Bang_CellContentClick;
            bangLichSu.CellFormatting += Bang_CellFormatting;
            bangLichSu.CellPainting += Bang_CellPainting;
            bangLichSu.CellToolTipTextNeeded += Bang_CellToolTipTextNeeded;
            bangLichSu.CellMouseEnter += (sender, e) =>
            {
                if (e.ColumnIndex == colPhieuKham.Index || e.ColumnIndex == colThaoTac.Index)
                {
                    DatHover(e.RowIndex);
                }
            };
            bangLichSu.CellMouseLeave += (sender, e) =>
            {
                if ((e.ColumnIndex == colPhieuKham.Index || e.ColumnIndex == colThaoTac.Index) &&
                    e.RowIndex == dongHover)
                {
                    DatHover(-1);
                }
            };
            bangLichSu.Scroll += (sender, e) => DatHover(-1);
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

        private ModernDataGridView TaoBangLichSu()
        {
            var bang = new ModernDataGridView
            {
                AccessibleName = "Danh sách lịch sử khám bệnh", Dock = DockStyle.Fill, ReadOnly = true,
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

            colBenhNhan = TaoCot("Họ tên bệnh nhân", nameof(LichSuKhamBacSiDTO.TenBenhNhan));
            colBenhNhan.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colBenhNhan.FillWeight = 100F;
            colSoDienThoai = TaoCot("Số điện thoại", nameof(LichSuKhamBacSiDTO.SoDienThoaiBenhNhan));
            colNgayGioHen = TaoCot("Ngày giờ hẹn khám", nameof(LichSuKhamBacSiDTO.NgayHenKham));
            colThoiDiemLap = TaoCot("Thời điểm lập phiếu", nameof(LichSuKhamBacSiDTO.NgayLapPhieuKham));
            colLyDo = TaoCot("Lý do khám", nameof(LichSuKhamBacSiDTO.LyDoKham));
            colLyDo.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colLyDo.FillWeight = 92F;
            colLyDo.DefaultCellStyle.ForeColor = UITheme.Muted;
            colChanDoan = TaoCot("Chẩn đoán tóm tắt", nameof(LichSuKhamBacSiDTO.ChanDoan));
            colChanDoan.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colChanDoan.FillWeight = 130F;
            colPhieuKham = new DataGridViewButtonColumn
            {
                HeaderText = "Phiếu khám", Text = "Phiếu khám", UseColumnTextForButtonValue = false,
                FlatStyle = FlatStyle.Flat, SortMode = DataGridViewColumnSortMode.NotSortable,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None, Resizable = DataGridViewTriState.False,
                Name = "colPhieuKham"
            };
            colThaoTac = new DataGridViewButtonColumn
            {
                HeaderText = "Thao tác", Text = "Chi tiết", UseColumnTextForButtonValue = false,
                FlatStyle = FlatStyle.Flat, SortMode = DataGridViewColumnSortMode.NotSortable,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None, Resizable = DataGridViewTriState.False,
                Name = "colThaoTac"
            };
            bang.Columns.AddRange(colBenhNhan, colSoDienThoai, colNgayGioHen, colThoiDiemLap, colLyDo, colChanDoan,
                colPhieuKham, colThaoTac);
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
