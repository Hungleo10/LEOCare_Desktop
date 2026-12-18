using System.Drawing;
using System.Windows.Forms;

namespace LEOCare.GUI
{
    partial class FrmChiTietLichSuKhamBacSi
    {
        private Panel pnlCuon;
        private TableLayoutPanel khungNoiDung;
        private ModernSurface theBenhNhan;
        private ModernSurface theLichHen;
        private ModernSurface theKetQua;
        private ModernSurface theLichSu;
        private Label lblHoTen;
        private Label lblNgaySinh;
        private Label lblGioiTinh;
        private Label lblSoDienThoai;
        private Label lblDiaChi;
        private Label lblMaLichHen;
        private Label lblNgayGioHen;
        private Label lblLyDoKham;
        private Label lblBacSi;
        private Label lblMaPhieuKham;
        private Label lblThoiDiemLap;
        private Label lblTrieuChung;
        private Label lblChanDoan;
        private Label lblGhiChu;
        private TableLayoutPanel dauLichSu;
        private Label lblTieuDeLichSu;
        private Label lblMoTaLichSu;
        private Panel pnlLichSuBody;
        private ModernDataGridView dgvLichSu;
        private DataGridViewTextBoxColumn colLsNgayHen;
        private DataGridViewTextBoxColumn colLsThoiDiemLap;
        private DataGridViewTextBoxColumn colLsChanDoan;
        private DataGridViewButtonColumn colLsXem;
        private TableLayoutPanel pnlLichSuTrong;
        private ModernIconBadge iconLichSuTrong;
        private Label lblTrangThaiLichSu;
        private Label lblThongBao;
        private ModernButton btnDong;
        private ModernButton btnPhieuKham;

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
            khungNoiDung.RowCount = 4;
            for (int i = 0; i < 4; i++)
            {
                khungNoiDung.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            }

            theBenhNhan = TaoThe();
            TableLayoutPanel bangBenhNhan = TaoBangThongTin();
            ThemTieuDe(bangBenhNhan, "Thông tin bệnh nhân");
            lblHoTen = ThemDong(bangBenhNhan, "Họ tên");
            lblNgaySinh = ThemDong(bangBenhNhan, "Ngày sinh");
            lblGioiTinh = ThemDong(bangBenhNhan, "Giới tính");
            lblSoDienThoai = ThemDong(bangBenhNhan, "Số điện thoại");
            lblDiaChi = ThemDong(bangBenhNhan, "Địa chỉ");
            theBenhNhan.Controls.Add(bangBenhNhan);
            khungNoiDung.Controls.Add(theBenhNhan, 0, 0);

            theLichHen = TaoThe();
            TableLayoutPanel bangLichHen = TaoBangThongTin();
            ThemTieuDe(bangLichHen, "Thông tin lịch hẹn");
            lblMaLichHen = ThemDong(bangLichHen, "Mã lịch hẹn");
            lblNgayGioHen = ThemDong(bangLichHen, "Ngày giờ hẹn khám");
            lblLyDoKham = ThemDong(bangLichHen, "Lý do khám");
            lblBacSi = ThemDong(bangLichHen, "Bác sĩ");
            theLichHen.Controls.Add(bangLichHen);
            khungNoiDung.Controls.Add(theLichHen, 0, 1);

            theKetQua = TaoThe();
            var bangKetQua = new TableLayoutPanel
            {
                Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 1, RowCount = 0, BackColor = UITheme.Surface, Margin = new Padding(0)
            };
            bangKetQua.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            int hang = bangKetQua.RowCount++;
            bangKetQua.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            Label tieuDeKetQua = TaoTieuDeMuc("Kết quả khám");
            bangKetQua.Controls.Add(tieuDeKetQua, 0, hang);

            TableLayoutPanel bangThongTinKetQua = TaoBangThongTin();
            lblMaPhieuKham = ThemDong(bangThongTinKetQua, "Mã phiếu khám");
            lblThoiDiemLap = ThemDong(bangThongTinKetQua, "Thời điểm lập phiếu khám");
            hang = bangKetQua.RowCount++;
            bangKetQua.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            bangKetQua.Controls.Add(bangThongTinKetQua, 0, hang);

            ThemMucNoiDung(bangKetQua, "Triệu chứng", out lblTrieuChung);
            ThemMucNoiDung(bangKetQua, "Chẩn đoán", out lblChanDoan);
            ThemMucNoiDung(bangKetQua, "Ghi chú", out lblGhiChu);
            lblGhiChu.Margin = new Padding(0);
            theKetQua.Controls.Add(bangKetQua);
            khungNoiDung.Controls.Add(theKetQua, 0, 2);

