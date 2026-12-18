using System.Drawing;
using System.Windows.Forms;

namespace LEOCare.GUI
{
    partial class UcQuanLyChuyenKhoa
    {
        private TableLayoutPanel boCuc;
        private ModernSurface theDem;
        private TableLayoutPanel boCucDem;
        private ModernIconBadge iconDem;
        private Label lblLoaiSoLuong;
        private Label lblSoLuong;
        private ModernSurface theDanhSach;
        private TableLayoutPanel boCucDanhSach;
        private TableLayoutPanel dauDanhSach;
        private Label lblTieuDe;
        private Label lblMoTaDanhSach;
        private TableLayoutPanel thanhCongCu;
        private ModernTextField txtTuKhoa;
        private ModernButton btnTim;
        private ModernButton btnLamMoi;
        private ModernButton btnThem;
        private ModernButton btnSua;
        private ModernButton btnXoa;
        private Label lblTrangThai;
        private Panel pnlDanhSach;
        private TableLayoutPanel pnlRong;
        private ModernIconBadge iconRong;
        private Label lblTieuDeRong;
        private Label lblGoiYRong;
        private ModernDataGridView dgvChuyenKhoa;
        private DataGridViewTextBoxColumn colMa;
        private DataGridViewTextBoxColumn colTen;
        private DataGridViewTextBoxColumn colMoTa;

