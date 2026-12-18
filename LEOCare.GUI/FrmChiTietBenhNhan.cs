using System;
using System.Drawing;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using LEOCare.BLL;
using LEOCare.Models;
using LoiBenhNhanException = LEOCare.BLL.BenhNhanBLL.LoiBenhNhanException;

namespace LEOCare.GUI
{
    public partial class FrmChiTietBenhNhan : Form
    {
        private readonly int maBenhNhan;
        private readonly CancellationTokenSource vongDoi = new CancellationTokenSource();
        private BenhNhanDTO hoSo;
        private bool dangSapXep;

        public FrmChiTietBenhNhan()
        {
            InitializeComponent();
            BackColor = UITheme.Background;
            ForeColor = UITheme.Text;
            theTieuDe.BackColor = theCaNhan.BackColor = UITheme.Background;
            boCucTieuDe.BackColor = boCucCaNhan.BackColor = UITheme.Surface;
            iconHoSo.BackColor = iconCaNhan.BackColor = UITheme.Surface;
            foreach (Label nhan in new[]
            {
                lblMa, lblThongBao, nhanNgaySinh, nhanTuoi, nhanGioiTinh, nhanDienThoai,
                nhanEmail, nhanDiaChi
            })
            {
                nhan.ForeColor = UITheme.Muted;
            }

            lblNhomCaNhan.ForeColor = UITheme.Navy;
            foreach (Label giaTri in new[]
                     {
                         lblNgaySinh, lblTuoi, lblGioiTinh, lblDienThoai, lblEmail, lblDiaChi
                     })
            {
                giaTri.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            }

            Disposed += (sender, e) =>
            {
                vongDoi.Cancel();
                vongDoi.Dispose();
            };
        }

        internal FrmChiTietBenhNhan(int maBenhNhan) : this()
        {
            this.maBenhNhan = maBenhNhan;
        }

        internal bool DaChinhSua { get; private set; }
        internal string LoiQuyen { get; private set; }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            Rectangle vungLamViec = Screen.FromControl(Owner ?? this).WorkingArea;
            if (Height > vungLamViec.Height)
            {
                Height = vungLamViec.Height;
                Top = vungLamViec.Top;
            }
        }

        protected override async void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (!DesignMode)
            {
                await TaiHoSoAsync(vongDoi.Token);
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            vongDoi.Cancel();
            base.OnFormClosed(e);
        }

        protected override void OnDpiChanged(DpiChangedEventArgs e)
        {
            base.OnDpiChanged(e);
            if (IsHandleCreated)
            {
                BeginInvoke((MethodInvoker)SapXepNoiDung);
            }
        }

        private async Task TaiHoSoAsync(CancellationToken token)
        {
            hoSo = null;
            pnlThongTin.Visible = btnSua.Enabled = false;
            lblHoTen.Text = "Chi tiết hồ sơ bệnh nhân";
            lblMa.Text = string.Empty;
            lblThongBao.ForeColor = UITheme.Muted;
            lblThongBao.Text = "Đang tải chi tiết hồ sơ…";
            try
            {
                BenhNhanDTO duLieu = await BenhNhanBLL.TaiChiTietAsync(maBenhNhan, token);
                if (token.IsCancellationRequested || IsDisposed || Disposing)
                {
                    return;
                }

                if (duLieu == null)
                {
                    BaoLoi("Hồ sơ bệnh nhân không còn tồn tại.");
                    return;
                }

                hoSo = duLieu;
                DatThongTin(duLieu);
                lblThongBao.Text = string.Empty;
                btnSua.Enabled = true;
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
                // Hộp thoại đã đóng.
            }
            catch (UnauthorizedAccessException ex)
            {
                if (!token.IsCancellationRequested && !IsDisposed && !Disposing)
                {
                    MatQuyen(ex.Message);
                }
            }
            catch (LoiBenhNhanException ex)
            {
                if (!token.IsCancellationRequested && !IsDisposed && !Disposing)
                {
                    BaoLoi(ex.Message);
                }
            }
        }

