using System;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using LEOCare.BLL;
using LEOCare.Models;
using LoiThuoc = LEOCare.BLL.ThuocBLL.LoiThuocException;

namespace LEOCare.GUI
{
    public partial class FrmChiTietThuoc : Form
    {
        private readonly int? maThuoc;
        private readonly CancellationTokenSource vongDoi = new CancellationTokenSource();
        private ThuocDTO hoSo;
        internal bool DaChinhSua { get; private set; }
        internal string LoiQuyen { get; private set; }

        public FrmChiTietThuoc() : this(null)
        {
        }

        internal FrmChiTietThuoc(int? maThuoc)
        {
            this.maThuoc = maThuoc;
            InitializeComponent();
            Disposed += (sender, e) =>
            {
                vongDoi.Cancel();
                vongDoi.Dispose();
            };
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            Rectangle vung = Screen.FromControl(Owner ?? this).WorkingArea;
            if (Height > vung.Height)
            {
                Height = vung.Height;
                Top = vung.Top;
            }
        }

        protected override async void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (maThuoc.HasValue)
            {
                await TaiHoSoAsync(vongDoi.Token);
            }
        }

        private bool ConHienThi(CancellationToken token) => !IsDisposed && !Disposing && !token.IsCancellationRequested;

        private async Task TaiHoSoAsync(CancellationToken token)
        {
            hoSo = null;
            pnlCuon.Visible = btnSua.Enabled = false;
            lblThongBao.ForeColor = UITheme.Muted;
            lblThongBao.Text = "Đang tải chi tiết thuốc…";
            try
            {
                ThuocDTO thuoc = await ThuocBLL.TaiChiTietAsync(maThuoc.Value, token);
                if (!ConHienThi(token))
                {
                    return;
                }

                hoSo = thuoc;
                DatGiaTri(lblMa, thuoc.MaThuoc.ToString(GiaoDienThuoc.TiengViet));
                DatGiaTri(lblTen, thuoc.TenThuoc);
                DatGiaTri(lblDonVi, thuoc.DonViTinh);
                DatGiaTri(lblGia, GiaoDienThuoc.GiaVnd(thuoc.Gia));
                DatGiaTri(lblSoLuong, thuoc.SoLuongTon.ToString("N0", GiaoDienThuoc.TiengViet));
                DatGiaTri(lblKinhDoanh, GiaoDienThuoc.NhanKinhDoanh(thuoc.TrangThai).Chu);
                var tonKho = GiaoDienThuoc.NhanTonKho(thuoc.TonKho);
                lblTonKho.Text = tonKho.Chu;
                lblTonKho.ForeColor = tonKho.MauChu;
                DatGiaTri(lblHoatChat, thuoc.HoatChat);
                DatGiaTri(lblHamLuong, thuoc.HamLuong);
                DatGiaTri(lblDangBaoChe, thuoc.DangBaoChe);
                DatGiaTri(lblNhaSanXuat, thuoc.NhaSanXuat);
                DatGiaTri(lblMoTa, thuoc.MoTa);
                lblThongBao.Text = string.Empty;
                pnlCuon.Visible = btnSua.Enabled = true;
                DatChieuRongVanBan();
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
            catch (LoiThuoc ex)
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
            await TaiHoSoAsync(token);
            if (hoSo == null || !ConHienThi(token))
            {
                return;
            }

            using (var dialog = new FrmHoSoThuoc(hoSo))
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
                await TaiHoSoAsync(token);
            }
        }

        private void MatQuyen(string thongBao)
        {
            LoiQuyen = thongBao;
            hoSo = null;
            pnlCuon.Visible = btnSua.Enabled = false;
            DialogResult = DialogResult.Abort;
        }

        private static void DatGiaTri(Label nhan, string giaTri)
        {
            bool coGiaTri = !string.IsNullOrWhiteSpace(giaTri);
            nhan.Text = coGiaTri ? giaTri.Trim() : "Không có thông tin";
            nhan.ForeColor = coGiaTri ? UITheme.Text : UITheme.Muted;
        }

        private void DatChieuRongVanBan()
        {
            if (lblMoTa == null || !pnlCuon.Visible || IsDisposed || Disposing)
            {
                return;
            }

            int rong = Math.Max(1, pnlCuon.ClientSize.Width - SystemInformation.VerticalScrollBarWidth -
                theThongTin.Padding.Horizontal - UITheme.Scale(152, DeviceDpi));
            foreach (Label nhan in cacGiaTri)
            {
                nhan.MaximumSize = new Size(rong, 0);
            }
        }
    }
}
