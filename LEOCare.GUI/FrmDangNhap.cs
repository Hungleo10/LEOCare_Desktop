using System;
using System.Threading;
using System.Windows.Forms;
using LEOCare.BLL;

namespace LEOCare.GUI
{
    public partial class FrmDangNhap : Form
    {
        private CancellationTokenSource yeuCauDangNhap;

        internal event Action<TaiKhoanBLL.PhieuXacThuc> XacThucThanhCong;

        public FrmDangNhap()
        {
            InitializeComponent();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (!e.Cancel)
            {
                yeuCauDangNhap?.Cancel();
            }
        }

        private void chkHienMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            txtMatKhau.UseSystemPasswordChar = !chkHienMatKhau.Checked;
            chkHienMatKhau.Text = chkHienMatKhau.Checked ? "Ẩn" : "Hiện";
        }

        private async void btnDangNhap_Click(object sender, EventArgs e)
        {
            if (yeuCauDangNhap != null)
            {
                return;
            }

            string tenDangNhap = txtTenDangNhap.Text.Trim();
            if (tenDangNhap.Length == 0 || tenDangNhap.Length > TaiKhoanBLL.DoDaiTenDangNhapToiDa)
            {
                lblThongBao.Text = "Nhập tên đăng nhập từ 1 đến 50 ký tự.";
                txtTenDangNhap.Focus();
                return;
            }

            if (txtMatKhau.TextLength == 0)
            {
                lblThongBao.Text = "Vui lòng nhập mật khẩu.";
                txtMatKhau.Focus();
                return;
            }

            var yeuCau = new CancellationTokenSource();
            yeuCauDangNhap = yeuCau;
            TaiKhoanBLL.PhieuXacThuc phieu = null;
            try
            {
                string matKhau = txtMatKhau.Text;
                txtMatKhau.Clear();
                chkHienMatKhau.Checked = false;
                DatTrangThaiDangXuLy(true);
                lblThongBao.Text = string.Empty;

                var ketQua = await TaiKhoanBLL.XacThucAsync(tenDangNhap, matKhau, yeuCau.Token);
                if (yeuCau.IsCancellationRequested || IsDisposed || Disposing)
                {
                    return;
                }

                phieu = ketQua.Phieu;
                if (phieu == null)
                {
                    lblThongBao.Text = ketQua.LoiKetNoi
                        ? "Không thể kết nối dữ liệu. Vui lòng thử lại."
                        : "Thông tin đăng nhập không hợp lệ hoặc tài khoản không được phép truy cập.";
                }
            }
            catch (OperationCanceledException) when (yeuCau.IsCancellationRequested)
            {
                return;
            }
            finally
            {
                yeuCauDangNhap = null;
                bool capNhatGiaoDien = !yeuCau.IsCancellationRequested && !IsDisposed && !Disposing;
                yeuCau.Dispose();
                if (capNhatGiaoDien)
                {
                    DatTrangThaiDangXuLy(false);
                }
            }

            if (IsDisposed || Disposing)
            {
                return;
            }

            if (phieu != null)
            {
                XacThucThanhCong?.Invoke(phieu);
            }
            else
            {
                txtMatKhau.Focus();
            }
        }

        private void DatTrangThaiDangXuLy(bool dangXuLy)
        {
            txtTenDangNhap.Enabled = !dangXuLy;
            txtMatKhau.Enabled = !dangXuLy;
            chkHienMatKhau.Enabled = !dangXuLy;
            btnDangNhap.Enabled = !dangXuLy;
            btnDangNhap.Text = dangXuLy ? "ĐANG XÁC THỰC…" : "ĐĂNG NHẬP";
        }
    }
}
