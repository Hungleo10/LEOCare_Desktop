using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using LEOCare.BLL;
using LEOCare.Models;
using LoiDashboardBacSi = LEOCare.BLL.DashboardBacSiBLL.LoiDashboardBacSiException;

namespace LEOCare.GUI
{
    public partial class UcDashboardBacSi : UserControl
    {
        private static readonly CultureInfo DinhDangVietNam = CultureInfo.GetCultureInfo("vi-VN");
        private readonly CancellationTokenSource vongDoi = new CancellationTokenSource();
        private readonly UserSession phienBanDau;
        private readonly ToolTip goiY = new ToolTip();
        private bool dangBan;
        private bool daMatQuyen;
        private bool coDuLieu;
        private bool daXepThe;
        private bool theHaiCot;
        private int dongHover = -1;

        internal event Action<BacSiLichKhamDTO> DaXacMinhBacSi;
        internal event Action<int> YeuCauBatDauKham;

        public UcDashboardBacSi()
        {
            phienBanDau = TaiKhoanBLL.PhienHienTai;
            InitializeComponent();
            DoubleBuffered = true;
            lblTrangThai.ForeColor = UITheme.Muted;
            lblTrangThaiThe.ForeColor = UITheme.Muted;
            lblMoTaLichHen.ForeColor = UITheme.Muted;
            lblMoTaBieuDo.ForeColor = UITheme.Muted;
            lblTrangThaiLichHen.ForeColor = UITheme.Muted;
            lblTrangThaiBieuDo.ForeColor = UITheme.Muted;
            HienDangTaiTatCa();
            CapNhatNut();

            bool daDonDep = false;
            Disposed += (sender, e) =>
            {
                if (daDonDep)
                {
                    return;
                }

                daDonDep = true;
                vongDoi.Cancel();
                vongDoi.Dispose();
                goiY.Dispose();
            };
        }

        private bool ConHienThi => !IsDisposed && !Disposing;

        internal Task TaiLanDauAsync() => ChayAsync(TaiDuLieuAsync);

        internal void HuyTaiDuLieu()
        {
            if (ConHienThi)
            {
                vongDoi.Cancel();
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            SapXepTheThongKe();
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            SapXepTheThongKe();
        }

        private void SapXepTheThongKe()
        {
            if (boCucThe == null || !IsHandleCreated || Disposing || DesignMode)
            {
                return;
            }

            bool haiCot = ClientSize.Width < UITheme.Scale(700, DeviceDpi);
            if (daXepThe && theHaiCot == haiCot)
            {
                return;
            }

            int soCot = haiCot ? 2 : 4;
            int soHang = haiCot ? 2 : 1;
            Control[] cacThe = { theLichHenHomNay, theDaKhamHomNay, theLichBayNgayToi, thePhieuKhamThangNay };
            boCucThe.SuspendLayout();
            try
            {
                boCucThe.Controls.Clear();
                boCucThe.ColumnCount = soCot;
                boCucThe.RowCount = soHang;
                boCucThe.ColumnStyles.Clear();
                boCucThe.RowStyles.Clear();
                for (int i = 0; i < soCot; i++)
                {
                    boCucThe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / soCot));
                }

                for (int i = 0; i < soHang; i++)
                {
                    boCucThe.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                }

                for (int i = 0; i < cacThe.Length; i++)
                {
                    boCucThe.Controls.Add(cacThe[i], i % soCot, i / soCot);
                }

                theHaiCot = haiCot;
                daXepThe = true;
            }
            finally
            {
                boCucThe.ResumeLayout(true);
            }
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
            if (!ReferenceEquals(phienBanDau, TaiKhoanBLL.YeuCauVaiTro(TaiKhoanBLL.VaiTroBacSi)))
            {
                throw new UnauthorizedAccessException("Phiên đăng nhập đã thay đổi.");
            }
        }