        private void DatThongTin(BenhNhanDTO duLieu)
        {
            DateTime homNay = BenhNhanBLL.HomNay;
            string tuoi = duLieu.NgaySinh.HasValue && duLieu.NgaySinh.Value.Date <= homNay
                ? $"{ValidationHelper.TinhTuoi(duLieu.NgaySinh.Value, homNay)} tuổi" : null;
            lblHoTen.Text = string.IsNullOrWhiteSpace(duLieu.HoTen)
                ? "Chi tiết hồ sơ bệnh nhân"
                : duLieu.HoTen.Trim();
            lblMa.Text = $"Mã bệnh nhân: {duLieu.MaBenhNhan}";
            DatGiaTri(lblNgaySinh, duLieu.NgaySinh?.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture));
            DatGiaTri(lblTuoi, tuoi);
            DatGiaTri(lblGioiTinh, duLieu.GioiTinh);
            DatGiaTri(lblDienThoai, duLieu.SoDienThoai);
            DatGiaTri(lblEmail, duLieu.Email);
            DatGiaTri(lblDiaChi, duLieu.DiaChi);
            pnlThongTin.Visible = true;
            SapXepNoiDung();
        }

        private static void DatGiaTri(Label nhan, string giaTri)
        {
            bool coGiaTri = !string.IsNullOrWhiteSpace(giaTri);
            nhan.Text = coGiaTri ? giaTri.Trim() : "Không có thông tin";
            nhan.ForeColor = coGiaTri ? UITheme.Text : UITheme.Muted;
        }

        private void DanhSachThe_SizeChanged(object sender, EventArgs e)
        {
            SapXepNoiDung();
        }

        private void SapXepNoiDung()
        {
            if (hoSo == null || IsDisposed || Disposing || dangSapXep || !pnlThongTin.Visible)
            {
                return;
            }

            dangSapXep = true;
            try
            {
                // Đo lại nếu thanh cuộn dọc vừa thay đổi bề rộng khả dụng.
                for (int luot = 0; luot < 3; luot++)
                {
                    int rong = danhSachThe.ClientSize.Width;
                    int rongDiaChi = rong - theCaNhan.Padding.Horizontal - theCaNhan.Margin.Horizontal;
                    if (rongDiaChi <= 0)
                    {
                        return;
                    }

                    int caoDiaChi = Math.Max(UITheme.Scale(24, DeviceDpi),
                        lblDiaChi.GetPreferredSize(new Size(rongDiaChi, 0)).Height + UITheme.Scale(6, DeviceDpi));
                    boCucCaNhan.RowStyles[boCucCaNhan.GetRow(lblDiaChi)].Height = caoDiaChi;
                    int caoCaNhan = theCaNhan.Padding.Vertical + theCaNhan.Margin.Vertical;
                    foreach (RowStyle hang in boCucCaNhan.RowStyles)
                    {
                        caoCaNhan += (int)Math.Ceiling(hang.Height);
                    }

                    danhSachThe.RowStyles[0].Height = caoCaNhan;
                    danhSachThe.Height = caoCaNhan;
                    if (rong == danhSachThe.ClientSize.Width)
                    {
                        break;
                    }
                }
            }
            finally
            {
                dangSapXep = false;
            }
        }

        private async void Sua_Click(object sender, EventArgs e)
        {
            if (hoSo == null || !btnSua.Enabled)
            {
                return;
            }

            CancellationToken token = vongDoi.Token;
            // Đọc lại khi mở sửa để bản gốc không lấy từ màn hình chi tiết đã cũ.
            await TaiHoSoAsync(token);
            if (hoSo == null || token.IsCancellationRequested || IsDisposed || Disposing)
            {
                return;
            }

            using (var dialog = new FrmHoSoBenhNhan(hoSo))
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

            if (!token.IsCancellationRequested && !IsDisposed && !Disposing)
            {
                await TaiHoSoAsync(token);
            }
        }

        private void MatQuyen(string thongBao)
        {
            LoiQuyen = thongBao;
            hoSo = null;
            pnlThongTin.Visible = btnSua.Enabled = false;
            lblHoTen.Text = "Chi tiết hồ sơ bệnh nhân";
            lblMa.Text = string.Empty;
            BaoLoi(thongBao);
            DialogResult = DialogResult.Abort;
        }

        private void BaoLoi(string thongBao)
        {
            lblThongBao.ForeColor = UITheme.Danger;
            lblThongBao.Text = thongBao;
        }
    }
}
