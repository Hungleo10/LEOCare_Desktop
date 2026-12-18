using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using LEOCare.BLL;
using LEOCare.Models;
using LoiBacSiException = LEOCare.BLL.BacSiBLL.LoiBacSiException;
using LoiChuyenKhoaException = LEOCare.BLL.ChuyenKhoaBLL.LoiChuyenKhoaException;

namespace LEOCare.GUI
{
    public partial class FrmChiTietBacSi : Form
    {
        private readonly int maBacSi;
        private readonly CancellationTokenSource vongDoi = new CancellationTokenSource();
        private BacSiDTO hoSo;
        private bool dangSapXepNoiDung;

        public FrmChiTietBacSi()
        {
            InitializeComponent();
            BackColor = UITheme.Background;
            ForeColor = UITheme.Text;
            theTieuDe.BackColor = UITheme.Background;
            theCaNhan.BackColor = UITheme.Background;
            theChuyenMon.BackColor = UITheme.Background;
            theTaiKhoan.BackColor = UITheme.Background;
            boCucTieuDe.BackColor = UITheme.Surface;
            boCucCaNhan.BackColor = UITheme.Surface;
            boCucChuyenMon.BackColor = UITheme.Surface;
            boCucTaiKhoan.BackColor = UITheme.Surface;
            avatarBacSi.BackColor = UITheme.Surface;
            iconCaNhan.BackColor = UITheme.Surface;
            iconChuyenMon.BackColor = UITheme.Surface;
            iconTaiKhoan.BackColor = UITheme.Surface;
            vanBanDiaChi.BackColor = UITheme.Surface;
            vanBanGioiThieu.BackColor = UITheme.Surface;
            vanBanQuaTrinhCongTac.BackColor = UITheme.Surface;
            var nhanThongTin = new[]
            {
                nhanNgaySinh, nhanTuoi, nhanGioiTinh, nhanDienThoai, nhanEmail, lblDiaChi,
                nhanChuyenKhoa, nhanTrangThaiLamViec, nhanHocVi, nhanKinhNghiem, nhanGiayPhep,
                lblGioiThieu, lblQuaTrinhCongTac, nhanTaiKhoan, nhanTrangThaiTaiKhoan
            };
            foreach (Label nhan in nhanThongTin)
            {
                nhan.ForeColor = UITheme.Muted;
            }

            foreach (Label nhan in new[] { lblNhanCaNhan, lblNhanChuyenMon, lblNhanTaiKhoan })
            {
                nhan.ForeColor = UITheme.Navy;
            }

            foreach (Label giaTri in new[]
                     {
                         lblNgaySinh, lblTuoi, lblGioiTinh, lblDienThoai, lblEmail, lblChuyenKhoa,
                         lblHocVi, lblKinhNghiem, lblGiayPhep, lblTaiKhoan
                     })
            {
                giaTri.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            }

            foreach (VanBanHoSoBacSi vanBan in new[] { vanBanDiaChi, vanBanGioiThieu, vanBanQuaTrinhCongTac })
            {
                vanBan.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            }

            lblMa.ForeColor = UITheme.Muted;
            lblThongBao.ForeColor = UITheme.Muted;
            Disposed += (sender, e) =>
            {
                vongDoi.Cancel();
                vongDoi.Dispose();
            };
        }

        internal FrmChiTietBacSi(int maBacSi) : this()
        {
            this.maBacSi = maBacSi;
        }

        internal bool DaChinhSua { get; private set; }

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

        private bool CoTheHienThi(CancellationToken token)
        {
            return !token.IsCancellationRequested && !IsDisposed && !Disposing;
        }

        private async Task TaiHoSoAsync(CancellationToken token)
        {
            DatHoSo(null);
            lblThongBao.ForeColor = UITheme.Muted;
            lblThongBao.Text = "Đang tải chi tiết hồ sơ…";
            try
            {
                BacSiDTO duLieu = await BacSiBLL.TaiChiTietAsync(maBacSi, token);
                if (!CoTheHienThi(token))
                {
                    return;
                }

                if (duLieu == null)
                {
                    HienThiLoi("Hồ sơ bác sĩ không còn tồn tại.");
                    return;
                }

                DatHoSo(duLieu);
                if (!string.IsNullOrEmpty(duLieu.AnhDaiDien))
                {
                    Bitmap anh = await Task.Run(() => BacSiBLL.DocAnhDaiDien(duLieu.AnhDaiDien, 512), token);
                    if (!CoTheHienThi(token))
                    {
                        anh?.Dispose();
                        return;
                    }

                    avatarBacSi.DatAnh(anh);
                }

                lblThongBao.Text = string.Empty;
                btnSua.Enabled = true;
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
                // Hộp thoại đã đóng.
            }
            catch (Exception ex) when (ex is LoiBacSiException || ex is UnauthorizedAccessException)
            {
                if (CoTheHienThi(token))
                {
                    DatHoSo(null);
                    HienThiLoi(ex.Message);
                }
            }
        }

