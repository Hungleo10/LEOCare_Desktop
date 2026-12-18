using System;
using System.Drawing;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using LEOCare.BLL;
using LEOCare.Models;
using LoiPhieuKham = LEOCare.BLL.PhieuKhamBLL.LoiPhieuKhamException;

namespace LEOCare.GUI
{
    public partial class FrmChiTietPhieuKham : Form
    {
        private readonly int maPhieuKham;
        private readonly CancellationTokenSource vongDoi = new CancellationTokenSource();
        internal string LoiQuyen { get; private set; }

        public FrmChiTietPhieuKham()
            : this(0)
        {
        }

        internal FrmChiTietPhieuKham(int maPhieuKham)
        {
            this.maPhieuKham = maPhieuKham;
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
            lblThongBao.ForeColor = UITheme.Muted;
            lblThongBao.Text = "Đang tải chi tiết phiếu khám…";
            try
            {
                PhieuKhamDTO chiTiet = await PhieuKhamBLL.TaiChiTietAsync(maPhieuKham, token);
                if (!ConHienThi(token))
                {
                    return;
                }

                DatThongTin(chiTiet);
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
                    MatQuyen(ex.Message);
                }
            }
            catch (LoiPhieuKham ex)
            {
                if (ConHienThi(token))
                {
                    lblThongBao.ForeColor = UITheme.Danger;
                    lblThongBao.Text = ex.Message;
                }
            }
        }

        private void DatThongTin(PhieuKhamDTO chiTiet)
        {
            DatGiaTri(lblMaPhieuKham, chiTiet.MaPhieuKham.ToString(CultureInfo.InvariantCulture));
            DatGiaTri(lblMaLichHen, chiTiet.MaLichHen.ToString(CultureInfo.InvariantCulture));
            DatGiaTri(lblBenhNhan, NoiMotDong(chiTiet.TenBenhNhan, chiTiet.SoDienThoaiBenhNhan));
            DatGiaTri(lblBacSi, NoiMotDong(chiTiet.TenBacSi, chiTiet.TenChuyenKhoa));
            DatGiaTri(lblNgayKham, GiaoDienPhieuKham.NgayGio(chiTiet.NgayKham));
            DatNoiDung(lblTrieuChung, chiTiet.TrieuChung);
            DatNoiDung(lblChanDoan, chiTiet.ChanDoan);
            DatNoiDung(lblGhiChu, chiTiet.GhiChu);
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

        private static void DatNoiDung(Label nhan, string noiDung)
        {
            bool coNoiDung = !string.IsNullOrWhiteSpace(noiDung);
            nhan.Text = coNoiDung ? noiDung.Trim() : "Không có thông tin";
            nhan.ForeColor = coNoiDung ? UITheme.Text : UITheme.Muted;
        }

        private void CapNhatRongNoiDung()
        {
            if (pnlCuon == null || khungNoiDung == null || theThongTin == null || lblTrieuChung == null)
            {
                return;
            }

            int rong = pnlCuon.ClientSize.Width - khungNoiDung.Padding.Horizontal - theThongTin.Padding.Horizontal -
                SystemInformation.VerticalScrollBarWidth - 8;
            rong = Math.Max(120, rong);
            int rongThongTin = Math.Max(80, rong - 138 - 8);
            foreach (Label nhan in new[] { lblMaPhieuKham, lblMaLichHen, lblBenhNhan, lblBacSi, lblNgayKham })
            {
                nhan.MaximumSize = new Size(rongThongTin, 0);
            }

            foreach (Label nhan in new[] { lblTrieuChung, lblChanDoan, lblGhiChu })
            {
                nhan.MaximumSize = new Size(rong, 0);
            }
        }

        private void MatQuyen(string thongBao)
        {
            LoiQuyen = thongBao;
            pnlCuon.Visible = false;
            DialogResult = DialogResult.Abort;
        }
    }
}