        private async Task TaiDuLieuAsync(CancellationToken token)
        {
            BaoTrangThai("Đang tải dữ liệu…");
            if (!coDuLieu)
            {
                HienDangTaiTatCa();
            }
            else
            {
                lblTrangThaiThe.ForeColor = UITheme.Muted;
                lblTrangThaiThe.Text = "Đang làm mới số liệu thống kê…";
                goiY.SetToolTip(lblTrangThaiThe, lblTrangThaiThe.Text);
                lblMoTaLichHen.ForeColor = UITheme.Muted;
                lblMoTaLichHen.Text = "Đang làm mới…";
                lblMoTaBieuDo.ForeColor = UITheme.Muted;
                lblMoTaBieuDo.Text = "Đang làm mới…";
            }

            try
            {
                DashboardBacSiDTO duLieu = await DashboardBacSiBLL.TaiAsync(token);
                if (!ConHienThi || token.IsCancellationRequested)
                {
                    return;
                }

                KiemTraPhien();
                HienThiDuLieu(duLieu);
            }
            catch (LoiDashboardBacSi ex)
            {
                if (ConHienThi)
                {
                    KiemTraPhien();
                    XuLyLoi(ex.Message);
                }
            }
            catch (LoiXacMinhBacSiException ex)
            {
                if (ConHienThi)
                {
                    KiemTraPhien();
                    XuLyXacMinh(ex);
                }
            }
        }

        private void HienDangTaiTatCa()
        {
            theLichHenHomNay.ValueText = "…";
            theDaKhamHomNay.ValueText = "…";
            theLichBayNgayToi.ValueText = "…";
            thePhieuKhamThangNay.ValueText = "…";
            lblTrangThaiThe.ForeColor = UITheme.Muted;
            lblTrangThaiThe.Text = "Đang tải số liệu thống kê…";
            goiY.SetToolTip(lblTrangThaiThe, lblTrangThaiThe.Text);

            lblMoTaLichHen.ForeColor = UITheme.Muted;
            lblMoTaLichHen.Text = string.Empty;
            DatHover(-1);
            dgvLichHen.DataSource = null;
            HienDanhSachTrong(UIIcon.Schedule, "Đang tải lịch khám hôm nay…");

            lblMoTaBieuDo.ForeColor = UITheme.Muted;
            lblMoTaBieuDo.Text = string.Empty;
            chartLuotKham.Series["LuotKham"].Points.Clear();
            HienBieuDoTrong(UIIcon.Report, "Đang tải biểu đồ lượt khám…");
        }

