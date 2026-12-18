using System.Drawing;
using System.Windows.Forms;
using LEOCare.Models;

namespace LEOCare.GUI
{
    partial class UcKeDonThuocBacSi
    {
        private Panel pnlTrang;
        private TableLayoutPanel boCuc;
        private TableLayoutPanel khuThe;
        private TableLayoutPanel boCucThe;
        private ModernStatCard theTongDon;
        private ModernStatCard theBanNhap;
        private ModernStatCard theHoanTat;
        private Label lblTrangThaiThe;
        private ModernSurface theDieuHuong;
        private TableLayoutPanel bangDieuHuong;
        private Label lblDieuHuong;
        private FlowLayoutPanel thanhDieuHuong;
        private ModernButton btnDieuHuongChinh;
        private ModernButton btnXemPhieuKham;
        private ModernSurface thePhieuKham;
        private TableLayoutPanel dauPhieuKham;
        private Label lblTieuDePhieuKham;
        private Label lblMoTaPhieuKham;
        private Panel pnlPhieuKhamBody;
        private ModernDataGridView dgvPhieuKham;
        private DataGridViewTextBoxColumn colPkMa;
        private DataGridViewTextBoxColumn colPkBenhNhan;
        private DataGridViewTextBoxColumn colPkSdt;
        private DataGridViewTextBoxColumn colPkNgay;
        private DataGridViewTextBoxColumn colPkChanDoan;
        private DataGridViewButtonColumn colPkTaoDon;
        private TableLayoutPanel pnlPhieuKhamTrong;
        private ModernIconBadge iconPhieuKhamTrong;
        private Label lblTrangThaiPhieuKham;
        private ModernSurface theDonThuoc;
        private TableLayoutPanel noiDungDon;
        private TableLayoutPanel dauDon;
        private Label lblTieuDeDon;
        private Label lblMoTaDon;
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
        private Panel pnlDanhSachDon;
        private ModernDataGridView dgvDonThuoc;
        private DataGridViewTextBoxColumn colDonMa;
        private DataGridViewTextBoxColumn colDonBenhNhan;
        private DataGridViewTextBoxColumn colDonSdt;
        private DataGridViewTextBoxColumn colDonMaPhieu;
        private DataGridViewTextBoxColumn colDonNgay;
        private DataGridViewTextBoxColumn colDonTrangThai;
        private DataGridViewButtonColumn colDonThaoTac;
        private TableLayoutPanel pnlDonTrong;
        private ModernIconBadge iconDonTrong;
        private Label lblTrangThaiDon;

        private void InitializeComponent()
        {
            SuspendLayout();
            Font = new Font("Segoe UI", 9F);
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = UITheme.Background;
            ForeColor = UITheme.Text;
            Name = "UcKeDonThuocBacSi";
            Size = new Size(920, 680);

            pnlTrang = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Margin = new Padding(0) };
            boCuc = GiaoDienLichLamViec.MotCot();
            boCuc.Dock = DockStyle.Top;
            boCuc.Padding = new Padding(18);
            boCuc.RowCount = 4;
            boCuc.RowStyles.Add(new RowStyle(SizeType.Absolute, 164F));
            boCuc.RowStyles.Add(new RowStyle(SizeType.Absolute, 0F));
            boCuc.RowStyles.Add(new RowStyle(SizeType.Absolute, 202F));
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
            theTongDon = TaoThe("Tổng đơn", UIIcon.Prescription, "theTongDon");
            theBanNhap = TaoThe("Bản nháp", UIIcon.Schedule, "theBanNhap");
            theHoanTat = TaoThe("Hoàn tất", UIIcon.MedicalRecord, "theHoanTat");
            boCucThe.Controls.Add(theTongDon, 0, 0);
            boCucThe.Controls.Add(theBanNhap, 1, 0);
            boCucThe.Controls.Add(theHoanTat, 2, 0);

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
            btnDieuHuongChinh = GiaoDienLichLamViec.Nut("Tạo đơn thuốc", UIIcon.Prescription,
                ModernButtonTone.Primary);
            btnDieuHuongChinh.Margin = new Padding(8, 0, 0, 0);
            btnXemPhieuKham = GiaoDienLichLamViec.Nut("Xem phiếu khám", UIIcon.MedicalRecord);
            btnXemPhieuKham.Margin = new Padding(0);
            thanhDieuHuong.Controls.Add(btnDieuHuongChinh);
            thanhDieuHuong.Controls.Add(btnXemPhieuKham);
            bangDieuHuong.Controls.Add(lblDieuHuong, 0, 0);
            bangDieuHuong.Controls.Add(thanhDieuHuong, 1, 0);
            theDieuHuong.Controls.Add(bangDieuHuong);
            boCuc.Controls.Add(theDieuHuong, 0, 1);