        private void DatHoSo(BacSiDTO duLieu)
        {
            hoSo = duLieu;
            btnSua.Enabled = false;
            avatarBacSi.DatAnh(null);
            lblHoTen.Text = duLieu == null || string.IsNullOrWhiteSpace(duLieu.HoTen)
                ? "Chi tiết hồ sơ bác sĩ"
                : duLieu.HoTen.Trim();
            lblMa.Text = duLieu == null ? string.Empty : $"Mã bác sĩ: {duLieu.MaBacSi}";
            if (duLieu == null)
            {
                pnlThongTin.Visible = false;
                return;
            }

            DateTime homNay = DateTime.UtcNow.AddHours(7).Date;
            string tuoi = duLieu.NgaySinh.HasValue && duLieu.NgaySinh.Value.Date <= homNay
                ? $"{ValidationHelper.TinhTuoi(duLieu.NgaySinh.Value, homNay)} tuổi" : null;
            DatGiaTri(lblNgaySinh, duLieu.NgaySinh?.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture));
            DatGiaTri(lblTuoi, tuoi);
            DatGiaTri(lblGioiTinh, duLieu.GioiTinh);
            DatGiaTri(lblDienThoai, duLieu.SoDienThoai);
            DatGiaTri(lblEmail, duLieu.Email);
            vanBanDiaChi.DatNoiDung(duLieu.DiaChi);
            DatGiaTri(lblChuyenKhoa, duLieu.TenChuyenKhoa);
            DatGiaTri(lblHocVi, duLieu.HocVi);
            DatGiaTri(lblKinhNghiem, duLieu.SoNamKinhNghiem.HasValue
                ? $"{duLieu.SoNamKinhNghiem.Value} năm" : null);
            DatGiaTri(lblGiayPhep, duLieu.SoGiayPhepHanhNghe);
            vanBanGioiThieu.DatNoiDung(duLieu.GioiThieu);
            vanBanQuaTrinhCongTac.DatNoiDung(duLieu.QuaTrinhCongTac, thuHienThiTimeline: true);
            pnlTrangThaiLamViec.AccessibleName = "Trạng thái làm việc: " +
                UITheme.NhanTrangThaiLamViec(duLieu.TrangThaiLamViec).Chu;
            DatGiaTri(lblTaiKhoan, duLieu.TenDangNhap);
            pnlTrangThaiTaiKhoan.AccessibleName = "Trạng thái tài khoản: " +
                UITheme.NhanTrangThaiBacSi(duLieu.TrangThaiLienKet).Chu;
            pnlThongTin.Visible = true;
            SapXepNoiDung();
            pnlTrangThaiLamViec.Invalidate();
            pnlTrangThaiTaiKhoan.Invalidate();
        }

        private static void DatGiaTri(Label nhan, string giaTri)
        {
            bool coGiaTri = !string.IsNullOrWhiteSpace(giaTri);
            nhan.Text = coGiaTri ? giaTri.Trim() : "Không có thông tin";
            nhan.ForeColor = coGiaTri ? UITheme.Text : UITheme.Muted;
        }

        private void danhSachThe_SizeChanged(object sender, EventArgs e)
        {
            SapXepNoiDung();
        }

        private void SapXepNoiDung()
        {
            if (IsDisposed || Disposing || hoSo == null || dangSapXepNoiDung ||
                !pnlThongTin.Visible || danhSachThe.ClientSize.Width <= 0)
            {
                return;
            }

            dangSapXepNoiDung = true;
            try
            {
                // Thanh cuộn dọc có thể xuất hiện sau lượt đo đầu và làm hẹp vùng văn bản.
                for (int luot = 0; luot < 3; luot++)
                {
                    int rong = danhSachThe.ClientSize.Width;
                    DatChieuCaoVanBan(theCaNhan, boCucCaNhan, vanBanDiaChi, rong);
                    DatChieuCaoVanBan(theChuyenMon, boCucChuyenMon, vanBanGioiThieu, rong);
                    DatChieuCaoVanBan(theChuyenMon, boCucChuyenMon, vanBanQuaTrinhCongTac, rong);

                    int caoCaNhan = ChieuCaoThe(theCaNhan, boCucCaNhan);
                    int caoChuyenMon = ChieuCaoThe(theChuyenMon, boCucChuyenMon);
                    danhSachThe.SuspendLayout();
                    danhSachThe.RowStyles[0].Height = caoCaNhan;
                    danhSachThe.RowStyles[1].Height = caoChuyenMon;
                    danhSachThe.Height = caoCaNhan + caoChuyenMon + (int)danhSachThe.RowStyles[2].Height;
                    danhSachThe.ResumeLayout(true);
                    if (rong == danhSachThe.ClientSize.Width)
                    {
                        break;
                    }
                }
            }
            finally
            {
                dangSapXepNoiDung = false;
            }
        }

