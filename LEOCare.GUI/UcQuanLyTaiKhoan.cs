using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using LEOCare.BLL;
using LEOCare.Models;
using LoiTaiKhoan = LEOCare.BLL.QuanLyTaiKhoanBLL.LoiQuanLyTaiKhoanException;

namespace LEOCare.GUI
{
    public partial class UcQuanLyTaiKhoan : UserControl
    {
        private readonly CancellationTokenSource vongDoi = new CancellationTokenSource();
        private readonly UserSession phienBanDau;
        private (string TuKhoa, string VaiTro, bool? TrangThai) boLocDaApDung = (string.Empty, null, null);
        private bool dangBan;
        private bool daMatQuyen;
        private int dongHover = -1;

        public UcQuanLyTaiKhoan()
        {
            phienBanDau = TaiKhoanBLL.PhienHienTai;
            InitializeComponent();
            cboVaiTro.Items.Add(string.Empty);
            foreach (string vaiTro in QuanLyTaiKhoanBLL.CacVaiTro)
            {
                cboVaiTro.Items.Add(vaiTro);
            }

            DatBoLocDaApDung();
            CapNhatNut();
            Disposed += (sender, e) =>
            {
                vongDoi.Cancel();
                vongDoi.Dispose();
            };
        }

        private bool ConHienThi => !IsDisposed && !Disposing;
        private QuanLyTaiKhoanDTO DongDangChon => bangTaiKhoan.SelectedRows.Count == 1
            ? bangTaiKhoan.SelectedRows[0].DataBoundItem as QuanLyTaiKhoanDTO : null;
        private (string TuKhoa, string VaiTro, bool? TrangThai) BoLocDangNhap =>
            (txtTuKhoa.Text.Trim(), cboVaiTro.SelectedIndex > 0 ? cboVaiTro.SelectedItem as string : null,
                cboTrangThai.SelectedIndex > 0 ? (bool?)(cboTrangThai.SelectedIndex == 1) : null);

        internal Task TaiLanDauAsync()
        {
            return ChayAsync(token => TaiDanhSachAsync(boLocDaApDung, token));
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            DatKichThuocBang();
        }

        protected override void OnDpiChangedAfterParent(EventArgs e)
        {
            base.OnDpiChangedAfterParent(e);
            DatKichThuocBang();
        }

        private void DatKichThuocBang()
        {
            if (bangTaiKhoan == null)
            {
                return;
            }

            var dem = new Padding(UITheme.Scale(10, DeviceDpi), 0, UITheme.Scale(6, DeviceDpi), 0);
            bangTaiKhoan.ColumnHeadersDefaultCellStyle.Padding = dem;
            bangTaiKhoan.DefaultCellStyle.Padding = dem;
            bangTaiKhoan.Columns[0].Width = UITheme.Scale(56, DeviceDpi);
            bangTaiKhoan.Columns[1].MinimumWidth = UITheme.Scale(104, DeviceDpi);
            colVaiTro.MinimumWidth = UITheme.Scale(102, DeviceDpi);
            colTrangThai.MinimumWidth = UITheme.Scale(120, DeviceDpi);
            colChiTiet.MinimumWidth = UITheme.Scale(130, DeviceDpi);
            colChiTiet.Width = colChiTiet.MinimumWidth;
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
                if (ConHienThi)
                {
                    KiemTraPhien();
                }
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
                // Người dùng đã rời màn hình hoặc phiên không còn quyền.
            }
            catch (UnauthorizedAccessException ex)
            {
                MatQuyen(ex.Message);
            }
            catch (LoiTaiKhoan ex)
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

        private async Task TaiDanhSachAsync((string TuKhoa, string VaiTro, bool? TrangThai) boLoc,
            CancellationToken token, string thongBaoSauKhiGhi = null)
        {
            BaoTrangThai("Đang tải danh sách tài khoản…");
            try
            {
                DanhSachTaiKhoanDTO duLieu = await QuanLyTaiKhoanBLL.TaiAsync(boLoc.TuKhoa, boLoc.VaiTro, boLoc.TrangThai, token);
                if (!ConHienThi || token.IsCancellationRequested)
                {
                    return;
                }

                KiemTraPhien();
                boLocDaApDung = boLoc;
                DatThongKe(duLieu);
                DatHover(-1);
                bangTaiKhoan.DataSource = duLieu.DanhSach;
                bangTaiKhoan.ClearSelection();
                bool rong = duLieu.DanhSach.Count == 0;
                bool coLoc = boLoc.TuKhoa.Length > 0 || boLoc.VaiTro != null || boLoc.TrangThai.HasValue;
                lblRong.Text = coLoc ? "Không tìm thấy tài khoản phù hợp." : "Chưa có tài khoản.";
                pnlRong.Visible = rong;
                bangTaiKhoan.Visible = !rong;
                string soKetQua = $"{duLieu.DanhSach.Count:N0} kết quả";
                BaoTrangThai(thongBaoSauKhiGhi == null ? soKetQua : $"{thongBaoSauKhiGhi} {soKetQua}");
            }
            catch (LoiTaiKhoan ex)
            {
                if (!ConHienThi)
                {
                    return;
                }

                KiemTraPhien();
                string thongBao = thongBaoSauKhiGhi != null
                    ? $"{thongBaoSauKhiGhi} {ex.Message} Hãy bấm Làm mới."
                    : bangTaiKhoan.DataSource != null ? $"{ex.Message} Đang hiển thị kết quả lần trước." : ex.Message;
                BaoTrangThai(thongBao, true);
            }
        }

