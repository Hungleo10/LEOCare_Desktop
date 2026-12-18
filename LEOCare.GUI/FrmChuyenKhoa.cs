using System;
using System.Threading;
using System.Windows.Forms;
using LEOCare.BLL;
using LEOCare.Models;
using LoiChuyenKhoaException = LEOCare.BLL.ChuyenKhoaBLL.LoiChuyenKhoaException;

namespace LEOCare.GUI
{
    public partial class FrmChuyenKhoa : Form
    {
        private readonly int? maChuyenKhoa;
        private bool dangLuu;

        public FrmChuyenKhoa()
        {
            InitializeComponent();
            txtMoTa.MaxLength = ChuyenKhoaBLL.DoDaiMoTaToiDa;
            BackColor = UITheme.Surface;
            ForeColor = UITheme.Text;
            iconTieuDe.BackColor = UITheme.Surface;
            lblMoTaHopThoai.ForeColor = UITheme.Muted;
            lblTrangThai.ForeColor = UITheme.Muted;
            CapNhatDemTen();
        }

        internal FrmChuyenKhoa(ChuyenKhoaDTO muc) : this()
        {
            if (muc != null)
            {
                maChuyenKhoa = muc.MaChuyenKhoa;
                txtTen.Text = muc.TenChuyenKhoa;
                txtMoTa.Text = muc.MoTa ?? string.Empty;
                Text = "Sửa chuyên khoa";
                lblTieuDe.Text = Text;
                lblMoTaHopThoai.Text = "Cập nhật tên hoặc mô tả của chuyên khoa này.";
            }
        }

        private void txtTen_TextChanged(object sender, EventArgs e)
        {
            CapNhatDemTen();
        }

        private void CapNhatDemTen()
        {
            int doDai = txtTen.Text.Trim().Length;
            int toiDa = ChuyenKhoaBLL.DoDaiTenToiDa;
            lblDemTen.Text = $"{doDai} / {toiDa}";
            lblDemTen.ForeColor = doDai > toiDa ? UITheme.Danger : UITheme.Muted;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (dangLuu)
            {
                e.Cancel = true;
            }
        }

        private async void btnLuu_Click(object sender, EventArgs e)
        {
            if (dangLuu)
            {
                return;
            }

            DatDangLuu(true);
            lblTrangThai.ForeColor = UITheme.Muted;
            lblTrangThai.Text = "Đang lưu chuyên khoa…";
            try
            {
                if (maChuyenKhoa.HasValue)
                {
                    await ChuyenKhoaBLL.SuaAsync(maChuyenKhoa.Value, txtTen.Text, txtMoTa.Text, CancellationToken.None);
                }
                else
                {
                    await ChuyenKhoaBLL.ThemAsync(txtTen.Text, txtMoTa.Text, CancellationToken.None);
                }
            }
            catch (Exception ex) when (ex is LoiChuyenKhoaException || ex is UnauthorizedAccessException)
            {
                lblTrangThai.Text = ex.Message;
                return;
            }
            finally
            {
                DatDangLuu(false);
            }

            DialogResult = DialogResult.OK;
        }

        private void DatDangLuu(bool giaTri)
        {
            dangLuu = giaTri;
            txtTen.Enabled = !giaTri;
            txtMoTa.Enabled = !giaTri;
            btnLuu.Enabled = !giaTri;
            btnHuy.Enabled = !giaTri;
        }
    }
}
