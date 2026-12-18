using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using LEOCare.BLL;
using LEOCare.Models;
using LoiLich = LEOCare.BLL.LichLamViecBLL.LoiLichLamViecException;

namespace LEOCare.GUI
{
    public partial class FrmChiTietLichLamViec : Form
    {
        private readonly int? maCa;
        private readonly IEnumerable<BacSiChonLichDTO> bacSi;
        private readonly CancellationTokenSource vongDoi = new CancellationTokenSource();
        private LichLamViecHienThiDTO hoSo;
        private bool dangXoa;
        internal bool DaChinhSua { get; private set; }
        internal bool DaXoa { get; private set; }
        internal string LoiQuyen { get; private set; }

        public FrmChiTietLichLamViec() : this(null, Array.Empty<BacSiChonLichDTO>())
        {
        }

        internal FrmChiTietLichLamViec(int? maCa, IEnumerable<BacSiChonLichDTO> bacSi)
        {
            this.maCa = maCa;
            this.bacSi = bacSi;
            InitializeComponent();
            Disposed += (sender, e) =>
            {
                vongDoi.Cancel();
                vongDoi.Dispose();
            };
        }

        protected override async void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (maCa.HasValue && !IsDisposed)
            {
                await TaiAsync(vongDoi.Token);
            }
        }

        private bool ConHienThi(CancellationToken token) => !IsDisposed && !Disposing && !token.IsCancellationRequested;

        private static void DatGiaTri(Label nhan, string giaTri)
        {
            bool coGiaTri = !string.IsNullOrWhiteSpace(giaTri);
            nhan.Text = coGiaTri ? giaTri.Trim() : "Không có thông tin";
            nhan.ForeColor = coGiaTri ? UITheme.Text : UITheme.Muted;
        }

        private async Task TaiAsync(CancellationToken token)
        {
            hoSo = null;
            pnlCuon.Visible = btnSua.Enabled = btnXoa.Enabled = false;
            lblThongBao.ForeColor = UITheme.Muted;
            lblThongBao.Text = "Đang tải chi tiết ca làm việc…";
            try
            {
                var chiTiet = await LichLamViecBLL.TaiChiTietAsync(maCa.Value, token);
                if (!ConHienThi(token))
                {
                    return;
                }

                hoSo = chiTiet;
                DatGiaTri(lblMa, chiTiet.MaLichLamViec.ToString());
                DatGiaTri(lblBacSi, chiTiet.TenBacSi);
                DatGiaTri(lblChuyenKhoa, chiTiet.TenChuyenKhoa);
                DatGiaTri(lblTrangThaiBacSi, chiTiet.BacSiDangLamViec ? "Đang làm việc" : "Ngừng làm việc");
                DatGiaTri(lblNgay, GiaoDienLichLamViec.Ngay(chiTiet.NgayLam));
                DatGiaTri(lblBatDau, GiaoDienLichLamViec.Gio(chiTiet.GioBatDau));
                DatGiaTri(lblKetThuc, GiaoDienLichLamViec.Gio(chiTiet.GioKetThuc));
                bool quaKhu = chiTiet.NgayLam < LichLamViecBLL.HomNay;
                lblThongBao.Text = quaKhu ? "Ca thuộc ngày quá khứ, chỉ được xem." : string.Empty;
                pnlCuon.Visible = true;
                btnSua.Enabled = btnXoa.Enabled = !quaKhu;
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
            catch (LoiLich ex)
            {
                if (ConHienThi(token))
                {
                    lblThongBao.ForeColor = UITheme.Danger;
                    lblThongBao.Text = ex.Message;
                }
            }
        }

        private async void Sua_Click(object sender, EventArgs e)
        {
            if (hoSo == null || !btnSua.Enabled)
            {
                return;
            }

            CancellationToken token = vongDoi.Token;
            await TaiAsync(token);
            if (hoSo == null || !ConHienThi(token) || !btnSua.Enabled)
            {
                return;
            }

            using (var dialog = new FrmHoSoLichLamViec(hoSo, bacSi, hoSo.NgayLam, null))
            {
                DialogResult ketQua = dialog.ShowDialog(this);
                if (dialog.LoiQuyen != null)
                {
                    MatQuyen(dialog.LoiQuyen);
                    return;
                }

                if (ketQua != DialogResult.OK)
                {
                    return;
                }

                DaChinhSua = true;
            }

            if (ConHienThi(token))
            {
                await TaiAsync(token);
            }
        }

        private void MatQuyen(string thongBao)
        {
            LoiQuyen = thongBao;
            hoSo = null;
            pnlCuon.Visible = btnSua.Enabled = btnXoa.Enabled = false;
            DialogResult = DialogResult.Abort;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (dangXoa)
            {
                e.Cancel = true;
            }
        }

        private async void Xoa_Click(object sender, EventArgs e)
        {
            LichLamViecHienThiDTO banGoc = hoSo;
            if (dangXoa || banGoc == null || !btnXoa.Enabled || MessageBox.Show(this,
                $"Xóa ca của {banGoc.TenBacSi} ngày {GiaoDienLichLamViec.Ngay(banGoc.NgayLam)}?\r\n" +
                $"{GiaoDienLichLamViec.Gio(banGoc.GioBatDau)} – {GiaoDienLichLamViec.Gio(banGoc.GioKetThuc)} (mã ca {banGoc.MaLichLamViec})",
                "Xác nhận xóa ca", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            {
                return;
            }

            dangXoa = true;
            btnSua.Enabled = btnXoa.Enabled = btnDong.Enabled = false;
            lblThongBao.ForeColor = UITheme.Muted;
            lblThongBao.Text = "Đang xóa ca làm việc…";
            try
            {
                await LichLamViecBLL.XoaAsync(banGoc.Ca, CancellationToken.None);
                DaXoa = true;
            }
            catch (UnauthorizedAccessException ex)
            {
                MatQuyen(ex.Message);
            }
            catch (LoiLich ex)
            {
                lblThongBao.ForeColor = UITheme.Danger;
                lblThongBao.Text = ex.Message;
            }
            finally
            {
                dangXoa = false;
                if (LoiQuyen == null)
                {
                    btnDong.Enabled = true;
                    btnSua.Enabled = btnXoa.Enabled = !DaXoa && banGoc.NgayLam >= LichLamViecBLL.HomNay;
                }
            }

            if (DaXoa || LoiQuyen != null)
            {
                DialogResult = DaXoa ? DialogResult.OK : DialogResult.Abort;
            }
        }
    }
}