            theLichSu = TaoThe();
            theLichSu.Margin = new Padding(0);
            dauLichSu = new TableLayoutPanel
            {
                Dock = DockStyle.Top, Height = 32, ColumnCount = 2, RowCount = 1, Margin = new Padding(0, 0, 0, 4),
                BackColor = UITheme.Surface
            };
            dauLichSu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            dauLichSu.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            dauLichSu.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            lblTieuDeLichSu = new Label
            {
                Dock = DockStyle.Fill, Font = new Font("Segoe UI", 11F, FontStyle.Bold), ForeColor = UITheme.Navy,
                TextAlign = ContentAlignment.MiddleLeft, UseMnemonic = false, BackColor = UITheme.Surface,
                Margin = new Padding(0), Text = "Lịch sử khám của bệnh nhân với bác sĩ"
            };
            lblMoTaLichSu = new Label
            {
                AutoSize = true, Anchor = AnchorStyles.Right, ForeColor = UITheme.Muted,
                TextAlign = ContentAlignment.MiddleRight, UseMnemonic = false, BackColor = UITheme.Surface,
                Margin = new Padding(10, 0, 0, 0), Text = ""
            };
            dauLichSu.Controls.Add(lblTieuDeLichSu, 0, 0);
            dauLichSu.Controls.Add(lblMoTaLichSu, 1, 0);

            pnlLichSuBody = new Panel { Dock = DockStyle.Top, Height = 176, Margin = new Padding(0), BackColor = UITheme.Surface };
            dgvLichSu = TaoBangLichSu();
            pnlLichSuTrong = GiaoDienLichLamViec.MotCot();
            pnlLichSuTrong.RowCount = 4;
            pnlLichSuTrong.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlLichSuTrong.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            pnlLichSuTrong.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            pnlLichSuTrong.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlLichSuTrong.BackColor = UITheme.Surface;
            pnlLichSuTrong.Padding = new Padding(10, 0, 10, 0);
            iconLichSuTrong = new ModernIconBadge
            {
                Icon = UIIcon.Schedule, Anchor = AnchorStyles.None, Size = new Size(36, 36),
                BackColor = UITheme.Surface, Margin = new Padding(0)
            };
            lblTrangThaiLichSu = new Label
            {
                Dock = DockStyle.Fill, ForeColor = UITheme.Muted, TextAlign = ContentAlignment.MiddleCenter,
                UseMnemonic = false, AutoEllipsis = true, BackColor = UITheme.Surface, Margin = new Padding(0)
            };
            pnlLichSuTrong.Controls.Add(iconLichSuTrong, 0, 1);
            pnlLichSuTrong.Controls.Add(lblTrangThaiLichSu, 0, 2);
            pnlLichSuBody.Controls.Add(dgvLichSu);
            pnlLichSuBody.Controls.Add(pnlLichSuTrong);
            theLichSu.Controls.Add(pnlLichSuBody);
            theLichSu.Controls.Add(dauLichSu);
            khungNoiDung.Controls.Add(theLichSu, 0, 3);

            pnlCuon.Controls.Add(khungNoiDung);
            pnlCuon.SizeChanged += (sender, e) => CapNhatRongNoiDung();
            Load += (sender, e) => CapNhatRongNoiDung();

            lblThongBao = GiaoDienLichLamViec.Nhan("");
            lblThongBao.AutoEllipsis = true;
            btnDong = GiaoDienLichLamViec.Nut("Đóng");
            btnDong.DialogResult = DialogResult.Cancel;
            btnPhieuKham = GiaoDienLichLamViec.Nut("Mở phiếu khám", UIIcon.MedicalRecord, ModernButtonTone.Primary);
            btnPhieuKham.Visible = false;
            btnPhieuKham.Enabled = false;
            btnPhieuKham.Click += btnPhieuKham_Click;
            GiaoDienLichKham.TaoKhungDoc(this, "Chi tiết phiếu khám",
                "Thông tin phiếu khám và lịch sử các lần khám của bệnh nhân với bác sĩ. Chọn 'Mở phiếu khám' để xem phiếu khám và kê đơn.",
                pnlCuon, lblThongBao, btnDong, btnPhieuKham);
            ClientSize = new Size(760, 780);
            MinimumSize = new Size(640, 560);
        }

        private static ModernSurface TaoThe()
        {
            return new ModernSurface
            {
                Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = UITheme.Background, Padding = new Padding(14, 12, 14, 12), Margin = new Padding(0, 0, 0, 10)
            };
        }