        private async void Tim_Click(object sender, EventArgs e)
        {
            await ChayAsync(token => TaiDanhSachAsync(BoLocDangNhap, token));
        }

        private async void TuKhoa_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await ChayAsync(token => TaiDanhSachAsync(BoLocDangNhap, token));
            }
        }

        private async void Loc_SelectionChangeCommitted(object sender, EventArgs e)
        {
            await ChayAsync(token => TaiDanhSachAsync(BoLocDangNhap, token));
        }

        private async void LamMoi_Click(object sender, EventArgs e)
        {
            await ChayAsync(token =>
            {
                DatBoLocDaApDung();
                return TaiDanhSachAsync(boLocDaApDung, token);
            });
        }

        private async void Them_Click(object sender, EventArgs e)
        {
            await ChayAsync(token => MoHoSoAsync(null, token));
        }

        private async void Sua_Click(object sender, EventArgs e)
        {
            QuanLyTaiKhoanDTO taiKhoan = DongDangChon;
            if (taiKhoan != null)
            {
                await ChayAsync(token => MoHoSoAsync(taiKhoan.MaTaiKhoan, token));
            }
        }

        private async Task MoHoSoAsync(int? ma, CancellationToken token)
        {
            QuanLyTaiKhoanDTO taiKhoan = null;
            if (ma.HasValue)
            {
                ChiTietTaiKhoanDTO chiTiet = await TaiChiTietAsync(ma.Value, token);
                if (chiTiet == null)
                {
                    return;
                }

                taiKhoan = chiTiet.TaiKhoan;
            }

            using (var dialog = new FrmHoSoTaiKhoan(taiKhoan))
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

            await TaiLaiSauKhiGhiAsync(ma == null ? "Đã thêm tài khoản." : "Đã cập nhật tài khoản.", token);
        }

        private async void DatLaiMatKhau_Click(object sender, EventArgs e)
        {
            QuanLyTaiKhoanDTO taiKhoan = DongDangChon;
            if (taiKhoan != null)
            {
                await ChayAsync(async token =>
                {
                    ChiTietTaiKhoanDTO chiTiet = await TaiChiTietAsync(taiKhoan.MaTaiKhoan, token);
                    if (chiTiet == null)
                    {
                        return;
                    }

                    using (var dialog = new FrmDatLaiMatKhau(chiTiet.TaiKhoan))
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

                    await TaiLaiSauKhiGhiAsync("Đã đặt lại mật khẩu.", token);
                });
            }
        }

        private async void DoiTrangThai_Click(object sender, EventArgs e)
        {
            QuanLyTaiKhoanDTO taiKhoan = DongDangChon;
            if (taiKhoan != null)
            {
                await ChayAsync(async token =>
                {
                    string thaoTac = taiKhoan.TrangThai ? "Khóa" : "Mở khóa";
                    if (!XacNhan(taiKhoan, thaoTac, string.Empty))
                    {
                        return;
                    }

                    BaoTrangThai("Đang cập nhật trạng thái tài khoản…");
                    await QuanLyTaiKhoanBLL.DoiTrangThaiAsync(taiKhoan, token);
                    if (ConHienThi)
                    {
                        await TaiLaiSauKhiGhiAsync(taiKhoan.TrangThai ? "Đã khóa tài khoản." : "Đã mở khóa tài khoản.", token);
                    }
                });
            }
        }

        private async void XoaMem_Click(object sender, EventArgs e)
        {
            QuanLyTaiKhoanDTO taiKhoan = DongDangChon;
            if (taiKhoan != null)
            {
                await ChayAsync(async token =>
                {
                    if (!XacNhan(taiKhoan, "Xóa mềm", "\r\nHồ sơ liên kết được giữ nguyên."))
                    {
                        return;
                    }

                    BaoTrangThai("Đang xóa mềm tài khoản…");
                    await QuanLyTaiKhoanBLL.XoaMemAsync(taiKhoan, token);
                    if (ConHienThi)
                    {
                        await TaiLaiSauKhiGhiAsync("Đã xóa mềm tài khoản.", token);
                    }
                });
            }
        }

        private bool XacNhan(QuanLyTaiKhoanDTO taiKhoan, string thaoTac, string moTa)
        {
            return MessageBox.Show(this,
                $"{thaoTac} tài khoản “{taiKhoan.TenDangNhap}” (mã {taiKhoan.MaTaiKhoan})?{moTa}",
                $"Xác nhận {thaoTac.ToLowerInvariant()}", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }

        private async void Bang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colChiTiet.Index ||
                !(bangTaiKhoan.Rows[e.RowIndex].DataBoundItem is QuanLyTaiKhoanDTO taiKhoan))
            {
                return;
            }

            await ChayAsync(async token =>
            {
                ChiTietTaiKhoanDTO chiTiet = await TaiChiTietAsync(taiKhoan.MaTaiKhoan, token);
                if (chiTiet != null)
                {
                    using (var dialog = new FrmChiTietTaiKhoan(chiTiet))
                    {
                        dialog.ShowDialog((IWin32Window)FindForm() ?? this);
                    }
                }
            });
        }

        private async Task<ChiTietTaiKhoanDTO> TaiChiTietAsync(int ma, CancellationToken token)
        {
            string thongBaoCu = lblTrangThai.Text;
            Color mauCu = lblTrangThai.ForeColor;
            BaoTrangThai("Đang tải thông tin tài khoản…");
            ChiTietTaiKhoanDTO chiTiet = await QuanLyTaiKhoanBLL.TaiChiTietAsync(ma, token);
            if (!ConHienThi || token.IsCancellationRequested)
            {
                return null;
            }

            KiemTraPhien();
            lblTrangThai.Text = thongBaoCu;
            lblTrangThai.ForeColor = mauCu;
            return chiTiet;
        }

        private Task TaiLaiSauKhiGhiAsync(string thongBao, CancellationToken token)
        {
            DatBoLocDaApDung();
            XoaHienThi();
            return TaiDanhSachAsync(boLocDaApDung, token, thongBao);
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
            boLocDaApDung = (string.Empty, null, null);
            DatBoLocDaApDung();
            CapNhatNut();
            BaoTrangThai(thongBao, true);
        }

        private void XoaHienThi()
        {
            DatHover(-1);
            bangTaiKhoan.DataSource = null;
            bangTaiKhoan.Visible = pnlRong.Visible = false;
            lblRong.Text = string.Empty;
            DatThongKe(null);
        }

        private void DatBoLocDaApDung()
        {
            txtTuKhoa.Text = boLocDaApDung.TuKhoa;
            cboVaiTro.SelectedItem = boLocDaApDung.VaiTro ?? string.Empty;
            cboTrangThai.SelectedIndex = !boLocDaApDung.TrangThai.HasValue ? 0 : boLocDaApDung.TrangThai.Value ? 1 : 2;
        }

        private void DatThongKe(DanhSachTaiKhoanDTO duLieu)
        {
            theTong.ValueText = duLieu?.TongSo.ToString("N0") ?? "—";
            theHoatDong.ValueText = duLieu?.DangHoatDong.ToString("N0") ?? "—";
            theBiKhoa.ValueText = duLieu?.BiKhoa.ToString("N0") ?? "—";
        }

        private void BaoTrangThai(string thongBao, bool laLoi = false)
        {
            lblTrangThai.ForeColor = laLoi ? UITheme.Danger : UITheme.Muted;
            lblTrangThai.Text = thongBao;
        }

        private void Bang_SelectionChanged(object sender, EventArgs e)
        {
            if (ConHienThi)
            {
                CapNhatNut();
            }
        }

        private void CapNhatNut()
        {
            bool sanSang = !dangBan && !daMatQuyen;
            txtTuKhoa.Enabled = cboVaiTro.Enabled = cboTrangThai.Enabled =
                btnTim.Enabled = btnLamMoi.Enabled = btnThem.Enabled = sanSang;
            QuanLyTaiKhoanDTO taiKhoan = DongDangChon;
            bool daChon = sanSang && taiKhoan != null;
            bool laTaiKhoanHienTai = taiKhoan?.MaTaiKhoan == phienBanDau?.MaTaiKhoan;
            btnSua.Enabled = btnDatLai.Enabled = daChon;
            btnXoaMem.Enabled = daChon && !laTaiKhoanHienTai;
            btnDoiTrangThai.Enabled = daChon && !laTaiKhoanHienTai;
            btnDoiTrangThai.Text = taiKhoan?.TrangThai == false ? "Mở khóa" : "Khóa";
            bangTaiKhoan.Enabled = !daMatQuyen;
            if (colChiTiet.Index >= 0)
            {
                bangTaiKhoan.InvalidateColumn(colChiTiet.Index);
            }
        }

        private void Bang_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == colChiTiet.Index)
            {
                DatHover(e.RowIndex);
            }
        }

        private void Bang_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == colChiTiet.Index && e.RowIndex == dongHover)
            {
                DatHover(-1);
            }
        }

        private void DatHover(int dong)
        {
            if (!ConHienThi || dongHover == dong || colChiTiet.Index < 0)
            {
                return;
            }

            int dongCu = dongHover;
            dongHover = dong;
            if (dongCu >= 0 && dongCu < bangTaiKhoan.Rows.Count)
            {
                bangTaiKhoan.InvalidateCell(colChiTiet.Index, dongCu);
            }

            if (dong >= 0 && dong < bangTaiKhoan.Rows.Count)
            {
                bangTaiKhoan.InvalidateCell(colChiTiet.Index, dong);
            }
        }

        private void Bang_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 && bangTaiKhoan.Rows[e.RowIndex].DataBoundItem is QuanLyTaiKhoanDTO taiKhoan)
            {
                if (e.ColumnIndex == colVaiTro.Index)
                {
                    e.Value = GiaoDienTaiKhoan.NhanVaiTro(taiKhoan.VaiTro).Chu;
                    e.FormattingApplied = true;
                }
                else if (e.ColumnIndex == colTrangThai.Index)
                {
                    e.Value = GiaoDienTaiKhoan.NhanTrangThai(taiKhoan.TrangThai).Chu;
                    e.FormattingApplied = true;
                }
            }
        }

        private void Bang_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || !(bangTaiKhoan.Rows[e.RowIndex].DataBoundItem is QuanLyTaiKhoanDTO taiKhoan))
            {
                return;
            }

            if (e.ColumnIndex == colChiTiet.Index)
            {
                VeNutChiTiet(e);
            }
            else if (e.ColumnIndex == colVaiTro.Index || e.ColumnIndex == colTrangThai.Index)
            {
                var nhan = e.ColumnIndex == colVaiTro.Index ? GiaoDienTaiKhoan.NhanVaiTro(taiKhoan.VaiTro)
                    : GiaoDienTaiKhoan.NhanTrangThai(taiKhoan.TrangThai);
                e.Paint(e.ClipBounds, e.PaintParts & ~DataGridViewPaintParts.ContentForeground);
                GiaoDienTaiKhoan.VeNhan(e.Graphics, e.CellBounds, e.CellStyle.Font ?? bangTaiKhoan.Font, nhan, DeviceDpi);
                e.Handled = true;
            }
        }

        private void VeNutChiTiet(DataGridViewCellPaintingEventArgs e)
        {
            int dem = UITheme.Scale(6, DeviceDpi);
            Rectangle nut = Rectangle.Inflate(e.CellBounds, -dem, -dem);
            int canhIcon = UITheme.Scale(16, DeviceDpi);
            if (nut.Width <= canhIcon + 3 * dem || nut.Height <= canhIcon)
            {
                return;
            }

            e.Paint(e.ClipBounds, e.PaintParts & ~(DataGridViewPaintParts.ContentForeground |
                DataGridViewPaintParts.ContentBackground | DataGridViewPaintParts.Focus));
            GraphicsState state = e.Graphics.Save();
            try
            {
                e.Graphics.SetClip(Rectangle.Intersect(e.CellBounds, e.ClipBounds), CombineMode.Intersect);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Color nen = dangBan ? UITheme.Line : dongHover == e.RowIndex ? UITheme.DetailButtonHover : UITheme.DetailButton;
                Color chu = dangBan ? UITheme.Muted : UITheme.Navy;
                using (GraphicsPath vien = UITheme.RoundedRect(nut, UITheme.Scale(8, DeviceDpi)))
                using (var mauNen = new SolidBrush(nen))
                {
                    e.Graphics.FillPath(mauNen, vien);
                }

                var icon = new Rectangle(nut.Left + dem, nut.Top + (nut.Height - canhIcon) / 2, canhIcon, canhIcon);
                UITheme.DrawIcon(e.Graphics, UIIcon.Eye, icon, chu);
                TextRenderer.DrawText(e.Graphics, colChiTiet.Text, e.CellStyle.Font ?? bangTaiKhoan.Font,
                    new Rectangle(icon.Right + dem, nut.Top, nut.Right - icon.Right - 2 * dem, nut.Height), chu,
                    TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis |
                    TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding | TextFormatFlags.PreserveGraphicsClipping);
                if (bangTaiKhoan.Focused && bangTaiKhoan.CurrentCellAddress == new Point(e.ColumnIndex, e.RowIndex))
                {
                    ControlPaint.DrawFocusRectangle(e.Graphics, Rectangle.Inflate(nut, -dem / 2, -dem / 2), chu, nen);
                }
            }
            finally
            {
                e.Graphics.Restore(state);
            }

            e.Handled = true;
        }
    }
}