        private void InitializeComponent()
        {
            this.boCuc = new TableLayoutPanel();
            this.theDem = new ModernSurface();
            this.boCucDem = new TableLayoutPanel();
            this.iconDem = new ModernIconBadge();
            this.lblLoaiSoLuong = new Label();
            this.lblSoLuong = new Label();
            this.theDanhSach = new ModernSurface();
            this.boCucDanhSach = new TableLayoutPanel();
            this.dauDanhSach = new TableLayoutPanel();
            this.lblTieuDe = new Label();
            this.lblMoTaDanhSach = new Label();
            this.thanhCongCu = new TableLayoutPanel();
            this.txtTuKhoa = new ModernTextField();
            this.btnTim = new ModernButton();
            this.btnLamMoi = new ModernButton();
            this.btnThem = new ModernButton();
            this.btnSua = new ModernButton();
            this.btnXoa = new ModernButton();
            this.lblTrangThai = new Label();
            this.pnlDanhSach = new Panel();
            this.pnlRong = new TableLayoutPanel();
            this.iconRong = new ModernIconBadge();
            this.lblTieuDeRong = new Label();
            this.lblGoiYRong = new Label();
            this.dgvChuyenKhoa = new ModernDataGridView();
            this.colMa = new DataGridViewTextBoxColumn();
            this.colTen = new DataGridViewTextBoxColumn();
            this.colMoTa = new DataGridViewTextBoxColumn();
            this.boCuc.SuspendLayout();
            this.theDem.SuspendLayout();
            this.boCucDem.SuspendLayout();
            this.theDanhSach.SuspendLayout();
            this.boCucDanhSach.SuspendLayout();
            this.dauDanhSach.SuspendLayout();
            this.thanhCongCu.SuspendLayout();
            this.pnlDanhSach.SuspendLayout();
            this.pnlRong.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)this.dgvChuyenKhoa).BeginInit();
            this.SuspendLayout();
            //
            // boCuc
            //
            this.boCuc.ColumnCount = 1;
            this.boCuc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.boCuc.RowCount = 2;
            this.boCuc.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
            this.boCuc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.boCuc.Controls.Add(this.theDem, 0, 0);
            this.boCuc.Controls.Add(this.theDanhSach, 0, 1);
            this.boCuc.Dock = DockStyle.Fill;
            this.boCuc.Name = "boCuc";
            this.boCuc.Padding = new Padding(18);
            //
            // theDem
            //
            this.theDem.Controls.Add(this.boCucDem);
            this.theDem.Dock = DockStyle.Left;
            this.theDem.Margin = new Padding(0, 0, 0, 12);
            this.theDem.Name = "theDem";
            this.theDem.Padding = new Padding(14, 8, 14, 8);
            this.theDem.Width = 280;
            //
            // boCucDem
            //
            this.boCucDem.ColumnCount = 2;
            this.boCucDem.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 54F));
            this.boCucDem.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.boCucDem.RowCount = 2;
            this.boCucDem.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            this.boCucDem.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.boCucDem.Controls.Add(this.iconDem, 0, 0);
            this.boCucDem.SetRowSpan(this.iconDem, 2);
            this.boCucDem.Controls.Add(this.lblLoaiSoLuong, 1, 0);
            this.boCucDem.Controls.Add(this.lblSoLuong, 1, 1);
            this.boCucDem.Dock = DockStyle.Fill;
            this.boCucDem.Name = "boCucDem";
            //
            // iconDem
            //
            this.iconDem.Anchor = AnchorStyles.Left;
            this.iconDem.Icon = UIIcon.Specialty;
            this.iconDem.Margin = new Padding(0);
            this.iconDem.Name = "iconDem";
            this.iconDem.Size = new Size(42, 42);
            //
            // lblLoaiSoLuong
            //
            this.lblLoaiSoLuong.Dock = DockStyle.Fill;
            this.lblLoaiSoLuong.Margin = new Padding(0);
            this.lblLoaiSoLuong.Name = "lblLoaiSoLuong";
            this.lblLoaiSoLuong.Text = "Số chuyên khoa";
            this.lblLoaiSoLuong.TextAlign = ContentAlignment.BottomLeft;
            //
            // lblSoLuong
            //
            this.lblSoLuong.Dock = DockStyle.Fill;
            this.lblSoLuong.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            this.lblSoLuong.Margin = new Padding(0);
            this.lblSoLuong.Name = "lblSoLuong";
            this.lblSoLuong.Text = "—";
            this.lblSoLuong.TextAlign = ContentAlignment.MiddleLeft;
            //
            // theDanhSach
            //
            this.theDanhSach.Controls.Add(this.boCucDanhSach);
            this.theDanhSach.Dock = DockStyle.Fill;
            this.theDanhSach.Margin = new Padding(0);
            this.theDanhSach.Name = "theDanhSach";
            this.theDanhSach.Padding = new Padding(16);
            //
            // boCucDanhSach
            //
            this.boCucDanhSach.ColumnCount = 1;
            this.boCucDanhSach.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.boCucDanhSach.RowCount = 4;
            this.boCucDanhSach.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            this.boCucDanhSach.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            this.boCucDanhSach.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            this.boCucDanhSach.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.boCucDanhSach.Controls.Add(this.dauDanhSach, 0, 0);
            this.boCucDanhSach.Controls.Add(this.thanhCongCu, 0, 1);
            this.boCucDanhSach.Controls.Add(this.lblTrangThai, 0, 2);
            this.boCucDanhSach.Controls.Add(this.pnlDanhSach, 0, 3);
            this.boCucDanhSach.Dock = DockStyle.Fill;
            this.boCucDanhSach.Name = "boCucDanhSach";
            //
            // dauDanhSach
            //
            this.dauDanhSach.ColumnCount = 4;
            this.dauDanhSach.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.dauDanhSach.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 96F));
            this.dauDanhSach.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 86F));
            this.dauDanhSach.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 86F));
            this.dauDanhSach.RowCount = 2;
            this.dauDanhSach.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            this.dauDanhSach.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.dauDanhSach.Controls.Add(this.lblTieuDe, 0, 0);
            this.dauDanhSach.Controls.Add(this.lblMoTaDanhSach, 0, 1);
            this.dauDanhSach.Controls.Add(this.btnThem, 1, 0);
            this.dauDanhSach.Controls.Add(this.btnSua, 2, 0);
            this.dauDanhSach.Controls.Add(this.btnXoa, 3, 0);
            this.dauDanhSach.SetRowSpan(this.btnThem, 2);
            this.dauDanhSach.SetRowSpan(this.btnSua, 2);
            this.dauDanhSach.SetRowSpan(this.btnXoa, 2);
            this.dauDanhSach.Dock = DockStyle.Fill;
            this.dauDanhSach.Margin = new Padding(0);
            this.dauDanhSach.Name = "dauDanhSach";
            this.dauDanhSach.TabIndex = 1;
            //
            // lblTieuDe
            //
            this.lblTieuDe.AutoEllipsis = true;
            this.lblTieuDe.Dock = DockStyle.Fill;
            this.lblTieuDe.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblTieuDe.Margin = new Padding(0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Text = "Danh sách chuyên khoa";
            //
            // lblMoTaDanhSach
            //
            this.lblMoTaDanhSach.Dock = DockStyle.Fill;
            this.lblMoTaDanhSach.Margin = new Padding(0, 0, 8, 0);
            this.lblMoTaDanhSach.Name = "lblMoTaDanhSach";
            this.lblMoTaDanhSach.Text = "Theo dõi tên và mô tả của từng chuyên khoa.";
            //
            // thanhCongCu
            //
            this.thanhCongCu.ColumnCount = 4;
            this.thanhCongCu.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 236F));
            this.thanhCongCu.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 86F));
            this.thanhCongCu.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 118F));
            this.thanhCongCu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.thanhCongCu.RowCount = 1;
            this.thanhCongCu.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.thanhCongCu.Controls.Add(this.txtTuKhoa, 0, 0);
            this.thanhCongCu.Controls.Add(this.btnTim, 1, 0);
            this.thanhCongCu.Controls.Add(this.btnLamMoi, 2, 0);
            this.thanhCongCu.Dock = DockStyle.Fill;
            this.thanhCongCu.Margin = new Padding(0);
            this.thanhCongCu.Name = "thanhCongCu";
            this.thanhCongCu.TabIndex = 0;
            //
            // txtTuKhoa
            //
            this.txtTuKhoa.AccessibleName = "Tìm theo tên chuyên khoa";
            this.txtTuKhoa.Dock = DockStyle.Fill;
            this.txtTuKhoa.Icon = UIIcon.Search;
            this.txtTuKhoa.Margin = new Padding(0, 2, 8, 2);
            this.txtTuKhoa.Name = "txtTuKhoa";
            this.txtTuKhoa.PlaceholderText = "Tìm theo tên chuyên khoa…";
            this.txtTuKhoa.TabIndex = 0;
            this.txtTuKhoa.KeyDown += new KeyEventHandler(this.txtTuKhoa_KeyDown);
            //
            // btnTim
            //
            this.btnTim.Dock = DockStyle.Fill;
            this.btnTim.Icon = UIIcon.Search;
            this.btnTim.Margin = new Padding(0, 2, 6, 2);
            this.btnTim.Name = "btnTim";
            this.btnTim.PaintParentBackColor = true;
            this.btnTim.TabIndex = 1;
            this.btnTim.Text = "Tìm";
            this.btnTim.Tone = ModernButtonTone.Neutral;
            this.btnTim.Click += new System.EventHandler(this.btnTim_Click);
            //
            // btnLamMoi
            //
            this.btnLamMoi.Dock = DockStyle.Fill;
            this.btnLamMoi.Icon = UIIcon.Refresh;
            this.btnLamMoi.Margin = new Padding(0, 2, 6, 2);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.PaintParentBackColor = true;
            this.btnLamMoi.TabIndex = 2;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.Tone = ModernButtonTone.Neutral;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            //
            // btnThem
            //
            this.btnThem.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.btnThem.Height = 38;
            this.btnThem.Icon = UIIcon.Add;
            this.btnThem.Margin = new Padding(0, 0, 6, 0);
            this.btnThem.Name = "btnThem";
            this.btnThem.PaintParentBackColor = true;
            this.btnThem.TabIndex = 0;
            this.btnThem.Text = "Thêm";
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            //
            // btnSua
            //
            this.btnSua.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.btnSua.Enabled = false;
            this.btnSua.Height = 38;
            this.btnSua.Icon = UIIcon.Edit;
            this.btnSua.Margin = new Padding(0, 0, 6, 0);
            this.btnSua.Name = "btnSua";
            this.btnSua.PaintParentBackColor = true;
            this.btnSua.TabIndex = 1;
            this.btnSua.Text = "Sửa";
            this.btnSua.Tone = ModernButtonTone.Neutral;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            //
            // btnXoa
            //
            this.btnXoa.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.btnXoa.Enabled = false;
            this.btnXoa.Height = 38;
            this.btnXoa.Icon = UIIcon.Delete;
            this.btnXoa.Margin = new Padding(0);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.PaintParentBackColor = true;
            this.btnXoa.TabIndex = 2;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.Tone = ModernButtonTone.Danger;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            //
            // lblTrangThai
            //
            this.lblTrangThai.AutoEllipsis = true;
            this.lblTrangThai.Dock = DockStyle.Fill;
            this.lblTrangThai.Margin = new Padding(0);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.TextAlign = ContentAlignment.MiddleLeft;
            //
            // pnlDanhSach
            //
            this.pnlDanhSach.Controls.Add(this.dgvChuyenKhoa);
            this.pnlDanhSach.Controls.Add(this.pnlRong);
            this.pnlDanhSach.Dock = DockStyle.Fill;
            this.pnlDanhSach.Margin = new Padding(0);
            this.pnlDanhSach.Name = "pnlDanhSach";
            this.pnlDanhSach.TabIndex = 2;
            //
            // pnlRong
            //
            this.pnlRong.ColumnCount = 1;
            this.pnlRong.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.pnlRong.RowCount = 5;
            this.pnlRong.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            this.pnlRong.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            this.pnlRong.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            this.pnlRong.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            this.pnlRong.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            this.pnlRong.Controls.Add(this.iconRong, 0, 1);
            this.pnlRong.Controls.Add(this.lblTieuDeRong, 0, 2);
            this.pnlRong.Controls.Add(this.lblGoiYRong, 0, 3);
            this.pnlRong.Dock = DockStyle.Fill;
            this.pnlRong.Name = "pnlRong";
            this.pnlRong.Visible = false;
            //
            // iconRong
            //
            this.iconRong.Anchor = AnchorStyles.None;
            this.iconRong.Icon = UIIcon.Specialty;
            this.iconRong.Margin = new Padding(0);
            this.iconRong.Name = "iconRong";
            this.iconRong.Size = new Size(44, 44);
            //
            // lblTieuDeRong
            //
            this.lblTieuDeRong.Dock = DockStyle.Fill;
            this.lblTieuDeRong.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblTieuDeRong.Margin = new Padding(0);
            this.lblTieuDeRong.Name = "lblTieuDeRong";
            this.lblTieuDeRong.Text = "Chưa có chuyên khoa";
            this.lblTieuDeRong.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblGoiYRong
            //
            this.lblGoiYRong.Dock = DockStyle.Fill;
            this.lblGoiYRong.Margin = new Padding(0);
            this.lblGoiYRong.Name = "lblGoiYRong";
            this.lblGoiYRong.Text = "Chọn Thêm để tạo chuyên khoa đầu tiên.";
            this.lblGoiYRong.TextAlign = ContentAlignment.TopCenter;
            //
            // dgvChuyenKhoa
            //
            this.dgvChuyenKhoa.AccessibleName = "Danh sách chuyên khoa";
            this.dgvChuyenKhoa.AllowUserToAddRows = false;
            this.dgvChuyenKhoa.AllowUserToDeleteRows = false;
            this.dgvChuyenKhoa.AllowUserToResizeRows = false;
            this.dgvChuyenKhoa.AutoGenerateColumns = false;
            this.dgvChuyenKhoa.BorderStyle = BorderStyle.None;
            this.dgvChuyenKhoa.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvChuyenKhoa.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvChuyenKhoa.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            this.dgvChuyenKhoa.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.dgvChuyenKhoa.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            this.dgvChuyenKhoa.Columns.AddRange(this.colMa, this.colTen, this.colMoTa);
            this.dgvChuyenKhoa.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            this.dgvChuyenKhoa.Dock = DockStyle.Fill;
            this.dgvChuyenKhoa.EnableHeadersVisualStyles = false;
            this.dgvChuyenKhoa.Margin = new Padding(0);
            this.dgvChuyenKhoa.MultiSelect = false;
            this.dgvChuyenKhoa.Name = "dgvChuyenKhoa";
            this.dgvChuyenKhoa.ReadOnly = true;
            this.dgvChuyenKhoa.RowHeadersVisible = false;
            this.dgvChuyenKhoa.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvChuyenKhoa.TabIndex = 1;
            this.dgvChuyenKhoa.SelectionChanged += new System.EventHandler(this.dgvChuyenKhoa_SelectionChanged);
            //
            // colMa, colTen, colMoTa
            //
            this.colMa.DataPropertyName = "MaChuyenKhoa";
            this.colMa.HeaderText = "Mã";
            this.colMa.Name = "colMa";
            this.colMa.SortMode = DataGridViewColumnSortMode.NotSortable;
            this.colMa.Width = 76;
            this.colTen.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            this.colTen.DataPropertyName = "TenChuyenKhoa";
            this.colTen.FillWeight = 40F;
            this.colTen.HeaderText = "Tên chuyên khoa";
            this.colTen.MinimumWidth = 120;
            this.colTen.Name = "colTen";
            this.colTen.SortMode = DataGridViewColumnSortMode.NotSortable;
            this.colMoTa.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            this.colMoTa.DataPropertyName = "MoTa";
            this.colMoTa.FillWeight = 60F;
            this.colMoTa.HeaderText = "Mô tả";
            this.colMoTa.Name = "colMoTa";
            this.colMoTa.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // UcQuanLyChuyenKhoa
            //
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.Controls.Add(this.boCuc);
            this.Font = new Font("Segoe UI", 9F);
            this.Name = "UcQuanLyChuyenKhoa";
            this.Size = new Size(840, 540);
            this.thanhCongCu.ResumeLayout(false);
            this.dauDanhSach.ResumeLayout(false);
            this.boCucDem.ResumeLayout(false);
            this.theDem.ResumeLayout(false);
            this.pnlRong.ResumeLayout(false);
            this.pnlDanhSach.ResumeLayout(false);
            this.boCucDanhSach.ResumeLayout(false);
            this.theDanhSach.ResumeLayout(false);
            this.boCuc.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)this.dgvChuyenKhoa).EndInit();
            this.ResumeLayout(false);
        }
    }
}
