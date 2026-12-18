using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using LEOCare.BLL;
using LEOCare.Models;
using LoiBenhNhanException = LEOCare.BLL.BenhNhanBLL.LoiBenhNhanException;

namespace LEOCare.GUI
{
    public partial class UcQuanLyBenhNhan : UserControl
    {
        private CancellationTokenSource yeuCauHienTai;
        private string tuKhoaDaApDung = string.Empty;
        private bool dangBan;
        private bool dangMoChiTiet;
        private bool daMatQuyen;
        private int dongHover = -1;

        public UcQuanLyBenhNhan()
        {
            InitializeComponent();
            BackColor = UITheme.Background;
            ForeColor = UITheme.Text;
            theTong.BackColor = UITheme.Background;
            theDanhSach.BackColor = UITheme.Background;
            noiDungThe.BackColor = UITheme.Surface;
            iconRong.BackColor = UITheme.Surface;
            lblMoTa.ForeColor = lblTrangThai.ForeColor = UITheme.Muted;
            dgvBenhNhan.BackgroundColor = UITheme.Surface;
            dgvBenhNhan.GridColor = UITheme.Line;
            dgvBenhNhan.ColumnHeadersDefaultCellStyle.BackColor = UITheme.Background;
            dgvBenhNhan.ColumnHeadersDefaultCellStyle.ForeColor = UITheme.Navy;
            dgvBenhNhan.ColumnHeadersDefaultCellStyle.SelectionBackColor = UITheme.Background;
            dgvBenhNhan.ColumnHeadersDefaultCellStyle.SelectionForeColor = UITheme.Navy;
            dgvBenhNhan.DefaultCellStyle.BackColor = UITheme.Surface;
            dgvBenhNhan.DefaultCellStyle.SelectionBackColor = UITheme.NeutralButtonHover;
            dgvBenhNhan.DefaultCellStyle.SelectionForeColor = UITheme.Navy;
            dgvBenhNhan.AlternatingRowsDefaultCellStyle.BackColor = UITheme.Background;
            dgvBenhNhan.Scroll += (sender, e) => DatHover(-1);
            Disposed += (sender, e) => yeuCauHienTai?.Cancel();
            CapNhatNutTheoDong();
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
            if (dgvBenhNhan == null)
            {
                return;
            }

            var padding = new Padding(UITheme.Scale(10, DeviceDpi), 0, UITheme.Scale(6, DeviceDpi), 0);
            dgvBenhNhan.ColumnHeadersDefaultCellStyle.Padding = padding;
            dgvBenhNhan.DefaultCellStyle.Padding = padding;
            int rongThaoTac = Math.Max(UITheme.Scale(156, DeviceDpi),
                TextRenderer.MeasureText(colThaoTac.Text, dgvBenhNhan.Font).Width + UITheme.Scale(66, DeviceDpi));
            colThaoTac.MinimumWidth = rongThaoTac;
            colThaoTac.Width = rongThaoTac;
        }

        private bool ConHienThi => !IsDisposed && !Disposing;
        private BenhNhanDTO DongDangChon => dgvBenhNhan.SelectedRows.Count == 1
            ? dgvBenhNhan.SelectedRows[0].DataBoundItem as BenhNhanDTO : null;

        internal Task TaiLanDauAsync()
        {
            return TaiAsync(string.Empty);
        }

