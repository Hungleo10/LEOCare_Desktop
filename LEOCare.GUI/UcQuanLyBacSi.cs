using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using LEOCare.BLL;
using LEOCare.Models;
using LoiBacSiException = LEOCare.BLL.BacSiBLL.LoiBacSiException;
using LoiChuyenKhoaException = LEOCare.BLL.ChuyenKhoaBLL.LoiChuyenKhoaException;

namespace LEOCare.GUI
{
    public partial class UcQuanLyBacSi : UserControl
    {
        private const int KichThuocAvatar = 44;
        private const int SoAnhDemToiDa = 128;
        private List<ChuyenKhoaDTO> dsChuyenKhoa = new List<ChuyenKhoaDTO>();
        private readonly Dictionary<string, Bitmap> boDemAnh = new Dictionary<string, Bitmap>(StringComparer.Ordinal);
        private CancellationTokenSource yeuCauTai;
        private CancellationTokenSource yeuCauNapAnh;
        private string tuKhoaDaApDung = string.Empty;
        private int? chuyenKhoaDaApDung;
        private bool? trangThaiLamViecDaApDung;
        private bool dangBan;
        private bool canNapAnh;
        private bool dangMoChiTiet;
        private int dongHoverChiTiet = -1;
        private int phienBanBoDemAnh;

        public UcQuanLyBacSi()
        {
            InitializeComponent();
            cboTrangThaiLamViec.SelectedIndex = 0;
            BackColor = UITheme.Background;
            ForeColor = UITheme.Text;
            theTong.BackColor = UITheme.Background;
            theDaLienKet.BackColor = UITheme.Background;
            theChuaLienKet.BackColor = UITheme.Background;
            theDanhSach.BackColor = UITheme.Background;
            dauThe.BackColor = UITheme.Surface;
            dauTheDaLienKet.BackColor = UITheme.Surface;
            dauTheChuaLienKet.BackColor = UITheme.Surface;
            noiDungThe.BackColor = UITheme.Surface;
            iconTong.BackColor = UITheme.Surface;
            iconDaLienKet.BackColor = UITheme.Surface;
            iconChuaLienKet.BackColor = UITheme.Surface;
            iconRong.BackColor = UITheme.Surface;
            lblMoTa.ForeColor = UITheme.Muted;
            lblTrangThai.ForeColor = UITheme.Muted;
            lblTongNhan.ForeColor = UITheme.Muted;
            lblNhanDaLienKet.ForeColor = UITheme.Muted;
            lblNhanChuaLienKet.ForeColor = UITheme.Muted;
            dgvBacSi.BackgroundColor = UITheme.Surface;
            dgvBacSi.GridColor = UITheme.Line;
            dgvBacSi.ColumnHeadersDefaultCellStyle.BackColor = UITheme.Background;
            dgvBacSi.ColumnHeadersDefaultCellStyle.ForeColor = UITheme.Navy;
            dgvBacSi.ColumnHeadersDefaultCellStyle.SelectionBackColor = UITheme.Background;
            dgvBacSi.ColumnHeadersDefaultCellStyle.SelectionForeColor = UITheme.Navy;
            dgvBacSi.DefaultCellStyle.BackColor = UITheme.Surface;
            dgvBacSi.DefaultCellStyle.ForeColor = UITheme.Text;
            dgvBacSi.DefaultCellStyle.SelectionBackColor = UITheme.NeutralButtonHover;
            dgvBacSi.DefaultCellStyle.SelectionForeColor = UITheme.Navy;
            dgvBacSi.AlternatingRowsDefaultCellStyle.BackColor = UITheme.Background;
            dgvBacSi.Scroll += (sender, e) =>
            {
                DatDongHoverChiTiet(-1);
                LenLichNapAnh();
            };
            dgvBacSi.Resize += (sender, e) => LenLichNapAnh();
            dgvBacSi.VisibleChanged += (sender, e) => LenLichNapAnh();
            Disposed += (sender, e) =>
            {
                yeuCauTai?.Cancel();
                yeuCauNapAnh?.Cancel();
                XoaBoDemAnh();
            };
            CapNhatNut();
        }

