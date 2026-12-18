using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using LEOCare.BLL;
using LEOCare.Models;
using LoiLichSuKham = LEOCare.BLL.LichSuKhamBacSiBLL.LoiLichSuKhamException;

namespace LEOCare.GUI
{
    public partial class FrmChiTietLichSuKhamBacSi : Form
    {
        private readonly int maPhieuKhamBanDau;
        private readonly CancellationTokenSource vongDoi = new CancellationTokenSource();
        private readonly ToolTip goiY = new ToolTip();
        private int maPhieuKhamHienTai;
        private int maBenhNhanHienTai;
        private bool dangBan;
        private bool dangMoPhieuKham;
        private int dongHover = -1;

        internal string LoiQuyen { get; private set; }
        internal LoiXacMinhBacSiException LoiXacMinh { get; private set; }
        internal bool CanTaiLai { get; private set; }
        internal string ThongBaoLoi { get; private set; }
        internal int? MaPhieuKhamYeuCauKeDon { get; private set; }

        public FrmChiTietLichSuKhamBacSi()
            : this(0)
        {
        }

        internal FrmChiTietLichSuKhamBacSi(int maPhieuKham)
        {
            maPhieuKhamBanDau = maPhieuKham;
            InitializeComponent();
            dgvLichSu.CellContentClick += Bang_CellContentClick;
            dgvLichSu.CellFormatting += Bang_CellFormatting;
            dgvLichSu.CellPainting += Bang_CellPainting;
            dgvLichSu.CellToolTipTextNeeded += Bang_CellToolTipTextNeeded;
            dgvLichSu.CellMouseEnter += (sender, e) =>
            {
                if (e.ColumnIndex == colLsXem.Index)
                {
                    DatHover(e.RowIndex);
                }
            };
            dgvLichSu.CellMouseLeave += (sender, e) =>
            {
                if (e.ColumnIndex == colLsXem.Index && e.RowIndex == dongHover)
                {
                    DatHover(-1);
                }
            };
            dgvLichSu.Scroll += (sender, e) => DatHover(-1);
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

        protected override async void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (maPhieuKhamBanDau > 0 && !IsDisposed)
            {
                await TaiChiTietAsync(maPhieuKhamBanDau, true);
            }
            else if (!IsDisposed)
            {
                lblThongBao.ForeColor = UITheme.Danger;
                lblThongBao.Text = "Mã phiếu khám không hợp lệ.";
            }
        }

        private bool ConHienThi => !IsDisposed && !Disposing;

        private bool CoTheCapNhat(CancellationToken token)
        {
            return ConHienThi && !token.IsCancellationRequested;
        }

        private async Task TaiChiTietAsync(int maPhieuKham, bool lanDau, bool cuonLenDau = false)
        {
            if (dangBan)
            {
                return;
            }

            CancellationToken token = vongDoi.Token;
            int maBenhNhanCu = maBenhNhanHienTai;
            dangBan = true;
            CapNhatNut();
            if (lanDau)
            {
                pnlCuon.Visible = false;
            }

            lblThongBao.ForeColor = UITheme.Muted;
            lblThongBao.Text = "Đang tải chi tiết phiếu khám…";
            try
            {
                LichSuKhamBacSiDTO chiTiet = await LichSuKhamBacSiBLL.TaiChiTietAsync(maPhieuKham, token);
                if (!CoTheCapNhat(token))
                {
                    return;
                }

                HienThiChiTiet(chiTiet);
                CapNhatRongNoiDung();
                pnlCuon.Visible = true;
                lblThongBao.Text = string.Empty;
                CanTaiLai = false;
                ThongBaoLoi = null;
                if (lanDau || maBenhNhanCu != chiTiet.MaBenhNhan)
                {
                    await TaiLichSuBenhNhanAsync(chiTiet.MaBenhNhan, chiTiet.MaPhieuKham, token);
                }
                else
                {
                    ChonDongHienTai();
                }

                if (cuonLenDau)
                {
                    CuonLenDau();
                }
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
                // Cửa sổ đã đóng.
            }
            catch (UnauthorizedAccessException ex)
            {
                if (CoTheCapNhat(token))
                {
                    LoiQuyen = ex.Message;
                    pnlCuon.Visible = false;
                    DialogResult = DialogResult.Abort;
                }
            }
            catch (LoiXacMinhBacSiException ex)
            {
                if (CoTheCapNhat(token))
                {
                    LoiXacMinh = ex;
                    pnlCuon.Visible = false;
                    DialogResult = DialogResult.Abort;
                }
            }
            catch (LoiLichSuKham ex)
            {
                if (CoTheCapNhat(token))
                {
                    CanTaiLai = true;
                    ThongBaoLoi = ex.Message;
                    lblThongBao.ForeColor = UITheme.Danger;
                    lblThongBao.Text = ex.Message;
                    if (lanDau)
                    {
                        pnlCuon.Visible = false;
                    }
                }
            }
            finally
            {
                dangBan = false;
                if (!IsDisposed && !Disposing)
                {
                    CapNhatNut();
                }
            }
        }