        private async Task TaiAsync(string tuKhoa, bool sauKhiGhi = false)
        {
            if (!ConHienThi || daMatQuyen || yeuCauHienTai != null)
            {
                return;
            }

            var yeuCau = new CancellationTokenSource();
            yeuCauHienTai = yeuCau;
            DatDangBan(true);
            lblTrangThai.Text = "Đang tải danh sách bệnh nhân…";
            try
            {
                DanhSachBenhNhanDTO ketQua = await BenhNhanBLL.TaiAsync(tuKhoa, null, yeuCau.Token);
                if (!ConHienThi || daMatQuyen || yeuCau.IsCancellationRequested)
                {
                    return;
                }

                tuKhoaDaApDung = tuKhoa;
                DatThongKe(ketQua);
                DatHover(-1);
                dgvBenhNhan.DataSource = ketQua.DanhSach;
                dgvBenhNhan.ClearSelection();
                bool rong = ketQua.DanhSach.Count == 0;
                lblRong.Text = tuKhoa.Length > 0
                    ? "Không tìm thấy bệnh nhân phù hợp." : "Chưa có hồ sơ bệnh nhân.";
                pnlRong.Visible = rong;
                dgvBenhNhan.Visible = !rong;
                lblTrangThai.Text = $"{ketQua.DanhSach.Count:N0} kết quả";
            }
            catch (OperationCanceledException) when (yeuCau.IsCancellationRequested)
            {
                // Đã rời trang.
            }
            catch (UnauthorizedAccessException ex)
            {
                MatQuyen(ex.Message);
            }
            catch (LoiBenhNhanException ex)
            {
                if (ConHienThi)
                {
                    lblTrangThai.Text = sauKhiGhi ? "Thay đổi đã được lưu. " + ex.Message + " Hãy bấm Làm mới."
                        : dgvBenhNhan.DataSource == null ? ex.Message : ex.Message + " Đang hiển thị kết quả lần trước.";
                }
            }
            finally
            {
                yeuCauHienTai = null;
                yeuCau.Dispose();
                if (ConHienThi)
                {
                    DatDangBan(false);
                }
            }
        }

        private async void Tim_Click(object sender, EventArgs e)
        {
            await TaiAsync(txtTuKhoa.Text.Trim());
        }