        private static void DatChieuCaoVanBan(ModernSurface the, TableLayoutPanel boCucThe,
            VanBanHoSoBacSi vanBan, int rong)
        {
            int rongVanBan = rong - the.Margin.Horizontal - the.Padding.Horizontal - vanBan.Margin.Horizontal;
            boCucThe.RowStyles[boCucThe.GetRow(vanBan)].Height =
                vanBan.DoChieuCao(rongVanBan) + vanBan.Margin.Vertical;
        }

        private static int ChieuCaoThe(ModernSurface the, TableLayoutPanel boCucThe)
        {
            int cao = the.Margin.Vertical + the.Padding.Vertical;
            foreach (RowStyle hang in boCucThe.RowStyles)
            {
                cao += (int)Math.Ceiling(hang.Height);
            }

            return cao;
        }

        private void TrangThai_Paint(object sender, PaintEventArgs e)
        {
            if (hoSo == null)
            {
                return;
            }

            var panel = (Panel)sender;
            var (chu, nen, mauChu) = panel == pnlTrangThaiLamViec
                ? UITheme.NhanTrangThaiLamViec(hoSo.TrangThaiLamViec)
                : UITheme.NhanTrangThaiBacSi(hoSo.TrangThaiLienKet);
            int dem = UITheme.Scale(9, DeviceDpi);
            int cao = Math.Min(UITheme.Scale(28, DeviceDpi), panel.ClientSize.Height);
            int rong = Math.Min(TextRenderer.MeasureText(chu, Font).Width + 2 * dem, panel.ClientSize.Width);
            if (cao < 2 || rong <= 2 * dem)
            {
                return;
            }

            var bounds = new Rectangle(0, (panel.ClientSize.Height - cao) / 2, rong, cao);
            GraphicsState state = e.Graphics.Save();
            try
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath shape = UITheme.RoundedRect(bounds, cao / 2F))
                using (var brush = new SolidBrush(nen))
                {
                    e.Graphics.FillPath(brush, shape);
                }

