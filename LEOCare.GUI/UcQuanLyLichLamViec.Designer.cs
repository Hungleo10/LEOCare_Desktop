using System;
using System.Drawing;
using System.Windows.Forms;
using LEOCare.Models;

namespace LEOCare.GUI
{
    partial class UcQuanLyLichLamViec
    {
        private ModernStatCard theBacSi;
        private ModernStatCard theCaTuan;
        private ModernStatCard theHomNay;
        private TableLayoutPanel noiDung;
        private TableLayoutPanel thanhLoc;
        private FlowLayoutPanel thanhCheDo;
        private FlowLayoutPanel thanhDieuHuong;
        private FlowLayoutPanel thanhNgay;
        private ModernTextField txtTuKhoa;
        private ModernTextField txtTuNgay;
        private ModernTextField txtDenNgay;
        private ComboBox cboChuyenKhoa;
        private ComboBox cboBacSi;
        private ModernButton btnLamMoi;
        private ModernButton btnDanhSach;
        private ModernButton btnLichTuan;
        private ModernButton btnTuanTruoc;
        private ModernButton btnTuanSau;
        private ModernButton btnTuanNay;
        private ModernButton btnThem;
        private ModernButton btnInLich;
        private ContextMenuStrip menuInLich;
        private Label lblKhoangTuan;
        private Label lblTuanDanhSach;
        private Label lblTrangThai;
        private Label lblRong;
        private ModernDataGridView bangLich;
        private DataGridViewTextBoxColumn colNgay;
        private DataGridViewTextBoxColumn colBatDau;
        private DataGridViewTextBoxColumn colKetThuc;
        private DataGridViewButtonColumn colChiTiet;
        private MaTranLichTuan bangTuan;

        private void InitializeComponent()
        {
            SuspendLayout();
            Font = new Font("Segoe UI", 9F);
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = UITheme.Background;
            ForeColor = UITheme.Text;
            Name = "UcQuanLyLichLamViec";
            Size = new Size(920, 660);

            var boCuc = GiaoDienLichLamViec.MotCot();
            boCuc.Padding = new Padding(16);
            boCuc.RowCount = 2;
            boCuc.RowStyles.Add(new RowStyle(SizeType.Absolute, 124F));
            boCuc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            var thongKe = new TableLayoutPanel
            {
                ColumnCount = 3, RowCount = 1, Dock = DockStyle.Fill, Margin = new Padding(0, 0, 0, 8)
            };
            foreach (float tiLe in new[] { 33.33F, 33.34F, 33.33F })
            {
                thongKe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, tiLe));
            }
            theBacSi = TaoThe("Bác sĩ có ca trong tuần", UIIcon.Doctor, 10);
            theCaTuan = TaoThe("Số ca trong tuần", UIIcon.Schedule, 10);
            theHomNay = TaoThe("Số ca hôm nay", UIIcon.Appointment, 0);
            thongKe.Controls.Add(theBacSi, 0, 0);
            thongKe.Controls.Add(theCaTuan, 1, 0);
            thongKe.Controls.Add(theHomNay, 2, 0);
            boCuc.Controls.Add(thongKe, 0, 0);