        private void HienThiDuLieu(DashboardBacSiDTO duLieu)
        {
            if (duLieu == null)
            {
                XuLyLoi("Không thể tải dữ liệu tổng quan.");
                return;
            }

            theLichHenHomNay.ValueText = duLieu.LichHenHomNay.ToString("N0", DinhDangVietNam);
            theDaKhamHomNay.ValueText = duLieu.DaKhamHomNay.ToString("N0", DinhDangVietNam);
            theLichBayNgayToi.ValueText = duLieu.LichBayNgayToi.ToString("N0", DinhDangVietNam);
            thePhieuKhamThangNay.ValueText = duLieu.PhieuKhamThangNay.ToString("N0", DinhDangVietNam);
            lblTrangThaiThe.ForeColor = UITheme.Muted;
            lblTrangThaiThe.Text = string.Empty;
            goiY.SetToolTip(lblTrangThaiThe, string.Empty);

            DatHover(-1);
            dgvLichHen.DataSource = null;
            dgvLichHen.DataSource = duLieu.LichKhamHomNay;
            dgvLichHen.ClearSelection();
            int soLich = duLieu.LichKhamHomNay.Count;
            lblMoTaLichHen.ForeColor = UITheme.Muted;
            if (soLich == 0)
            {
                HienDanhSachTrong(UIIcon.Appointment, "Hôm nay chưa có lịch khám.");
                lblMoTaLichHen.Text = "Hôm nay · 0 lịch";
            }
            else
            {
                pnlLichHenTrong.Visible = false;
                dgvLichHen.Visible = true;
                lblMoTaLichHen.Text = "Hôm nay · " + soLich.ToString("N0", DinhDangVietNam) + " lịch";
            }

            var diem = chartLuotKham.Series["LuotKham"].Points;
            diem.Clear();
            long tong = 0;
            long lonNhat = 0;
            for (int i = 0; i < duLieu.LuotKhamBayNgay.Count; i++)
            {
                LuotKhamBacSiTheoNgayDTO muc = duLieu.LuotKhamBayNgay[i];
                string ngay = muc.Ngay.ToString("dd/MM", DinhDangVietNam);
                int viTri = diem.AddXY(i + 1, muc.SoLuot);
                diem[viTri].AxisLabel = ngay;
                diem[viTri].ToolTip = ngay + ": " + muc.SoLuot.ToString("N0", DinhDangVietNam) + " lượt khám";
                if (muc.Ngay.Date == duLieu.HomNay.Date)
                {
                    diem[viTri].Color = UITheme.Navy;
                }

                tong += muc.SoLuot;
                if (muc.SoLuot > lonNhat)
                {
                    lonNhat = muc.SoLuot;
                }
            }

            chartLuotKham.ChartAreas[0].AxisY.Maximum = lonNhat <= 5 ? 5 : double.NaN;
            chartLuotKham.ChartAreas[0].AxisY.Interval = lonNhat <= 5 ? 1 : 0;
            lblMoTaBieuDo.ForeColor = UITheme.Muted;
            if (tong == 0)
            {
                HienBieuDoTrong(UIIcon.Report, "Chưa có lượt khám hoàn thành trong 7 ngày gần nhất.");
                lblMoTaBieuDo.Text = "7 ngày gần nhất";
            }
            else
            {
                pnlBieuDoTrong.Visible = false;
                chartLuotKham.Visible = true;
                DateTime dau = duLieu.LuotKhamBayNgay.Count > 0
                    ? duLieu.LuotKhamBayNgay[0].Ngay
                    : duLieu.HomNay.AddDays(-6);
                DateTime cuoi = duLieu.LuotKhamBayNgay.Count > 0
                    ? duLieu.LuotKhamBayNgay[duLieu.LuotKhamBayNgay.Count - 1].Ngay
                    : duLieu.HomNay;
                lblMoTaBieuDo.Text = "Tổng " + tong.ToString("N0", DinhDangVietNam) + " lượt · " +
                    dau.ToString("dd/MM", DinhDangVietNam) + " – " + cuoi.ToString("dd/MM", DinhDangVietNam);
            }

            BaoTrangThai("Dữ liệu ngày " + duLieu.HomNay.ToString("dd/MM/yyyy", DinhDangVietNam) +
                " · Giờ Việt Nam");
            coDuLieu = true;
            if (duLieu.BacSi != null)
            {
                DaXacMinhBacSi?.Invoke(duLieu.BacSi);
            }
        }

        private void XuLyXacMinh(LoiXacMinhBacSiException ex)
        {
            switch (ex.LyDo)
            {
                case LyDoXacMinhBacSi.ThieuHoSoBacSi:
                case LyDoXacMinhBacSi.TrungHoSoBacSi:
                    HienLoiLienKetHoSo(ex);
                    break;
                case LyDoXacMinhBacSi.SaiVaiTro:
                    MatQuyen(ex.Message, "Không có quyền truy cập số liệu thống kê.");
                    break;
                default:
                    MatQuyen(ex.Message, "Tài khoản bác sĩ không hoạt động hoặc không hợp lệ.");
                    break;
            }
        }

        private void HienLoiLienKetHoSo(LoiXacMinhBacSiException ex)
        {
            coDuLieu = false;
            XoaDuLieuHienThi();
            theLichHenHomNay.ValueText = "—";
            theDaKhamHomNay.ValueText = "—";
            theLichBayNgayToi.ValueText = "—";
            thePhieuKhamThangNay.ValueText = "—";
            lblTrangThaiThe.ForeColor = UITheme.Danger;
            lblTrangThaiThe.Text = ex.LyDo == LyDoXacMinhBacSi.ThieuHoSoBacSi
                ? "Chưa liên kết hồ sơ bác sĩ."
                : "Liên kết hồ sơ bác sĩ không hợp lệ.";
            goiY.SetToolTip(lblTrangThaiThe, ex.Message);
            lblMoTaLichHen.ForeColor = UITheme.Danger;
            lblMoTaLichHen.Text = string.Empty;
            HienDanhSachTrong(UIIcon.Doctor, ex.Message);
            lblMoTaBieuDo.ForeColor = UITheme.Danger;
            lblMoTaBieuDo.Text = string.Empty;
            HienBieuDoTrong(UIIcon.Report, ex.Message);
            BaoTrangThai(ex.Message, true);
            CapNhatNut();
        }

