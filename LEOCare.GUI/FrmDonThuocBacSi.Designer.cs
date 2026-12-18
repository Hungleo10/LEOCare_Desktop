using System.Drawing;
using System.Windows.Forms;

namespace LEOCare.GUI
{
    partial class FrmDonThuocBacSi
    {
        private Panel pnlCuon;
        private TableLayoutPanel khungNoiDung;
        private ModernSurface theThongTin;
        private Label lblBenhNhan;
        private Label lblSoDienThoai;
        private Label lblMaPhieuKham;
        private Label lblTrangThaiDon;
        private Label lblNgayPhieuKham;
        private Label lblNgayKeDon;
        private Label lblChanDoan;
        private ModernSurface theNhapThuoc;
        private TableLayoutPanel bangNhapThuoc;
        private Label lblTieuDeNhap;
        private OLuaChonLichHen cboThuoc;
        private ModernTextField txtSoLuong;
        private ModernTextField txtCachDung;
        private FlowLayoutPanel thanhNutNhap;
        private ModernButton btnThemThuoc;
        private ModernButton btnHuySua;
        private ModernSurface theBangThuoc;
        private TableLayoutPanel dauBangThuoc;
        private Label lblTieuDeBang;
        private Label lblMoTaBang;
        private Panel pnlBangBody;
        private ModernDataGridView dgvThuoc;
        private DataGridViewTextBoxColumn colThuoc;
        private DataGridViewTextBoxColumn colDonVi;
        private DataGridViewTextBoxColumn colSoLuong;
        private DataGridViewTextBoxColumn colCachDung;
        private DataGridViewTextBoxColumn colDonGia;
        private DataGridViewTextBoxColumn colThanhTien;
        private DataGridViewButtonColumn colSua;
        private DataGridViewButtonColumn colXoa;
        private TableLayoutPanel pnlBangTrong;
        private ModernIconBadge iconBangTrong;
        private Label lblTrangThaiBang;
        private TableLayoutPanel thanhThaoTac;
        private Label lblHuongDan;
        private FlowLayoutPanel thanhNutDon;
        private ModernButton btnChotDon;
        private ModernButton btnMoLai;
        private Label lblThongBao;
        private ModernButton btnDong;

