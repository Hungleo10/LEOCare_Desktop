using System.Drawing;
using System.Windows.Forms;
using LEOCare.Models;

namespace LEOCare.GUI
{
    partial class UcQuanLyThuoc
    {
        private Panel pnlTrang;
        private TableLayoutPanel boCuc;
        private TableLayoutPanel bangThe;
        private ModernStatCard[] cacThe;
        private ModernSurface theDanhSach;
        private TableLayoutPanel noiDung;
        private FlowLayoutPanel thanhLoc;
        private FlowLayoutPanel thanhNut;
        private ModernTextField txtTuKhoa;
        private ComboBox cboKinhDoanh;
        private ComboBox cboTonKho;
        private ModernButton btnTim;
        private ModernButton btnLamMoi;
        private ModernButton btnThem;
        private ModernButton btnSua;
        private ModernButton btnXoa;
        private Label lblTrangThai;
        private Label lblRong;
        private TableLayoutPanel pnlRong;
        private ModernDataGridView bangThuoc;
        private DataGridViewTextBoxColumn colTen;
        private DataGridViewTextBoxColumn colGia;
        private DataGridViewTextBoxColumn colSoLuong;
        private DataGridViewTextBoxColumn colKinhDoanh;
        private DataGridViewTextBoxColumn colTonKho;
        private DataGridViewButtonColumn colChiTiet;

        private void InitializeComponent()
        {
            SuspendLayout();
            Font = new Font("Segoe UI", 9F);
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = UITheme.Background;
            ForeColor = UITheme.Text;
            Name = "UcQuanLyThuoc";
            Size = new Size(920, 640);

            pnlTrang = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Margin = new Padding(0) };
            boCuc = GiaoDienThuoc.BangMotCot();
            boCuc.Dock = DockStyle.Top;
            boCuc.Height = 640;
            boCuc.Padding = new Padding(18);
            boCuc.RowCount = 2;
            boCuc.RowStyles.Add(new RowStyle(SizeType.Absolute, 136F));
            boCuc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            bangThe = new TableLayoutPanel { Dock = DockStyle.Fill, Margin = new Padding(0) };
            cacThe = new[]
            {
                TaoThe("Tổng số thuốc", UIIcon.Medicine),
                TaoThe("Đang kinh doanh", UIIcon.Save),
                TaoThe("Sắp hết hàng", UIIcon.Schedule),
                TaoThe("Hết hàng", UIIcon.MedicalRecord)
            };
            boCuc.Controls.Add(bangThe, 0, 0);

            theDanhSach = new ModernSurface
            {
                Dock = DockStyle.Fill, BackColor = UITheme.Background, Margin = new Padding(0), Padding = new Padding(16)
            };
            noiDung = GiaoDienThuoc.BangMotCot();
            noiDung.BackColor = UITheme.Surface;
            noiDung.RowCount = 5;
            noiDung.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
            noiDung.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            noiDung.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            noiDung.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            noiDung.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var dau = GiaoDienThuoc.BangMotCot();
            dau.RowCount = 2;
            dau.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            dau.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            Label tieuDe = GiaoDienThuoc.TaoNhan("Danh mục thuốc");
            tieuDe.Dock = DockStyle.Fill;
            tieuDe.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            Label moTa = GiaoDienThuoc.TaoNhan("Theo dõi giá bán, trạng thái kinh doanh và tồn kho.");
            moTa.ForeColor = UITheme.Muted;
            moTa.Dock = DockStyle.Fill;
            dau.Controls.Add(tieuDe, 0, 0);
            dau.Controls.Add(moTa, 0, 1);
            noiDung.Controls.Add(dau, 0, 0);

            thanhLoc = TaoThanh();
            txtTuKhoa = new ModernTextField
            {
                AccessibleName = "Tìm theo tên thuốc hoặc hoạt chất",
                PlaceholderText = "Tên thuốc hoặc hoạt chất…", Icon = UIIcon.Search,
                Size = new Size(188, 36), Margin = new Padding(0, 0, 8, 5)
            };
            cboKinhDoanh = TaoBoLoc("Lọc trạng thái kinh doanh",
                "Mọi trạng thái", "Đang kinh doanh", "Ngừng kinh doanh");
            cboTonKho = TaoBoLoc("Lọc tình trạng tồn kho", "Mọi mức tồn kho", "Hết hàng", "Sắp hết hàng", "Còn hàng");
            btnTim = GiaoDienThuoc.Nut("Tìm", UIIcon.None);
            btnLamMoi = GiaoDienThuoc.Nut("Làm mới", UIIcon.Refresh);
            thanhLoc.Controls.AddRange(new Control[] { txtTuKhoa, cboKinhDoanh, cboTonKho, btnTim, btnLamMoi });
            noiDung.Controls.Add(thanhLoc, 0, 1);

            thanhNut = TaoThanh();
            btnThem = GiaoDienThuoc.Nut("Thêm thuốc", UIIcon.Add, ModernButtonTone.Primary);
            btnSua = GiaoDienThuoc.Nut("Chỉnh sửa", UIIcon.Edit);
            btnXoa = GiaoDienThuoc.Nut("Xóa thuốc", UIIcon.Delete, ModernButtonTone.Danger);
            thanhNut.Controls.AddRange(new Control[] { btnThem, btnSua, btnXoa });
            foreach (ModernButton nut in new[] { btnTim, btnLamMoi, btnThem, btnSua, btnXoa })
            {
                nut.Margin = new Padding(0, 0, 8, 5);
            }

