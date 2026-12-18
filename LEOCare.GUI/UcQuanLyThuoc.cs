using System;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using LEOCare.BLL;
using LEOCare.Models;
using LoiThuoc = LEOCare.BLL.ThuocBLL.LoiThuocException;

namespace LEOCare.GUI
{
    public partial class UcQuanLyThuoc : UserControl
    {
        private readonly CancellationTokenSource vongDoi = new CancellationTokenSource();
        private readonly UserSession phienBanDau;
        private (string TuKhoa, bool? TrangThai, TinhTrangTonKho? TonKho) boLoc = (string.Empty, null, null);
        private bool dangBan;
        private bool daMatQuyen;
        private bool dangSapXep;
        private int soCotThe;
        private int dongHover = -1;
        private decimal giaLonNhat;

        public UcQuanLyThuoc()
        {
            phienBanDau = TaiKhoanBLL.PhienHienTai;
            InitializeComponent();
            DatBoLoc();
            CapNhatNut();
            Disposed += (sender, e) =>
            {
                vongDoi.Cancel();
                vongDoi.Dispose();
            };
        }

        private bool ConHienThi => !IsDisposed && !Disposing;
        private ThuocDTO ThuocDangChon => bangThuoc.SelectedRows.Count == 1
            ? bangThuoc.SelectedRows[0].DataBoundItem as ThuocDTO : null;

        internal Task TaiLanDauAsync() => ChayAsync(token => TaiAsync(boLoc, token));

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            DatKichThuoc();
        }

        protected override void OnDpiChangedAfterParent(EventArgs e)
        {
            base.OnDpiChangedAfterParent(e);
            DatKichThuoc();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            DatKichThuoc();
        }

        private void DatKichThuoc()
        {
            if (bangThuoc == null)
            {
                return;
            }

            int dpi = DeviceDpi;
            foreach (ModernButton nut in new[] { btnThem, btnSua, btnXoa, btnTim, btnLamMoi })
            {
                GiaoDienThuoc.DatKichThuoc(nut, dpi);
            }

            DatRongBoLoc(cboKinhDoanh);
            DatRongBoLoc(cboTonKho);
            txtTuKhoa.Size = new Size(UITheme.Scale(188, dpi), UITheme.Scale(36, dpi));
            var padding = new Padding(UITheme.Scale(9, dpi), 0, UITheme.Scale(6, dpi), 0);
            bangThuoc.DefaultCellStyle.Padding = bangThuoc.ColumnHeadersDefaultCellStyle.Padding = padding;
            Font fontDau = bangThuoc.ColumnHeadersDefaultCellStyle.Font ?? bangThuoc.Font;
            foreach (DataGridViewColumn cot in bangThuoc.Columns)
            {
                cot.MinimumWidth = TextRenderer.MeasureText(cot.HeaderText, fontDau).Width + UITheme.Scale(26, dpi);
                if (cot.AutoSizeMode == DataGridViewAutoSizeColumnMode.None)
                {
                    cot.Width = cot.MinimumWidth;
                }
            }

            colTen.MinimumWidth = Math.Max(colTen.MinimumWidth, UITheme.Scale(135, dpi));
            DatRongGia();
            colSoLuong.Width = Math.Max(colSoLuong.MinimumWidth, TextRenderer.MeasureText("2.147.483.647", bangThuoc.Font).Width +
                UITheme.Scale(22, dpi));
            DatRongBadge(colKinhDoanh, "Ngừng kinh doanh");
            DatRongBadge(colTonKho, "Sắp hết hàng");
            colChiTiet.Width = Math.Max(colChiTiet.MinimumWidth, TextRenderer.MeasureText(colChiTiet.Text, bangThuoc.Font).Width +
                UITheme.Scale(61, dpi));
            SapXepTrang();
        }

        private void DatRongBoLoc(ComboBox combo)
        {
            int rong = 0;
            foreach (string muc in combo.Items)
            {
                rong = Math.Max(rong, TextRenderer.MeasureText(muc, combo.Font).Width);
            }

            combo.Width = rong + UITheme.Scale(36, DeviceDpi);
            combo.DropDownWidth = combo.Width;
        }