        private static TableLayoutPanel TaoBangThongTin()
        {
            var bang = new TableLayoutPanel
            {
                Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 2, RowCount = 0, BackColor = UITheme.Surface, Margin = new Padding(0)
            };
            bang.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160F));
            bang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            return bang;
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

        private static void ThemTieuDe(TableLayoutPanel bang, string chu)
        {
            int hang = bang.RowCount++;
            bang.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            Label tieuDe = TaoTieuDeMuc(chu);
            bang.Controls.Add(tieuDe, 0, hang);
            bang.SetColumnSpan(tieuDe, 2);
        }

        private static Label ThemDong(TableLayoutPanel bang, string ten)
        {
            int hang = bang.RowCount++;
            bang.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            Label nhan = GiaoDienLichLamViec.Nhan(ten);
            nhan.AutoSize = true;
            nhan.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            nhan.ForeColor = UITheme.Muted;
            nhan.Margin = new Padding(0, 4, 8, 4);
            Label giaTri = GiaoDienLichLamViec.Nhan("");
            giaTri.AutoSize = true;
            giaTri.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            giaTri.ForeColor = UITheme.Text;
            giaTri.Margin = new Padding(0, 4, 0, 4);
            giaTri.MaximumSize = new Size(320, 0);
            bang.Controls.Add(nhan, 0, hang);
            bang.Controls.Add(giaTri, 1, hang);
            return giaTri;
        }

        private static void ThemMucNoiDung(TableLayoutPanel bang, string ten, out Label giaTri)
        {
            int hang = bang.RowCount++;
            bang.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            Label nhan = GiaoDienLichLamViec.Nhan(ten);
            nhan.AutoSize = true;
            nhan.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            nhan.ForeColor = UITheme.Muted;
            nhan.Margin = new Padding(0, 6, 0, 4);
            bang.Controls.Add(nhan, 0, hang);

            hang = bang.RowCount++;
            bang.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            var hop = new Label
            {
                AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                BackColor = Color.FromArgb(248, 250, 252), ForeColor = UITheme.Text,
                BorderStyle = BorderStyle.None, Padding = new Padding(10, 7, 10, 7),
                Margin = new Padding(0, 0, 0, 8), MaximumSize = new Size(360, 0), Dock = DockStyle.Top
            };
            hop.Paint += (sender, e) =>
            {
                ControlPaint.DrawBorder(e.Graphics, hop.ClientRectangle, UITheme.Line, ButtonBorderStyle.Solid);
            };
            bang.Controls.Add(hop, 0, hang);
            giaTri = hop;
        }

        private ModernDataGridView TaoBangLichSu()
        {
            var bang = new ModernDataGridView
            {
                AccessibleName = "Lịch sử khám của bệnh nhân với bác sĩ", Dock = DockStyle.Fill, ReadOnly = true,
                MultiSelect = false, RowHeadersVisible = false, AutoGenerateColumns = false,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false, AllowUserToResizeRows = false,
                EnableHeadersVisualStyles = false, BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                BackgroundColor = UITheme.Surface,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, GridColor = UITheme.Line,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 38, RowTemplate = { Height = 40 }, ShowCellToolTips = true,
                Name = "dgvLichSu"
            };
            bang.ColumnHeadersDefaultCellStyle.BackColor = bang.ColumnHeadersDefaultCellStyle.SelectionBackColor =
                UITheme.Background;
            bang.ColumnHeadersDefaultCellStyle.ForeColor = bang.ColumnHeadersDefaultCellStyle.SelectionForeColor =
                UITheme.Navy;
            bang.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            bang.ColumnHeadersDefaultCellStyle.Padding = new Padding(7, 0, 4, 0);
            bang.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            bang.DefaultCellStyle.BackColor = UITheme.Surface;
            bang.DefaultCellStyle.ForeColor = UITheme.Text;
            bang.DefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            bang.DefaultCellStyle.SelectionBackColor = Color.FromArgb(221, 247, 240);
            bang.DefaultCellStyle.SelectionForeColor = UITheme.Navy;
            bang.DefaultCellStyle.Padding = new Padding(7, 0, 4, 0);
            bang.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            bang.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 250, 253);

            colLsNgayHen = TaoCot("Ngày giờ hẹn", 132);
            colLsThoiDiemLap = TaoCot("Thời điểm lập phiếu", 138);
            colLsChanDoan = TaoCot("Chẩn đoán", 100);
            colLsChanDoan.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colLsChanDoan.MinimumWidth = 120;
            colLsXem = new DataGridViewButtonColumn
            {
                HeaderText = "Thao tác", Text = "Xem", UseColumnTextForButtonValue = false,
                FlatStyle = FlatStyle.Flat, SortMode = DataGridViewColumnSortMode.NotSortable,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None, Width = 62, MinimumWidth = 58,
                Resizable = DataGridViewTriState.False, Name = "colLsXem"
            };
            bang.Columns.AddRange(colLsNgayHen, colLsThoiDiemLap, colLsChanDoan, colLsXem);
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