            thePhieuKham = new ModernSurface
            {
                Dock = DockStyle.Fill, BackColor = UITheme.Background, Margin = new Padding(0, 0, 0, 12),
                Padding = new Padding(16, 12, 16, 12), Name = "thePhieuKham"
            };
            dauPhieuKham = new TableLayoutPanel
            {
                Dock = DockStyle.Top, Height = 32, ColumnCount = 2, RowCount = 1, Margin = new Padding(0, 0, 0, 4),
                BackColor = UITheme.Surface
            };
            dauPhieuKham.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            dauPhieuKham.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            dauPhieuKham.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            lblTieuDePhieuKham = new Label
            {
                Dock = DockStyle.Fill, Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = UITheme.Text,
                TextAlign = ContentAlignment.MiddleLeft, UseMnemonic = false, BackColor = UITheme.Surface,
                Margin = new Padding(0), Text = "Phiếu khám đủ điều kiện kê đơn"
            };
            lblMoTaPhieuKham = new Label
            {
                AutoSize = true, Anchor = AnchorStyles.Right, ForeColor = UITheme.Muted,
                TextAlign = ContentAlignment.MiddleRight, UseMnemonic = false, BackColor = UITheme.Surface,
                Margin = new Padding(10, 0, 0, 0), Text = ""
            };
            dauPhieuKham.Controls.Add(lblTieuDePhieuKham, 0, 0);
            dauPhieuKham.Controls.Add(lblMoTaPhieuKham, 1, 0);

