using System;
using System.Collections.Generic;
using System.Threading;
using System.Windows.Forms;
using LEOCare.BLL;
using LEOCare.Models;
using LoiTaiKhoan = LEOCare.BLL.QuanLyTaiKhoanBLL.LoiQuanLyTaiKhoanException;

namespace LEOCare.GUI
{
    public partial class FrmHoSoTaiKhoan : Form
    {
        private readonly QuanLyTaiKhoanDTO banDau;
        private bool dangLuu;
        internal string LoiQuyen { get; private set; }

        public FrmHoSoTaiKhoan() : this(null)
        {
        }

        internal FrmHoSoTaiKhoan(QuanLyTaiKhoanDTO banDau)
        {
            this.banDau = banDau;
            InitializeComponent();
            foreach (string vaiTro in QuanLyTaiKhoanBLL.CacVaiTro)
            {
                cboVaiTro.Items.Add(vaiTro);
            }

            if (banDau != null)
            {
                txtTen.Text = banDau.TenDangNhap;
                cboVaiTro.SelectedItem = banDau.VaiTro;
                if (banDau.MaTaiKhoan == TaiKhoanBLL.PhienHienTai?.MaTaiKhoan)
                {
                    cboVaiTro.Enabled = false;
                }
            }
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
            if (dangLuu || LoiQuyen != null)
            {
                return;
            }

            string ten = txtTen.Text;
            string vaiTro = cboVaiTro.SelectedItem as string;
            string matKhau = txtMatKhau?.Text;
            string xacNhan = txtXacNhan?.Text;
            try
            {
                var loi = new Dictionary<string, string>();
                foreach (var muc in QuanLyTaiKhoanBLL.KiemTraThongTin(ten, vaiTro))
                {
                    loi.Add(muc.Key, muc.Value);
                }

                if (banDau == null)
                {
                    foreach (var muc in QuanLyTaiKhoanBLL.KiemTraMatKhau(matKhau, xacNhan))
                    {
                        loi.Add(muc.Key, muc.Value);
                    }
                }

                DatLoi(string.Empty, loi);
                if (loi.Count > 0)
                {
                    return;
                }

                dangLuu = true;
                bangTruong.Enabled = btnLuu.Enabled = btnHuy.Enabled = false;
                lblThongBao.ForeColor = UITheme.Muted;
                lblThongBao.Text = "Đang lưu tài khoản…";
                if (banDau == null)
                {
                    await QuanLyTaiKhoanBLL.ThemAsync(ten, vaiTro, matKhau, xacNhan, CancellationToken.None);
                }
                else
                {
                    await QuanLyTaiKhoanBLL.SuaAsync(banDau, ten, vaiTro, CancellationToken.None);
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                LoiQuyen = ex.Message;
                bangTruong.Visible = false;
                txtTen.Text = string.Empty;
                cboVaiTro.SelectedIndex = -1;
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
            if (banDau == null)
            {
                GiaoDienTaiKhoan.HienThiLoi(loiNhap, lblThongBao, thongBao, loi,
                    (nameof(QuanLyTaiKhoanDTO.TenDangNhap), txtTen), (nameof(QuanLyTaiKhoanDTO.VaiTro), cboVaiTro),
                    ("matKhau", txtMatKhau), ("xacNhan", txtXacNhan));
            }
            else
            {
                GiaoDienTaiKhoan.HienThiLoi(loiNhap, lblThongBao, thongBao, loi,
                    (nameof(QuanLyTaiKhoanDTO.TenDangNhap), txtTen), (nameof(QuanLyTaiKhoanDTO.VaiTro), cboVaiTro));
            }
        }

        private void XoaMatKhau()
        {
            txtMatKhau?.Clear();
            txtXacNhan?.Clear();
        }
    }
}
