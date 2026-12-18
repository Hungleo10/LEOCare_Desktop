using System;
using System.Collections.Generic;
using System.Threading;
using System.Windows.Forms;
using LEOCare.BLL;
using LEOCare.Models;
using CanhBaoLienHeException = LEOCare.BLL.BenhNhanBLL.CanhBaoLienHeException;
using LoiBenhNhanException = LEOCare.BLL.BenhNhanBLL.LoiBenhNhanException;

namespace LEOCare.GUI
{
    public partial class FrmHoSoBenhNhan : Form
    {
        private readonly BenhNhanDTO hoSoBanDau;
        private readonly CancellationTokenSource vongDoi = new CancellationTokenSource();
        private DateTime? ngaySinhNgoaiKhoang;
        private bool dangLuu;

        internal string LoiQuyen { get; private set; }

        public FrmHoSoBenhNhan()
        {
            InitializeComponent();
            BackColor = UITheme.Surface;
            ForeColor = UITheme.Text;
            iconTieuDe.BackColor = UITheme.Surface;
            lblMoTa.ForeColor = UITheme.Muted;
            lblNhomCaNhan.BackColor = UITheme.Background;
            cboGioiTinh.Items.Add("Không cung cấp");
            foreach (string muc in BenhNhanBLL.CacGioiTinh)
            {
                cboGioiTinh.Items.Add(muc);
            }

            cboGioiTinh.SelectedIndex = 0;
            dtpNgaySinh.Value = BenhNhanBLL.HomNay;
            dtpNgaySinh.Checked = false;
            Disposed += (sender, e) =>
            {
                vongDoi.Cancel();
                vongDoi.Dispose();
            };
        }

