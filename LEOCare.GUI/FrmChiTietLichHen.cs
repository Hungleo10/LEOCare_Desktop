using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using LEOCare.BLL;
using LEOCare.Models;
using LoiLichHen = LEOCare.BLL.LichHenBLL.LoiLichHenException;

namespace LEOCare.GUI
{
    public partial class FrmChiTietLichHen : Form
    {
        private readonly int maLichHen;
        private readonly IReadOnlyList<BacSiChonLichHenDTO> bacSi;
        private readonly IReadOnlyList<BenhNhanChonLichHenDTO> benhNhan;
        private readonly CancellationTokenSource vongDoi = new CancellationTokenSource();
        private LichHenHienThiDTO hoSo;
        internal bool DaChinhSua { get; private set; }
        internal string LoiQuyen { get; private set; }

        public FrmChiTietLichHen()
            : this(0, Array.Empty<BacSiChonLichHenDTO>(), Array.Empty<BenhNhanChonLichHenDTO>())
        {
        }

        internal FrmChiTietLichHen(int maLichHen, IReadOnlyList<BacSiChonLichHenDTO> bacSi,
            IReadOnlyList<BenhNhanChonLichHenDTO> benhNhan)
        {
            this.maLichHen = maLichHen;
            this.bacSi = bacSi ?? Array.Empty<BacSiChonLichHenDTO>();
            this.benhNhan = benhNhan ?? Array.Empty<BenhNhanChonLichHenDTO>();
            InitializeComponent();
            bool daDonDep = false;
            Disposed += (sender, e) =>
            {
                if (daDonDep)
                {
                    return;
                }

                daDonDep = true;
                vongDoi.Cancel();
                vongDoi.Dispose();
            };
        }

        protected override async void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (maLichHen > 0 && !IsDisposed)
            {
                await TaiAsync(vongDoi.Token);
            }
        }

        private bool ConHienThi(CancellationToken token)
        {
            return !IsDisposed && !Disposing && !token.IsCancellationRequested;
        }

        private async Task TaiAsync(CancellationToken token)
        {
            hoSo = null;
            pnlCuon.Visible = btnSua.Enabled = false;
            lblThongBao.ForeColor = UITheme.Muted;
            lblThongBao.Text = "Đang tải chi tiết lịch hẹn…";
            try
            {
                LichHenHienThiDTO chiTiet = await LichHenBLL.TaiChiTietAsync(maLichHen, token);
                if (!ConHienThi(token))
                {
                    return;
                }

                hoSo = chiTiet;
                DatThongTin(chiTiet);
                bool ketThuc = LichHenBLL.LaTrangThaiKetThuc(chiTiet.TrangThai);
                bool hieuLuc = LichHenBLL.LaTrangThaiHieuLuc(chiTiet.TrangThai);
                bool quaGio = LichHenBLL.KhungGioDaKetThuc(chiTiet.NgayKham, chiTiet.GioKham, LichHenBLL.BayGio);
                lblThongBao.ForeColor = UITheme.Muted;
                lblThongBao.Text = ketThuc ? "Lịch hẹn đã ở trạng thái kết thúc, không thể sửa nội dung."
                    : !hieuLuc ? "Trạng thái lịch hẹn hiện tại không hợp lệ."
                    : quaGio ? "Lịch hẹn đã kết thúc, không thể sửa nội dung." : string.Empty;
                pnlCuon.Visible = true;
                btnSua.Enabled = CoTheSua(chiTiet);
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
            catch (LoiLichHen ex)
            {
                if (ConHienThi(token))
                {
                    lblThongBao.ForeColor = UITheme.Danger;
                    lblThongBao.Text = ex.Message;
                }
            }
        }

        private void DatThongTin(LichHenHienThiDTO chiTiet)
        {
            LichHenDTO ca = chiTiet.Ca;
            DatGiaTri(lblMa, ca.MaLichHen.ToString(CultureInfo.InvariantCulture));
            var nhan = GiaoDienLichHen.NhanTrangThai(ca.TrangThai);
            pnlTrangThai.Width = TextRenderer.MeasureText(nhan.Chu, pnlTrangThai.Font).Width +
                2 * UITheme.Scale(9, DeviceDpi);
            pnlTrangThai.AccessibleName = "Trạng thái: " + nhan.Chu;
            pnlTrangThai.Invalidate();
            DatGiaTri(lblBenhNhan, NoiMotDong(chiTiet.TenBenhNhan, chiTiet.SoDienThoaiBenhNhan));
            DatGiaTri(lblBacSi, chiTiet.TenBacSi);
            DatGiaTri(lblChuyenKhoa, chiTiet.TenChuyenKhoa);
            DatGiaTri(lblNgayKham, GiaoDienLichLamViec.Ngay(ca.NgayKham));
            DatGiaTri(lblGioKham, GiaoDienLichLamViec.Gio(ca.GioKham));
            DatGiaTri(lblLyDoKham, ca.LyDoKham);
            DatGiaTri(lblGhiChu, ca.GhiChu);
            DatGiaTri(lblNgayTao, ca.NgayTao.HasValue
                ? ca.NgayTao.Value.AddHours(7).ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture)
                : null);
        }

        private void TrangThai_Paint(object sender, PaintEventArgs e)
        {
            if (hoSo != null)
            {
                GiaoDienLichHen.VeNhan(e.Graphics, pnlTrangThai.ClientRectangle, pnlTrangThai.ClientRectangle,
                    pnlTrangThai.Font, DeviceDpi, GiaoDienLichHen.NhanTrangThai(hoSo.TrangThai), canLe: false);
            }
        }

        private static void DatGiaTri(Label nhan, string giaTri)
        {
            bool coGiaTri = !string.IsNullOrWhiteSpace(giaTri);
            nhan.Text = coGiaTri ? giaTri.Trim() : "Không có thông tin";
            nhan.ForeColor = coGiaTri ? UITheme.Text : UITheme.Muted;
        }

        private static string NoiMotDong(string chinh, string phu)
        {
            bool coChinh = !string.IsNullOrWhiteSpace(chinh);
            bool coPhu = !string.IsNullOrWhiteSpace(phu);
            if (coChinh && coPhu)
            {
                return chinh.Trim() + " - " + phu.Trim();
            }

            return coChinh ? chinh.Trim() : (coPhu ? phu.Trim() : null);
        }

        private static bool CoTheSua(LichHenHienThiDTO chiTiet)
        {
            return chiTiet != null && !LichHenBLL.LaTrangThaiKetThuc(chiTiet.TrangThai) &&
                LichHenBLL.LaTrangThaiHieuLuc(chiTiet.TrangThai) &&
                !LichHenBLL.KhungGioDaKetThuc(chiTiet.NgayKham, chiTiet.GioKham, LichHenBLL.BayGio);
        }

        private async void Sua_Click(object sender, EventArgs e)
        {
            if (hoSo == null || !btnSua.Enabled)
            {
                return;
            }

            CancellationToken token = vongDoi.Token;
            // Đọc lại trước khi mở sửa để bản gốc dùng cho kiểm tra đồng thời luôn là dữ liệu mới nhất.
            await TaiAsync(token);
            if (hoSo == null || !ConHienThi(token) || !btnSua.Enabled)
            {
                return;
            }

            using (var dialog = new FrmHoSoLichHen(bacSi, benhNhan, hoSo))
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
            pnlCuon.Visible = btnSua.Enabled = false;
            DialogResult = DialogResult.Abort;
        }
    }
}
