using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using LEOCare.BLL;
using LEOCare.Models;

namespace LEOCare.GUI
{
    public partial class UcDashboardAdmin : UserControl
    {
        private static readonly CultureInfo DinhDangVietNam = CultureInfo.GetCultureInfo("vi-VN");
        private CancellationTokenSource yeuCauHienTai;
        private bool daCoDuLieu;
        private bool theHaiCot;

        public UcDashboardAdmin()
        {
            InitializeComponent();
            DoubleBuffered = true;
            Disposed += (sender, e) => HuyTaiDuLieu();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            SapXepTheThongKe();
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            SapXepTheThongKe();
        }

        private void SapXepTheThongKe()
        {
            if (boCucThe == null || !IsHandleCreated || Disposing || DesignMode)
            {
                return;
            }

            bool haiCot = ClientSize.Width < UITheme.Scale(700, DeviceDpi);
            if (theHaiCot == haiCot)
            {
                return;
            }

            theHaiCot = haiCot;
            int soCot = haiCot ? 2 : 4;
            Control[] cacThe = { theBacSi, theBenhNhan, theLichHen, theLuotKham };
            boCucThe.SuspendLayout();
            try
            {
                boCucThe.Controls.Clear();
                boCucThe.ColumnCount = soCot;
                boCucThe.RowCount = haiCot ? 2 : 1;
                boCucThe.ColumnStyles.Clear();
                for (int i = 0; i < soCot; i++)
                {
                    boCucThe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / soCot));
                }