        internal Task TaiLanDauAsync()
        {
            return TaiAsync(string.Empty, null, null, napChuyenKhoa: true);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            DatKhoangDemBang();
            DongBoChieuCaoThanhLoc();
        }

        protected override void OnDpiChangedAfterParent(EventArgs e)
        {
            base.OnDpiChangedAfterParent(e);
            DatKhoangDemBang();
            DongBoChieuCaoThanhLoc();
            XoaBoDemAnh();
            LenLichNapAnh();
        }

        private void DongBoChieuCaoThanhLoc()
        {
            if (cboChuyenKhoa == null)
            {
                return;
            }

            cboChuyenKhoa.ItemHeight = UITheme.Scale(26, DeviceDpi);
            cboChuyenKhoa.Height = cboChuyenKhoa.PreferredHeight;
            int chieuCao = cboChuyenKhoa.Height;
            cboTrangThaiLamViec.ItemHeight = cboChuyenKhoa.ItemHeight;
            cboTrangThaiLamViec.Height = chieuCao;
            txtTuKhoa.Height = chieuCao;
            btnTim.Height = chieuCao;
            btnLamMoi.Height = chieuCao;
            btnThem.Height = chieuCao;
            btnSua.Height = chieuCao;
            btnXoa.Height = chieuCao;
        }

        private void BoLoc_DrawItem(object sender, DrawItemEventArgs e)
        {
            var comboBox = (ComboBox)sender;
            bool dangChon = (e.State & DrawItemState.Selected) != 0;
            Color nen = !comboBox.Enabled ? UITheme.Background : dangChon ? UITheme.TealLight : UITheme.Surface;
            Color chu = comboBox.Enabled ? UITheme.Navy : UITheme.Muted;
            using (var brush = new SolidBrush(nen))
            {
                e.Graphics.FillRectangle(brush, e.Bounds);
            }

            if (e.Index >= 0 && e.Index < comboBox.Items.Count)
            {
                int dem = UITheme.Scale(6, DeviceDpi);
                Rectangle vungChu = Rectangle.Inflate(e.Bounds, -dem, 0);
                if (vungChu.Width > 0)
                {
                    TextRenderer.DrawText(e.Graphics, comboBox.GetItemText(comboBox.Items[e.Index]),
                        e.Font ?? comboBox.Font, vungChu, chu,
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
                        TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.PreserveGraphicsClipping);
                }
            }

            e.DrawFocusRectangle();
        }

        private void DatKhoangDemBang()
        {
            if (dgvBacSi == null)
            {
                return;
            }

            var padding = new Padding(UITheme.Scale(10, DeviceDpi), 0, UITheme.Scale(6, DeviceDpi), 0);
            dgvBacSi.ColumnHeadersDefaultCellStyle.Padding = padding;
            dgvBacSi.DefaultCellStyle.Padding = padding;
            colTrangThaiLienKet.Width = UITheme.Scale(146, DeviceDpi);
            colTrangThaiLamViec.Width = UITheme.Scale(152, DeviceDpi);
            colHoTen.MinimumWidth = UITheme.Scale(162, DeviceDpi);
            int rongThaoTac = Math.Max(UITheme.Scale(156, DeviceDpi),
                TextRenderer.MeasureText(colThaoTac.Text, dgvBacSi.Font).Width + UITheme.Scale(66, DeviceDpi));
            colThaoTac.MinimumWidth = rongThaoTac;
            colThaoTac.Width = rongThaoTac;
            dgvBacSi.RowTemplate.Height = UITheme.Scale(56, DeviceDpi);
            foreach (DataGridViewRow dong in dgvBacSi.Rows)
            {
                dong.Height = dgvBacSi.RowTemplate.Height;
            }
        }

        private bool ConHienThi => !IsDisposed && !Disposing;

        private BacSiDTO BacSiDangChon => dgvBacSi.SelectedRows.Count == 1
            ? dgvBacSi.SelectedRows[0].DataBoundItem as BacSiDTO : null;

