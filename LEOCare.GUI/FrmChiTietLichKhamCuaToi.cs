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
    public partial class FrmChiTietLichKhamCuaToi : Form
    {
        private readonly int maLichHen;
        private readonly CancellationTokenSource vongDoi = new CancellationTokenSource();
        private DieuHuongBuoiKhamBacSiDTO dieuHuong;
        private bool dangXuLy;
        internal string LoiQuyen { get; private set; }
        internal LoiXacMinhBacSiException LoiXacMinh { get; private set; }
        internal int? MaLichHenYeuCauBatDau { get; private set; }

        public FrmChiTietLichKhamCuaToi()
            : this(0)
        {
        }

        internal FrmChiTietLichKhamCuaToi(int maLichHen)
        {
            this.maLichHen = maLichHen;
            InitializeComponent();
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
            };
        }

        protected override async void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (maLichHen > 0 && !IsDisposed)
            {
                await TaiAsync(vongDoi.Token);
            }
            else if (!IsDisposed)
            {
                lblThongBao.ForeColor = UITheme.Danger;
                lblThongBao.Text = "Mã lịch hẹn không hợp lệ.";
            }
        }

        private bool ConHienThi(CancellationToken token)
        {
            return !IsDisposed && !Disposing && !token.IsCancellationRequested;
        }

        private async Task TaiAsync(CancellationToken token)
        {
            pnlCuon.Visible = false;
            lblThongBao.ForeColor = UITheme.Muted;
            lblThongBao.Text = "Đang tải chi tiết lịch hẹn…";
            try
            {
                DieuHuongBuoiKhamBacSiDTO chiTiet = await QuanLyBuoiKhamBLL.TaiDieuHuongBuoiKhamAsync(maLichHen,
                    token);
                if (!ConHienThi(token))
                {
                    return;
                }

                DatThongTin(chiTiet);
                CapNhatRongNoiDung();
                pnlCuon.Visible = true;
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
                // Cửa sổ đã đóng.
            }
            catch (UnauthorizedAccessException ex)
            {
                if (ConHienThi(token))
                {
                    MatQuyen(ex.Message);
                }
            }
            catch (LoiXacMinhBacSiException ex)
            {
                if (ConHienThi(token))
                {
                    LoiXacMinh = ex;
                    pnlCuon.Visible = false;
                    if (ex.LyDo == LyDoXacMinhBacSi.ThieuHoSoBacSi ||
                        ex.LyDo == LyDoXacMinhBacSi.TrungHoSoBacSi)
                    {
                        lblThongBao.ForeColor = UITheme.Danger;
                        lblThongBao.Text = ex.Message;
                    }
                    else
                    {
                        lblThongBao.Text = string.Empty;
                        DialogResult = DialogResult.Abort;
                    }
                }
            }
            catch (LoiBuoiKham ex)
            {
                if (ConHienThi(token))
                {
                    lblThongBao.ForeColor = UITheme.Danger;
                    lblThongBao.Text = ex.Message;
                }
            }
        }

        private void DatThongTin(DieuHuongBuoiKhamBacSiDTO chiTiet)
        {
            dieuHuong = chiTiet;
            BuoiKhamBacSiDTO lich = chiTiet == null ? null : chiTiet.LichHen;
            if (lich == null)
            {
                lblThongBao.ForeColor = UITheme.Danger;
                lblThongBao.Text = "Không tìm thấy lịch hẹn hoặc bạn không có quyền xem.";
                CauHinhNutHanhDong(null);
                return;
            }

            DatGiaTri(lblMaLichHen, lich.MaLichHen.ToString(CultureInfo.InvariantCulture));
            DatGiaTri(lblBenhNhan, lich.TenBenhNhan);
            DatGiaTri(lblSoDienThoai, lich.SoDienThoaiBenhNhan);
            DatGiaTri(lblBacSi, NoiMotDong(lich.TenBacSi, lich.TenChuyenKhoa));
            DatGiaTri(lblNgayKham, GiaoDienLichLamViec.Ngay(lich.NgayKham));
            DatGiaTri(lblGioKham, GiaoDienLichLamViec.Gio(lich.GioKham));
            var nhan = GiaoDienLichKham.NhanTrangThai(lich.TrangThai);
            pnlTrangThai.Width = TextRenderer.MeasureText(nhan.Chu, pnlTrangThai.Font).Width +
                2 * UITheme.Scale(9, DeviceDpi);
            pnlTrangThai.AccessibleName = "Trạng thái: " + nhan.Chu;
            pnlTrangThai.Invalidate();
            DatNoiDung(lblLyDo, lich.LyDoKham);
            DatNoiDung(lblGhiChu, lich.GhiChu);
            CauHinhNutHanhDong(chiTiet);
        }

        private void CauHinhNutHanhDong(DieuHuongBuoiKhamBacSiDTO dh)
        {
            BuoiKhamBacSiDTO lich = dh == null ? null : dh.LichHen;
            if (lich == null)
            {
                btnHanhDong.Visible = false;
                btnHanhDong.Enabled = false;
                return;
            }

            btnHanhDong.Visible = true;
            if (dh.CoTheBatDau)
            {
                btnHanhDong.Text = "Bắt đầu khám";
                btnHanhDong.Icon = UIIcon.MedicalRecord;
                btnHanhDong.Tone = ModernButtonTone.Primary;
                btnHanhDong.Enabled = !dangXuLy;
                lblThongBao.ForeColor = UITheme.Muted;
                lblThongBao.Text = string.Empty;
            }
            else if (lich.MaPhieuKham.HasValue)
            {
                btnHanhDong.Text = "Xem phiếu khám";
                btnHanhDong.Icon = UIIcon.Prescription;
                btnHanhDong.Tone = ModernButtonTone.Primary;
                btnHanhDong.Enabled = !dangXuLy;
                lblThongBao.ForeColor = lich.TrangThai == TrangThaiLichHen.HoanThanh
                    ? UITheme.Muted
                    : UITheme.WarningInk;
                lblThongBao.Text = string.IsNullOrWhiteSpace(dh.LyDoKhongTheBatDau)
                    ? "Lịch hẹn đã có phiếu khám. Vui lòng xem phiếu khám."
                    : dh.LyDoKhongTheBatDau;
            }
            else
            {
                btnHanhDong.Text = "Bắt đầu khám";
                btnHanhDong.Icon = UIIcon.MedicalRecord;
                btnHanhDong.Tone = ModernButtonTone.Primary;
                btnHanhDong.Enabled = false;
                lblThongBao.ForeColor = lich.TrangThai == TrangThaiLichHen.DaXacNhan
                    ? UITheme.WarningInk
                    : UITheme.Danger;
                lblThongBao.Text = string.IsNullOrWhiteSpace(dh.LyDoKhongTheBatDau)
                    ? "Lịch hẹn không đủ điều kiện bắt đầu khám."
                    : dh.LyDoKhongTheBatDau;
            }

            GiaoDienLichLamViec.DatRongNut(btnHanhDong, DeviceDpi);
        }

        private void btnHanhDong_Click(object sender, EventArgs e)
        {
            if (dangXuLy || dieuHuong == null || dieuHuong.LichHen == null)
            {
                return;
            }

            BuoiKhamBacSiDTO lich = dieuHuong.LichHen;
            if (dieuHuong.CoTheBatDau)
            {
                if (lich.MaLichHen <= 0)
                {
                    return;
                }

                MaLichHenYeuCauBatDau = lich.MaLichHen;
                btnHanhDong.Enabled = false;
                DialogResult = DialogResult.OK;
                Close();
                return;
            }

            if (!lich.MaPhieuKham.HasValue)
            {
                return;
            }

            int maPhieuKham = lich.MaPhieuKham.Value;
            dangXuLy = true;
            btnHanhDong.Enabled = false;
            try
            {
                using (var dialog = new FrmChiTietPhieuKhamBacSi(maPhieuKham, false))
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
                }
            }
            finally
            {
                dangXuLy = false;
                if (!IsDisposed && !Disposing && LoiQuyen == null && LoiXacMinh == null)
                {
                    CauHinhNutHanhDong(dieuHuong);
                }
            }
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

        private void TrangThai_Paint(object sender, PaintEventArgs e)
        {
            if (dieuHuong != null && dieuHuong.LichHen != null)
            {
                GiaoDienLichKham.VeNhan(e.Graphics, pnlTrangThai.ClientRectangle, pnlTrangThai.ClientRectangle,
                    pnlTrangThai.Font, DeviceDpi, GiaoDienLichKham.NhanTrangThai(dieuHuong.LichHen.TrangThai),
                    canLe: false);
            }
        }

        private void CapNhatRongNoiDung()
        {
            if (pnlCuon == null || khungNoiDung == null || theThongTin == null || theNoiDung == null ||
                lblLyDo == null || lblGhiChu == null)
            {
                return;
            }

            int rong = pnlCuon.ClientSize.Width - khungNoiDung.Padding.Horizontal - theThongTin.Padding.Horizontal -
                SystemInformation.VerticalScrollBarWidth - 8;
            rong = Math.Max(140, rong);
            int rongThongTin = Math.Max(80, rong - 138 - 8);
            foreach (Label nhan in new[] { lblMaLichHen, lblBenhNhan, lblSoDienThoai, lblBacSi, lblNgayKham, lblGioKham })
            {
                nhan.MaximumSize = new Size(rongThongTin, 0);
            }

            int rongNoiDung = Math.Max(120, rong - 4);
            lblLyDo.MaximumSize = new Size(rongNoiDung, 0);
            lblGhiChu.MaximumSize = new Size(rongNoiDung, 0);
        }

        private void MatQuyen(string thongBao)
        {
            LoiQuyen = thongBao;
            pnlCuon.Visible = false;
            DialogResult = DialogResult.Abort;
        }
    }
}