        private async Task TaiLichSuBenhNhanAsync(int maBenhNhan, int maPhieuKhamChon, CancellationToken token)
        {
            HienLichSuTrong(UIIcon.Schedule, "Đang tải lịch sử khám…", false);
            lblMoTaLichSu.Text = string.Empty;
            try
            {
                List<LichSuKhamBacSiDTO> danhSach = await LichSuKhamBacSiBLL.TaiLichSuBenhNhanAsync(maBenhNhan, token);
                if (!CoTheCapNhat(token))
                {
                    return;
                }

                HienThiLichSu(danhSach, maPhieuKhamChon);
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
                // Cửa sổ đã đóng.
            }
            catch (UnauthorizedAccessException ex)
            {
                if (CoTheCapNhat(token))
                {
                    LoiQuyen = ex.Message;
                    pnlCuon.Visible = false;
                    DialogResult = DialogResult.Abort;
                }
            }
            catch (LoiXacMinhBacSiException ex)
            {
                if (CoTheCapNhat(token))
                {
                    LoiXacMinh = ex;
                    pnlCuon.Visible = false;
                    DialogResult = DialogResult.Abort;
                }
            }
            catch (LoiLichSuKham ex)
            {
                if (CoTheCapNhat(token))
                {
                    lblMoTaLichSu.Text = string.Empty;
                    HienLichSuTrong(UIIcon.Report, "Không thể tải lịch sử khám.", true);
                    goiY.SetToolTip(lblTrangThaiLichSu, ex.Message);
                }
            }
        }

