using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using LEOCare.BLL;
using LEOCare.Models;
using LoiLich = LEOCare.BLL.LichLamViecBLL.LoiLichLamViecException;

namespace LEOCare.GUI
{
    public partial class FrmHoSoLichLamViec : Form
    {
        private readonly LichLamViecDTO banGoc;
        private bool dangLuu;
        internal string LoiQuyen { get; private set; }

        public FrmHoSoLichLamViec() : this(null, Array.Empty<BacSiChonLichDTO>(), DateTime.Today, null)
        {
        }

        internal FrmHoSoLichLamViec(LichLamViecHienThiDTO chiTiet, IEnumerable<BacSiChonLichDTO> bacSi,
            DateTime ngayMacDinh, int? maBacSiMacDinh)
        {
            banGoc = chiTiet?.Ca;
            InitializeComponent();
            foreach (BacSiChonLichDTO muc in bacSi.Where(b => b.DangLamViec || b.MaBacSi == banGoc?.MaBacSi))
            {
                cboBacSi.Items.Add(muc);
            }

            if (banGoc != null && !cboBacSi.Items.Cast<BacSiChonLichDTO>().Any(b => b.MaBacSi == banGoc.MaBacSi))
            {
                cboBacSi.Items.Add(new BacSiChonLichDTO
                {
                    MaBacSi = banGoc.MaBacSi, HoTen = chiTiet.TenBacSi, DangLamViec = chiTiet.BacSiDangLamViec
                });
            }

            int? ma = banGoc?.MaBacSi ?? maBacSiMacDinh;
            cboBacSi.SelectedItem = cboBacSi.Items.Cast<BacSiChonLichDTO>().FirstOrDefault(b => b.MaBacSi == ma);
            DateTime homNay = LichLamViecBLL.HomNay;
            txtNgay.Text = GiaoDienLichLamViec.Ngay(banGoc?.NgayLam ?? (ngayMacDinh.Date < homNay ? homNay : ngayMacDinh.Date));
            if (banGoc != null)
            {
                txtBatDau.Text = GiaoDienLichLamViec.Gio(banGoc.GioBatDau);
                txtKetThuc.Text = GiaoDienLichLamViec.Gio(banGoc.GioKetThuc);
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
                LichLamViecDTO ca = DocNhap(loi);
                foreach (var muc in LichLamViecBLL.KiemTraNhap(ca))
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
                lblThongBao.Text = "Đang lưu ca làm việc…";
                if (banGoc == null)
                {
                    await LichLamViecBLL.ThemAsync(ca, CancellationToken.None);
                }
                else
                {
                    await LichLamViecBLL.SuaAsync(banGoc, ca, CancellationToken.None);
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                LoiQuyen = ex.Message;
                bangTruong.Visible = false;
                loiNhap.Clear();
                return;
            }
            catch (LoiLich ex)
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

        private LichLamViecDTO DocNhap(Dictionary<string, string> loi)
        {
            if (!GiaoDienLichLamViec.DocNgay(txtNgay.Text, out DateTime ngay))
            {
                loi.Add(nameof(LichLamViecDTO.NgayLam), "Nhập ngày hợp lệ theo định dạng dd/MM/yyyy.");
            }

            const string loiGio = "Nhập giờ theo HH:mm, có thể thêm giây và tối đa 7 chữ số phần lẻ.";
            if (!GiaoDienLichLamViec.DocGio(txtBatDau.Text, out TimeSpan batDau))
            {
                loi.Add(nameof(LichLamViecDTO.GioBatDau), loiGio);
                batDau = TimeSpan.FromDays(1);
            }

            if (!GiaoDienLichLamViec.DocGio(txtKetThuc.Text, out TimeSpan ketThuc))
            {
                loi.Add(nameof(LichLamViecDTO.GioKetThuc), loiGio);
            }

            return new LichLamViecDTO
            {
                MaBacSi = (cboBacSi.SelectedItem as BacSiChonLichDTO)?.MaBacSi ?? 0,
                NgayLam = ngay, GioBatDau = batDau, GioKetThuc = ketThuc
            };
        }

        private void HienThiLoi(IReadOnlyDictionary<string, string> loi, string thongBao)
        {
            var cacTruong = new (string Ten, Control Truong)[]
            {
                (nameof(LichLamViecDTO.MaBacSi), cboBacSi), (nameof(LichLamViecDTO.NgayLam), txtNgay),
                (nameof(LichLamViecDTO.GioBatDau), txtBatDau), (nameof(LichLamViecDTO.GioKetThuc), txtKetThuc)
            };
            loiNhap.Clear();
            Control truongDau = null;
            foreach (var muc in cacTruong)
            {
                if (loi != null && loi.TryGetValue(muc.Ten, out string chu))
                {
                    loiNhap.SetError(muc.Truong, chu);
                    if (truongDau == null)
                    {
                        truongDau = muc.Truong;
                        thongBao = chu;
                    }
                }
            }

            lblThongBao.ForeColor = UITheme.Danger;
            lblThongBao.Text = thongBao;
            if (truongDau != null)
            {
                pnlCuon.ScrollControlIntoView(truongDau);
                if (truongDau is ModernTextField txt)
                {
                    txt.FocusInput();
                }
                else
                {
                    truongDau.Focus();
                }
            }
        }
    }
}