        private void XuLyLoi(string thongBao)
        {
            string moTa = string.IsNullOrWhiteSpace(thongBao) ? "Không thể tải dữ liệu tổng quan." : thongBao;
            if (!coDuLieu)
            {
                theLichHenHomNay.ValueText = "—";
                theDaKhamHomNay.ValueText = "—";
                theLichBayNgayToi.ValueText = "—";
                thePhieuKhamThangNay.ValueText = "—";
                lblTrangThaiThe.ForeColor = UITheme.Danger;
                lblTrangThaiThe.Text = "Không thể tải số liệu thống kê.";
                goiY.SetToolTip(lblTrangThaiThe, lblTrangThaiThe.Text);

                lblMoTaLichHen.ForeColor = UITheme.Muted;
                lblMoTaLichHen.Text = string.Empty;
                HienDanhSachTrong(UIIcon.Report, "Không thể tải lịch khám hôm nay. Hãy bấm Làm mới.");

                lblMoTaBieuDo.ForeColor = UITheme.Muted;
                lblMoTaBieuDo.Text = string.Empty;
                HienBieuDoTrong(UIIcon.Report, "Không thể tải biểu đồ lượt khám. Hãy bấm Làm mới.");
                BaoTrangThai(moTa, true);
                return;
            }

            BaoTrangThai(moTa + " Đang hiển thị kết quả lần tải trước.", true);
            lblTrangThaiThe.ForeColor = UITheme.Danger;
            lblTrangThaiThe.Text = "Không thể làm mới số liệu. Đang hiển thị kết quả lần tải trước.";
            goiY.SetToolTip(lblTrangThaiThe, lblTrangThaiThe.Text);
            lblMoTaLichHen.ForeColor = UITheme.Danger;
            lblMoTaLichHen.Text = "Không thể làm mới";
            lblMoTaBieuDo.ForeColor = UITheme.Danger;
            lblMoTaBieuDo.Text = "Không thể làm mới";
        }

        private void MatQuyen(string thongBao, string thongBaoThe = "Không có quyền truy cập số liệu thống kê.")
        {
            if (!ConHienThi || daMatQuyen)
            {
                return;
            }

            daMatQuyen = true;
            coDuLieu = false;
            vongDoi.Cancel();
            XoaDuLieuHienThi();
            theLichHenHomNay.ValueText = "—";
            theDaKhamHomNay.ValueText = "—";
            theLichBayNgayToi.ValueText = "—";
            thePhieuKhamThangNay.ValueText = "—";
            lblTrangThaiThe.ForeColor = UITheme.Danger;
            lblTrangThaiThe.Text = string.IsNullOrWhiteSpace(thongBaoThe)
                ? "Không có quyền truy cập số liệu thống kê."
                : thongBaoThe;
            goiY.SetToolTip(lblTrangThaiThe, lblTrangThaiThe.Text);

            string moTa = string.IsNullOrWhiteSpace(thongBao)
                ? "Bạn không có quyền truy cập khu vực bác sĩ."
                : thongBao;
            lblMoTaLichHen.ForeColor = UITheme.Danger;
            lblMoTaLichHen.Text = string.Empty;
            HienDanhSachTrong(UIIcon.Appointment, moTa);
            lblMoTaBieuDo.ForeColor = UITheme.Danger;
            lblMoTaBieuDo.Text = string.Empty;
            HienBieuDoTrong(UIIcon.Report, moTa);
            BaoTrangThai(moTa, true);
            CapNhatNut();
        }

        private void XoaDuLieuHienThi()
        {
            DatHover(-1);
            dgvLichHen.DataSource = null;
            if (chartLuotKham.Series["LuotKham"] != null)
            {
                chartLuotKham.Series["LuotKham"].Points.Clear();
            }

            dgvLichHen.Visible = false;
            chartLuotKham.Visible = false;
            pnlLichHenTrong.Visible = false;
            pnlBieuDoTrong.Visible = false;
        }

        private void HienDanhSachTrong(UIIcon icon, string thongBao)
        {
            iconLichHenTrong.Icon = icon;
            lblTrangThaiLichHen.Text = thongBao;
            goiY.SetToolTip(lblTrangThaiLichHen, thongBao ?? string.Empty);
            pnlLichHenTrong.Visible = true;
            dgvLichHen.Visible = false;
            pnlLichHenTrong.BringToFront();
        }

