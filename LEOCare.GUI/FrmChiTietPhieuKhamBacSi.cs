using System;
using System.Drawing;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using LEOCare.BLL;
using LEOCare.Models;
using LoiBuoiKham = LEOCare.BLL.QuanLyBuoiKhamBLL.LoiQuanLyBuoiKhamException;

namespace LEOCare.GUI
{
    public partial class FrmChiTietPhieuKhamBacSi : Form
    {
        private readonly int maPhieuKham;
        private readonly PhieuKhamDTO phieuTruoc;
        private readonly bool choPhepKeDon;
        private readonly CancellationTokenSource vongDoi = new CancellationTokenSource();
        private int maPhieuKhamDangXem;
        private bool daYeuCauKeDon;
        private bool dangXuLyPhieuKham;

        internal string LoiQuyen { get; private set; }
        internal LoiXacMinhBacSiException LoiXacMinh { get; private set; }
        internal bool CanTaiLai { get; private set; }
        internal string ThongBaoLoi { get; private set; }
        internal int? MaPhieuKhamYeuCauKeDon { get; private set; }

        public FrmChiTietPhieuKhamBacSi()
            : this(0)
        {
        }

        internal FrmChiTietPhieuKhamBacSi(int maPhieuKham)
            : this(maPhieuKham, true)
        {
        }

        internal FrmChiTietPhieuKhamBacSi(int maPhieuKham, bool choPhepKeDon)
        {
            this.maPhieuKham = maPhieuKham;
            this.choPhepKeDon = choPhepKeDon;
            KhoiTao();
        }

        internal FrmChiTietPhieuKhamBacSi(PhieuKhamDTO phieu)
            : this(phieu, true)
        {
        }

        internal FrmChiTietPhieuKhamBacSi(PhieuKhamDTO phieu, bool choPhepKeDon)
        {
            phieuTruoc = phieu;
            maPhieuKham = phieu == null ? 0 : phieu.MaPhieuKham;
            this.choPhepKeDon = choPhepKeDon;
            KhoiTao();
        }

        private void KhoiTao()
        {
            InitializeComponent();
            btnKeDonThuoc.Visible = choPhepKeDon;
            btnKeDonThuoc.Enabled = false;
            btnKeDonThuoc.Click += btnKeDonThuoc_Click;
            btnPhieuKham.Visible = false;
            btnPhieuKham.Enabled = false;
            btnPhieuKham.Click += btnPhieuKham_Click;
            mnuXemTruoc.Click += mnuXemTruoc_Click;
            mnuXuatPdf.Click += mnuXuatPdf_Click;
            mnuInTrucTiep.Click += mnuInTrucTiep_Click;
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
                menuPhieuKham.Dispose();
            };
        }

        protected override async void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (phieuTruoc != null)
            {
                HienThi(phieuTruoc);
                CapNhatRongNoiDung();
                pnlCuon.Visible = true;
                lblThongBao.Text = string.Empty;
                return;
            }