        private async void TuKhoa_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !dangBan)
            {
                e.SuppressKeyPress = true;
                await TaiAsync(txtTuKhoa.Text.Trim());
            }
        }

        private async void LamMoi_Click(object sender, EventArgs e)
        {
            DatBoLocDaApDung();
            await TaiAsync(tuKhoaDaApDung);
        }

        private void DatBoLocDaApDung()
        {
            txtTuKhoa.Text = tuKhoaDaApDung;
        }

        private async void Them_Click(object sender, EventArgs e)
        {
            await MoHoSoAsync(null);
        }

        private async void Sua_Click(object sender, EventArgs e)
        {
            BenhNhanDTO hoSo = DongDangChon;
            if (hoSo != null)
            {
                await MoHoSoAsync(hoSo.MaBenhNhan);
            }
        }

        private async void Bang_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && e.ColumnIndex != colThaoTac.Index &&
                dgvBenhNhan.Rows[e.RowIndex].DataBoundItem is BenhNhanDTO hoSo)
            {
                await MoHoSoAsync(hoSo.MaBenhNhan);
            }
        }

        private async Task MoHoSoAsync(int? ma)
        {
            if (dangBan || dangMoChiTiet || !ConHienThi || !KiemTraQuyen())
            {
                return;
            }

            BenhNhanDTO hoSo = null;
            if (ma.HasValue)
            {
                hoSo = await TaiHoSoDeSuaAsync(ma.Value);
                if (hoSo == null || !ConHienThi)
                {
                    return;
                }
            }

            using (var dialog = new FrmHoSoBenhNhan(hoSo))
            {
                DialogResult ketQua = dialog.ShowDialog((IWin32Window)FindForm() ?? this);
                if (dialog.LoiQuyen != null)
                {
                    MatQuyen(dialog.LoiQuyen);
                    return;
                }

                if (!ConHienThi || !KiemTraQuyen() || ketQua != DialogResult.OK)
                {
                    return;
                }
            }

            await TaiLaiSauKhiGhiAsync();
        }

        private async Task<BenhNhanDTO> TaiHoSoDeSuaAsync(int ma)
        {
            var yeuCau = new CancellationTokenSource();
            yeuCauHienTai = yeuCau;
            DatDangBan(true);
            string trangThaiCu = lblTrangThai.Text;
            lblTrangThai.Text = "Đang tải hồ sơ bệnh nhân…";
            try
            {
                BenhNhanDTO hoSo = await BenhNhanBLL.TaiChiTietAsync(ma, yeuCau.Token);
                if (ConHienThi && !yeuCau.IsCancellationRequested)
                {
                    lblTrangThai.Text = hoSo == null ? "Hồ sơ không còn tồn tại. Hãy làm mới danh sách." : trangThaiCu;
                    return hoSo;
                }
            }
            catch (OperationCanceledException) when (yeuCau.IsCancellationRequested)
            {
                // Đã rời trang.
            }
            catch (UnauthorizedAccessException ex)
            {
                MatQuyen(ex.Message);
            }
            catch (LoiBenhNhanException ex)
            {
                if (ConHienThi)
                {
                    lblTrangThai.Text = ex.Message;
                }
            }
            finally
            {
                yeuCauHienTai = null;
                yeuCau.Dispose();
                if (ConHienThi)
                {
                    DatDangBan(false);
                }
            }

            return null;
        }

        private async void Bang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colThaoTac.Index || dangBan || dangMoChiTiet ||
                !ConHienThi || !(dgvBenhNhan.Rows[e.RowIndex].DataBoundItem is BenhNhanDTO hoSo) || !KiemTraQuyen())
            {
                return;
            }

            bool daChinhSua;
            dangMoChiTiet = true;
            DatHover(-1);
            try
            {
                using (var dialog = new FrmChiTietBenhNhan(hoSo.MaBenhNhan))
                {
                    dialog.ShowDialog((IWin32Window)FindForm() ?? this);
                    if (dialog.LoiQuyen != null)
                    {
                        MatQuyen(dialog.LoiQuyen);
                        return;
                    }

                    daChinhSua = dialog.DaChinhSua;
                }
            }
            finally
            {
                dangMoChiTiet = false;
            }

            if (ConHienThi && KiemTraQuyen() && daChinhSua)
            {
                await TaiLaiSauKhiGhiAsync();
            }
        }

        private async void Xoa_Click(object sender, EventArgs e)
        {
            BenhNhanDTO hoSo = DongDangChon;
            if (dangBan || hoSo == null || !KiemTraQuyen() || MessageBox.Show(this,
                $"Bạn có muốn xóa hồ sơ sau?\r\n\r\nMã bệnh nhân: {hoSo.MaBenhNhan}\r\nHọ tên: {hoSo.HoTen}",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            {
                return;
            }

            DatDangBan(true);
            lblTrangThai.Text = "Đang xóa hồ sơ bệnh nhân…";
            try
            {
                await BenhNhanBLL.XoaAsync(hoSo.MaBenhNhan, CancellationToken.None);
                if (ConHienThi)
                {
                    await TaiLaiSauKhiGhiAsync();
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                MatQuyen(ex.Message);
            }
            catch (LoiBenhNhanException ex)
            {
                if (ConHienThi)
                {
                    lblTrangThai.Text = ex.Message;
                }
            }
            finally
            {
                if (ConHienThi)
                {
                    DatDangBan(false);
                }
            }
        }

        private Task TaiLaiSauKhiGhiAsync()
        {
            DatBoLocDaApDung();
            DatHover(-1);
            dgvBenhNhan.DataSource = null;
            dgvBenhNhan.Visible = true;
            pnlRong.Visible = false;
            DatThongKe(null);
            return TaiAsync(tuKhoaDaApDung, sauKhiGhi: true);
        }

        private void DatThongKe(DanhSachBenhNhanDTO ketQua)
        {
            theTong.ValueText = ketQua?.TongSo.ToString("N0") ?? "—";
        }

        private void Bang_SelectionChanged(object sender, EventArgs e)
        {
            CapNhatNutTheoDong();
        }

        private bool KiemTraQuyen()
        {
            if (daMatQuyen)
            {
                return false;
            }

            try
            {
                TaiKhoanBLL.YeuCauVaiTro(TaiKhoanBLL.VaiTroAdmin);
                return true;
            }
            catch (UnauthorizedAccessException ex)
            {
                MatQuyen(ex.Message);
                return false;
            }
        }

        private void MatQuyen(string thongBao)
        {
            if (!ConHienThi || daMatQuyen)
            {
                return;
            }

            daMatQuyen = true;
            yeuCauHienTai?.Cancel();
            DatHover(-1);
            dgvBenhNhan.DataSource = null;
            dgvBenhNhan.Visible = pnlRong.Visible = false;
            dgvBenhNhan.Enabled = false;
            DatThongKe(null);
            tuKhoaDaApDung = string.Empty;
            DatBoLocDaApDung();
            DatDangBan(false);
            lblTrangThai.Text = thongBao;
        }

        private void DatDangBan(bool giaTri)
        {
            dangBan = giaTri;
            txtTuKhoa.Enabled = btnTim.Enabled = btnLamMoi.Enabled = btnThem.Enabled = !giaTri && !daMatQuyen;
            dgvBenhNhan.InvalidateColumn(colThaoTac.Index);
            CapNhatNutTheoDong();
        }

        private void CapNhatNutTheoDong()
        {
            bool choPhep = ConHienThi && !dangBan && !daMatQuyen && DongDangChon != null;
            btnSua.Enabled = btnXoa.Enabled = choPhep;
        }

        private void Bang_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == colThaoTac.Index)
            {
                DatHover(e.RowIndex);
            }
        }

        private void Bang_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == colThaoTac.Index && e.RowIndex == dongHover)
            {
                DatHover(-1);
            }
        }

        private void DatHover(int dong)
        {
            if (!ConHienThi || dongHover == dong || colThaoTac.Index < 0)
            {
                return;
            }

            int dongCu = dongHover;
            dongHover = dong;
            if (dongCu >= 0 && dongCu < dgvBenhNhan.Rows.Count)
            {
                dgvBenhNhan.InvalidateCell(colThaoTac.Index, dongCu);
            }

            if (dong >= 0 && dong < dgvBenhNhan.Rows.Count)
            {
                dgvBenhNhan.InvalidateCell(colThaoTac.Index, dong);
            }
        }

        private void Bang_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colThaoTac.Index)
            {
                return;
            }

            VeNutChiTiet(e);
        }

        private void VeNutChiTiet(DataGridViewCellPaintingEventArgs e)
        {
            int dem = UITheme.Scale(8, DeviceDpi);
            int cao = Math.Min(UITheme.Scale(34, DeviceDpi), e.CellBounds.Height - dem);
            int rong = e.CellBounds.Width - 2 * dem;
            int canhIcon = UITheme.Scale(18, DeviceDpi);
            int cach = UITheme.Scale(7, DeviceDpi);
            if (cao < canhIcon || rong <= canhIcon + cach + 2 * dem)
            {
                return;
            }

            Rectangle nut = new Rectangle(e.CellBounds.Left + dem, e.CellBounds.Top + (e.CellBounds.Height - cao) / 2, rong, cao);
            e.Paint(e.ClipBounds, e.PaintParts & ~(DataGridViewPaintParts.ContentForeground |
                DataGridViewPaintParts.ContentBackground | DataGridViewPaintParts.Focus));
            GraphicsState state = e.Graphics.Save();
            try
            {
                e.Graphics.SetClip(Rectangle.Intersect(e.CellBounds, e.ClipBounds), CombineMode.Intersect);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Color nen = dangBan ? UITheme.Line : dongHover == e.RowIndex ? UITheme.DetailButtonHover : UITheme.DetailButton;
                Color chu = dangBan ? UITheme.Muted : UITheme.Navy;
                using (GraphicsPath shape = UITheme.RoundedRect(nut, UITheme.Scale(8, DeviceDpi)))
                using (var brush = new SolidBrush(nen))
                {
                    e.Graphics.FillPath(brush, shape);
                }

                Font font = e.CellStyle.Font ?? dgvBenhNhan.Font;
                const TextFormatFlags flags = TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
                    TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.PreserveGraphicsClipping;
                int rongChu = TextRenderer.MeasureText(e.Graphics, colThaoTac.Text, font,
                    new Size(int.MaxValue, int.MaxValue), flags).Width;
                int x = nut.Left + Math.Max(dem, (rong - rongChu - canhIcon - cach) / 2);
                var icon = new Rectangle(x, nut.Top + (cao - canhIcon) / 2, canhIcon, canhIcon);
                UITheme.DrawIcon(e.Graphics, UIIcon.Eye, icon, chu);
                int batDauChu = icon.Right + cach;
                TextRenderer.DrawText(e.Graphics, colThaoTac.Text, font,
                    new Rectangle(batDauChu, nut.Top, nut.Right - dem - batDauChu, cao), chu, flags);

                if (dgvBenhNhan.Focused && dgvBenhNhan.CurrentCellAddress == new Point(e.ColumnIndex, e.RowIndex))
                {
                    int inset = UITheme.Scale(3, DeviceDpi);
                    ControlPaint.DrawFocusRectangle(e.Graphics, Rectangle.Inflate(nut, -inset, -inset), chu, nen);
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