        internal FrmHoSoBenhNhan(BenhNhanDTO hoSo) : this()
        {
            hoSoBanDau = hoSo;
            if (hoSo == null)
            {
                return;
            }

            Text = lblTieuDe.Text = "Sửa hồ sơ bệnh nhân";
            lblMoTa.Text = "Cập nhật thông tin bệnh nhân.";
            txtHoTen.Text = hoSo.HoTen;
            txtDienThoai.Text = hoSo.SoDienThoai ?? string.Empty;
            txtEmail.Text = hoSo.Email ?? string.Empty;
            txtDiaChi.Text = hoSo.DiaChi ?? string.Empty;
            if (!string.IsNullOrEmpty(hoSo.GioiTinh))
            {
                int viTri = cboGioiTinh.Items.IndexOf(hoSo.GioiTinh);
                cboGioiTinh.SelectedIndex = viTri > 0 ? viTri : cboGioiTinh.Items.Add(hoSo.GioiTinh);
            }

            if (hoSo.NgaySinh.HasValue)
            {
                DateTime ngaySinh = hoSo.NgaySinh.Value;
                if (ngaySinh >= dtpNgaySinh.MinDate && ngaySinh <= dtpNgaySinh.MaxDate)
                {
                    dtpNgaySinh.Value = ngaySinh;
                }
                else
                {
                    ngaySinhNgoaiKhoang = ngaySinh;
                    dtpNgaySinh.Value = ngaySinh < dtpNgaySinh.MinDate ? dtpNgaySinh.MinDate : dtpNgaySinh.MaxDate;
                    dtpNgaySinh.CustomFormat = "'" + ngaySinh.ToString("dd/MM/yyyy") + "'";
                }

                dtpNgaySinh.Checked = true;
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            var vungLamViec = Screen.FromControl(Owner ?? this).WorkingArea;
            if (Height > vungLamViec.Height)
            {
                Height = vungLamViec.Height;
                Top = vungLamViec.Top;
            }
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (DesignMode)
            {
                return;
            }

            dtpNgaySinh.ValueChanged += (sender, args) =>
            {
                ngaySinhNgoaiKhoang = null;
                dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
            };
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (dangLuu)
            {
                e.Cancel = true;
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            vongDoi.Cancel();
            base.OnFormClosed(e);
        }

        private BenhNhanDTO DocHoSoNhap()
        {
            return new BenhNhanDTO
            {
                HoTen = txtHoTen.Text,
                NgaySinh = dtpNgaySinh.Checked ? ngaySinhNgoaiKhoang ?? dtpNgaySinh.Value.Date : (DateTime?)null,
                GioiTinh = cboGioiTinh.SelectedIndex > 0 ? cboGioiTinh.SelectedItem as string : null,
                SoDienThoai = txtDienThoai.Text,
                Email = txtEmail.Text,
                DiaChi = txtDiaChi.Text,
                // Giữ nguyên liên kết tài khoản cũ (nếu có); hồ sơ mới sẽ có MaTaiKhoan = NULL.
                MaTaiKhoan = hoSoBanDau?.MaTaiKhoan
            };
        }

        private string HienThiLoi(IReadOnlyDictionary<string, string> loi)
        {
            var cacTruong = new[]
            {
                (nameof(BenhNhanDTO.HoTen), (Control)txtHoTen),
                (nameof(BenhNhanDTO.NgaySinh), (Control)dtpNgaySinh),
                (nameof(BenhNhanDTO.GioiTinh), (Control)cboGioiTinh),
                (nameof(BenhNhanDTO.SoDienThoai), (Control)txtDienThoai),
                (nameof(BenhNhanDTO.Email), (Control)txtEmail),
                (nameof(BenhNhanDTO.DiaChi), (Control)txtDiaChi)
            };
            Control truongDauTien = null;
            string loiDauTien = null;
            foreach (var (ten, control) in cacTruong)
            {
                loi.TryGetValue(ten, out string thongBao);
                loiNhap.SetError(control, thongBao ?? string.Empty);
                if (thongBao != null && truongDauTien == null)
                {
                    truongDauTien = control;
                    loiDauTien = thongBao;
                }
            }

            if (truongDauTien != null)
            {
                pnlCuonTruong.ScrollControlIntoView(truongDauTien);
                if (truongDauTien is ModernTextField oNhap)
                {
                    oNhap.FocusInput();
                }
                else
                {
                    truongDauTien.Focus();
                }
            }

            return loiDauTien;
        }

        private async void Luu_Click(object sender, EventArgs e)
        {
            if (dangLuu || LoiQuyen != null)
            {
                return;
            }

            BenhNhanDTO hoSo = DocHoSoNhap();
            IReadOnlyDictionary<string, string> loi;
            try
            {
                loi = BenhNhanBLL.KiemTraDuLieuNhap(hoSo);
            }
            catch (UnauthorizedAccessException ex)
            {
                MatQuyen(ex.Message);
                return;
            }

            string loiDauTien = HienThiLoi(loi);
            if (loi.Count > 0)
            {
                BaoLoi(loiDauTien ?? "Kiểm tra lại các trường được đánh dấu.");
                return;
            }

            dangLuu = true;
            pnlTruong.Enabled = btnLuu.Enabled = btnHuy.Enabled = false;
            lblTrangThai.ForeColor = UITheme.Muted;
            lblTrangThai.Text = "Đang lưu hồ sơ…";
            IReadOnlyDictionary<string, string> loiKhiLuu = null;
            try
            {
                CanhBaoLienHeException xacNhan = null;
                while (LoiQuyen == null)
                {
                    try
                    {
                        if (hoSoBanDau == null)
                        {
                            await BenhNhanBLL.ThemAsync(hoSo, CancellationToken.None, xacNhan);
                        }
                        else
                        {
                            await BenhNhanBLL.SuaAsync(hoSoBanDau, hoSo, CancellationToken.None, xacNhan);
                        }

                        break;
                    }
                    catch (CanhBaoLienHeException canhBao)
                    {
                        if (LoiQuyen != null)
                        {
                            return;
                        }

                        if (MessageBox.Show(this, canhBao.Message + "\r\n\r\nBạn có muốn tiếp tục lưu?",
                            "Cảnh báo trùng liên hệ", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                            MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                        {
                            lblTrangThai.Text = "Chưa lưu hồ sơ.";
                            return;
                        }

                        xacNhan = canhBao;
                    }
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                MatQuyen(ex.Message);
                return;
            }
            catch (LoiBenhNhanException ex)
            {
                BaoLoi(ex.Message);
                loiKhiLuu = ex.LoiTheoTruong;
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
                    pnlTruong.Enabled = btnLuu.Enabled = btnHuy.Enabled = true;
                    if (loiKhiLuu != null)
                    {
                        HienThiLoi(loiKhiLuu);
                    }
                }
            }

            if (LoiQuyen == null)
            {
                DialogResult = DialogResult.OK;
            }
        }

        private void MatQuyen(string thongBao)
        {
            LoiQuyen = thongBao;
            pnlCuonTruong.Visible = btnLuu.Enabled = false;
            loiNhap.Clear();
            BaoLoi(thongBao);
            if (!dangLuu)
            {
                DialogResult = DialogResult.Abort;
            }
        }

        private void BaoLoi(string thongBao)
        {
            lblTrangThai.ForeColor = UITheme.Danger;
            lblTrangThai.Text = thongBao;
        }
    }
}