            if (maPhieuKham > 0 && !IsDisposed)
            {
                await TaiAsync(vongDoi.Token);
            }
            else if (!IsDisposed)
            {
                lblThongBao.ForeColor = UITheme.Danger;
                lblThongBao.Text = "Mã phiếu khám không hợp lệ.";
            }
        }

        private bool ConHienThi(CancellationToken token)
        {
            return !IsDisposed && !Disposing && !token.IsCancellationRequested;
        }

        private async Task TaiAsync(CancellationToken token)
        {
            pnlCuon.Visible = false;
            btnPhieuKham.Enabled = false;
            lblThongBao.ForeColor = UITheme.Muted;
            lblThongBao.Text = "Đang tải chi tiết phiếu khám…";
            try
            {
                PhieuKhamDTO chiTiet = await QuanLyBuoiKhamBLL.TaiPhieuKhamAsync(maPhieuKham, token);
                if (!ConHienThi(token))
                {
                    return;
                }

                HienThi(chiTiet);
                CapNhatRongNoiDung();
                pnlCuon.Visible = true;
                lblThongBao.Text = string.Empty;
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
                // Cửa sổ đã đóng.
            }
            catch (UnauthorizedAccessException ex)
            {
                if (ConHienThi(token))
                {
                    LoiQuyen = ex.Message;
                    pnlCuon.Visible = false;
                    DialogResult = DialogResult.Abort;
                }
            }
            catch (LoiXacMinhBacSiException ex)
            {
                if (ConHienThi(token))
                {
                    LoiXacMinh = ex;
                    pnlCuon.Visible = false;
                    DialogResult = DialogResult.Abort;
                }
            }
            catch (LoiBuoiKham ex)
            {
                if (ConHienThi(token))
                {
                    CanTaiLai = true;
                    ThongBaoLoi = ex.Message;
                    lblThongBao.ForeColor = UITheme.Danger;
                    lblThongBao.Text = ex.Message;
                }
            }
        }

        private void HienThi(PhieuKhamDTO phieu)
        {
            maPhieuKhamDangXem = phieu == null ? 0 : phieu.MaPhieuKham;
            btnKeDonThuoc.Visible = choPhepKeDon && maPhieuKhamDangXem > 0;
            btnKeDonThuoc.Enabled = btnKeDonThuoc.Visible && !daYeuCauKeDon;
            btnPhieuKham.Visible = maPhieuKhamDangXem > 0;
            btnPhieuKham.Enabled = btnPhieuKham.Visible && !dangXuLyPhieuKham;
            DatGiaTri(lblMaPhieuKham, phieu.MaPhieuKham.ToString(CultureInfo.InvariantCulture));
            DatGiaTri(lblMaLichHen, phieu.MaLichHen.ToString(CultureInfo.InvariantCulture));
            DatGiaTri(lblBenhNhan, phieu.TenBenhNhan);
            DatGiaTri(lblSoDienThoai, phieu.SoDienThoaiBenhNhan);
            DatGiaTri(lblBacSi, NoiMotDong(phieu.TenBacSi, phieu.TenChuyenKhoa));
            DatGiaTri(lblNgayKham, phieu.NgayKham.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture));
            DatNoiDung(lblTrieuChung, phieu.TrieuChung);
            DatNoiDung(lblChanDoan, phieu.ChanDoan);
            DatNoiDung(lblGhiChu, phieu.GhiChu);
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

        private void btnPhieuKham_Click(object sender, EventArgs e)
        {
            if (dangXuLyPhieuKham || maPhieuKhamDangXem <= 0 || !btnPhieuKham.Enabled)
            {
                return;
            }

            menuPhieuKham.Show(btnPhieuKham, new Point(0, 0), ToolStripDropDownDirection.AboveLeft);
        }

        private async void mnuXemTruoc_Click(object sender, EventArgs e)
        {
            await XemTruocPhieuKhamAsync();
        }

        private async void mnuXuatPdf_Click(object sender, EventArgs e)
        {
            await XuatPdfPhieuKhamAsync();
        }

        private void mnuInTrucTiep_Click(object sender, EventArgs e)
        {
            menuPhieuKham.Close();
            MessageBox.Show(this, InPhieuKhamBacSi.ThongBaoInTrucTiep, "Phiếu khám",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private async Task XemTruocPhieuKhamAsync()
        {
            if (dangXuLyPhieuKham || maPhieuKhamDangXem <= 0)
            {
                return;
            }

            menuPhieuKham.Close();
            CancellationToken token = vongDoi.Token;
            DatDangXuLyPhieuKham(true);
            try
            {
                string thongBaoLoi = await InPhieuKhamBacSi.XemTruocAsync(this, maPhieuKhamDangXem, token);
                if (ConHienThi(token) && !string.IsNullOrWhiteSpace(thongBaoLoi))
                {
                    BaoLoiPhieuKham(thongBaoLoi);
                }
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
                // Cửa sổ đã đóng.
            }
            catch (UnauthorizedAccessException ex)
            {
                XuLyMatQuyenPhieuKham(ex.Message);
            }
            catch (LoiXacMinhBacSiException ex)
            {
                XuLyXacMinhPhieuKham(ex);
            }
            catch (LichSuKhamBacSiBLL.LoiLichSuKhamException ex)
            {
                if (ConHienThi(token))
                {
                    BaoLoiPhieuKham(ex.Message);
                }
            }
            catch (LoiKeDonThuocBacSiException ex)
            {
                if (ConHienThi(token))
                {
                    BaoLoiPhieuKham(ex.Message);
                }
            }
            catch (InPhieuKhamBacSi.LoiInPhieuKhamException ex)
            {
                if (ConHienThi(token))
                {
                    BaoLoiPhieuKham(ex.Message);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                if (ConHienThi(token))
                {
                    BaoLoiPhieuKham("Không thể xử lý phiếu khám.");
                }
            }
            finally
            {
                if (!IsDisposed && !Disposing)
                {
                    DatDangXuLyPhieuKham(false);
                }
            }
        }

        private async Task XuatPdfPhieuKhamAsync()
        {
            if (dangXuLyPhieuKham || maPhieuKhamDangXem <= 0)
            {
                return;
            }

            menuPhieuKham.Close();
            CancellationToken token = vongDoi.Token;
            DatDangXuLyPhieuKham(true);
            try
            {
                KetQuaXuatPhieuKhamPdf ketQua = await InPhieuKhamBacSi.XuatPdfAsync(
                    this, maPhieuKhamDangXem, token);
                if (!ConHienThi(token) || ketQua == null || ketQua.DaHuy)
                {
                    return;
                }

                if (ketQua.ThanhCong)
                {
                    lblThongBao.ForeColor = UITheme.Muted;
                    lblThongBao.Text = "Đã xuất PDF: " + ketQua.DuongDan;
                    MessageBox.Show(this,
                        "Đã xuất PDF thành công.\nĐường dẫn: " + ketQua.DuongDan,
                        "Phiếu khám", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    BaoLoiPhieuKham(ketQua.ThongBao ?? "Không thể xuất PDF.");
                }
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
                // Cửa sổ đã đóng.
            }
            catch (UnauthorizedAccessException ex)
            {
                XuLyMatQuyenPhieuKham(ex.Message);
            }
            catch (LoiXacMinhBacSiException ex)
            {
                XuLyXacMinhPhieuKham(ex);
            }
            catch (LichSuKhamBacSiBLL.LoiLichSuKhamException ex)
            {
                if (ConHienThi(token))
                {
                    BaoLoiPhieuKham(ex.Message);
                }
            }
            catch (LoiKeDonThuocBacSiException ex)
            {
                if (ConHienThi(token))
                {
                    BaoLoiPhieuKham(ex.Message);
                }
            }
            catch (InPhieuKhamBacSi.LoiInPhieuKhamException ex)
            {
                if (ConHienThi(token))
                {
                    BaoLoiPhieuKham(ex.Message);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                if (ConHienThi(token))
                {
                    BaoLoiPhieuKham("Không thể xuất PDF phiếu khám.");
                }
            }
            finally
            {
                if (!IsDisposed && !Disposing)
                {
                    DatDangXuLyPhieuKham(false);
                }
            }
        }

        private void DatDangXuLyPhieuKham(bool dangXuLy)
        {
            dangXuLyPhieuKham = dangXuLy;
            mnuXemTruoc.Enabled = mnuXuatPdf.Enabled = mnuInTrucTiep.Enabled = !dangXuLy;
            btnPhieuKham.Enabled = !dangXuLy && maPhieuKhamDangXem > 0;
        }

        private void BaoLoiPhieuKham(string thongBao)
        {
            if (string.IsNullOrWhiteSpace(thongBao) || IsDisposed || Disposing)
            {
                return;
            }

            lblThongBao.ForeColor = UITheme.Danger;
            lblThongBao.Text = thongBao;
            MessageBox.Show(this, thongBao, "Phiếu khám", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void XuLyMatQuyenPhieuKham(string thongBao)
        {
            if (IsDisposed || Disposing)
            {
                return;
            }

            LoiQuyen = thongBao;
            pnlCuon.Visible = false;
            DialogResult = DialogResult.Abort;
        }

        private void XuLyXacMinhPhieuKham(LoiXacMinhBacSiException ex)
        {
            if (IsDisposed || Disposing)
            {
                return;
            }

            LoiXacMinh = ex;
            pnlCuon.Visible = false;
            DialogResult = DialogResult.Abort;
        }

        private void btnKeDonThuoc_Click(object sender, EventArgs e)
        {
            if (!choPhepKeDon || daYeuCauKeDon || maPhieuKhamDangXem <= 0)
            {
                return;
            }

            daYeuCauKeDon = true;
            MaPhieuKhamYeuCauKeDon = maPhieuKhamDangXem;
            btnKeDonThuoc.Enabled = false;
            DialogResult = DialogResult.OK;
            Close();
        }

        private static void DatNoiDung(Label nhan, string noiDung)
        {
            bool coNoiDung = !string.IsNullOrWhiteSpace(noiDung);
            nhan.Text = coNoiDung ? noiDung.Trim() : "Không có thông tin";
            nhan.ForeColor = coNoiDung ? UITheme.Text : UITheme.Muted;
        }

        private void CapNhatRongNoiDung()
        {
            if (pnlCuon == null || khungNoiDung == null || theThongTin == null || theKetQua == null ||
                lblTrieuChung == null || lblChanDoan == null || lblGhiChu == null)
            {
                return;
            }

            int rong = pnlCuon.ClientSize.Width - khungNoiDung.Padding.Horizontal - theThongTin.Padding.Horizontal -
                SystemInformation.VerticalScrollBarWidth - 8;
            rong = Math.Max(140, rong);
            int rongThongTin = Math.Max(80, rong - 138 - 8);
            foreach (Label nhan in new[]
                     {
                         lblMaPhieuKham, lblMaLichHen, lblBenhNhan, lblSoDienThoai, lblBacSi, lblNgayKham
                     })
            {
                nhan.MaximumSize = new Size(rongThongTin, 0);
            }

            foreach (Label nhan in new[] { lblTrieuChung, lblChanDoan, lblGhiChu })
            {
                nhan.MaximumSize = new Size(rong, 0);
            }
        }
    }
}