            var theLich = new ModernSurface
            {
                Dock = DockStyle.Fill, BackColor = UITheme.Background, Margin = new Padding(0), Padding = new Padding(12)
            };
            noiDung = GiaoDienLichLamViec.MotCot();
            noiDung.BackColor = UITheme.Surface;
            noiDung.RowCount = 6;
            foreach (int cao in new[] { 42, 39, 42, 38, 27 })
            {
                noiDung.RowStyles.Add(new RowStyle(SizeType.Absolute, cao));
            }
            noiDung.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var tieuDe = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, Margin = new Padding(0) };
            tieuDe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tieuDe.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tieuDe.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            Label ten = GiaoDienLichLamViec.Nhan("Lịch làm việc bác sĩ", true);
            ten.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnThem = GiaoDienLichLamViec.Nut("Thêm ca", UIIcon.Add, ModernButtonTone.Primary);
            btnThem.Anchor = AnchorStyles.Right;
            btnThem.Margin = new Padding(0);
            btnInLich = GiaoDienLichLamViec.Nut("In / Xuất lịch", UIIcon.Print);
            btnInLich.Anchor = AnchorStyles.Right;
            btnInLich.Margin = new Padding(0, 0, 7, 0);
            menuInLich = new ContextMenuStrip();
            menuInLich.Items.Add("Xem trước bản in", null, async (sender, e) => await ThucHienInAsync(ThaoTacInLich.XemTruoc));
            menuInLich.Items.Add("Xuất PDF", null, async (sender, e) => await ThucHienInAsync(ThaoTacInLich.XuatPdf));
            menuInLich.Items.Add("In trực tiếp", null, async (sender, e) => await ThucHienInAsync(ThaoTacInLich.In));
            tieuDe.Controls.Add(ten, 0, 0);
            tieuDe.Controls.Add(btnInLich, 1, 0);
            tieuDe.Controls.Add(btnThem, 2, 0);
            noiDung.Controls.Add(tieuDe, 0, 0);

            thanhCheDo = TaoThanh();
            var chuyenCheDo = TaoNhom();
            btnDanhSach = GiaoDienLichLamViec.Nut("Danh sách");
            btnLichTuan = GiaoDienLichLamViec.Nut("Lịch tuần", UIIcon.None, ModernButtonTone.Primary);
            btnDanhSach.Margin = new Padding(0, 0, 2, 0);
            btnLichTuan.Margin = new Padding(0);
            chuyenCheDo.Controls.AddRange(new Control[] { btnDanhSach, btnLichTuan });
            thanhCheDo.Controls.Add(chuyenCheDo);
            thanhDieuHuong = TaoNhom();
            btnTuanTruoc = TaoMuiTen("‹", "Tuần trước");
            btnTuanSau = TaoMuiTen("›", "Tuần sau");
            btnTuanNay = GiaoDienLichLamViec.Nut("Hôm nay");
            btnTuanNay.Margin = new Padding(6, 0, 0, 0);
            lblKhoangTuan = NhanNgang();
            lblKhoangTuan.AutoSize = false;
            lblKhoangTuan.Margin = new Padding(3, 0, 3, 0);
            lblKhoangTuan.TextAlign = ContentAlignment.MiddleCenter;
            thanhDieuHuong.Controls.AddRange(new Control[] { btnTuanTruoc, lblKhoangTuan, btnTuanSau, btnTuanNay });
            thanhCheDo.Controls.Add(thanhDieuHuong);
            lblTuanDanhSach = NhanNgang();
            thanhCheDo.Controls.Add(lblTuanDanhSach);
            noiDung.Controls.Add(thanhCheDo, 0, 1);

            thanhLoc = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1, Margin = new Padding(0) };
            thanhLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            thanhLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 146F));
            thanhLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 146F));
            thanhLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 51F));
            txtTuKhoa = TaoOChu("Tìm theo tên bác sĩ", "Tìm tên bác sĩ…");
            txtTuKhoa.Icon = UIIcon.Search;
            txtTuKhoa.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboChuyenKhoa = TaoCombo("Lọc theo chuyên khoa");
            cboChuyenKhoa.Format += (sender, e) =>
            {
                if (e.ListItem is ChuyenKhoaDTO khoa)
                {
                    e.Value = khoa.TenChuyenKhoa;
                }
            };
            cboBacSi = TaoCombo("Lọc theo bác sĩ");
            cboBacSi.Format += (sender, e) =>
            {
                if (e.ListItem is BacSiChonLichDTO bacSi)
                {
                    e.Value = $"{bacSi.HoTen} (#{bacSi.MaBacSi})";
                }
            };
            btnLamMoi = GiaoDienLichLamViec.Nut("", UIIcon.Refresh);
            btnLamMoi.AccessibleName = "Làm mới";
            btnLamMoi.Anchor = AnchorStyles.Right;
            btnLamMoi.Margin = new Padding(0);
            goiY.SetToolTip(btnLamMoi, "Làm mới");
            goiY.SetToolTip(txtTuKhoa, "Tự tìm sau khi dừng gõ; nhấn Enter để tìm ngay.");
            thanhLoc.Controls.Add(txtTuKhoa, 0, 0);
            thanhLoc.Controls.Add(cboChuyenKhoa, 1, 0);
            thanhLoc.Controls.Add(cboBacSi, 2, 0);
            thanhLoc.Controls.Add(btnLamMoi, 3, 0);
            noiDung.Controls.Add(thanhLoc, 0, 2);

            thanhNgay = TaoThanh();
            txtTuNgay = TaoOChu("Từ ngày của danh sách", "dd/MM/yyyy");
            txtDenNgay = TaoOChu("Đến ngày của danh sách", "dd/MM/yyyy");
            thanhNgay.Controls.AddRange(new Control[]
            {
                NhanNgang("Khoảng ngày danh sách"), txtTuNgay, NhanNgang("đến"), txtDenNgay
            });
            noiDung.Controls.Add(thanhNgay, 0, 3);

            lblTrangThai = GiaoDienLichLamViec.Nhan("");
            lblTrangThai.AutoEllipsis = true;
            noiDung.Controls.Add(lblTrangThai, 0, 4);

            var vung = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0) };
            bangLich = TaoBangLich();
            bangTuan = new MaTranLichTuan { Dock = DockStyle.Fill, Visible = false };
            lblRong = GiaoDienLichLamViec.Nhan("", true);
            lblRong.TextAlign = ContentAlignment.MiddleCenter;
            lblRong.Visible = false;
            vung.Controls.Add(bangLich);
            vung.Controls.Add(bangTuan);
            vung.Controls.Add(lblRong);
            noiDung.Controls.Add(vung, 0, 5);
            theLich.Controls.Add(noiDung);
            boCuc.Controls.Add(theLich, 0, 1);
            Controls.Add(boCuc);

            noiDung.SizeChanged += (sender, e) => SapXepTrang();
            txtTuKhoa.TextChanged += LichNhap_Changed;
            txtTuNgay.TextChanged += LichNhap_Changed;
            txtDenNgay.TextChanged += LichNhap_Changed;
            txtTuKhoa.KeyDown += Tim_KeyDown;
            txtTuNgay.KeyDown += Tim_KeyDown;
            txtDenNgay.KeyDown += Tim_KeyDown;
            cboChuyenKhoa.SelectionChangeCommitted += LocKhoa_SelectionChangeCommitted;
            cboBacSi.SelectionChangeCommitted += LocBacSi_SelectionChangeCommitted;
            btnLamMoi.Click += LamMoi_Click;
            btnDanhSach.Click += DanhSach_Click;
            btnLichTuan.Click += LichTuan_Click;
            btnTuanTruoc.Click += TuanTruoc_Click;
            btnTuanSau.Click += TuanSau_Click;
            btnTuanNay.Click += TuanHienTai_Click;
            btnThem.Click += Them_Click;
            btnInLich.Click += InLich_Click;
            bangLich.CellContentClick += Bang_CellContentClick;
            bangLich.CellFormatting += Bang_CellFormatting;
            bangLich.CellPainting += Bang_CellPainting;
            bangLich.CellMouseEnter += (sender, e) =>
            {
                if (e.ColumnIndex == colChiTiet.Index)
                {
                    DatHover(e.RowIndex);
                }
            };
            bangLich.CellMouseLeave += (sender, e) =>
            {
                if (e.ColumnIndex == colChiTiet.Index)
                {
                    DatHover(-1);
                }
            };
            bangLich.Scroll += (sender, e) => DatHover(-1);
            bangTuan.XemCa += async ma => await MoTacVuAsync(() => MoChiTiet(ma));
            bangTuan.ThemCa += async (maBacSi, ngay) => await MoTacVuAsync(() => ThemCa(maBacSi, ngay));
            bangTuan.XemCacCa += async cacCa => await MoTacVuAsync(() => ChonCa(cacCa));
            ResumeLayout(false);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            DatKichThuoc();
        }

        protected override void OnDpiChangedAfterParent(EventArgs e)
        {
            base.OnDpiChangedAfterParent(e);
            DatKichThuoc();
        }

        private void DatKichThuoc()
        {
            if (bangLich == null)
            {
                return;
            }

            int dpi = DeviceDpi;
            foreach (ModernButton nut in new[] { btnDanhSach, btnLichTuan, btnTuanNay, btnThem, btnInLich })
            {
                GiaoDienLichLamViec.DatRongNut(nut, dpi);
            }
            btnTuanTruoc.Size = btnTuanSau.Size = new Size(UITheme.Scale(35, dpi), UITheme.Scale(36, dpi));
            btnLamMoi.Size = new Size(UITheme.Scale(48, dpi), UITheme.Scale(36, dpi));
            txtTuKhoa.Height = UITheme.Scale(35, dpi);
            txtTuNgay.Size = txtDenNgay.Size = new Size(UITheme.Scale(112, dpi), UITheme.Scale(34, dpi));
            cboBacSi.DropDownWidth = cboChuyenKhoa.DropDownWidth = UITheme.Scale(275, dpi);
            foreach (DataGridViewColumn cot in bangLich.Columns)
            {
                int rong = TextRenderer.MeasureText(cot.HeaderText, bangLich.ColumnHeadersDefaultCellStyle.Font).Width +
                    UITheme.Scale(24, dpi);
                if (cot == colBatDau || cot == colKetThuc)
                {
                    rong = Math.Max(rong, TextRenderer.MeasureText("23:59:59.9999999", bangLich.Font).Width +
                        UITheme.Scale(12, dpi));
                }
                if (cot == colChiTiet)
                {
                    rong = TextRenderer.MeasureText(colChiTiet.Text, bangLich.Font).Width + UITheme.Scale(50, dpi);
                }
                cot.MinimumWidth = rong;
                if (cot.AutoSizeMode != DataGridViewAutoSizeColumnMode.Fill)
                {
                    cot.Width = rong;
                }
            }
            SapXepTrang();
        }

        private void SapXepTrang()
        {
            if (noiDung == null || thanhLoc == null || IsDisposed || Disposing)
            {
                return;
            }

            int dpi = DeviceDpi;
            // Chừa chiều rộng cho tên; rút gọn combo ở cửa sổ hẹp.
            int rongLoc = Math.Max(UITheme.Scale(110, dpi), Math.Min(UITheme.Scale(166, dpi),
                (noiDung.ClientSize.Width - UITheme.Scale(205, dpi)) / 2));
            thanhLoc.ColumnStyles[1].Width = thanhLoc.ColumnStyles[2].Width = rongLoc;
            thanhLoc.ColumnStyles[3].Width = UITheme.Scale(49, dpi);
            int rongTuan = TextRenderer.MeasureText(lblKhoangTuan.Text, lblKhoangTuan.Font).Width + UITheme.Scale(12, dpi);
            lblKhoangTuan.Size = new Size(rongTuan, UITheme.Scale(36, dpi));
            int rongCheDo = btnDanhSach.Width + btnLichTuan.Width + UITheme.Scale(17, dpi);
            int rongDieuHuong = btnTuanTruoc.Width + btnTuanSau.Width + btnTuanNay.Width + rongTuan + UITheme.Scale(14, dpi);
            int rongNhanTuan = TextRenderer.MeasureText(lblTuanDanhSach.Text, lblTuanDanhSach.Font).Width + UITheme.Scale(16, dpi);
            bool xuongDong = rongCheDo + (xemTuan ? rongDieuHuong : rongNhanTuan) > noiDung.ClientSize.Width;
            noiDung.RowStyles[1].Height = UITheme.Scale(xuongDong ? 78 : 39, dpi);
            noiDung.RowStyles[3].Height = xemTuan ? 0 : UITheme.Scale(38, dpi);
        }

        private ModernButton TaoMuiTen(string kyHieu, string ten)
        {
            var nut = GiaoDienLichLamViec.Nut(kyHieu);
            nut.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            nut.AccessibleName = ten;
            nut.Margin = new Padding(0);
            goiY.SetToolTip(nut, ten);
            return nut;
        }

        private static FlowLayoutPanel TaoThanh()
            => new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = true, Margin = new Padding(0) };

        private static FlowLayoutPanel TaoNhom()
            => new FlowLayoutPanel
            {
                AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = false, Margin = new Padding(0, 0, 10, 3)
            };

        private static Label NhanNgang(string chu = "")
        {
            Label nhan = GiaoDienLichLamViec.Nhan(chu);
            nhan.Dock = DockStyle.None;
            nhan.AutoSize = true;
            nhan.ForeColor = UITheme.Muted;
            nhan.Margin = new Padding(3, 8, 6, 0);
            return nhan;
        }

        private static ModernStatCard TaoThe(string ten, UIIcon icon, int le)
            => new ModernStatCard { Title = ten, Icon = icon, Dock = DockStyle.Fill, BackColor = UITheme.Background,
                Margin = new Padding(0, 0, le, 0) };

        private static ComboBox TaoCombo(string ten)
            => new ComboBox { AccessibleName = ten, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat,
                FormattingEnabled = true, Anchor = AnchorStyles.Left | AnchorStyles.Right, Margin = new Padding(0, 0, 6, 0) };

        private static ModernTextField TaoOChu(string ten, string goiY)
            => new ModernTextField { AccessibleName = ten, PlaceholderText = goiY, Margin = new Padding(0, 1, 7, 1) };

        private ModernDataGridView TaoBangLich()
        {
            var bang = new ModernDataGridView
            {
                AccessibleName = "Danh sách ca làm việc", Dock = DockStyle.Fill, ReadOnly = true, MultiSelect = false,
                RowHeadersVisible = false, AutoGenerateColumns = false, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false, EnableHeadersVisualStyles = false, BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal, ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                BackgroundColor = UITheme.Surface, GridColor = UITheme.Line, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing, Visible = false
            };
            bang.ColumnHeadersDefaultCellStyle.BackColor = bang.ColumnHeadersDefaultCellStyle.SelectionBackColor = UITheme.Background;
            bang.ColumnHeadersDefaultCellStyle.ForeColor = bang.ColumnHeadersDefaultCellStyle.SelectionForeColor = UITheme.Navy;
            bang.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            bang.DefaultCellStyle.BackColor = UITheme.Surface;
            bang.DefaultCellStyle.SelectionBackColor = UITheme.NeutralButtonHover;
            bang.DefaultCellStyle.SelectionForeColor = UITheme.Navy;
            bang.AlternatingRowsDefaultCellStyle.BackColor = UITheme.Background;
            colNgay = TaoCot("Ngày làm", nameof(LichLamViecHienThiDTO.NgayLam));
            colBatDau = TaoCot("Bắt đầu", nameof(LichLamViecHienThiDTO.GioBatDau));
            colKetThuc = TaoCot("Kết thúc", nameof(LichLamViecHienThiDTO.GioKetThuc));
            var bacSi = TaoCot("Bác sĩ", nameof(LichLamViecHienThiDTO.TenBacSi));
            bacSi.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            var khoa = TaoCot("Chuyên khoa", nameof(LichLamViecHienThiDTO.TenChuyenKhoa));
            khoa.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colChiTiet = new DataGridViewButtonColumn
            {
                HeaderText = "Thao tác", Text = "Xem chi tiết", UseColumnTextForButtonValue = true, FlatStyle = FlatStyle.Flat,
                SortMode = DataGridViewColumnSortMode.NotSortable, AutoSizeMode = DataGridViewAutoSizeColumnMode.None
            };
            bang.Columns.AddRange(colNgay, colBatDau, colKetThuc, bacSi, khoa, colChiTiet);
            return bang;
        }

        private static DataGridViewTextBoxColumn TaoCot(string ten, string thuocTinh)
            => new DataGridViewTextBoxColumn { HeaderText = ten, DataPropertyName = thuocTinh,
                SortMode = DataGridViewColumnSortMode.NotSortable, AutoSizeMode = DataGridViewAutoSizeColumnMode.None };
    }
}