                for (int i = 0; i < cacThe.Length; i++)
                {
                    boCucThe.Controls.Add(cacThe[i], i % soCot, i / soCot);
                }
            }
            finally
            {
                boCucThe.ResumeLayout(true);
            }
        }

        internal void HuyTaiDuLieu()
        {
            yeuCauHienTai?.Cancel();
        }

        internal async Task TaiDuLieuAsync()
        {
            if (yeuCauHienTai != null || IsDisposed || Disposing)
            {
                return;
            }

            var yeuCau = new CancellationTokenSource();
            UserSession phien = TaiKhoanBLL.PhienHienTai;
            yeuCauHienTai = yeuCau;
            btnLamMoi.Enabled = false;
            chartLuotKham.Visible = daCoDuLieu && string.IsNullOrEmpty(lblTrangThaiBieuDo.Text);
            lblTrangThai.ForeColor = UITheme.Muted;
            lblTrangThai.Text = "Đang tải dữ liệu…";

            try
            {
                DashboardAdminDTO dashboard = await DashboardAdminBLL.TaiAsync(yeuCau.Token);
                if (CoTheCapNhat(yeuCau, phien))
                {
                    HienThiDuLieu(dashboard);
                }
            }
            catch (OperationCanceledException) when (yeuCau.IsCancellationRequested)
            {
                // Đã rời trang hoặc đóng form.
            }
            catch (DashboardAdminBLL.LoiTaiDashboardException)
            {
                if (CoTheCapNhat(yeuCau, phien))
                {
                    lblTrangThai.ForeColor = Color.FromArgb(155, 41, 63);
                    lblTrangThai.Text = daCoDuLieu
                        ? "Không thể làm mới từ nguồn dữ liệu. Đang hiển thị kết quả lần tải trước."
                        : "Không thể tải dữ liệu. Kiểm tra kết nối rồi bấm Làm mới.";
                }
            }
            catch (UnauthorizedAccessException)
            {
                if (CoTheCapNhat(yeuCau, phien))
                {
                    lblTrangThai.ForeColor = Color.FromArgb(155, 41, 63);
                    lblTrangThai.Text = "Phiên hiện tại không có quyền xem Dashboard.";
                }
            }
            finally
            {
                if (CoTheCapNhat(yeuCau, phien))
                {
                    btnLamMoi.Enabled = true;
                }

                yeuCauHienTai = null;
                yeuCau.Dispose();
            }
        }

        private bool CoTheCapNhat(CancellationTokenSource yeuCau, UserSession phien)
        {
            return !yeuCau.IsCancellationRequested && !IsDisposed && !Disposing &&
                ReferenceEquals(phien, TaiKhoanBLL.PhienHienTai);
        }

        private void HienThiDuLieu(DashboardAdminDTO dashboard)
        {
            theBacSi.ValueText = dashboard.TongBacSi.ToString("N0", DinhDangVietNam);
            theBenhNhan.ValueText = dashboard.TongBenhNhan.ToString("N0", DinhDangVietNam);
            theLichHen.ValueText = dashboard.SoLichHenHomNay.ToString("N0", DinhDangVietNam);
            theLuotKham.ValueText = dashboard.LuotKhamHomNay.ToString("N0", DinhDangVietNam);

            var diem = chartLuotKham.Series["LuotKham"].Points;
            diem.Clear();
            for (int i = 0; i < dashboard.LuotKhamBayNgay.Count; i++)
            {
                LuotKhamTheoNgayDTO muc = dashboard.LuotKhamBayNgay[i];
                string ngay = muc.Ngay.ToString("dd/MM", DinhDangVietNam);
                int viTri = diem.AddXY(i + 1, muc.SoLuot);
                diem[viTri].AxisLabel = ngay;
                diem[viTri].ToolTip = ngay + ": " + muc.SoLuot.ToString("N0", DinhDangVietNam) + " lượt khám";
                if (muc.Ngay == dashboard.HomNay)
                {
                    diem[viTri].Color = UITheme.Navy;
                }
            }

            long soLuotLonNhat = dashboard.LuotKhamBayNgay.Max(muc => muc.SoLuot);
            chartLuotKham.ChartAreas[0].AxisY.Maximum = soLuotLonNhat <= 5 ? 5 : double.NaN;
            chartLuotKham.ChartAreas[0].AxisY.Interval = soLuotLonNhat <= 5 ? 1 : 0;
            bool bieuDoTrong = soLuotLonNhat == 0;
            lblTrangThaiBieuDo.Text = bieuDoTrong ? "Chưa có lượt khám trong 7 ngày gần nhất." : string.Empty;
            pnlBieuDoTrong.Visible = bieuDoTrong;
            chartLuotKham.Visible = !bieuDoTrong;
            dgvLichHen.AutoGenerateColumns = false;
            dgvLichHen.DataSource = dashboard.LichHenHomNay;
            lblTrangThaiLichHen.Text = dashboard.SoLichHenHomNay == 0 ? "Không có lịch hẹn hôm nay." : string.Empty;
            lblTrangThaiLichHen.Visible = dashboard.SoLichHenHomNay == 0;
            lblTrangThai.Text = "Dữ liệu ngày " + dashboard.HomNay.ToString("dd/MM/yyyy", DinhDangVietNam) + " · Giờ Việt Nam";
            daCoDuLieu = true;
        }

        private void dgvLichHen_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colTrangThai.Index ||
                !(e.FormattedValue is string trangThai) || string.IsNullOrWhiteSpace(trangThai))
            {
                return;
            }

            int inset = UITheme.Scale(9, DeviceDpi);
            int height = Math.Min(UITheme.Scale(27, DeviceDpi), e.CellBounds.Height - 4);
            Font font = e.CellStyle.Font ?? dgvLichHen.Font;
            var flags = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix |
                TextFormatFlags.NoPadding | TextFormatFlags.PreserveGraphicsClipping;
            int width = Math.Min(e.CellBounds.Width - inset * 2,
                TextRenderer.MeasureText(e.Graphics, trangThai, font, new Size(int.MaxValue, int.MaxValue),
                    flags & ~TextFormatFlags.EndEllipsis).Width + inset * 2);
            if (height <= 0 || width <= 6)
            {
                return;
            }

            e.Paint(e.ClipBounds, e.PaintParts & ~DataGridViewPaintParts.ContentForeground);
            var bounds = new Rectangle(e.CellBounds.Left + inset, e.CellBounds.Top + (e.CellBounds.Height - height) / 2,
                width, height);
            var (nen, chu) = MauTrangThaiLichHen(trangThai);
            GraphicsState state = e.Graphics.Save();
            try
            {
                e.Graphics.SetClip(Rectangle.Intersect(e.CellBounds, e.ClipBounds), CombineMode.Intersect);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath shape = UITheme.RoundedRect(bounds, height / 2F))
                using (var brush = new SolidBrush(nen))
                {
                    e.Graphics.FillPath(brush, shape);
                }

                TextRenderer.DrawText(e.Graphics, trangThai, font, Rectangle.Inflate(bounds, -3, 0), chu, flags);
            }
            finally
            {
                e.Graphics.Restore(state);
            }

            e.Handled = true;
        }

        private static (Color Nen, Color Chu) MauTrangThaiLichHen(string trangThai)
        {
            switch (trangThai)
            {
                case TrangThaiLichHen.ChoXacNhan:
                    return (Color.FromArgb(255, 242, 212), Color.FromArgb(119, 74, 15));
                case TrangThaiLichHen.DaXacNhan:
                    return (Color.FromArgb(229, 239, 254), Color.FromArgb(35, 76, 143));
                case TrangThaiLichHen.HoanThanh:
                    return (UITheme.TealLight, UITheme.Teal);
                case TrangThaiLichHen.DaHuy:
                    return (Color.FromArgb(253, 230, 235), Color.FromArgb(155, 41, 63));
                default:
                    return (UITheme.Background, UITheme.Muted);
            }
        }

        private async void btnLamMoi_Click(object sender, EventArgs e)
        {
            await TaiDuLieuAsync();
        }
    }
}