        private void DatRongBadge(DataGridViewColumn cot, string nhan)
        {
            cot.Width = Math.Max(cot.MinimumWidth, TextRenderer.MeasureText(nhan, bangThuoc.Font).Width +
                UITheme.Scale(38, DeviceDpi));
        }

        private void DatRongGia()
        {
            string giaMau = GiaoDienThuoc.GiaVnd(Math.Max(giaLonNhat, 9999999.99m));
            colGia.Width = Math.Max(colGia.MinimumWidth, TextRenderer.MeasureText(giaMau, bangThuoc.Font).Width +
                UITheme.Scale(22, DeviceDpi));
        }

        private void SapXepTrang()
        {
            if (!ConHienThi || dangSapXep || pnlTrang == null || bangThuoc == null)
            {
                return;
            }

            dangSapXep = true;
            try
            {
                int dpi = DeviceDpi;
                int rongTrang = Math.Max(1, pnlTrang.ClientSize.Width - SystemInformation.VerticalScrollBarWidth -
                    boCuc.Padding.Horizontal);
                int rongThe = UITheme.Scale(146, dpi);
                foreach (ModernStatCard the in cacThe)
                {
                    rongThe = Math.Max(rongThe, TextRenderer.MeasureText(the.Title, the.Font).Width +
                        UITheme.Scale(41, dpi));
                }

                int cotThe = rongTrang >= rongThe * 4 ? 4 : rongTrang >= rongThe * 2 ? 2 : 1;
                if (soCotThe != cotThe)
                {
                    DatTheThongKe(cotThe);
                    soCotThe = cotThe;
                }

                int caoThe = UITheme.Scale(136, dpi) * (cacThe.Length / cotThe);
                int rongDanhSach = Math.Max(1, rongTrang - theDanhSach.Padding.Horizontal);
                int caoLoc = DoCaoThanh(thanhLoc, rongDanhSach);
                int caoNut = DoCaoThanh(thanhNut, rongDanhSach);
                boCuc.RowStyles[0].Height = caoThe;
                noiDung.RowStyles[1].Height = caoLoc;
                noiDung.RowStyles[2].Height = caoNut;
                int caoToiThieu = boCuc.Padding.Vertical + caoThe + theDanhSach.Padding.Vertical +
                    (int)noiDung.RowStyles[0].Height + caoLoc + caoNut + (int)noiDung.RowStyles[3].Height +
                    UITheme.Scale(178, dpi);
                boCuc.Height = Math.Max(caoToiThieu, pnlTrang.ClientSize.Height);
            }
            finally
            {
                dangSapXep = false;
            }
        }

        private static int DoCaoThanh(FlowLayoutPanel thanh, int rong)
        {
            int cao = 0;
            int rongHang = 0;
            int caoHang = 0;
            foreach (Control ctl in thanh.Controls)
            {
                int kichThuoc = ctl.Width + ctl.Margin.Horizontal;
                if (rongHang > 0 && rongHang + kichThuoc > rong)
                {
                    cao += caoHang;
                    rongHang = caoHang = 0;
                }

                rongHang += kichThuoc;
                caoHang = Math.Max(caoHang, ctl.Height + ctl.Margin.Vertical);
            }

            return cao + caoHang;
        }