            pnlPhieuKhamBody = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0), BackColor = UITheme.Surface };
            dgvPhieuKham = TaoBangPhieuKham();
            pnlPhieuKhamTrong = GiaoDienLichLamViec.MotCot();
            pnlPhieuKhamTrong.RowCount = 4;
            pnlPhieuKhamTrong.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlPhieuKhamTrong.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            pnlPhieuKhamTrong.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            pnlPhieuKhamTrong.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlPhieuKhamTrong.BackColor = UITheme.Surface;
            pnlPhieuKhamTrong.Visible = false;
            iconPhieuKhamTrong = new ModernIconBadge
            {
                Icon = UIIcon.MedicalRecord, Anchor = AnchorStyles.None, Size = new Size(30, 30),
                BackColor = UITheme.Surface, Margin = new Padding(0)
            };
            lblTrangThaiPhieuKham = new Label
            {
                Dock = DockStyle.Fill, ForeColor = UITheme.Muted, TextAlign = ContentAlignment.MiddleCenter,
                UseMnemonic = false, AutoEllipsis = true, BackColor = UITheme.Surface, Margin = new Padding(0)
            };
            pnlPhieuKhamTrong.Controls.Add(iconPhieuKhamTrong, 0, 1);
            pnlPhieuKhamTrong.Controls.Add(lblTrangThaiPhieuKham, 0, 2);
            pnlPhieuKhamBody.Controls.Add(dgvPhieuKham);
            pnlPhieuKhamBody.Controls.Add(pnlPhieuKhamTrong);
            thePhieuKham.Controls.Add(pnlPhieuKhamBody);
            thePhieuKham.Controls.Add(dauPhieuKham);
            boCuc.Controls.Add(thePhieuKham, 0, 2);

            theDonThuoc = new ModernSurface
            {
                Dock = DockStyle.Fill, BackColor = UITheme.Background, Margin = new Padding(0), Padding = new Padding(16),
                Name = "theDonThuoc"
            };
            noiDungDon = GiaoDienLichLamViec.MotCot();
            noiDungDon.BackColor = UITheme.Surface;
            noiDungDon.RowCount = 4;
            noiDungDon.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            noiDungDon.RowStyles.Add(new RowStyle(SizeType.Absolute, 86F));
            noiDungDon.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            noiDungDon.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            dauDon = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = new Padding(0), BackColor = UITheme.Surface
            };
            dauDon.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            dauDon.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            dauDon.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            lblTieuDeDon = new Label
            {
                Dock = DockStyle.Fill, Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = UITheme.Text,
                TextAlign = ContentAlignment.MiddleLeft, UseMnemonic = false, BackColor = UITheme.Surface,
                Margin = new Padding(0), Text = "Danh sách đơn thuốc"
            };
            lblMoTaDon = new Label
            {
                AutoSize = true, Anchor = AnchorStyles.Right, ForeColor = UITheme.Muted,
                TextAlign = ContentAlignment.MiddleRight, UseMnemonic = false, BackColor = UITheme.Surface,
                Margin = new Padding(10, 0, 0, 0), Text = ""
            };
            dauDon.Controls.Add(lblTieuDeDon, 0, 0);
            dauDon.Controls.Add(lblMoTaDon, 1, 0);
            noiDungDon.Controls.Add(dauDon, 0, 0);

            khungLoc = new Panel
            {
                Dock = DockStyle.Fill, BackColor = UITheme.Background, Margin = new Padding(0, 0, 0, 6),
                Padding = new Padding(14, 8, 14, 8)
            };
            bangLoc = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, Margin = new Padding(0), ColumnCount = 4, RowCount = 2,
                BackColor = UITheme.Background
            };
            bangLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            bangLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16F));
            bangLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 21F));
            bangLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 29F));
            bangLoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 18F));
            bangLoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            lblLocTuKhoa = TaoNhanLoc("Bệnh nhân / Số điện thoại");
            lblLocNgay = TaoNhanLoc("Ngày kê đơn");
            lblLocTrangThai = TaoNhanLoc("Trạng thái");
            txtTuKhoa = new ModernTextField
            {
                AccessibleName = "Tìm theo tên bệnh nhân hoặc số điện thoại",
                PlaceholderText = "Tên bệnh nhân hoặc số điện thoại…", Icon = UIIcon.Search,
                Dock = DockStyle.Fill, Margin = new Padding(0, 0, 14, 0)
            };
            txtNgay = new ModernTextField
            {
                AccessibleName = "Ngày kê đơn (dd/MM/yyyy)", PlaceholderText = "dd/MM/yyyy",
                Dock = DockStyle.Fill, Margin = new Padding(0, 0, 14, 0), MaxLength = 10
            };
            cboTrangThai = new OLuaChonLichHen
            {
                AccessibleName = "Lọc theo trạng thái đơn thuốc", Dock = DockStyle.Top,
                Margin = new Padding(0, 2, 14, 0)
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
            noiDungDon.Controls.Add(khungLoc, 0, 1);

            lblTrangThai = GiaoDienLichLamViec.Nhan("");
            lblTrangThai.AutoEllipsis = true;
            noiDungDon.Controls.Add(lblTrangThai, 0, 2);

            pnlDanhSachDon = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0) };
            dgvDonThuoc = TaoBangDonThuoc();
            pnlDonTrong = GiaoDienLichLamViec.MotCot();
            pnlDonTrong.RowCount = 4;
            pnlDonTrong.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlDonTrong.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            pnlDonTrong.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            pnlDonTrong.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlDonTrong.BackColor = UITheme.Surface;
            pnlDonTrong.Padding = new Padding(12, 0, 12, 0);
            pnlDonTrong.Visible = false;
            iconDonTrong = new ModernIconBadge
            {
                Icon = UIIcon.Prescription, Anchor = AnchorStyles.None, Size = new Size(38, 38),
                BackColor = UITheme.Surface, Margin = new Padding(0)
            };
            lblTrangThaiDon = new Label
            {
                Dock = DockStyle.Fill, ForeColor = UITheme.Muted, TextAlign = ContentAlignment.MiddleCenter,
                UseMnemonic = false, AutoEllipsis = true, BackColor = UITheme.Surface, Margin = new Padding(0)
            };
            pnlDonTrong.Controls.Add(iconDonTrong, 0, 1);
            pnlDonTrong.Controls.Add(lblTrangThaiDon, 0, 2);
            pnlDanhSachDon.Controls.Add(dgvDonThuoc);
            pnlDanhSachDon.Controls.Add(pnlDonTrong);
            noiDungDon.Controls.Add(pnlDanhSachDon, 0, 3);

            theDonThuoc.Controls.Add(noiDungDon);
            boCuc.Controls.Add(theDonThuoc, 0, 3);
            pnlTrang.Controls.Add(boCuc);
            Controls.Add(pnlTrang);

            pnlTrang.SizeChanged += (sender, e) => SapXepTrang();
            txtTuKhoa.KeyDown += TuKhoa_KeyDown;
            txtNgay.KeyDown += TuKhoa_KeyDown;
            cboTrangThai.SelectionChangeCommitted += Loc_SelectionChangeCommitted;
            btnTim.Click += Tim_Click;
            btnLamMoi.Click += LamMoi_Click;
            btnDieuHuongChinh.Click += btnDieuHuongChinh_Click;
            btnXemPhieuKham.Click += btnXemPhieuKham_Click;
            dgvPhieuKham.CellContentClick += PhieuKham_CellContentClick;
            dgvPhieuKham.CellFormatting += PhieuKham_CellFormatting;
            dgvPhieuKham.CellPainting += PhieuKham_CellPainting;
            dgvPhieuKham.CellToolTipTextNeeded += PhieuKham_CellToolTipTextNeeded;
            dgvPhieuKham.CellMouseEnter += (sender, e) =>
            {
                if (e.ColumnIndex == colPkTaoDon.Index)
                {
                    DatHoverPhieuKham(e.RowIndex);
                }
            };
            dgvPhieuKham.CellMouseLeave += (sender, e) =>
            {
                if (e.ColumnIndex == colPkTaoDon.Index && e.RowIndex == dongHoverPhieuKham)
                {
                    DatHoverPhieuKham(-1);
                }
            };
            dgvPhieuKham.Scroll += (sender, e) => DatHoverPhieuKham(-1);

            dgvDonThuoc.CellContentClick += DonThuoc_CellContentClick;
            dgvDonThuoc.CellFormatting += DonThuoc_CellFormatting;
            dgvDonThuoc.CellPainting += DonThuoc_CellPainting;
            dgvDonThuoc.CellToolTipTextNeeded += DonThuoc_CellToolTipTextNeeded;
            dgvDonThuoc.CellMouseEnter += (sender, e) =>
            {
                if (e.ColumnIndex == colDonThaoTac.Index)
                {
                    DatHoverDon(e.RowIndex);
                }
            };
            dgvDonThuoc.CellMouseLeave += (sender, e) =>
            {
                if (e.ColumnIndex == colDonThaoTac.Index && e.RowIndex == dongHoverDon)
                {
                    DatHoverDon(-1);
                }
            };
            dgvDonThuoc.Scroll += (sender, e) => DatHoverDon(-1);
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

        private ModernDataGridView TaoBangPhieuKham()
        {
            var bang = new ModernDataGridView
            {
                AccessibleName = "Phiếu khám đủ điều kiện kê đơn", Dock = DockStyle.Fill, ReadOnly = true,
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
            bang.RowTemplate.Height = UITheme.Scale(42, 96);

            colPkMa = TaoCot("Mã phiếu", 76);
            colPkBenhNhan = TaoCot("Bệnh nhân", 100);
            colPkBenhNhan.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colPkBenhNhan.FillWeight = 100F;
            colPkSdt = TaoCot("Số điện thoại", 104);
            colPkNgay = TaoCot("Ngày lập phiếu", 136);
            colPkChanDoan = TaoCot("Chẩn đoán", 100);
            colPkChanDoan.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colPkChanDoan.FillWeight = 115F;
            colPkTaoDon = new DataGridViewButtonColumn
            {
                HeaderText = "Thao tác", Text = "Tạo đơn", UseColumnTextForButtonValue = false,
                FlatStyle = FlatStyle.Flat, SortMode = DataGridViewColumnSortMode.NotSortable,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None, Width = 86, MinimumWidth = 82,
                Resizable = DataGridViewTriState.False, Name = "colPkTaoDon"
            };
            bang.Columns.AddRange(colPkMa, colPkBenhNhan, colPkSdt, colPkNgay, colPkChanDoan, colPkTaoDon);
            return bang;
        }

        private ModernDataGridView TaoBangDonThuoc()
        {
            var bang = new ModernDataGridView
            {
                AccessibleName = "Danh sách đơn thuốc của tôi", Dock = DockStyle.Fill, ReadOnly = true,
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
            bang.RowTemplate.Height = UITheme.Scale(52, 96);

            colDonMa = TaoCot("Mã đơn", 72);
            colDonBenhNhan = TaoCot("Bệnh nhân", 100);
            colDonBenhNhan.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colDonBenhNhan.FillWeight = 100F;
            colDonSdt = TaoCot("Số điện thoại", 104);
            colDonMaPhieu = TaoCot("Mã phiếu khám", 92);
            colDonNgay = TaoCot("Ngày kê đơn", 136);
            colDonTrangThai = TaoCot("Trạng thái", 104);
            colDonThaoTac = new DataGridViewButtonColumn
            {
                HeaderText = "Thao tác", Text = "Xem đơn", UseColumnTextForButtonValue = false,
                FlatStyle = FlatStyle.Flat, SortMode = DataGridViewColumnSortMode.NotSortable,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None, Width = 96, MinimumWidth = 86,
                Resizable = DataGridViewTriState.False, Name = "colDonThaoTac"
            };
            bang.Columns.AddRange(colDonMa, colDonBenhNhan, colDonSdt, colDonMaPhieu, colDonNgay, colDonTrangThai,
                colDonThaoTac);
            return bang;
        }

        private static DataGridViewTextBoxColumn TaoCot(string ten, int width)
        {
            return new DataGridViewTextBoxColumn
            {
                HeaderText = ten, SortMode = DataGridViewColumnSortMode.NotSortable,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None, Width = width, MinimumWidth = width
            };
        }
    }
}