        private int? ChuyenKhoaDangLoc => cboChuyenKhoa.SelectedIndex > 0
            ? (cboChuyenKhoa.SelectedItem as ChuyenKhoaDTO)?.MaChuyenKhoa : null;

        private bool? TrangThaiLamViecDangLoc => cboTrangThaiLamViec.SelectedIndex > 0
            ? (bool?)(cboTrangThaiLamViec.SelectedIndex == 1) : null;

        private async Task TaiAsync(string tuKhoa, int? maChuyenKhoa, bool? trangThaiLamViec,
            bool napChuyenKhoa = false, bool sauKhiGhi = false)
        {
            if (!ConHienThi || yeuCauTai != null)
            {
                return;
            }

            var yeuCau = new CancellationTokenSource();
            yeuCauTai = yeuCau;
            DatDangBan(true);
            lblTrangThai.Text = "Đang tải danh sách bác sĩ…";
            try
            {
                if (napChuyenKhoa)
                {
                    List<ChuyenKhoaDTO> chuyenKhoa = await ChuyenKhoaBLL.TaiDanhSachAsync(string.Empty, yeuCau.Token);
                    if (!ConHienThi || yeuCau.IsCancellationRequested)
                    {
                        return;
                    }

                    dsChuyenKhoa = chuyenKhoa;
                    var boLoc = new List<ChuyenKhoaDTO>
                    {
                        new ChuyenKhoaDTO { TenChuyenKhoa = "Tất cả chuyên khoa" }
                    };
                    boLoc.AddRange(dsChuyenKhoa);
                    cboChuyenKhoa.DataSource = boLoc;
                    int viTri = maChuyenKhoa.HasValue
                        ? boLoc.FindIndex(1, muc => muc.MaChuyenKhoa == maChuyenKhoa.Value) : 0;
                    cboChuyenKhoa.SelectedIndex = Math.Max(0, viTri);
                    maChuyenKhoa = ChuyenKhoaDangLoc;
                }

                DanhSachBacSiDTO ketQua = await BacSiBLL.TaiAsync(tuKhoa, maChuyenKhoa, yeuCau.Token, trangThaiLamViec);
                if (!ConHienThi || yeuCau.IsCancellationRequested)
                {
                    return;
                }

                tuKhoaDaApDung = tuKhoa;
                chuyenKhoaDaApDung = maChuyenKhoa;
                trangThaiLamViecDaApDung = trangThaiLamViec;
                cboTrangThaiLamViec.SelectedIndex = trangThaiLamViec.HasValue ? (trangThaiLamViec.Value ? 1 : 2) : 0;
                HienThiThongKe(ketQua);
                XoaBoDemAnh();
                DatDongHoverChiTiet(-1);
                dgvBacSi.RowTemplate.Height = UITheme.Scale(56, DeviceDpi);
                dgvBacSi.DataSource = ketQua.BacSi;
                dgvBacSi.ClearSelection();
                bool danhSachRong = ketQua.BacSi.Count == 0;
                bool coBoLoc = tuKhoa.Length > 0 || maChuyenKhoa.HasValue || trangThaiLamViec.HasValue;
                lblRong.Text = coBoLoc ? "Không tìm thấy bác sĩ phù hợp." : "Chưa có hồ sơ bác sĩ.";
                pnlRong.Visible = danhSachRong;
                dgvBacSi.Visible = !danhSachRong;
                LenLichNapAnh();
                lblTrangThai.Text = dsChuyenKhoa.Count == 0
                    ? $"{ketQua.BacSi.Count:N0} kết quả. Cần có chuyên khoa để thêm hồ sơ."
                    : $"{ketQua.BacSi.Count:N0} kết quả";
            }
            catch (OperationCanceledException) when (yeuCau.IsCancellationRequested)
            {
                // Đã rời trang.
            }
            catch (Exception ex) when (ex is LoiBacSiException || ex is LoiChuyenKhoaException || ex is UnauthorizedAccessException)
            {
                if (ConHienThi)
                {
                    if (sauKhiGhi)
                    {
                        lblTrangThai.Text = "Thay đổi đã được lưu. " + ex.Message + " Hãy bấm Làm mới.";
                    }
                    else
                    {
                        lblTrangThai.Text = dgvBacSi.DataSource == null
                            ? ex.Message : ex.Message + " Đang hiển thị kết quả lần tải trước.";
                    }
                }
            }
            finally
            {
                yeuCauTai = null;
                yeuCau.Dispose();
                if (ConHienThi)
                {
                    DatDangBan(false);
                }
            }
        }