        private void DatTheThongKe(int cot)
        {
            bangThe.SuspendLayout();
            bangThe.Controls.Clear();
            bangThe.ColumnStyles.Clear();
            bangThe.RowStyles.Clear();
            bangThe.ColumnCount = cot;
            bangThe.RowCount = cacThe.Length / cot;
            for (int i = 0; i < cot; i++)
            {
                bangThe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / cot));
            }

            for (int i = 0; i < bangThe.RowCount; i++)
            {
                bangThe.RowStyles.Add(new RowStyle(SizeType.Percent, 100F / bangThe.RowCount));
            }

            for (int i = 0; i < cacThe.Length; i++)
            {
                cacThe[i].Margin = new Padding(0, 0, i % cot == cot - 1 ? 0 : UITheme.Scale(10, DeviceDpi),
                    UITheme.Scale(12, DeviceDpi));
                bangThe.Controls.Add(cacThe[i], i % cot, i / cot);
            }

            bangThe.ResumeLayout(true);
        }

        private async Task ChayAsync(Func<CancellationToken, Task> thaoTac)
        {
            if (!ConHienThi || dangBan || daMatQuyen)
            {
                return;
            }

            CancellationToken token = vongDoi.Token;
            dangBan = true;
            CapNhatNut();
            try
            {
                KiemTraPhien();
                await thaoTac(token);
                if (ConHienThi && !daMatQuyen)
                {
                    KiemTraPhien();
                }
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
                // Đã rời màn hình hoặc phiên đã bị khóa.
            }
            catch (UnauthorizedAccessException ex)
            {
                MatQuyen(ex.Message);
            }
            catch (LoiThuoc ex)
            {
                if (ConHienThi)
                {
                    BaoTrangThai(ex.Message, true);
                }
            }
            finally
            {
                dangBan = false;
                if (ConHienThi)
                {
                    CapNhatNut();
                }
            }
        }

        private void KiemTraPhien()
        {
            if (!ReferenceEquals(phienBanDau, TaiKhoanBLL.YeuCauVaiTro(TaiKhoanBLL.VaiTroAdmin)))
            {
                throw new UnauthorizedAccessException("Phiên quản trị đã thay đổi.");
            }
        }

        private async Task TaiAsync((string TuKhoa, bool? TrangThai, TinhTrangTonKho? TonKho) loc,
            CancellationToken token, string thongBaoGhi = null)
        {
            BaoTrangThai("Đang tải danh sách thuốc…");
            try
            {
                DanhSachThuocDTO duLieu = await ThuocBLL.TaiAsync(loc.TuKhoa, loc.TrangThai, loc.TonKho, token);
                if (!ConHienThi || token.IsCancellationRequested)
                {
                    return;
                }

                KiemTraPhien();
                boLoc = loc;
                DatThongKe(duLieu);
                DatHover(-1);
                giaLonNhat = duLieu.DanhSach.Count == 0 ? 0m : duLieu.DanhSach.Max(thuoc => thuoc.Gia);
                DatRongGia();
                bangThuoc.DataSource = duLieu.DanhSach;
                bangThuoc.ClearSelection();
                bool rong = duLieu.DanhSach.Count == 0;
                bool coLoc = loc.TuKhoa.Length > 0 || loc.TrangThai.HasValue || loc.TonKho.HasValue;
                lblRong.Text = coLoc ? "Không tìm thấy thuốc phù hợp." : "Chưa có thuốc trong danh mục.";
                pnlRong.Visible = rong;
                bangThuoc.Visible = !rong;
                string soKetQua = $"{duLieu.DanhSach.Count:N0} kết quả";
                BaoTrangThai(thongBaoGhi == null ? soKetQua : $"{thongBaoGhi} {soKetQua}");
            }
            catch (LoiThuoc ex)
            {
                if (ConHienThi)
                {
                    KiemTraPhien();
                    string thongBao = thongBaoGhi != null ? $"{thongBaoGhi} {ex.Message} Hãy bấm Làm mới."
                        : bangThuoc.DataSource != null ? $"{ex.Message} Đang hiển thị kết quả lần trước." : ex.Message;
                    BaoTrangThai(thongBao, true);
                }
            }
        }

        private Task TimTheoNhapAsync()
        {
            return ChayAsync(token =>
            {
                bool? kinhDoanh = cboKinhDoanh.SelectedIndex > 0 ? (bool?)(cboKinhDoanh.SelectedIndex == 1) : null;
                TinhTrangTonKho? tonKho = cboTonKho.SelectedIndex > 0
                    ? (TinhTrangTonKho?)(cboTonKho.SelectedIndex - 1) : null;
                return TaiAsync((txtTuKhoa.Text.Trim(), kinhDoanh, tonKho), token);
            });
        }

        private async void Tim_Click(object sender, EventArgs e) => await TimTheoNhapAsync();

        private async void TuKhoa_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await TimTheoNhapAsync();
            }
        }

        private async void Loc_SelectionChangeCommitted(object sender, EventArgs e) => await TimTheoNhapAsync();

        private async void LamMoi_Click(object sender, EventArgs e)
        {
            await ChayAsync(token =>
            {
                DatBoLoc();
                return TaiAsync(boLoc, token);
            });
        }

        private async void Them_Click(object sender, EventArgs e) => await ChayAsync(token => MoHoSoAsync(null, token));

        private async void Sua_Click(object sender, EventArgs e)
        {
            ThuocDTO thuoc = ThuocDangChon;
            if (thuoc != null)
            {
                await ChayAsync(token => MoHoSoAsync(thuoc.MaThuoc, token));
            }
        }

        private async Task MoHoSoAsync(int? ma, CancellationToken token)
        {
            ThuocDTO thuoc = null;
            if (ma.HasValue)
            {
                thuoc = await ThuocBLL.TaiChiTietAsync(ma.Value, token);
                if (!ConHienThi || token.IsCancellationRequested)
                {
                    return;
                }

                KiemTraPhien();
            }

            using (var dialog = new FrmHoSoThuoc(thuoc))
            {
                DialogResult ketQua = dialog.ShowDialog((IWin32Window)FindForm() ?? this);
                if (dialog.LoiQuyen != null)
                {
                    MatQuyen(dialog.LoiQuyen);
                    return;
                }

                if (ketQua != DialogResult.OK || !ConHienThi)
                {
                    return;
                }
            }

            await TaiLaiSauGhiAsync(ma.HasValue ? "Đã cập nhật thuốc." : "Đã thêm thuốc.", token);
        }

        private async void Xoa_Click(object sender, EventArgs e)
        {
            ThuocDTO thuoc = ThuocDangChon;
            if (thuoc == null)
            {
                return;
            }

            await ChayAsync(async token =>
            {
                if (MessageBox.Show(this, $"Xóa thuốc “{thuoc.TenThuoc}” (mã {thuoc.MaThuoc})?",
                    "Xác nhận xóa thuốc", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                {
                    return;
                }

                BaoTrangThai("Đang xóa thuốc…");
                await ThuocBLL.XoaAsync(thuoc.MaThuoc, token);
                if (ConHienThi)
                {
                    await TaiLaiSauGhiAsync("Đã xóa thuốc.", token);
                }
            });
        }

        private async void Bang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colChiTiet.Index ||
                !(bangThuoc.Rows[e.RowIndex].DataBoundItem is ThuocDTO thuoc))
            {
                return;
            }

            await ChayAsync(async token =>
            {
                using (var dialog = new FrmChiTietThuoc(thuoc.MaThuoc))
                {
                    dialog.ShowDialog((IWin32Window)FindForm() ?? this);
                    if (dialog.LoiQuyen != null)
                    {
                        MatQuyen(dialog.LoiQuyen);
                        return;
                    }

                    if (!ConHienThi || !dialog.DaChinhSua)
                    {
                        return;
                    }
                }

                await TaiLaiSauGhiAsync("Đã cập nhật thuốc.", token);
            });
        }

        private Task TaiLaiSauGhiAsync(string thongBao, CancellationToken token)
        {
            DatBoLoc();
            XoaHienThi();
            return TaiAsync(boLoc, token, thongBao);
        }

        private void MatQuyen(string thongBao)
        {
            if (!ConHienThi || daMatQuyen)
            {
                return;
            }

            daMatQuyen = true;
            vongDoi.Cancel();
            XoaHienThi();
            boLoc = (string.Empty, null, null);
            DatBoLoc();
            CapNhatNut();
            BaoTrangThai(thongBao, true);
        }

        private void XoaHienThi()
        {
            DatHover(-1);
            bangThuoc.DataSource = null;
            bangThuoc.Visible = pnlRong.Visible = false;
            lblRong.Text = string.Empty;
            DatThongKe(null);
        }

        private void DatBoLoc()
        {
            txtTuKhoa.Text = boLoc.TuKhoa;
            cboKinhDoanh.SelectedIndex = !boLoc.TrangThai.HasValue ? 0 : boLoc.TrangThai.Value ? 1 : 2;
            cboTonKho.SelectedIndex = boLoc.TonKho.HasValue ? (int)boLoc.TonKho.Value + 1 : 0;
        }

        private void DatThongKe(DanhSachThuocDTO duLieu)
        {
            cacThe[0].ValueText = duLieu?.TongSo.ToString("N0", GiaoDienThuoc.TiengViet) ?? "—";
            cacThe[1].ValueText = duLieu?.DangKinhDoanh.ToString("N0", GiaoDienThuoc.TiengViet) ?? "—";
            cacThe[2].ValueText = duLieu?.SapHetHang.ToString("N0", GiaoDienThuoc.TiengViet) ?? "—";
            cacThe[3].ValueText = duLieu?.HetHang.ToString("N0", GiaoDienThuoc.TiengViet) ?? "—";
        }

        private void BaoTrangThai(string thongBao, bool laLoi = false)
        {
            lblTrangThai.Text = thongBao;
            lblTrangThai.ForeColor = laLoi ? UITheme.Danger : UITheme.Muted;
        }

        private void CapNhatNut()
        {
            bool sanSang = !dangBan && !daMatQuyen;
            txtTuKhoa.Enabled = cboKinhDoanh.Enabled = cboTonKho.Enabled =
                btnTim.Enabled = btnLamMoi.Enabled = btnThem.Enabled = sanSang;
            btnSua.Enabled = btnXoa.Enabled = sanSang && ThuocDangChon != null;
            bangThuoc.Enabled = !daMatQuyen;
            if (colChiTiet.Index >= 0)
            {
                bangThuoc.InvalidateColumn(colChiTiet.Index);
            }
        }

        private void DatHover(int dong)
        {
            if (!ConHienThi || dongHover == dong)
            {
                return;
            }

            int dongCu = dongHover;
            dongHover = dong;
            if (dongCu >= 0 && dongCu < bangThuoc.Rows.Count)
            {
                bangThuoc.InvalidateCell(colChiTiet.Index, dongCu);
            }

            if (dong >= 0 && dong < bangThuoc.Rows.Count)
            {
                bangThuoc.InvalidateCell(colChiTiet.Index, dong);
            }
        }

        private void Bang_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || !(bangThuoc.Rows[e.RowIndex].DataBoundItem is ThuocDTO thuoc))
            {
                return;
            }

            if (e.ColumnIndex == colKinhDoanh.Index)
            {
                e.Value = GiaoDienThuoc.NhanKinhDoanh(thuoc.TrangThai).Chu;
            }
            else if (e.ColumnIndex == colTonKho.Index)
            {
                e.Value = GiaoDienThuoc.NhanTonKho(thuoc.TonKho).Chu;
            }
            else if (e.ColumnIndex == colGia.Index)
            {
                e.Value = GiaoDienThuoc.GiaVnd(thuoc.Gia);
            }
            else if (e.ColumnIndex == colSoLuong.Index)
            {
                e.Value = thuoc.SoLuongTon.ToString("N0", GiaoDienThuoc.TiengViet);
            }
            else
            {
                return;
            }

            e.FormattingApplied = true;
        }

        private void Bang_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || !(bangThuoc.Rows[e.RowIndex].DataBoundItem is ThuocDTO thuoc))
            {
                return;
            }

            bool laNut = e.ColumnIndex == colChiTiet.Index;
            (string Chu, Color Nen, Color MauChu) nhan;
            if (laNut)
            {
                nhan = (colChiTiet.Text, dangBan ? UITheme.Line : dongHover == e.RowIndex
                    ? UITheme.DetailButtonHover : UITheme.DetailButton, dangBan ? UITheme.Muted : UITheme.Navy);
            }
            else if (e.ColumnIndex == colKinhDoanh.Index)
            {
                nhan = GiaoDienThuoc.NhanKinhDoanh(thuoc.TrangThai);
            }
            else if (e.ColumnIndex == colTonKho.Index)
            {
                nhan = GiaoDienThuoc.NhanTonKho(thuoc.TonKho);
            }
            else
            {
                return;
            }

            DataGridViewPaintParts boQua = DataGridViewPaintParts.ContentForeground;
            if (laNut)
            {
                boQua |= DataGridViewPaintParts.ContentBackground | DataGridViewPaintParts.Focus;
            }

            e.Paint(e.ClipBounds, e.PaintParts & ~boQua);
            GiaoDienThuoc.VeNhan(e.Graphics, e.CellBounds, e.ClipBounds, e.CellStyle.Font ?? bangThuoc.Font,
                DeviceDpi, nhan, laNut);
            if (laNut && bangThuoc.Focused && bangThuoc.CurrentCellAddress == new Point(e.ColumnIndex, e.RowIndex))
            {
                int inset = UITheme.Scale(4, DeviceDpi);
                ControlPaint.DrawFocusRectangle(e.Graphics, Rectangle.Inflate(e.CellBounds, -inset, -inset));
            }

            e.Handled = true;
        }
    }
}
