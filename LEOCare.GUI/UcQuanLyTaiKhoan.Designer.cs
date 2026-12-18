using System.Drawing;
using System.Windows.Forms;
using LEOCare.Models;

namespace LEOCare.GUI
{
    partial class UcQuanLyTaiKhoan
    {
        private ModernStatCard theTong;
        private ModernStatCard theHoatDong;
        private ModernStatCard theBiKhoa;
        private ModernTextField txtTuKhoa;
        private ComboBox cboVaiTro;
        private ComboBox cboTrangThai;
        private ModernButton btnTim;
        private ModernButton btnLamMoi;
        private ModernButton btnThem;
        private ModernButton btnSua;
        private ModernButton btnDatLai;
        private ModernButton btnDoiTrangThai;
        private ModernButton btnXoaMem;
        private Label lblTrangThai;
        private TableLayoutPanel pnlRong;
        private Label lblRong;
        private ModernDataGridView bangTaiKhoan;
        private DataGridViewTextBoxColumn colVaiTro;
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
            Name = "UcQuanLyTaiKhoan";
            Size = new Size(900, 630);

            var boCuc = GiaoDienTaiKhoan.BangMotCot();
            boCuc.Padding = new Padding(18);
            boCuc.RowCount = 2;
            boCuc.RowStyles.Add(new RowStyle(SizeType.Absolute, 136F));
            boCuc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            var thongKe = new TableLayoutPanel
            {
                ColumnCount = 3, RowCount = 1, Dock = DockStyle.Fill, Margin = new Padding(0, 0, 0, 12)
            };
            thongKe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            thongKe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            thongKe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            thongKe.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            theTong = new ModernStatCard
            {
                Title = "Tổng tài khoản", Icon = UIIcon.Account, Dock = DockStyle.Fill,
                BackColor = UITheme.Background, Margin = new Padding(0, 0, 10, 0)
            };
            theHoatDong = new ModernStatCard
            {
                Title = "Đang hoạt động", Icon = UIIcon.Save, Dock = DockStyle.Fill,
                BackColor = UITheme.Background, Margin = new Padding(0, 0, 10, 0)
            };
            theBiKhoa = new ModernStatCard
            {
                Title = "Bị khóa", Icon = UIIcon.Account, Dock = DockStyle.Fill,
                BackColor = UITheme.Background, Margin = new Padding(0)
            };
            thongKe.Controls.Add(theTong, 0, 0);
            thongKe.Controls.Add(theHoatDong, 1, 0);
            thongKe.Controls.Add(theBiKhoa, 2, 0);
            boCuc.Controls.Add(thongKe, 0, 0);