            noiDung.Controls.Add(thanhNut, 0, 2);
            lblTrangThai = GiaoDienThuoc.TaoNhan();
            lblTrangThai.Dock = DockStyle.Fill;
            noiDung.Controls.Add(lblTrangThai, 0, 3);

            var pnlDanhSach = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0) };
            bangThuoc = TaoBangThuoc();
            pnlRong = GiaoDienThuoc.BangMotCot();
            pnlRong.RowCount = 4;
            pnlRong.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlRong.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            pnlRong.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            pnlRong.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            var iconRong = new ModernIconBadge
            {
                Icon = UIIcon.Medicine, Anchor = AnchorStyles.None, BackColor = UITheme.Surface,
                Size = new Size(40, 40), Margin = new Padding(0)
            };
            lblRong = GiaoDienThuoc.TaoNhan();
            lblRong.Dock = DockStyle.Fill;
            lblRong.TextAlign = ContentAlignment.MiddleCenter;
            pnlRong.Controls.Add(iconRong, 0, 1);
            pnlRong.Controls.Add(lblRong, 0, 2);
            pnlRong.Visible = false;
            pnlDanhSach.Controls.Add(bangThuoc);
            pnlDanhSach.Controls.Add(pnlRong);
            noiDung.Controls.Add(pnlDanhSach, 0, 4);

            theDanhSach.Controls.Add(noiDung);
            boCuc.Controls.Add(theDanhSach, 0, 1);
            pnlTrang.Controls.Add(boCuc);
            Controls.Add(pnlTrang);
            DatTheThongKe(4);
            soCotThe = 4;

            pnlTrang.SizeChanged += (sender, e) => SapXepTrang();
            txtTuKhoa.KeyDown += TuKhoa_KeyDown;
            cboKinhDoanh.SelectionChangeCommitted += Loc_SelectionChangeCommitted;
            cboTonKho.SelectionChangeCommitted += Loc_SelectionChangeCommitted;
            btnTim.Click += Tim_Click;
            btnLamMoi.Click += LamMoi_Click;
            btnThem.Click += Them_Click;
            btnSua.Click += Sua_Click;
            btnXoa.Click += Xoa_Click;
            bangThuoc.CellContentClick += Bang_CellContentClick;
            bangThuoc.CellFormatting += Bang_CellFormatting;
            bangThuoc.CellPainting += Bang_CellPainting;
            bangThuoc.SelectionChanged += (sender, e) =>
            {
                if (ConHienThi)
                {
                    CapNhatNut();
                }
            };
            bangThuoc.CellMouseEnter += (sender, e) =>
            {
                if (e.ColumnIndex == colChiTiet.Index)
                {
                    DatHover(e.RowIndex);
                }
            };
            bangThuoc.CellMouseLeave += (sender, e) =>
            {
                if (e.ColumnIndex == colChiTiet.Index && e.RowIndex == dongHover)
                {
                    DatHover(-1);
                }
            };
            bangThuoc.Scroll += (sender, e) => DatHover(-1);
            ResumeLayout(false);
        }

        private static ModernStatCard TaoThe(string ten, UIIcon icon)
        {
            return new ModernStatCard { Title = ten, Icon = icon, Dock = DockStyle.Fill, BackColor = UITheme.Background };
        }

        private static FlowLayoutPanel TaoThanh()
        {
            return new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = true, Margin = new Padding(0) };
        }

        private static ComboBox TaoBoLoc(string ten, params object[] cacMuc)
        {
            var cbo = new ComboBox
            {
                AccessibleName = ten, FlatStyle = FlatStyle.Flat, DropDownStyle = ComboBoxStyle.DropDownList,
                Margin = new Padding(0, 7, 8, 5)
            };
            cbo.Items.AddRange(cacMuc);
            return cbo;
        }

        private ModernDataGridView TaoBangThuoc()
        {
            var bang = new ModernDataGridView
            {
                AccessibleName = "Danh sách thuốc", Dock = DockStyle.Fill, ReadOnly = true, MultiSelect = false,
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
            bang.AlternatingRowsDefaultCellStyle.BackColor = UITheme.Background;
            colTen = TaoCot("Tên thuốc", nameof(ThuocDTO.TenThuoc));
            colTen.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colGia = TaoCot("Giá bán", nameof(ThuocDTO.Gia));
            colSoLuong = TaoCot("Tồn kho", nameof(ThuocDTO.SoLuongTon));
            colGia.DefaultCellStyle.Alignment = colSoLuong.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colKinhDoanh = TaoCot("Kinh doanh", nameof(ThuocDTO.TrangThai));
            colTonKho = TaoCot("Tình trạng tồn", nameof(ThuocDTO.TonKho));
            colChiTiet = new DataGridViewButtonColumn
            {
                HeaderText = "Thao tác", Text = "Xem chi tiết", UseColumnTextForButtonValue = true,
                FlatStyle = FlatStyle.Flat, SortMode = DataGridViewColumnSortMode.NotSortable,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None, Resizable = DataGridViewTriState.False
            };
            bang.Columns.AddRange(TaoCot("Mã", nameof(ThuocDTO.MaThuoc)), colTen, TaoCot("Đơn vị tính", nameof(ThuocDTO.DonViTinh)),
                colGia, colSoLuong, colKinhDoanh, colTonKho, colChiTiet);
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
