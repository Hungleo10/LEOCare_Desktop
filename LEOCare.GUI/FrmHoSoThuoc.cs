using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using LEOCare.BLL;
using LEOCare.Models;
using LoiThuoc = LEOCare.BLL.ThuocBLL.LoiThuocException;

namespace LEOCare.GUI
{
    public partial class FrmHoSoThuoc : Form
    {
        private readonly ThuocDTO banDau;
        private bool dangLuu;
        internal string LoiQuyen { get; private set; }

        public FrmHoSoThuoc() : this(null)
        {
        }

        internal FrmHoSoThuoc(ThuocDTO banDau)
        {
            this.banDau = banDau;
            InitializeComponent();
            cboTrangThai.SelectedIndex = banDau == null || banDau.TrangThai ? 0 : 1;
            txtSoLuong.Text = (banDau?.SoLuongTon ?? 0).ToString(GiaoDienThuoc.TiengViet);
            if (banDau != null)
            {
                txtTen.Text = banDau.TenThuoc;
                txtDonVi.Text = banDau.DonViTinh;
                txtGia.Text = banDau.Gia.ToString("0.##", GiaoDienThuoc.TiengViet);
                txtHoatChat.Text = banDau.HoatChat ?? string.Empty;
                txtHamLuong.Text = banDau.HamLuong ?? string.Empty;
                txtDangBaoChe.Text = banDau.DangBaoChe ?? string.Empty;
                txtNhaSanXuat.Text = banDau.NhaSanXuat ?? string.Empty;
                txtMoTa.Text = banDau.MoTa ?? string.Empty;
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            DatVungLamViec();
        }

        private void DatVungLamViec()
        {
            var vung = Screen.FromControl(Owner ?? this).WorkingArea;
            if (Height > vung.Height)
            {
                Height = vung.Height;
                Top = vung.Top;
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

            try
            {
                var loi = new Dictionary<string, string>();
                ThuocDTO thuoc = DocNhap(loi);
                foreach (var muc in ThuocBLL.KiemTraNhap(thuoc))
                {
                    if (!loi.ContainsKey(muc.Key))
                    {
                        loi.Add(muc.Key, muc.Value);
                    }
                }

                HienThiLoi(loi, string.Empty);
                if (loi.Count != 0)
                {
                    return;
                }

                dangLuu = true;
                bangTruong.Enabled = btnLuu.Enabled = btnHuy.Enabled = false;
                lblThongBao.ForeColor = UITheme.Muted;
                lblThongBao.Text = "Đang lưu thông tin thuốc…";
                if (banDau == null)
                {
                    await ThuocBLL.ThemAsync(thuoc, CancellationToken.None);
                }
                else
                {
                    await ThuocBLL.SuaAsync(banDau, thuoc, CancellationToken.None);
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                LoiQuyen = ex.Message;
                pnlCuon.Visible = false;
                loiNhap.Clear();
                return;
            }
            catch (LoiThuoc ex)
            {
                bangTruong.Enabled = true;
                HienThiLoi(ex.LoiTheoTruong, ex.Message);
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

            DialogResult = DialogResult.OK;
        }

        private ThuocDTO DocNhap(Dictionary<string, string> loi)
        {
            string chuGia = txtGia.Text.Trim();
            decimal gia = 0;
            if (!Regex.IsMatch(chuGia, @"\A-?[0-9]+(,[0-9]{1,2})?\z") ||
                !decimal.TryParse(chuGia, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                    GiaoDienThuoc.TiengViet, out gia))
            {
                loi.Add(nameof(ThuocDTO.Gia), "Nhập giá VNĐ không có dấu phân nhóm; dùng dấu phẩy và tối đa hai chữ số thập phân.");
            }

            if (!int.TryParse(txtSoLuong.Text.Trim(), NumberStyles.AllowLeadingSign,
                GiaoDienThuoc.TiengViet, out int soLuong))
            {
                loi.Add(nameof(ThuocDTO.SoLuongTon), "Số lượng tồn phải là số nguyên từ 0 đến 2.147.483.647.");
            }

            return new ThuocDTO
            {
                TenThuoc = txtTen.Text,
                DonViTinh = txtDonVi.Text,
                Gia = gia,
                SoLuongTon = soLuong,
                HoatChat = txtHoatChat.Text,
                HamLuong = txtHamLuong.Text,
                DangBaoChe = txtDangBaoChe.Text,
                NhaSanXuat = txtNhaSanXuat.Text,
                MoTa = txtMoTa.Text,
                TrangThai = cboTrangThai.SelectedIndex == 0
            };
        }

        private void HienThiLoi(IReadOnlyDictionary<string, string> loi, string thongBao)
        {
            var cacTruong = new (string Ten, ModernTextField ONhap)[]
            {
                (nameof(ThuocDTO.TenThuoc), txtTen), (nameof(ThuocDTO.DonViTinh), txtDonVi),
                (nameof(ThuocDTO.Gia), txtGia), (nameof(ThuocDTO.SoLuongTon), txtSoLuong),
                (nameof(ThuocDTO.HoatChat), txtHoatChat), (nameof(ThuocDTO.HamLuong), txtHamLuong),
                (nameof(ThuocDTO.DangBaoChe), txtDangBaoChe), (nameof(ThuocDTO.NhaSanXuat), txtNhaSanXuat),
                (nameof(ThuocDTO.MoTa), txtMoTa)
            };

            loiNhap.Clear();
            ModernTextField truongDau = null;
            foreach (var truong in cacTruong)
            {
                if (loi != null && loi.TryGetValue(truong.Ten, out string chu))
                {
                    loiNhap.SetError(truong.ONhap, chu);
                    if (truongDau == null)
                    {
                        truongDau = truong.ONhap;
                        thongBao = chu;
                    }
                }
            }

            lblThongBao.ForeColor = UITheme.Danger;
            lblThongBao.Text = thongBao;
            if (truongDau != null)
            {
                pnlCuon.ScrollControlIntoView(truongDau);
                truongDau.FocusInput();
            }
        }
    }
}