            var theDanhSach = new ModernSurface
            {
                Dock = DockStyle.Fill, Margin = new Padding(0), Padding = new Padding(16),
                BackColor = UITheme.Background
            };
            var noiDung = GiaoDienTaiKhoan.BangMotCot();
            noiDung.BackColor = UITheme.Surface;
            noiDung.RowCount = 5;
            noiDung.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F));
            noiDung.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            noiDung.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            noiDung.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            noiDung.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var dauDanhSach = GiaoDienTaiKhoan.BangMotCot();
            dauDanhSach.RowCount = 2;
            dauDanhSach.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            dauDanhSach.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            var tieuDe = GiaoDienTaiKhoan.Nhan("Danh sách tài khoản", true);
            tieuDe.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            dauDanhSach.Controls.Add(tieuDe, 0, 0);
            dauDanhSach.Controls.Add(GiaoDienTaiKhoan.Nhan("Quản lý tên đăng nhập, vai trò và trạng thái truy cập."), 0, 1);
            noiDung.Controls.Add(dauDanhSach, 0, 0);

            var thanhLoc = new TableLayoutPanel
            {
                ColumnCount = 5, RowCount = 1, Dock = DockStyle.Fill, Margin = new Padding(0), TabIndex = 0
            };
            thanhLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            thanhLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 104F));
            thanhLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 128F));
            thanhLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 58F));
            thanhLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 88F));
            thanhLoc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            txtTuKhoa = new ModernTextField
            {
                AccessibleName = "Tìm theo tên đăng nhập", PlaceholderText = "Tên đăng nhập…", Icon = UIIcon.Search,
                Anchor = AnchorStyles.Left | AnchorStyles.Right, Margin = new Padding(0, 0, 6, 0), Height = 34, TabIndex = 0
            };
            cboVaiTro = new ComboBox
            {
                AccessibleName = "Lọc theo vai trò", DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat,
                FormattingEnabled = true, Anchor = AnchorStyles.Left | AnchorStyles.Right, Margin = new Padding(0, 0, 6, 0),
                TabIndex = 1
            };
            cboVaiTro.Format += (sender, e) =>
            {
                if (e.ListItem is string vaiTro)
                {
                    e.Value = vaiTro.Length == 0 ? "Tất cả vai trò" : GiaoDienTaiKhoan.NhanVaiTro(vaiTro).Chu;
                }
            };
            cboTrangThai = new ComboBox
            {
                AccessibleName = "Lọc theo trạng thái", DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat,
                Anchor = AnchorStyles.Left | AnchorStyles.Right, Margin = new Padding(0, 0, 6, 0), TabIndex = 2
            };
            cboTrangThai.Items.AddRange(new object[] { "Mọi trạng thái", "Đang hoạt động", "Bị khóa" });
            btnTim = GiaoDienTaiKhoan.Nut("Tìm", UIIcon.None, ModernButtonTone.Neutral);
            btnLamMoi = GiaoDienTaiKhoan.Nut("Làm mới", UIIcon.Refresh, ModernButtonTone.Neutral);
            thanhLoc.Controls.Add(txtTuKhoa, 0, 0);
            thanhLoc.Controls.Add(cboVaiTro, 1, 0);
            thanhLoc.Controls.Add(cboTrangThai, 2, 0);
            DatNutTrenThanh(thanhLoc, btnTim, 3);
            DatNutTrenThanh(thanhLoc, btnLamMoi, 4);
            noiDung.Controls.Add(thanhLoc, 0, 1);

            var thanhThaoTac = new TableLayoutPanel
            {
                ColumnCount = 5, RowCount = 1, Dock = DockStyle.Fill, Margin = new Padding(0), TabIndex = 1
            };
            foreach (float tyLe in new[] { 19F, 14F, 27F, 21F, 19F })
            {
                thanhThaoTac.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, tyLe));
            }

            thanhThaoTac.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            btnThem = GiaoDienTaiKhoan.Nut("Thêm", UIIcon.Add, ModernButtonTone.Primary);
            btnSua = GiaoDienTaiKhoan.Nut("Sửa", UIIcon.Edit, ModernButtonTone.Neutral);
            btnDatLai = GiaoDienTaiKhoan.Nut("Đặt lại mật khẩu", UIIcon.None, ModernButtonTone.Neutral);
            btnDoiTrangThai = GiaoDienTaiKhoan.Nut("Khóa", UIIcon.None, ModernButtonTone.Neutral);
            btnXoaMem = GiaoDienTaiKhoan.Nut("Xóa mềm", UIIcon.Delete, ModernButtonTone.Danger);
            DatNutTrenThanh(thanhThaoTac, btnThem, 0);
            DatNutTrenThanh(thanhThaoTac, btnSua, 1);
            DatNutTrenThanh(thanhThaoTac, btnDatLai, 2);
            DatNutTrenThanh(thanhThaoTac, btnDoiTrangThai, 3);
            DatNutTrenThanh(thanhThaoTac, btnXoaMem, 4);
            noiDung.Controls.Add(thanhThaoTac, 0, 2);
            lblTrangThai = GiaoDienTaiKhoan.Nhan(string.Empty);
            noiDung.Controls.Add(lblTrangThai, 0, 3);

            var vungBang = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0), TabIndex = 2 };
            bangTaiKhoan = TaoBang();
            pnlRong = GiaoDienTaiKhoan.BangMotCot();
            pnlRong.RowCount = 4;
            pnlRong.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlRong.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            pnlRong.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            pnlRong.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            var iconRong = new ModernIconBadge
            {
                Anchor = AnchorStyles.None, Icon = UIIcon.Account, Size = new Size(40, 40),
                BackColor = UITheme.Surface, Margin = new Padding(0)
            };
            lblRong = GiaoDienTaiKhoan.Nhan(string.Empty, true);
            lblRong.TextAlign = ContentAlignment.MiddleCenter;
            pnlRong.Controls.Add(iconRong, 0, 1);
            pnlRong.Controls.Add(lblRong, 0, 2);
            pnlRong.Visible = false;
            vungBang.Controls.Add(bangTaiKhoan);
            vungBang.Controls.Add(pnlRong);
            noiDung.Controls.Add(vungBang, 0, 4);
            theDanhSach.Controls.Add(noiDung);
            boCuc.Controls.Add(theDanhSach, 0, 1);
            Controls.Add(boCuc);

            txtTuKhoa.KeyDown += TuKhoa_KeyDown;
            cboVaiTro.SelectionChangeCommitted += Loc_SelectionChangeCommitted;
            cboTrangThai.SelectionChangeCommitted += Loc_SelectionChangeCommitted;
            btnTim.Click += Tim_Click;
            btnLamMoi.Click += LamMoi_Click;
            btnThem.Click += Them_Click;
            btnSua.Click += Sua_Click;
            btnDatLai.Click += DatLaiMatKhau_Click;
            btnDoiTrangThai.Click += DoiTrangThai_Click;
            btnXoaMem.Click += XoaMem_Click;
            bangTaiKhoan.SelectionChanged += Bang_SelectionChanged;
            bangTaiKhoan.CellContentClick += Bang_CellContentClick;
            bangTaiKhoan.CellFormatting += Bang_CellFormatting;
            bangTaiKhoan.CellPainting += Bang_CellPainting;
            bangTaiKhoan.CellMouseEnter += Bang_CellMouseEnter;
            bangTaiKhoan.CellMouseLeave += Bang_CellMouseLeave;
            bangTaiKhoan.Scroll += (sender, e) => DatHover(-1);
            ResumeLayout(false);
        }

        private ModernDataGridView TaoBang()
        {
            var bang = new ModernDataGridView
            {
                AccessibleName = "Danh sách tài khoản", AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false, AutoGenerateColumns = false, BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal, BackgroundColor = UITheme.Surface,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None, GridColor = UITheme.Line,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                Dock = DockStyle.Fill, EnableHeadersVisualStyles = false, MultiSelect = false, ReadOnly = true,
                RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, Margin = new Padding(0)
            };
            bang.ColumnHeadersDefaultCellStyle.BackColor = UITheme.Background;
            bang.ColumnHeadersDefaultCellStyle.ForeColor = UITheme.Navy;
            bang.ColumnHeadersDefaultCellStyle.SelectionBackColor = UITheme.Background;
            bang.ColumnHeadersDefaultCellStyle.SelectionForeColor = UITheme.Navy;
            bang.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            bang.DefaultCellStyle.BackColor = UITheme.Surface;
            bang.DefaultCellStyle.SelectionBackColor = UITheme.NeutralButtonHover;
            bang.DefaultCellStyle.SelectionForeColor = UITheme.Navy;
            bang.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            bang.AlternatingRowsDefaultCellStyle.BackColor = UITheme.Background;
            colVaiTro = CotVua("Vai trò", nameof(QuanLyTaiKhoanDTO.VaiTro), 102, 24F);
            colTrangThai = CotVua("Trạng thái", nameof(QuanLyTaiKhoanDTO.TrangThai), 120, 29F);
            colChiTiet = new DataGridViewButtonColumn
            {
                HeaderText = "Thao tác", Text = "Xem chi tiết", UseColumnTextForButtonValue = true,
                FlatStyle = FlatStyle.Flat, Width = 130, SortMode = DataGridViewColumnSortMode.NotSortable,
                Resizable = DataGridViewTriState.False, AutoSizeMode = DataGridViewAutoSizeColumnMode.None
            };
            bang.Columns.AddRange(new DataGridViewTextBoxColumn
            {
                HeaderText = "Mã", DataPropertyName = nameof(QuanLyTaiKhoanDTO.MaTaiKhoan), Width = 56,
                SortMode = DataGridViewColumnSortMode.NotSortable
            }, CotVua("Tên đăng nhập", nameof(QuanLyTaiKhoanDTO.TenDangNhap), 104, 47F), colVaiTro, colTrangThai, colChiTiet);
            return bang;
        }

        private static DataGridViewTextBoxColumn CotVua(string tieuDe, string thuocTinh, int rongToiThieu, float tyLe)
        {
            return new DataGridViewTextBoxColumn
            {
                HeaderText = tieuDe, DataPropertyName = thuocTinh, MinimumWidth = rongToiThieu, FillWeight = tyLe,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, SortMode = DataGridViewColumnSortMode.NotSortable
            };
        }

        private static void DatNutTrenThanh(TableLayoutPanel thanh, ModernButton nut, int cot)
        {
            nut.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            nut.Height = 34;
            nut.Margin = new Padding(0, 0, cot + 1 == thanh.ColumnCount ? 0 : 6, 0);
            nut.TabIndex = cot;
            thanh.Controls.Add(nut, cot, 0);
        }
    }
}