        private async void Tim_Click(object sender, EventArgs e)
        {
            await TaiAsync(txtTuKhoa.Text.Trim(), ChuyenKhoaDangLoc, TrangThaiLamViecDangLoc);
        }

        private async void txtTuKhoa_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !dangBan)
            {
                e.SuppressKeyPress = true;
                await TaiAsync(txtTuKhoa.Text.Trim(), ChuyenKhoaDangLoc, TrangThaiLamViecDangLoc);
            }
        }

        private async void BoLoc_SelectionChangeCommitted(object sender, EventArgs e)
        {
            await TaiAsync(txtTuKhoa.Text.Trim(), ChuyenKhoaDangLoc, TrangThaiLamViecDangLoc);
        }

        private async void LamMoi_Click(object sender, EventArgs e)
        {
            txtTuKhoa.Text = tuKhoaDaApDung;
            await TaiAsync(tuKhoaDaApDung, chuyenKhoaDaApDung, trangThaiLamViecDaApDung, napChuyenKhoa: true);
        }

        private async void Them_Click(object sender, EventArgs e)
        {
            await MoHoSoAsync(null);
        }

        private async void Sua_Click(object sender, EventArgs e)
        {
            BacSiDTO bacSi = BacSiDangChon;
            if (bacSi != null)
            {
                await MoHoSoAsync(bacSi);
            }
        }

        private async void dgvBacSi_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && e.ColumnIndex != colThaoTac.Index &&
                dgvBacSi.Rows[e.RowIndex].DataBoundItem is BacSiDTO bacSi)
            {
                await MoHoSoAsync(bacSi);
            }
        }

        private async void dgvBacSi_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colThaoTac.Index || dangBan ||
                dangMoChiTiet || !ConHienThi || !(dgvBacSi.Rows[e.RowIndex].DataBoundItem is BacSiDTO bacSi))
            {
                return;
            }

            bool daChinhSua;
            dangMoChiTiet = true;
            DatDongHoverChiTiet(-1);
            try
            {
                using (var dialog = new FrmChiTietBacSi(bacSi.MaBacSi))
                {
                    dialog.ShowDialog((IWin32Window)FindForm() ?? this);
                    daChinhSua = dialog.DaChinhSua;
                }
            }
            finally
            {
                dangMoChiTiet = false;
            }

            if (daChinhSua && ConHienThi)
            {
                await TaiLaiSauKhiGhiAsync();
            }
        }

        private void dgvBacSi_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == colThaoTac.Index)
            {
                DatDongHoverChiTiet(e.RowIndex);
            }
        }

        private void dgvBacSi_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == colThaoTac.Index && e.RowIndex == dongHoverChiTiet)
            {
                DatDongHoverChiTiet(-1);
            }
        }

        private void DatDongHoverChiTiet(int dong)
        {
            if (dongHoverChiTiet == dong)
            {
                return;
            }

            int dongCu = dongHoverChiTiet;
            dongHoverChiTiet = dong;
            if (colThaoTac.Index >= 0 && ConHienThi)
            {
                if (dongCu >= 0 && dongCu < dgvBacSi.Rows.Count)
                {
                    dgvBacSi.InvalidateCell(colThaoTac.Index, dongCu);
                }

                if (dong >= 0 && dong < dgvBacSi.Rows.Count)
                {
                    dgvBacSi.InvalidateCell(colThaoTac.Index, dong);
                }
            }
        }

        private async Task MoHoSoAsync(BacSiDTO bacSi)
        {
            if (dangBan || !ConHienThi)
            {
                return;
            }

            if (bacSi != null)
            {
                bacSi = await TaiHoSoDeSuaAsync(bacSi.MaBacSi);
                if (bacSi == null || !ConHienThi)
                {
                    return;
                }
            }

            using (var dialog = new FrmHoSoBacSi(dsChuyenKhoa, bacSi))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK || !ConHienThi)
                {
                    return;
                }
            }

            await TaiLaiSauKhiGhiAsync();
        }

        private async Task<BacSiDTO> TaiHoSoDeSuaAsync(int maBacSi)
        {
            var yeuCau = new CancellationTokenSource();
            yeuCauTai = yeuCau;
            DatDangBan(true);
            string trangThaiCu = lblTrangThai.Text;
            lblTrangThai.Text = "Đang tải hồ sơ bác sĩ…";
            try
            {
                BacSiDTO hoSo = await BacSiBLL.TaiChiTietAsync(maBacSi, yeuCau.Token);
                if (ConHienThi && !yeuCau.IsCancellationRequested)
                {
                    lblTrangThai.Text = hoSo == null
                        ? "Hồ sơ bác sĩ không còn tồn tại. Hãy làm mới danh sách." : trangThaiCu;
                    return hoSo;
                }
            }
            catch (OperationCanceledException) when (yeuCau.IsCancellationRequested)
            {
                // Đã rời trang.
            }
            catch (Exception ex) when (ex is LoiBacSiException || ex is UnauthorizedAccessException)
            {
                if (ConHienThi)
                {
                    lblTrangThai.Text = ex.Message;
                }
            }
            finally
            {
                yeuCauTai = null;
                yeuCau.Dispose();
                if (ConHienThi)
                {
                    DatDangBan(false);
                }
            }

            return null;
        }

        private async void Xoa_Click(object sender, EventArgs e)
        {
            BacSiDTO bacSi = BacSiDangChon;
            if (dangBan || bacSi == null || MessageBox.Show(this,
                $"Bạn có muốn xóa hồ sơ bác sĩ sau?\r\n\r\nMã bác sĩ: {bacSi.MaBacSi}\r\nHọ tên: {bacSi.HoTen}",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            {
                return;
            }

            DatDangBan(true);
            lblTrangThai.Text = "Đang xóa hồ sơ bác sĩ…";
            try
            {
                await BacSiBLL.XoaAsync(bacSi.MaBacSi, CancellationToken.None);
                if (ConHienThi)
                {
                    await TaiLaiSauKhiGhiAsync();
                }
            }
            catch (Exception ex) when (ex is LoiBacSiException || ex is UnauthorizedAccessException)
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
            XoaBoDemAnh();
            dgvBacSi.DataSource = null;
            dgvBacSi.Visible = true;
            pnlRong.Visible = false;
            HienThiThongKe(null);
            return TaiAsync(tuKhoaDaApDung, chuyenKhoaDaApDung, trangThaiLamViecDaApDung, sauKhiGhi: true);
        }

        private void LenLichNapAnh()
        {
            if (!ConHienThi || !dgvBacSi.IsHandleCreated || !dgvBacSi.Visible)
            {
                return;
            }

            canNapAnh = true;
            if (yeuCauNapAnh == null)
            {
                _ = NapAnhDangHienThiAsync();
            }
        }

        private async Task NapAnhDangHienThiAsync()
        {
            var yeuCau = new CancellationTokenSource();
            yeuCauNapAnh = yeuCau;
            try
            {
                while (canNapAnh && ConHienThi && !yeuCau.IsCancellationRequested)
                {
                    canNapAnh = false;
                    int phienBan = phienBanBoDemAnh;
                    int canh = Math.Min(128, UITheme.Scale(48, DeviceDpi));
                    List<string> dangHienThi = LayDanhSachAnhDangHienThi();
                    foreach (string duongDan in dangHienThi)
                    {
                        if (boDemAnh.ContainsKey(duongDan))
                        {
                            continue;
                        }

                        Bitmap anh = await Task.Run(() => BacSiBLL.DocAnhDaiDien(duongDan, canh), yeuCau.Token);
                        if (!ConHienThi || yeuCau.IsCancellationRequested || phienBan != phienBanBoDemAnh)
                        {
                            anh?.Dispose();
                            break;
                        }

                        if (boDemAnh.Count >= SoAnhDemToiDa)
                        {
                            string itDung = boDemAnh.Keys.First(khoa => !dangHienThi.Contains(khoa));
                            boDemAnh[itDung]?.Dispose();
                            boDemAnh.Remove(itDung);
                        }

                        // Ghi cả kết quả thiếu ảnh để không đọc lại mỗi lần cuộn.
                        boDemAnh.Add(duongDan, anh);
                        if (anh != null)
                        {
                            dgvBacSi.InvalidateColumn(colHoTen.Index);
                        }

                        if (canNapAnh)
                        {
                            break;
                        }
                    }
                }
            }
            catch (OperationCanceledException) when (yeuCau.IsCancellationRequested)
            {
                // Đã rời trang.
            }
            catch (UnauthorizedAccessException)
            {
                // Giữ avatar mặc định nếu phiên đã thay đổi.
            }
            finally
            {
                yeuCauNapAnh = null;
                yeuCau.Dispose();
            }
        }

        private List<string> LayDanhSachAnhDangHienThi()
        {
            var duongDan = new HashSet<string>(StringComparer.Ordinal);
            int dau = dgvBacSi.FirstDisplayedScrollingRowIndex;
            if (dau >= 0)
            {
                int cuoi = Math.Min(dau + dgvBacSi.DisplayedRowCount(true), dgvBacSi.Rows.Count);
                for (int i = dau; i < cuoi && duongDan.Count < SoAnhDemToiDa; i++)
                {
                    if (dgvBacSi.Rows[i].DataBoundItem is BacSiDTO bacSi && !string.IsNullOrEmpty(bacSi.AnhDaiDien))
                    {
                        duongDan.Add(bacSi.AnhDaiDien);
                    }
                }
            }

            return duongDan.ToList();
        }

        private void XoaBoDemAnh()
        {
            phienBanBoDemAnh++;
            foreach (Bitmap anh in boDemAnh.Values)
            {
                anh?.Dispose();
            }

            boDemAnh.Clear();
        }

        private void HienThiThongKe(DanhSachBacSiDTO ketQua)
        {
            lblTong.Text = ketQua?.TongSoBacSi.ToString("N0") ?? "—";
            lblDaLienKet.Text = ketQua?.SoBacSiDaLienKet.ToString("N0") ?? "—";
            lblChuaLienKet.Text = ketQua?.SoBacSiChuaLienKet.ToString("N0") ?? "—";
        }

        private void dgvBacSi_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || (e.ColumnIndex != colTaiKhoan.Index && !LaCotTrangThai(e.ColumnIndex)) ||
                !(dgvBacSi.Rows[e.RowIndex].DataBoundItem is BacSiDTO bacSi))
            {
                return;
            }

            if (e.ColumnIndex == colTaiKhoan.Index)
            {
                e.Value = bacSi.TenDangNhap ?? (bacSi.MaTaiKhoan.HasValue ? $"Mã {bacSi.MaTaiKhoan}" : "—");
            }
            else
            {
                e.Value = NhanTrangThaiTheoCot(e.ColumnIndex, bacSi).Chu;
            }

            e.FormattingApplied = true;
        }

        private void dgvBacSi_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == colThaoTac.Index)
            {
                VeNutXemChiTiet(e);
                return;
            }

            if (e.RowIndex >= 0 && e.ColumnIndex == colHoTen.Index &&
                dgvBacSi.Rows[e.RowIndex].DataBoundItem is BacSiDTO hoSo)
            {
                VeHoTenVaAnh(e, hoSo);
                return;
            }

            if (e.RowIndex < 0 || !LaCotTrangThai(e.ColumnIndex) ||
                !(dgvBacSi.Rows[e.RowIndex].DataBoundItem is BacSiDTO bacSi))
            {
                return;
            }

            var (chu, nen, mauChu) = NhanTrangThaiTheoCot(e.ColumnIndex, bacSi);
            Font font = e.CellStyle.Font ?? dgvBacSi.Font;
            int benTrai = UITheme.Scale(10, DeviceDpi);
            int dem = UITheme.Scale(7, DeviceDpi);
            int cao = Math.Min(UITheme.Scale(26, DeviceDpi), e.CellBounds.Height - 2);
            int rong = Math.Min(e.CellBounds.Width - benTrai * 2,
                TextRenderer.MeasureText(chu, font).Width + dem * 2);
            if (cao <= 2 || rong <= dem * 2)
            {
                return;
            }

            Rectangle bounds = new Rectangle(e.CellBounds.Left + benTrai,
                e.CellBounds.Top + (e.CellBounds.Height - cao) / 2, rong, cao);
            e.Paint(e.ClipBounds, e.PaintParts & ~DataGridViewPaintParts.ContentForeground);
            GraphicsState state = e.Graphics.Save();
            try
            {
                e.Graphics.SetClip(Rectangle.Intersect(e.CellBounds, e.ClipBounds), CombineMode.Intersect);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath shape = UITheme.RoundedRect(bounds, cao / 2F))
                using (var brush = new SolidBrush(nen))
                {
                    e.Graphics.FillPath(brush, shape);
                }

                TextRenderer.DrawText(e.Graphics, chu, font, Rectangle.Inflate(bounds, -dem, 0), mauChu,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
                    TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.PreserveGraphicsClipping);
            }
            finally
            {
                e.Graphics.Restore(state);
            }

            e.Handled = true;
        }

        private bool LaCotTrangThai(int index)
        {
            return index == colTrangThaiLienKet.Index || index == colTrangThaiLamViec.Index;
        }

        private (string Chu, Color Nen, Color MauChu) NhanTrangThaiTheoCot(int index, BacSiDTO bacSi)
        {
            return index == colTrangThaiLamViec.Index ? UITheme.NhanTrangThaiLamViec(bacSi.TrangThaiLamViec)
                : UITheme.NhanTrangThaiBacSi(bacSi.TrangThaiLienKet);
        }

        private void VeNutXemChiTiet(DataGridViewCellPaintingEventArgs e)
        {
            int dem = UITheme.Scale(8, DeviceDpi);
            int cao = Math.Min(UITheme.Scale(34, DeviceDpi), e.CellBounds.Height - dem);
            int rong = e.CellBounds.Width - 2 * dem;
            int canhIcon = UITheme.Scale(18, DeviceDpi);
            int khoangCach = UITheme.Scale(7, DeviceDpi);
            if (cao < canhIcon || rong <= canhIcon + khoangCach + 2 * dem)
            {
                return;
            }

            var nut = new Rectangle(e.CellBounds.Left + dem, e.CellBounds.Top + (e.CellBounds.Height - cao) / 2, rong, cao);
            e.Paint(e.ClipBounds, e.PaintParts & ~(DataGridViewPaintParts.ContentForeground |
                DataGridViewPaintParts.ContentBackground | DataGridViewPaintParts.Focus));
            GraphicsState state = e.Graphics.Save();
            try
            {
                e.Graphics.SetClip(Rectangle.Intersect(e.CellBounds, e.ClipBounds), CombineMode.Intersect);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Color nen = dangBan ? UITheme.Line : e.RowIndex == dongHoverChiTiet
                    ? UITheme.DetailButtonHover : UITheme.DetailButton;
                Color mauChu = dangBan ? UITheme.Muted : UITheme.Navy;
                using (GraphicsPath shape = UITheme.RoundedRect(nut, UITheme.Scale(8, DeviceDpi)))
                using (var brush = new SolidBrush(nen))
                {
                    e.Graphics.FillPath(brush, shape);
                }

                Font font = e.CellStyle.Font ?? dgvBacSi.Font;
                const TextFormatFlags flags = TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                    TextFormatFlags.SingleLine | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix |
                    TextFormatFlags.PreserveGraphicsClipping;
                int rongChu = TextRenderer.MeasureText(e.Graphics, colThaoTac.Text, font,
                    new Size(int.MaxValue, int.MaxValue), flags).Width;
                int x = nut.Left + Math.Max(dem, (rong - canhIcon - khoangCach - rongChu) / 2);
                var icon = new Rectangle(x, nut.Top + (nut.Height - canhIcon) / 2, canhIcon, canhIcon);
                UITheme.DrawIcon(e.Graphics, UIIcon.Eye, icon, mauChu);
                int batDauChu = icon.Right + khoangCach;
                var vungChu = new Rectangle(batDauChu, nut.Top, nut.Right - dem - batDauChu, nut.Height);
                TextRenderer.DrawText(e.Graphics, colThaoTac.Text, font, vungChu, mauChu, flags);

                if (dgvBacSi.Focused && dgvBacSi.CurrentCellAddress.X == e.ColumnIndex &&
                    dgvBacSi.CurrentCellAddress.Y == e.RowIndex)
                {
                    int leFocus = UITheme.Scale(3, DeviceDpi);
                    ControlPaint.DrawFocusRectangle(e.Graphics, Rectangle.Inflate(nut, -leFocus, -leFocus), mauChu, nen);
                }
            }
            finally
            {
                e.Graphics.Restore(state);
            }

            e.Handled = true;
        }

        private void VeHoTenVaAnh(DataGridViewCellPaintingEventArgs e, BacSiDTO hoSo)
        {
            int dem = UITheme.Scale(8, DeviceDpi);
            int canh = Math.Min(UITheme.Scale(KichThuocAvatar, DeviceDpi), e.CellBounds.Height - dem);
            int rongChu = e.CellBounds.Width - canh - 3 * dem;
            if (canh <= 0 || rongChu <= 0)
            {
                return;
            }

            e.Paint(e.ClipBounds, e.PaintParts & ~DataGridViewPaintParts.ContentForeground);
            GraphicsState state = e.Graphics.Save();
            try
            {
                e.Graphics.SetClip(Rectangle.Intersect(e.CellBounds, e.ClipBounds), CombineMode.Intersect);
                Rectangle anh = new Rectangle(e.CellBounds.Left + dem,
                    e.CellBounds.Top + (e.CellBounds.Height - canh) / 2, canh, canh);
                Bitmap avatar = null;
                if (!string.IsNullOrEmpty(hoSo.AnhDaiDien))
                {
                    boDemAnh.TryGetValue(hoSo.AnhDaiDien, out avatar);
                }

                ModernAvatar.VeAnh(e.Graphics, anh, avatar);
                bool dangChon = (e.State & DataGridViewElementStates.Selected) != 0;
                var vungChu = new Rectangle(anh.Right + dem, e.CellBounds.Top, rongChu, e.CellBounds.Height);
                TextRenderer.DrawText(e.Graphics, hoSo.HoTen, e.CellStyle.Font ?? dgvBacSi.Font, vungChu,
                    dangChon ? e.CellStyle.SelectionForeColor : e.CellStyle.ForeColor,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
                    TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.PreserveGraphicsClipping);
            }
            finally
            {
                e.Graphics.Restore(state);
            }

            e.Handled = true;
        }

        private void dgvBacSi_SelectionChanged(object sender, EventArgs e)
        {
            CapNhatNut();
        }

        private void DatDangBan(bool giaTri)
        {
            dangBan = giaTri;
            txtTuKhoa.Enabled = !giaTri;
            btnTim.Enabled = !giaTri;
            btnLamMoi.Enabled = !giaTri;
            cboChuyenKhoa.Enabled = !giaTri && dsChuyenKhoa.Count > 0;
            cboTrangThaiLamViec.Enabled = !giaTri;
            btnThem.Enabled = !giaTri && dsChuyenKhoa.Count > 0;
            dgvBacSi.InvalidateColumn(colThaoTac.Index);
            CapNhatNut();
        }

        private void CapNhatNut()
        {
            bool choPhep = ConHienThi && !dangBan && BacSiDangChon != null;
            btnSua.Enabled = choPhep;
            btnXoa.Enabled = choPhep;
        }
    }
}