        private void HienBieuDoTrong(UIIcon icon, string thongBao)
        {
            iconBieuDoTrong.Icon = icon;
            lblTrangThaiBieuDo.Text = thongBao;
            goiY.SetToolTip(lblTrangThaiBieuDo, thongBao ?? string.Empty);
            pnlBieuDoTrong.Visible = true;
            chartLuotKham.Visible = false;
            pnlBieuDoTrong.BringToFront();
        }

        private void BaoTrangThai(string thongBao, bool laLoi = false)
        {
            lblTrangThai.Text = thongBao;
            lblTrangThai.ForeColor = laLoi ? UITheme.Danger : UITheme.Muted;
            goiY.SetToolTip(lblTrangThai, thongBao ?? string.Empty);
        }

        private void CapNhatNut()
        {
            bool sanSang = !dangBan && !daMatQuyen;
            btnLamMoi.Enabled = sanSang;
            dgvLichHen.Enabled = !daMatQuyen;
            if (colChiTiet != null && colChiTiet.Index >= 0)
            {
                dgvLichHen.InvalidateColumn(colChiTiet.Index);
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
            if (colChiTiet == null || colChiTiet.Index < 0)
            {
                return;
            }

            if (dongCu >= 0 && dongCu < dgvLichHen.Rows.Count)
            {
                dgvLichHen.InvalidateCell(colChiTiet.Index, dongCu);
            }

            if (dong >= 0 && dong < dgvLichHen.Rows.Count)
            {
                dgvLichHen.InvalidateCell(colChiTiet.Index, dong);
            }
        }

        private async void btnLamMoi_Click(object sender, EventArgs e)
        {
            await ChayAsync(TaiDuLieuAsync);
        }

        private async void Bang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colChiTiet.Index || dangBan || daMatQuyen || !ConHienThi ||
                !(dgvLichHen.Rows[e.RowIndex].DataBoundItem is LichKhamBacSiDTO muc))
            {
                return;
            }

