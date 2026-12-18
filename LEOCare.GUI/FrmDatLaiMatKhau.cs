using System;
using System.Collections.Generic;
using System.Threading;
using System.Windows.Forms;
using LEOCare.BLL;
using LEOCare.Models;
using LoiTaiKhoan = LEOCare.BLL.QuanLyTaiKhoanBLL.LoiQuanLyTaiKhoanException;

namespace LEOCare.GUI
{
    public partial class FrmDatLaiMatKhau : Form
    {
        private readonly QuanLyTaiKhoanDTO taiKhoan;
        private bool dangLuu;
        internal string LoiQuyen { get; private set; }

        public FrmDatLaiMatKhau() : this(null)
        {
        }

        internal FrmDatLaiMatKhau(QuanLyTaiKhoanDTO taiKhoan)
        {
            this.taiKhoan = taiKhoan;
            InitializeComponent();
            btnLuu.Enabled = taiKhoan != null;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (dangLuu)
            {
                e.Cancel = true;
            }
        }

        private async void Luu_Click(object sender, EventArgs e)
        {
            if (dangLuu || taiKhoan == null || LoiQuyen != null)
            {
                return;
            }

            string matKhau = txtMatKhau.Text;
            string xacNhan = txtXacNhan.Text;
            try
            {
                IReadOnlyDictionary<string, string> loi = QuanLyTaiKhoanBLL.KiemTraMatKhau(matKhau, xacNhan);
                DatLoi(string.Empty, loi);
                if (loi.Count > 0 || MessageBox.Show(this,
                    $"Đặt lại mật khẩu cho tài khoản “{taiKhoan.TenDangNhap}” (mã {taiKhoan.MaTaiKhoan})?",
                    "Xác nhận đặt lại mật khẩu", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                {
                    return;
                }

                dangLuu = true;
                bangTruong.Enabled = btnLuu.Enabled = btnHuy.Enabled = false;
                lblThongBao.ForeColor = UITheme.Muted;
                lblThongBao.Text = "Đang đặt lại mật khẩu…";
                await QuanLyTaiKhoanBLL.DatLaiMatKhauAsync(taiKhoan, matKhau, xacNhan, CancellationToken.None);
            }
            catch (UnauthorizedAccessException ex)
            {
                LoiQuyen = ex.Message;
                bangTruong.Visible = false;
                XoaMatKhau();
                return;
            }
            catch (LoiTaiKhoan ex)
            {
                bangTruong.Enabled = true;
                DatLoi(ex.Message, ex.LoiTheoTruong);
                return;
            }
            finally
            {
                dangLuu = false;
                if (LoiQuyen != null)
                {
                    DialogResult = DialogResult.Abort;
                }
                else
                {
                    bangTruong.Enabled = btnLuu.Enabled = btnHuy.Enabled = true;
                }
            }

            XoaMatKhau();
            DialogResult = DialogResult.OK;
        }

        private void DatLoi(string thongBao, IReadOnlyDictionary<string, string> loi)
        {
            GiaoDienTaiKhoan.HienThiLoi(loiNhap, lblThongBao, thongBao, loi,
                ("matKhau", txtMatKhau), ("xacNhan", txtXacNhan));
        }

        private void XoaMatKhau()
        {
            txtMatKhau?.Clear();
            txtXacNhan?.Clear();
        }
    }
}