        private void HienThiChiTiet(LichSuKhamBacSiDTO chiTiet)
        {
            maPhieuKhamHienTai = chiTiet.MaPhieuKham;
            maBenhNhanHienTai = chiTiet.MaBenhNhan;
            DatGiaTri(lblHoTen, chiTiet.TenBenhNhan);
            DatGiaTri(lblNgaySinh, chiTiet.NgaySinhBenhNhan?.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture));
            DatGiaTri(lblGioiTinh, chiTiet.GioiTinhBenhNhan);
            DatGiaTri(lblSoDienThoai, chiTiet.SoDienThoaiBenhNhan);
            DatGiaTri(lblDiaChi, chiTiet.DiaChiBenhNhan);
            DatGiaTri(lblMaLichHen, chiTiet.MaLichHen.ToString(CultureInfo.InvariantCulture));
            DatGiaTri(lblNgayGioHen, GiaoDienLichLamViec.Ngay(chiTiet.NgayHenKham) + " lúc " +
                GiaoDienLichLamViec.Gio(chiTiet.GioHenKham));
            DatGiaTri(lblLyDoKham, chiTiet.LyDoKham);
            DatGiaTri(lblBacSi, NoiMotDong(chiTiet.TenBacSi, chiTiet.TenChuyenKhoa));
            DatGiaTri(lblMaPhieuKham, chiTiet.MaPhieuKham.ToString(CultureInfo.InvariantCulture));
            DatGiaTri(lblThoiDiemLap, chiTiet.NgayLapPhieuKham.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture));
            DatNoiDung(lblTrieuChung, chiTiet.TrieuChung);
            DatNoiDung(lblChanDoan, chiTiet.ChanDoan);
            DatNoiDung(lblGhiChu, chiTiet.GhiChu);
        }

        private void HienThiLichSu(List<LichSuKhamBacSiDTO> danhSach, int maPhieuKhamChon)
        {
            DatHover(-1);
            dgvLichSu.DataSource = null;
            dgvLichSu.DataSource = danhSach;
            dgvLichSu.ClearSelection();
            int soLan = danhSach == null ? 0 : danhSach.Count;
            lblMoTaLichSu.Text = soLan.ToString("N0", CultureInfo.GetCultureInfo("vi-VN")) + " lần khám";
            if (soLan == 0)
            {
                HienLichSuTrong(UIIcon.MedicalRecord, "Chưa có lịch sử khám của bệnh nhân với bác sĩ.", false);
                return;
            }

            pnlLichSuTrong.Visible = false;
            dgvLichSu.Visible = true;
            dgvLichSu.BringToFront();
            ChonDong(maPhieuKhamChon);
        }

        private void ChonDongHienTai()
        {
            ChonDong(maPhieuKhamHienTai);
        }

        private void CuonLenDau()
        {
            if (!ConHienThi || pnlCuon == null || pnlCuon.IsDisposed)
            {
                return;
            }

            pnlCuon.AutoScrollPosition = Point.Empty;
        }

        private void ChonDong(int maPhieuKhamChon)
        {
            if (!ConHienThi || dgvLichSu == null || !dgvLichSu.Visible)
            {
                return;
            }

            dgvLichSu.ClearSelection();
            foreach (DataGridViewRow dong in dgvLichSu.Rows)
            {
                if (dong.DataBoundItem is LichSuKhamBacSiDTO muc && muc.MaPhieuKham == maPhieuKhamChon)
                {
                    dong.Selected = true;
                    try
                    {
                        if (dong.Index >= 0)
                        {
                            dgvLichSu.FirstDisplayedScrollingRowIndex = Math.Max(0, dong.Index);
                        }
                    }
                    catch (InvalidOperationException)
                    {
                        // Bỏ qua nếu lưới chưa sẵn sàng cuộn.
                    }

                    break;
                }
            }
        }

        private void HienLichSuTrong(UIIcon icon, string thongBao, bool laLoi)
        {
            iconLichSuTrong.Icon = icon;
            lblTrangThaiLichSu.Text = thongBao;
            lblTrangThaiLichSu.ForeColor = laLoi ? UITheme.Danger : UITheme.Muted;
            goiY.SetToolTip(lblTrangThaiLichSu, thongBao ?? string.Empty);
            pnlLichSuTrong.Visible = true;
            dgvLichSu.Visible = false;
            pnlLichSuTrong.BringToFront();
        }

        private static void DatGiaTri(Label nhan, string giaTri)
        {
            bool coGiaTri = !string.IsNullOrWhiteSpace(giaTri);
            nhan.Text = coGiaTri ? giaTri.Trim() : "Không có thông tin";
            nhan.ForeColor = coGiaTri ? UITheme.Text : UITheme.Muted;
        }

        private static string NoiMotDong(string chinh, string phu)
        {
            bool coChinh = !string.IsNullOrWhiteSpace(chinh);
            bool coPhu = !string.IsNullOrWhiteSpace(phu);
            if (coChinh && coPhu)
            {
                return chinh.Trim() + " - " + phu.Trim();
            }

            return coChinh ? chinh.Trim() : (coPhu ? phu.Trim() : null);
        }

        private static void DatNoiDung(Label nhan, string noiDung) => DatGiaTri(nhan, noiDung);

        private void CapNhatRongNoiDung()
        {
            if (pnlCuon == null || khungNoiDung == null || theBenhNhan == null || theLichHen == null ||
                theKetQua == null)
            {
                return;
            }

            int rong = pnlCuon.ClientSize.Width - khungNoiDung.Padding.Horizontal - theBenhNhan.Padding.Horizontal -
                SystemInformation.VerticalScrollBarWidth - 8;
            rong = Math.Max(140, rong);
            int rongThongTin = Math.Max(80, rong - 160 - 8);
            foreach (Label nhan in new[]
                     {
                         lblHoTen, lblNgaySinh, lblGioiTinh, lblSoDienThoai, lblDiaChi, lblMaLichHen,
                         lblNgayGioHen, lblLyDoKham, lblBacSi, lblMaPhieuKham, lblThoiDiemLap
                     })
            {
                nhan.MaximumSize = new Size(rongThongTin, 0);
            }

            foreach (Label nhan in new[] { lblTrieuChung, lblChanDoan, lblGhiChu })
            {
                nhan.MaximumSize = new Size(Math.Max(120, rong - 4), 0);
            }
        }

        private void btnPhieuKham_Click(object sender, EventArgs e)
        {
            if (dangBan || dangMoPhieuKham || maPhieuKhamHienTai <= 0)
            {
                return;
            }

            int maPhieuKham = maPhieuKhamHienTai;
            dangMoPhieuKham = true;
            CapNhatNut();
            try
            {
                using (var dialog = new FrmChiTietPhieuKhamBacSi(maPhieuKham))
                {
                    dialog.ShowDialog(this);
                    if (dialog.LoiQuyen != null)
                    {
                        LoiQuyen = dialog.LoiQuyen;
                        pnlCuon.Visible = false;
                        DialogResult = DialogResult.Abort;
                        Close();
                        return;
                    }

                    if (dialog.LoiXacMinh != null)
                    {
                        LoiXacMinh = dialog.LoiXacMinh;
                        pnlCuon.Visible = false;
                        DialogResult = DialogResult.Abort;
                        Close();
                        return;
                    }

                    if (dialog.MaPhieuKhamYeuCauKeDon.HasValue)
                    {
                        MaPhieuKhamYeuCauKeDon = dialog.MaPhieuKhamYeuCauKeDon;
                        btnPhieuKham.Enabled = false;
                        DialogResult = DialogResult.OK;
                        Close();
                        return;
                    }

                    if (dialog.CanTaiLai && !string.IsNullOrWhiteSpace(dialog.ThongBaoLoi))
                    {
                        CanTaiLai = true;
                        ThongBaoLoi = dialog.ThongBaoLoi;
                        lblThongBao.ForeColor = UITheme.Danger;
                        lblThongBao.Text = dialog.ThongBaoLoi;
                    }
                }
            }
            finally
            {
                dangMoPhieuKham = false;
                if (!IsDisposed && !Disposing && DialogResult == DialogResult.None)
                {
                    CapNhatNut();
                }
            }
        }

        private void CapNhatNut()
        {
            dgvLichSu.Enabled = !dangBan;
            if (colLsXem != null && colLsXem.Index >= 0)
            {
                dgvLichSu.InvalidateColumn(colLsXem.Index);
            }

            if (btnPhieuKham != null)
            {
                bool coPhieu = maPhieuKhamHienTai > 0;
                btnPhieuKham.Visible = coPhieu;
                btnPhieuKham.Enabled = coPhieu && !dangBan && !dangMoPhieuKham;
                if (coPhieu)
                {
                    GiaoDienLichLamViec.DatRongNut(btnPhieuKham, DeviceDpi);
                }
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
            if (colLsXem == null || colLsXem.Index < 0)
            {
                return;
            }

            if (dongCu >= 0 && dongCu < dgvLichSu.Rows.Count)
            {
                dgvLichSu.InvalidateCell(colLsXem.Index, dongCu);
            }

            if (dong >= 0 && dong < dgvLichSu.Rows.Count)
            {
                dgvLichSu.InvalidateCell(colLsXem.Index, dong);
            }
        }

        private static string MotDong(string giaTri)
        {
            if (string.IsNullOrWhiteSpace(giaTri))
            {
                return "—";
            }

            return giaTri.Replace("\r", " ").Replace("\n", " ").Replace("\t", " ").Trim();
        }

        private async void Bang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colLsXem.Index || dangBan || !ConHienThi ||
                !(dgvLichSu.Rows[e.RowIndex].DataBoundItem is LichSuKhamBacSiDTO muc))
            {
                return;
            }

            if (muc.MaPhieuKham == maPhieuKhamHienTai)
            {
                ChonDongHienTai();
                CuonLenDau();
                lblThongBao.ForeColor = UITheme.Muted;
                lblThongBao.Text = "Đang xem phiếu khám #" +
                    maPhieuKhamHienTai.ToString(CultureInfo.InvariantCulture) + ".";
                return;
            }

            await TaiChiTietAsync(muc.MaPhieuKham, false, true);
        }

        private void Bang_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || !(dgvLichSu.Rows[e.RowIndex].DataBoundItem is LichSuKhamBacSiDTO muc))
            {
                return;
            }

            if (e.ColumnIndex == colLsNgayHen.Index)
            {
                e.Value = GiaoDienLichLamViec.Ngay(muc.NgayHenKham) + " " +
                    GiaoDienLichLamViec.Gio(muc.GioHenKham);
            }
            else if (e.ColumnIndex == colLsThoiDiemLap.Index)
            {
                e.Value = muc.NgayLapPhieuKham.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
            }
            else if (e.ColumnIndex == colLsChanDoan.Index)
            {
                e.Value = MotDong(muc.ChanDoan);
            }
            else if (e.ColumnIndex == colLsXem.Index)
            {
                e.Value = "Xem";
            }
            else
            {
                return;
            }

            e.FormattingApplied = true;
        }

        private void Bang_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colLsXem.Index ||
                !(dgvLichSu.Rows[e.RowIndex].DataBoundItem is LichSuKhamBacSiDTO))
            {
                return;
            }

            e.Paint(e.ClipBounds, e.PaintParts & ~(DataGridViewPaintParts.ContentForeground |
                DataGridViewPaintParts.ContentBackground | DataGridViewPaintParts.Focus));
            int dpi = DeviceDpi;
            int dem = UITheme.Scale(4, dpi);
            Rectangle nut = Rectangle.Inflate(e.CellBounds, -dem, -dem);
            Font font = e.CellStyle.Font ?? dgvLichSu.Font;
            bool hover = !dangBan && dongHover == e.RowIndex;
            Color mauChu = dangBan ? UITheme.Muted : UITheme.Navy;
            GraphicsState state = e.Graphics.Save();
            try
            {
                e.Graphics.SetClip(Rectangle.Intersect(e.CellBounds, e.ClipBounds), CombineMode.Intersect);
                if (hover)
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    using (GraphicsPath vien = UITheme.RoundedRect(nut, UITheme.Scale(7, dpi)))
                    using (var nen = new SolidBrush(UITheme.DetailButton))
                    {
                        e.Graphics.FillPath(nen, vien);
                    }
                }

                TextRenderer.DrawText(e.Graphics, "Xem", font, nut, mauChu,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
                    TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding |
                    TextFormatFlags.PreserveGraphicsClipping);
                if (dgvLichSu.Focused && dgvLichSu.CurrentCellAddress == new Point(e.ColumnIndex, e.RowIndex))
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

        private void Bang_CellToolTipTextNeeded(object sender, DataGridViewCellToolTipTextNeededEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.ColumnIndex >= dgvLichSu.Columns.Count ||
                !(dgvLichSu.Rows[e.RowIndex].DataBoundItem is LichSuKhamBacSiDTO muc))
            {
                return;
            }

            if (e.ColumnIndex == colLsNgayHen.Index)
            {
                e.ToolTipText = "Hẹn khám: " + GiaoDienLichLamViec.Ngay(muc.NgayHenKham) + " lúc " +
                    GiaoDienLichLamViec.Gio(muc.GioHenKham);
            }
            else if (e.ColumnIndex == colLsThoiDiemLap.Index)
            {
                e.ToolTipText = "Thời điểm lập phiếu khám: " +
                    muc.NgayLapPhieuKham.ToString("dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
            }
            else if (e.ColumnIndex == colLsChanDoan.Index)
            {
                e.ToolTipText = string.IsNullOrWhiteSpace(muc.ChanDoan) ? "Chưa có chẩn đoán" : muc.ChanDoan.Trim();
            }
            else if (e.ColumnIndex == colLsXem.Index)
            {
                e.ToolTipText = "Xem chi tiết phiếu khám này";
            }
        }
    }
}