            await ChayAsync(token =>
            {
                int? maLichHenCanBatDau = null;
                using (var dialog = new FrmChiTietLichKhamCuaToi(muc.MaLichHen))
                {
                    dialog.ShowDialog((IWin32Window)FindForm() ?? this);
                    if (dialog.LoiQuyen != null)
                    {
                        MatQuyen(dialog.LoiQuyen);
                    }
                    else if (dialog.LoiXacMinh != null)
                    {
                        XuLyXacMinh(dialog.LoiXacMinh);
                    }
                    else
                    {
                        maLichHenCanBatDau = dialog.MaLichHenYeuCauBatDau;
                    }
                }

                if (maLichHenCanBatDau.HasValue && ConHienThi && !daMatQuyen)
                {
                    BaoTrangThai($"Đang chuyển đến bắt đầu khám lịch hẹn #{maLichHenCanBatDau.Value}…");
                    YeuCauBatDauKham?.Invoke(maLichHenCanBatDau.Value);
                }

                return Task.CompletedTask;
            });
        }

        private void Bang_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || !(dgvLichHen.Rows[e.RowIndex].DataBoundItem is LichKhamBacSiDTO muc))
            {
                return;
            }

            if (e.ColumnIndex == colGio.Index)
            {
                e.Value = GiaoDienLichLamViec.Gio(muc.GioKham);
            }
            else if (e.ColumnIndex == colBenhNhan.Index)
            {
                e.Value = string.IsNullOrWhiteSpace(muc.TenBenhNhan) ? "—" : muc.TenBenhNhan.Trim();
            }
            else if (e.ColumnIndex == colSoDienThoai.Index)
            {
                e.Value = string.IsNullOrWhiteSpace(muc.SoDienThoaiBenhNhan) ? "—" : muc.SoDienThoaiBenhNhan.Trim();
            }
            else if (e.ColumnIndex == colLyDo.Index)
            {
                e.Value = string.IsNullOrWhiteSpace(muc.LyDoKham) ? "—" : muc.LyDoKham.Trim();
            }
            else if (e.ColumnIndex == colTrangThai.Index)
            {
                e.Value = GiaoDienLichKham.NhanTrangThai(muc.TrangThai).Chu;
            }
            else
            {
                return;
            }

            e.FormattingApplied = true;
        }

        private void Bang_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || !(dgvLichHen.Rows[e.RowIndex].DataBoundItem is LichKhamBacSiDTO muc))
            {
                return;
            }

            if (e.ColumnIndex == colChiTiet.Index)
            {
                VeNutChiTiet(e);
                return;
            }

            if (e.ColumnIndex != colTrangThai.Index)
            {
                return;
            }

            Font font = e.CellStyle.Font ?? dgvLichHen.Font;
            e.Paint(e.ClipBounds, e.PaintParts & ~DataGridViewPaintParts.ContentForeground);
            GiaoDienLichKham.VeNhan(e.Graphics, e.CellBounds, e.ClipBounds, font, DeviceDpi,
                GiaoDienLichKham.NhanTrangThai(muc.TrangThai), canLe: true);
            e.Handled = true;
        }

        private void Bang_CellToolTipTextNeeded(object sender, DataGridViewCellToolTipTextNeededEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.ColumnIndex >= dgvLichHen.Columns.Count ||
                !(dgvLichHen.Rows[e.RowIndex].DataBoundItem is LichKhamBacSiDTO muc))
            {
                return;
            }

            if (e.ColumnIndex == colGio.Index)
            {
                e.ToolTipText = "Giờ khám: " + GiaoDienLichLamViec.Gio(muc.GioKham);
            }
            else if (e.ColumnIndex == colBenhNhan.Index)
            {
                e.ToolTipText = string.IsNullOrWhiteSpace(muc.TenBenhNhan)
                    ? "Chưa cập nhật bệnh nhân"
                    : muc.TenBenhNhan.Trim();
            }
            else if (e.ColumnIndex == colSoDienThoai.Index)
            {
                e.ToolTipText = string.IsNullOrWhiteSpace(muc.SoDienThoaiBenhNhan)
                    ? "Chưa có số điện thoại"
                    : muc.SoDienThoaiBenhNhan.Trim();
            }
            else if (e.ColumnIndex == colLyDo.Index)
            {
                e.ToolTipText = string.IsNullOrWhiteSpace(muc.LyDoKham) ? "Chưa có lý do khám" : muc.LyDoKham.Trim();
            }
            else if (e.ColumnIndex == colTrangThai.Index)
            {
                e.ToolTipText = GiaoDienLichKham.NhanTrangThai(muc.TrangThai).Chu;
            }
            else if (e.ColumnIndex == colChiTiet.Index)
            {
                e.ToolTipText = "Xem chi tiết lịch hẹn";
            }
        }

        private void VeNutChiTiet(DataGridViewCellPaintingEventArgs e)
        {
            e.Paint(e.ClipBounds, e.PaintParts & ~(DataGridViewPaintParts.ContentForeground |
                DataGridViewPaintParts.ContentBackground | DataGridViewPaintParts.Focus));
            int dpi = DeviceDpi;
            int dem = UITheme.Scale(5, dpi);
            Rectangle nut = Rectangle.Inflate(e.CellBounds, -dem, -dem);
            Font font = e.CellStyle.Font ?? dgvLichHen.Font;
            bool hover = !dangBan && !daMatQuyen && dongHover == e.RowIndex;
            Color mauChu = dangBan || daMatQuyen ? UITheme.Muted : UITheme.Navy;
            GraphicsState state = e.Graphics.Save();
            try
            {
                e.Graphics.SetClip(Rectangle.Intersect(e.CellBounds, e.ClipBounds), CombineMode.Intersect);
                if (hover)
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    using (GraphicsPath vien = UITheme.RoundedRect(nut, UITheme.Scale(8, dpi)))
                    using (var nen = new SolidBrush(UITheme.DetailButton))
                    {
                        e.Graphics.FillPath(nen, vien);
                    }
                }

                TextRenderer.DrawText(e.Graphics, colChiTiet.Text, font, nut, mauChu,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
                    TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding |
                    TextFormatFlags.PreserveGraphicsClipping);
                if (dgvLichHen.Focused && dgvLichHen.CurrentCellAddress == new Point(e.ColumnIndex, e.RowIndex))
                {
                    ControlPaint.DrawFocusRectangle(e.Graphics, Rectangle.Inflate(nut, -2, -2), mauChu, UITheme.Surface);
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