                TextRenderer.DrawText(e.Graphics, chu, Font, Rectangle.Inflate(bounds, -dem, 0), mauChu,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
                    TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.PreserveGraphicsClipping);
            }
            finally
            {
                e.Graphics.Restore(state);
            }
        }

        private async void Sua_Click(object sender, EventArgs e)
        {
            if (hoSo == null || !btnSua.Enabled)
            {
                return;
            }

            CancellationToken token = vongDoi.Token;
            btnSua.Enabled = false;
            lblThongBao.ForeColor = UITheme.Muted;
            lblThongBao.Text = "Đang tải danh sách chuyên khoa…";
            try
            {
                List<ChuyenKhoaDTO> chuyenKhoa = await ChuyenKhoaBLL.TaiDanhSachAsync(string.Empty, token);
                if (!CoTheHienThi(token))
                {
                    return;
                }

                lblThongBao.Text = string.Empty;
                using (var dialog = new FrmHoSoBacSi(chuyenKhoa, hoSo))
                {
                    if (dialog.ShowDialog(this) != DialogResult.OK)
                    {
                        return;
                    }

                    DaChinhSua = true;
                }

                if (CoTheHienThi(token))
                {
                    await TaiHoSoAsync(token);
                }
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
                // Hộp thoại đã đóng.
            }
            catch (Exception ex) when (ex is LoiChuyenKhoaException || ex is UnauthorizedAccessException)
            {
                if (CoTheHienThi(token))
                {
                    HienThiLoi(ex.Message);
                }
            }
            finally
            {
                if (CoTheHienThi(token))
                {
                    btnSua.Enabled = hoSo != null;
                }
            }
        }

        private void HienThiLoi(string thongBao)
        {
            lblThongBao.ForeColor = UITheme.Danger;
            lblThongBao.Text = thongBao;
        }
    }

    [ToolboxItem(false)]
    public class VanBanHoSoBacSi : Control
    {
        private const string NamHoacNgay = @"(?:[0-9]{1,2}/){0,2}[0-9]{4}";
        private static readonly Regex DongThoiGian = new Regex(
            @"^\s*(?:[•-]\s+)?" + NamHoacNgay + @"(?:\s*[-–—]\s*(?:" + NamHoacNgay +
            @"|nay|hiện tại))?(?:\s*$|\s*[:：]\s*\S|\s+[-–—]\s+\S)",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        private const TextFormatFlags DinhDangVanBan = TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix |
            TextFormatFlags.TextBoxControl | TextFormatFlags.NoPadding;

        private string[] cacDong = Array.Empty<string>();
        private readonly List<int> cacMoc = new List<int>();
        private int[] viTriDong = Array.Empty<int>();
        private int rongDaDo;
        private int dpiDaDo;
        private Font fontDaDo;

        public VanBanHoSoBacSi()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.ResizeRedraw, true);
            AccessibleRole = AccessibleRole.StaticText;
            TabStop = false;
        }

        internal void DatNoiDung(string noiDung, bool thuHienThiTimeline = false)
        {
            bool coNoiDung = !string.IsNullOrWhiteSpace(noiDung);
            string vanBan = coNoiDung ? noiDung.Trim() : "Không có thông tin";
            ForeColor = coNoiDung ? UITheme.Text : UITheme.Muted;
            Text = vanBan;
            cacDong = vanBan.Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.None);
            cacMoc.Clear();
            if (thuHienThiTimeline)
            {
                TimCacMocThoiGian();
            }

            rongDaDo = 0;
            Invalidate();
        }

        private void TimCacMocThoiGian()
        {
            bool batDauDoan = true;
            for (int i = 0; i < cacDong.Length; i++)
            {
                string dong = cacDong[i];
                if (string.IsNullOrWhiteSpace(dong))
                {
                    batDauDoan = true;
                    continue;
                }

                if (DongThoiGian.IsMatch(dong))
                {
                    cacMoc.Add(i);
                }
                else if (batDauDoan)
                {
                    cacMoc.Clear();
                    return;
                }

                batDauDoan = false;
            }

            if (cacMoc.Count < 2)
            {
                cacMoc.Clear();
            }
        }

        private int LeTrangTri => cacMoc.Count == 0 ? 0 : UITheme.Scale(24, DeviceDpi);
        private int DemDoc => UITheme.Scale(4, DeviceDpi);

        internal int DoChieuCao(int rong)
        {
            int rongChu = Math.Max(1, rong - LeTrangTri);
            if (rongDaDo != rongChu || dpiDaDo != DeviceDpi || fontDaDo != Font)
            {
                using (Graphics graphics = CreateGraphics())
                {
                    var kichThuocDo = new Size(rongChu, int.MaxValue);
                    int caoDongTrong = TextRenderer.MeasureText(graphics, "A", Font, kichThuocDo, DinhDangVanBan).Height;
                    viTriDong = new int[cacDong.Length + 1];
                    viTriDong[0] = DemDoc;
                    for (int i = 0; i < cacDong.Length; i++)
                    {
                        int cao = cacDong[i].Length == 0
                            ? caoDongTrong
                            : TextRenderer.MeasureText(graphics, cacDong[i], Font, kichThuocDo, DinhDangVanBan).Height;
                        viTriDong[i + 1] = viTriDong[i] + Math.Max(caoDongTrong, cao);
                    }
                }

                rongDaDo = rongChu;
                dpiDaDo = DeviceDpi;
                fontDaDo = Font;
            }

            return viTriDong[viTriDong.Length - 1] + DemDoc;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            int rongChu = ClientSize.Width - LeTrangTri;
            if (cacDong.Length == 0 || rongChu <= 0)
            {
                return;
            }

            DoChieuCao(ClientSize.Width);
            if (cacMoc.Count > 0)
            {
                VeTimeline(e.Graphics);
            }

            for (int i = 0; i < cacDong.Length && viTriDong[i] < e.ClipRectangle.Bottom; i++)
            {
                if (cacDong[i].Length > 0 && viTriDong[i + 1] > e.ClipRectangle.Top)
                {
                    var vung = new Rectangle(LeTrangTri, viTriDong[i], rongChu, viTriDong[i + 1] - viTriDong[i]);
                    TextRenderer.DrawText(e.Graphics, cacDong[i], Font, vung, ForeColor, DinhDangVanBan);
                }
            }
        }

        private void VeTimeline(Graphics graphics)
        {
            int x = UITheme.Scale(8, DeviceDpi);
            int banKinh = Math.Max(2, UITheme.Scale(3, DeviceDpi));
            int leMoc = (int)Math.Ceiling(Font.GetHeight(graphics) / 2);
            GraphicsState state = graphics.Save();
            try
            {
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var duong = new Pen(UITheme.Teal, UITheme.Scale(1, DeviceDpi)))
                using (var cham = new SolidBrush(UITheme.Teal))
                {
                    graphics.DrawLine(duong, x, viTriDong[cacMoc[0]] + leMoc,
                        x, viTriDong[cacMoc[cacMoc.Count - 1]] + leMoc);
                    foreach (int moc in cacMoc)
                    {
                        graphics.FillEllipse(cham, x - banKinh, viTriDong[moc] + leMoc - banKinh,
                            2 * banKinh, 2 * banKinh);
                    }
                }
            }
            finally
            {
                graphics.Restore(state);
            }
        }

    }
}