        private void InitializeComponent()
        {
            pnlCuon = new Panel
            {
                Dock = DockStyle.Fill, AutoScroll = true, Margin = new Padding(0),
                BackColor = UITheme.Background, Visible = false
            };
            khungNoiDung = GiaoDienLichLamViec.MotCot();
            khungNoiDung.Dock = DockStyle.Top;
            khungNoiDung.AutoSize = true;
            khungNoiDung.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            khungNoiDung.Padding = new Padding(14, 12, 14, 12);
            khungNoiDung.BackColor = UITheme.Background;
            khungNoiDung.RowCount = 3;
            for (int i = 0; i < 3; i++)
            {
                khungNoiDung.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            }

            theThongTin = TaoThe();
            TableLayoutPanel bangThongTin = new TableLayoutPanel
            {
                Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 4, RowCount = 0, BackColor = UITheme.Surface, Margin = new Padding(0)
            };
            bangThongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 142F));
            bangThongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            bangThongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 118F));
            bangThongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

            int hang = bangThongTin.RowCount++;
            bangThongTin.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            Label tieuDe = TaoTieuDeMuc("Thông tin bệnh nhân và phiếu khám");
            bangThongTin.Controls.Add(tieuDe, 0, hang);
            bangThongTin.SetColumnSpan(tieuDe, 4);

            hang = bangThongTin.RowCount++;
            bangThongTin.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            bangThongTin.Controls.Add(TaoNhan("Bệnh nhân"), 0, hang);
            lblBenhNhan = TaoGiaTri();
            bangThongTin.Controls.Add(lblBenhNhan, 1, hang);
            bangThongTin.Controls.Add(TaoNhan("Số điện thoại"), 2, hang);
            lblSoDienThoai = TaoGiaTri();
            bangThongTin.Controls.Add(lblSoDienThoai, 3, hang);

            hang = bangThongTin.RowCount++;
            bangThongTin.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            bangThongTin.Controls.Add(TaoNhan("Mã phiếu khám"), 0, hang);
            lblMaPhieuKham = TaoGiaTri();
            bangThongTin.Controls.Add(lblMaPhieuKham, 1, hang);
            bangThongTin.Controls.Add(TaoNhan("Trạng thái đơn"), 2, hang);
            lblTrangThaiDon = TaoGiaTri();
            bangThongTin.Controls.Add(lblTrangThaiDon, 3, hang);

            hang = bangThongTin.RowCount++;
            bangThongTin.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            bangThongTin.Controls.Add(TaoNhan("Ngày lập phiếu khám"), 0, hang);
            lblNgayPhieuKham = TaoGiaTri();
            bangThongTin.Controls.Add(lblNgayPhieuKham, 1, hang);
            bangThongTin.Controls.Add(TaoNhan("Ngày kê đơn"), 2, hang);
            lblNgayKeDon = TaoGiaTri();
            bangThongTin.Controls.Add(lblNgayKeDon, 3, hang);

            hang = bangThongTin.RowCount++;
            bangThongTin.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            bangThongTin.Controls.Add(TaoNhan("Chẩn đoán"), 0, hang);
            lblChanDoan = TaoGiaTri();
            bangThongTin.Controls.Add(lblChanDoan, 1, hang);
            bangThongTin.SetColumnSpan(lblChanDoan, 3);
            theThongTin.Controls.Add(bangThongTin);
            khungNoiDung.Controls.Add(theThongTin, 0, 0);

            theNhapThuoc = new ModernSurface
            {
                Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = UITheme.Background, Padding = new Padding(14, 10, 14, 12), Margin = new Padding(0, 0, 0, 8),
                Name = "theNhapThuoc"
            };
            bangNhapThuoc = GiaoDienLichLamViec.MotCot();
            bangNhapThuoc.Dock = DockStyle.Top;
            bangNhapThuoc.AutoSize = true;
            bangNhapThuoc.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            bangNhapThuoc.BackColor = UITheme.Surface;
            bangNhapThuoc.RowCount = 3;
            bangNhapThuoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            bangNhapThuoc.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            bangNhapThuoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            lblTieuDeNhap = new Label
            {
                Dock = DockStyle.Fill, Font = new Font("Segoe UI", 11F, FontStyle.Bold), ForeColor = UITheme.Navy,
                TextAlign = ContentAlignment.MiddleLeft, UseMnemonic = false, BackColor = UITheme.Surface,
                Margin = new Padding(0, 0, 0, 2), Text = "Thêm thuốc vào đơn"
            };
            bangNhapThuoc.Controls.Add(lblTieuDeNhap, 0, 0);

            var bangTruong = new TableLayoutPanel
            {
                Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 3, RowCount = 2, BackColor = UITheme.Surface, Margin = new Padding(0)
            };
            bangTruong.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            bangTruong.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12F));
            bangTruong.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            bangTruong.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            bangTruong.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            Label nhanThuoc = TaoNhanTruong("Thuốc");
            nhanThuoc.Margin = new Padding(0, 0, 10, 2);
            Label nhanSoLuong = TaoNhanTruong("Số lượng");
            nhanSoLuong.Margin = new Padding(0, 0, 10, 2);
            Label nhanCachDung = TaoNhanTruong("Cách dùng (tối đa 500 ký tự)");
            cboThuoc = new OLuaChonLichHen
            {
                AccessibleName = "Chọn thuốc", Dock = DockStyle.Top, Margin = new Padding(0, 0, 10, 0)
            };
            txtSoLuong = new ModernTextField
            {
                AccessibleName = "Số lượng", PlaceholderText = "SL", Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 10, 0), MaxLength = 10
            };
            txtCachDung = new ModernTextField
            {
                AccessibleName = "Cách dùng", PlaceholderText = "Cách dùng (không bắt buộc)",
                Dock = DockStyle.Fill, Margin = new Padding(0), MaxLength = 500
            };
            bangTruong.Controls.Add(nhanThuoc, 0, 0);
            bangTruong.Controls.Add(nhanSoLuong, 1, 0);
            bangTruong.Controls.Add(nhanCachDung, 2, 0);
            bangTruong.Controls.Add(cboThuoc, 0, 1);
            bangTruong.Controls.Add(txtSoLuong, 1, 1);
            bangTruong.Controls.Add(txtCachDung, 2, 1);
            bangNhapThuoc.Controls.Add(bangTruong, 0, 1);

            thanhNutNhap = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, WrapContents = false,
                Margin = new Padding(0), BackColor = UITheme.Surface
            };
            btnThemThuoc = GiaoDienLichLamViec.Nut("Thêm thuốc", UIIcon.Add, ModernButtonTone.Primary);
            btnThemThuoc.Margin = new Padding(0);
            btnHuySua = GiaoDienLichLamViec.Nut("Hủy sửa");
            btnHuySua.Margin = new Padding(8, 0, 0, 0);
            btnHuySua.Visible = false;
            thanhNutNhap.Controls.Add(btnThemThuoc);
            thanhNutNhap.Controls.Add(btnHuySua);
            bangNhapThuoc.Controls.Add(thanhNutNhap, 0, 2);
            theNhapThuoc.Controls.Add(bangNhapThuoc);
            khungNoiDung.Controls.Add(theNhapThuoc, 0, 1);

            theBangThuoc = TaoThe();
            theBangThuoc.Margin = new Padding(0);
            var bangThuocHost = GiaoDienLichLamViec.MotCot();
            bangThuocHost.BackColor = UITheme.Surface;
            bangThuocHost.RowCount = 3;
            bangThuocHost.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            bangThuocHost.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            bangThuocHost.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            bangThuocHost.Dock = DockStyle.Top;
            bangThuocHost.AutoSize = true;
            bangThuocHost.AutoSizeMode = AutoSizeMode.GrowAndShrink;

            dauBangThuoc = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = new Padding(0),
                BackColor = UITheme.Surface
            };
            dauBangThuoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            dauBangThuoc.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            dauBangThuoc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            lblTieuDeBang = new Label
            {
                Dock = DockStyle.Fill, Font = new Font("Segoe UI", 11F, FontStyle.Bold), ForeColor = UITheme.Navy,
                TextAlign = ContentAlignment.MiddleLeft, UseMnemonic = false, BackColor = UITheme.Surface,
                Margin = new Padding(0), Text = "Danh sách thuốc trong đơn"
            };
            lblMoTaBang = new Label
            {
                AutoSize = true, Anchor = AnchorStyles.Right, ForeColor = UITheme.Muted,
                TextAlign = ContentAlignment.MiddleRight, UseMnemonic = false, BackColor = UITheme.Surface,
                Margin = new Padding(10, 0, 0, 0), Text = ""
            };
            dauBangThuoc.Controls.Add(lblTieuDeBang, 0, 0);
            dauBangThuoc.Controls.Add(lblMoTaBang, 1, 0);
            bangThuocHost.Controls.Add(dauBangThuoc, 0, 0);

            pnlBangBody = new Panel { Dock = DockStyle.Top, Height = 148, Margin = new Padding(0), BackColor = UITheme.Surface };
            dgvThuoc = TaoBangThuoc();
            pnlBangTrong = GiaoDienLichLamViec.MotCot();
            pnlBangTrong.RowCount = 4;
            pnlBangTrong.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlBangTrong.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            pnlBangTrong.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            pnlBangTrong.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlBangTrong.BackColor = UITheme.Surface;
            pnlBangTrong.Visible = false;
            iconBangTrong = new ModernIconBadge
            {
                Icon = UIIcon.Prescription, Anchor = AnchorStyles.None, Size = new Size(34, 34),
                BackColor = UITheme.Surface, Margin = new Padding(0)
            };
            lblTrangThaiBang = new Label
            {
                Dock = DockStyle.Fill, ForeColor = UITheme.Muted, TextAlign = ContentAlignment.MiddleCenter,
                UseMnemonic = false, AutoEllipsis = true, BackColor = UITheme.Surface, Margin = new Padding(0)
            };
            pnlBangTrong.Controls.Add(iconBangTrong, 0, 1);
            pnlBangTrong.Controls.Add(lblTrangThaiBang, 0, 2);
            pnlBangBody.Controls.Add(dgvThuoc);
            pnlBangBody.Controls.Add(pnlBangTrong);
            bangThuocHost.Controls.Add(pnlBangBody, 0, 1);

            thanhThaoTac = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = new Padding(0, 6, 0, 0),
                BackColor = UITheme.Surface
            };
            thanhThaoTac.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            thanhThaoTac.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            thanhThaoTac.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            lblHuongDan = new Label
            {
                Dock = DockStyle.Fill, ForeColor = UITheme.Muted, TextAlign = ContentAlignment.MiddleLeft,
                UseMnemonic = false, AutoEllipsis = true, BackColor = UITheme.Surface, Margin = new Padding(0, 0, 10, 0),
                Text = ""
            };
            thanhNutDon = new FlowLayoutPanel
            {
                AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false, Anchor = AnchorStyles.Right, Margin = new Padding(0), BackColor = UITheme.Surface
            };
            btnChotDon = GiaoDienLichLamViec.Nut("Chốt đơn", UIIcon.Save, ModernButtonTone.Primary);
            btnChotDon.Margin = new Padding(0);
            btnMoLai = GiaoDienLichLamViec.Nut("Mở lại đơn");
            btnMoLai.Margin = new Padding(0);
            btnMoLai.Visible = false;
            thanhNutDon.Controls.Add(btnChotDon);
            thanhNutDon.Controls.Add(btnMoLai);
            thanhThaoTac.Controls.Add(lblHuongDan, 0, 0);
            thanhThaoTac.Controls.Add(thanhNutDon, 1, 0);
            bangThuocHost.Controls.Add(thanhThaoTac, 0, 2);

            theBangThuoc.Controls.Add(bangThuocHost);
            khungNoiDung.Controls.Add(theBangThuoc, 0, 2);

            pnlCuon.Controls.Add(khungNoiDung);
            pnlCuon.SizeChanged += (sender, e) => CapNhatRongNoiDung();
            Load += (sender, e) => CapNhatRongNoiDung();

            lblThongBao = GiaoDienLichLamViec.Nhan("");
            lblThongBao.AutoEllipsis = true;
            btnDong = GiaoDienLichLamViec.Nut("Đóng");
            btnDong.DialogResult = DialogResult.Cancel;
            GiaoDienDonThuoc.TaoKhungDoc(this, "Đơn thuốc",
                "Lập đơn thuốc cho phiếu khám đã hoàn thành. Tồn kho cập nhật theo từng dòng thuốc.",
                pnlCuon, lblThongBao, btnDong);
            AcceptButton = btnThemThuoc;
            ClientSize = new Size(920, 900);
            MinimumSize = new Size(760, 620);
        }

        private static ModernSurface TaoThe()
        {
            return new ModernSurface
            {
                Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = UITheme.Background, Padding = new Padding(14, 10, 14, 12), Margin = new Padding(0, 0, 0, 10)
            };
        }

        private static Label TaoTieuDeMuc(string chu)
        {
            Label nhan = GiaoDienLichLamViec.Nhan(chu);
            nhan.AutoSize = true;
            nhan.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            nhan.ForeColor = UITheme.Navy;
            nhan.Margin = new Padding(0, 0, 0, 6);
            return nhan;
        }

        private static Label TaoNhan(string chu)
        {
            Label nhan = GiaoDienLichLamViec.Nhan(chu);
            nhan.AutoSize = true;
            nhan.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            nhan.ForeColor = UITheme.Muted;
            nhan.BackColor = UITheme.Surface;
            nhan.Margin = new Padding(0, 4, 8, 4);
            return nhan;
        }

        private static Label TaoGiaTri()
        {
            Label giaTri = GiaoDienLichLamViec.Nhan("");
            giaTri.AutoSize = true;
            giaTri.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            giaTri.ForeColor = UITheme.Text;
            giaTri.BackColor = UITheme.Surface;
            giaTri.Margin = new Padding(0, 4, 12, 4);
            return giaTri;
        }

        private static Label TaoNhanTruong(string chu)
        {
            return new Label
            {
                Dock = DockStyle.Fill, Text = chu, UseMnemonic = false, Font = new Font("Segoe UI", 8.25F, FontStyle.Bold),
                ForeColor = UITheme.Muted, BackColor = UITheme.Surface, TextAlign = ContentAlignment.BottomLeft,
                AutoEllipsis = true, Margin = new Padding(0, 0, 10, 2)
            };
        }

        private ModernDataGridView TaoBangThuoc()
        {
            var bang = new ModernDataGridView
            {
                AccessibleName = "Danh sách thuốc trong đơn", Dock = DockStyle.Fill, ReadOnly = true,
                MultiSelect = false, RowHeadersVisible = false, AutoGenerateColumns = false,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false, AllowUserToResizeRows = false,
                EnableHeadersVisualStyles = false, BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                BackgroundColor = UITheme.Surface,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, GridColor = UITheme.Line,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 38, RowTemplate = { Height = 40 }, ShowCellToolTips = true,
                Name = "dgvThuoc"
            };
            bang.ColumnHeadersDefaultCellStyle.BackColor = bang.ColumnHeadersDefaultCellStyle.SelectionBackColor =
                UITheme.Background;
            bang.ColumnHeadersDefaultCellStyle.ForeColor = bang.ColumnHeadersDefaultCellStyle.SelectionForeColor =
                UITheme.Navy;
            bang.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            bang.ColumnHeadersDefaultCellStyle.Padding = new Padding(7, 0, 4, 0);
            bang.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            bang.DefaultCellStyle.BackColor = UITheme.Surface;
            bang.DefaultCellStyle.ForeColor = UITheme.Text;
            bang.DefaultCellStyle.SelectionBackColor = Color.FromArgb(221, 247, 240);
            bang.DefaultCellStyle.SelectionForeColor = UITheme.Navy;
            bang.DefaultCellStyle.Padding = new Padding(7, 0, 4, 0);
            bang.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            bang.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 250, 253);

            colThuoc = TaoCot("Thuốc", "TenThuoc", 120);
            colThuoc.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colThuoc.FillWeight = 100F;
            colDonVi = TaoCot("Đơn vị", "DonViTinh", 62);
            colSoLuong = TaoCot("Số lượng", "SoLuong", 62);
            colCachDung = TaoCot("Cách dùng", "CachDung", 110);
            colCachDung.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colCachDung.FillWeight = 105F;
            colDonGia = TaoCot("Đơn giá", "DonGia", 92);
            colThanhTien = TaoCot("Thành tiền", "ThanhTien", 96);
            colSua = new DataGridViewButtonColumn
            {
                HeaderText = "Sửa", Text = "Sửa", UseColumnTextForButtonValue = false,
                FlatStyle = FlatStyle.Flat, SortMode = DataGridViewColumnSortMode.NotSortable,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None, Width = 58, MinimumWidth = 54,
                Resizable = DataGridViewTriState.False, Name = "colSua"
            };
            colXoa = new DataGridViewButtonColumn
            {
                HeaderText = "Xóa", Text = "Xóa", UseColumnTextForButtonValue = false,
                FlatStyle = FlatStyle.Flat, SortMode = DataGridViewColumnSortMode.NotSortable,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None, Width = 54, MinimumWidth = 50,
                Resizable = DataGridViewTriState.False, Name = "colXoa"
            };
            bang.Columns.AddRange(colThuoc, colDonVi, colSoLuong, colCachDung, colDonGia, colThanhTien, colSua, colXoa);
            return bang;
        }

        private static DataGridViewTextBoxColumn TaoCot(string ten, string truong, int width)
        {
            return new DataGridViewTextBoxColumn
            {
                HeaderText = ten, DataPropertyName = truong, SortMode = DataGridViewColumnSortMode.NotSortable,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None, Width = width, MinimumWidth = width
            };
        }
    }
}
