using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using LEOCare.BLL;
using LEOCare.Models;
using LoiBuoiKham = LEOCare.BLL.QuanLyBuoiKhamBLL.LoiQuanLyBuoiKhamException;

namespace LEOCare.GUI
{
    public partial class UcQuanLyBuoiKham : UserControl
    {
        private static readonly CultureInfo DinhDangVietNam = CultureInfo.GetCultureInfo("vi-VN");
        private readonly CancellationTokenSource vongDoi = new CancellationTokenSource();
        private readonly UserSession phienBanDau;
        private readonly ToolTip goiY = new ToolTip();
        private readonly int? maLichHenCanBatDau;
        private BoLoc boLocDaApDung = new BoLoc { TuKhoa = string.Empty };
        private DieuHuongBuoiKhamBacSiDTO dieuHuongHienTai;
        private DanhSachBuoiKhamBacSiDTO duLieuHienTai;
        private TrangThaiQuanLyBuoiKham trangThaiKhoiPhuc;
        private bool dangBan;
        private bool daMatQuyen;
        private bool coKetQua;
        private bool dangSapXep;
        private int dongHover = -1;
        private string loiLanTaiGanNhat;

        internal event Action<BacSiLichKhamDTO> DaXacMinhBacSi;
        internal event Action<int> YeuCauKeDonThuoc;
        internal event Action DuLieuDaThayDoi;

        internal sealed class TrangThaiQuanLyBuoiKham
        {
            public string TuKhoa { get; set; }
            public DateTime? NgayKham { get; set; }
            public string TrangThai { get; set; }
            public string ChuTuKhoa { get; set; }
            public string ChuNgay { get; set; }
            public int ChiSoTrangThai { get; set; }
            public int? MaLichHenDongDau { get; set; }
            public int? MaLichHenDangChon { get; set; }
            public int DongDau { get; set; } = -1;
            public int? MaLichHenCanBatDau { get; set; }
            public DanhSachBuoiKhamBacSiDTO DuLieu { get; set; }
            public DieuHuongBuoiKhamBacSiDTO DieuHuong { get; set; }
            public bool CoDieuHuongLoi { get; set; }
            public string ThongBaoDieuHuongLoi { get; set; }
            public bool CanTaiLai { get; set; }
        }

        public UcQuanLyBuoiKham()
            : this((int?)null, null)
        {
        }

        internal UcQuanLyBuoiKham(int maLichHenCanBatDau)
            : this((int?)maLichHenCanBatDau, null)
        {
        }

        internal UcQuanLyBuoiKham(TrangThaiQuanLyBuoiKham trangThai)
            : this(null, trangThai)
        {
        }

        private UcQuanLyBuoiKham(int? maLichHenCanBatDau, TrangThaiQuanLyBuoiKham trangThai)
        {
            this.maLichHenCanBatDau = maLichHenCanBatDau ??
                (trangThai == null ? (int?)null : trangThai.MaLichHenCanBatDau);
            phienBanDau = TaiKhoanBLL.PhienHienTai;
            InitializeComponent();
            theDieuHuong.Visible = false;
            txtTuKhoa.MaxLength = QuanLyBuoiKhamBLL.DoDaiTenBenhNhan;
            cboTrangThai.Items.Add("Tất cả trạng thái");
            foreach (string trangThaiItem in QuanLyBuoiKhamBLL.TrangThaiBuoiKham)
            {
                cboTrangThai.Items.Add(trangThaiItem);
            }

            lblTrangThai.ForeColor = UITheme.Muted;
            lblTrangThaiThe.ForeColor = UITheme.Muted;
            lblBacSi.ForeColor = UITheme.Muted;
            lblRong.ForeColor = UITheme.Muted;
            lblRong.AutoEllipsis = true;
            if (trangThai != null)
            {
                boLocDaApDung = new BoLoc
                {
                    TuKhoa = (trangThai.TuKhoa ?? string.Empty).Trim(),
                    NgayKham = trangThai.NgayKham,
                    TrangThai = trangThai.TrangThai
                };
                DatBoLoc(boLocDaApDung);
                txtTuKhoa.Text = trangThai.ChuTuKhoa ?? boLocDaApDung.TuKhoa;
                txtNgay.Text = trangThai.ChuNgay ??
                    (trangThai.NgayKham.HasValue ? GiaoDienLichLamViec.Ngay(trangThai.NgayKham.Value) : string.Empty);
                if (trangThai.ChiSoTrangThai >= 0 && trangThai.ChiSoTrangThai < cboTrangThai.Items.Count)
                {
                    cboTrangThai.SelectedIndex = trangThai.ChiSoTrangThai;
                }

                trangThaiKhoiPhuc = trangThai;
            }
            else
            {
                DatBoLoc(boLocDaApDung);
            }

            HienDangTaiTatCa();
            CapNhatNut();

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
                goiY.Dispose();
            };
        }

        private bool ConHienThi => !IsDisposed && !Disposing;

        internal Task TaiLanDauAsync() => ChayAsync(async token =>
        {
            TrangThaiQuanLyBuoiKham trangThai = trangThaiKhoiPhuc;
            trangThaiKhoiPhuc = null;
            if (trangThai != null && !trangThai.CanTaiLai && trangThai.DuLieu != null)
            {
                KiemTraPhien();
                HienThiDuLieu(trangThai.DuLieu, boLocDaApDung);
                if (maLichHenCanBatDau.HasValue)
                {
                    if (trangThai.CoDieuHuongLoi)
                    {
                        dieuHuongHienTai = null;
                        HienDieuHuongLoi(trangThai.ThongBaoDieuHuongLoi ??
                            "Không tìm thấy lịch hẹn hoặc lịch hẹn không thuộc bác sĩ đang đăng nhập.");
                    }
                    else if (trangThai.DieuHuong != null)
                    {
                        dieuHuongHienTai = trangThai.DieuHuong;
                        HienThiDieuHuong();
                    }
                    else
                    {
                        await CapNhatDieuHuongAsync(token);
                    }
                }

                if (!ConHienThi || daMatQuyen || token.IsCancellationRequested)
                {
                    return;
                }

                KhoiPhucViTriDanhSach(trangThai);
                return;
            }

            await TaiAsync(boLocDaApDung, token);
            if (maLichHenCanBatDau.HasValue && ConHienThi && !daMatQuyen && !token.IsCancellationRequested)
            {
                await CapNhatDieuHuongAsync(token);
            }

            if (trangThai != null && ConHienThi && !daMatQuyen && !token.IsCancellationRequested)
            {
                KhoiPhucViTriDanhSach(trangThai);
            }
        });

        internal TrangThaiQuanLyBuoiKham LayTrangThai()
        {
            bool coLoiDieuHuong = maLichHenCanBatDau.HasValue && dieuHuongHienTai == null &&
                theDieuHuong != null && theDieuHuong.Visible;
            var trangThai = new TrangThaiQuanLyBuoiKham
            {
                TuKhoa = boLocDaApDung.TuKhoa,
                NgayKham = boLocDaApDung.NgayKham,
                TrangThai = boLocDaApDung.TrangThai,
                ChuTuKhoa = txtTuKhoa.Text,
                ChuNgay = txtNgay.Text,
                ChiSoTrangThai = cboTrangThai.SelectedIndex,
                MaLichHenCanBatDau = maLichHenCanBatDau,
                DuLieu = duLieuHienTai,
                DieuHuong = dieuHuongHienTai,
                CoDieuHuongLoi = coLoiDieuHuong,
                ThongBaoDieuHuongLoi = coLoiDieuHuong ? lblDieuHuong.Text : null
            };
            if (bangBuoiKham != null)
            {
                try
                {
                    if (bangBuoiKham.Rows.Count > 0)
                    {
                        int dongDau = bangBuoiKham.FirstDisplayedScrollingRowIndex;
                        if (dongDau >= 0 && dongDau < bangBuoiKham.Rows.Count)
                        {
                            trangThai.DongDau = dongDau;
                            if (bangBuoiKham.Rows[dongDau].DataBoundItem is BuoiKhamBacSiDTO mucDau)
                            {
                                trangThai.MaLichHenDongDau = mucDau.MaLichHen;
                            }
                        }

                        if (bangBuoiKham.CurrentRow != null &&
                            bangBuoiKham.CurrentRow.DataBoundItem is BuoiKhamBacSiDTO mucChon)
                        {
                            trangThai.MaLichHenDangChon = mucChon.MaLichHen;
                        }
                    }
                }
                catch (InvalidOperationException)
                {
                    // Lưới chưa sẵn sàng.
                }
                catch (ArgumentOutOfRangeException)
                {
                    // Lưới chưa sẵn sàng.
                }
            }

            return trangThai;
        }

        private int? TimDongTheoMaLichHen(int? maLichHen)
        {
            if (!maLichHen.HasValue || bangBuoiKham == null)
            {
                return null;
            }

            foreach (DataGridViewRow dong in bangBuoiKham.Rows)
            {
                if (dong.DataBoundItem is BuoiKhamBacSiDTO muc && muc.MaLichHen == maLichHen.Value)
                {
                    return dong.Index;
                }
            }

            return null;
        }

        private void KhoiPhucViTriDanhSach(TrangThaiQuanLyBuoiKham trangThai)
        {
            if (trangThai == null || bangBuoiKham == null || !bangBuoiKham.Visible ||
                bangBuoiKham.Rows.Count == 0)
            {
                return;
            }

            try
            {
                int? dongDau = TimDongTheoMaLichHen(trangThai.MaLichHenDongDau)
                    ?? TimDongTheoMaLichHen(trangThai.MaLichHenDangChon);
                int? dongChon = TimDongTheoMaLichHen(trangThai.MaLichHenDangChon);
                if (!dongDau.HasValue && trangThai.DongDau >= 0)
                {
                    dongDau = Math.Max(0, Math.Min(trangThai.DongDau, bangBuoiKham.Rows.Count - 1));
                }

                if (dongChon.HasValue)
                {
                    DataGridViewRow dong = bangBuoiKham.Rows[dongChon.Value];
                    bangBuoiKham.ClearSelection();
                    if (colNgay != null && colNgay.Index >= 0)
                    {
                        bangBuoiKham.CurrentCell = dong.Cells[colNgay.Index];
                    }

                    dong.Selected = true;
                }

                if (dongDau.HasValue && dongDau.Value >= 0 && dongDau.Value < bangBuoiKham.Rows.Count)
                {
                    bangBuoiKham.FirstDisplayedScrollingRowIndex = dongDau.Value;
                }
            }
            catch (InvalidOperationException)
            {
                // Bỏ qua nếu lưới chưa sẵn sàng.
            }
            catch (ArgumentOutOfRangeException)
            {
                // Bỏ qua nếu vị trí cũ không còn hợp lệ.
            }
        }

        internal void HuyTaiDuLieu()
        {
            if (ConHienThi)
            {
                vongDoi.Cancel();
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            DatKichThuoc();
        }

        protected override void OnDpiChangedAfterParent(EventArgs e)
        {
            base.OnDpiChangedAfterParent(e);
            DatKichThuoc();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            DatKichThuoc();
        }

        private void DatKichThuoc()
        {
            if (bangBuoiKham == null)
            {
                return;
            }

            int dpi = DeviceDpi;
            foreach (ModernButton nut in new[] { btnTim, btnLamMoi, btnDieuHuongChinh })
            {
                GiaoDienLichLamViec.DatRongNut(nut, dpi);
            }

            int gap = UITheme.Scale(14, dpi);
            foreach (Label nhan in new[] { lblLocTuKhoa, lblLocNgay, lblLocTrangThai })
            {
                nhan.Margin = new Padding(0, 0, gap, UITheme.Scale(2, dpi));
            }

            txtTuKhoa.Margin = txtNgay.Margin = new Padding(0, 0, gap, 0);
            cboTrangThai.Margin = new Padding(0, UITheme.Scale(2, dpi), gap, 0);
            thanhLoc.Margin = new Padding(0, UITheme.Scale(2, dpi), 0, 0);
            khungLoc.Padding = new Padding(UITheme.Scale(14, dpi), UITheme.Scale(8, dpi), UITheme.Scale(14, dpi),
                UITheme.Scale(8, dpi));
            bangLoc.RowStyles[0].Height = UITheme.Scale(18, dpi);
            bangLoc.RowStyles[1].Height = UITheme.Scale(40, dpi);

            var padding = new Padding(UITheme.Scale(10, dpi), 0, UITheme.Scale(6, dpi), 0);
            bangBuoiKham.DefaultCellStyle.Padding = bangBuoiKham.ColumnHeadersDefaultCellStyle.Padding = padding;
            bangBuoiKham.RowTemplate.Height = UITheme.Scale(54, dpi);
            foreach (DataGridViewRow dong in bangBuoiKham.Rows)
            {
                dong.Height = bangBuoiKham.RowTemplate.Height;
            }

            Font fontDau = bangBuoiKham.ColumnHeadersDefaultCellStyle.Font ?? bangBuoiKham.Font;
            foreach (DataGridViewColumn cot in bangBuoiKham.Columns)
            {
                cot.MinimumWidth = TextRenderer.MeasureText(cot.HeaderText, fontDau).Width + UITheme.Scale(26, dpi);
            }

            colNgay.MinimumWidth = Math.Max(colNgay.MinimumWidth, UITheme.Scale(96, dpi));
            colGio.MinimumWidth = Math.Max(colGio.MinimumWidth, UITheme.Scale(66, dpi));
            colBenhNhan.MinimumWidth = Math.Max(colBenhNhan.MinimumWidth, UITheme.Scale(160, dpi));
            colLyDo.MinimumWidth = Math.Max(colLyDo.MinimumWidth, UITheme.Scale(150, dpi));
            colTrangThai.MinimumWidth = Math.Max(colTrangThai.MinimumWidth,
                RongNhan(new[] { TrangThaiLichHen.DaXacNhan, TrangThaiLichHen.HoanThanh }, dpi));
            foreach (DataGridViewColumn cot in new DataGridViewColumn[] { colNgay, colGio, colTrangThai })
            {
                cot.Width = cot.MinimumWidth;
            }

            int rongThaoTac = Math.Max(UITheme.Scale(124, dpi),
                TextRenderer.MeasureText("Bắt đầu khám", bangBuoiKham.Font).Width + UITheme.Scale(32, dpi));
            colThaoTac.Width = Math.Max(colThaoTac.MinimumWidth, rongThaoTac);
            colThaoTac.MinimumWidth = colThaoTac.Width;
            SapXepTrang();
        }

        private int RongNhan(IEnumerable<string> nhan, int dpi)
        {
            int rong = 0;
            foreach (string chu in nhan)
            {
                rong = Math.Max(rong, TextRenderer.MeasureText(GiaoDienLichKham.NhanTrangThai(chu).Chu,
                    bangBuoiKham.Font).Width);
            }

            return rong + UITheme.Scale(40, dpi);
        }

        private void SapXepTrang()
        {
            if (!ConHienThi || dangSapXep || pnlTrang == null || boCuc == null || bangBuoiKham == null ||
                khuThe == null || theDieuHuong == null || theNoiDung == null)
            {
                return;
            }

            dangSapXep = true;
            try
            {
                int dpi = DeviceDpi;
                noiDung.RowStyles[0].Height = UITheme.Scale(36, dpi);
                int caoKhungLoc = khungLoc.Padding.Vertical + (int)bangLoc.RowStyles[0].Height +
                    (int)bangLoc.RowStyles[1].Height;
                noiDung.RowStyles[1].Height = caoKhungLoc + khungLoc.Margin.Bottom;
                noiDung.RowStyles[2].Height = UITheme.Scale(26, dpi);
                int caoKhuThe = Math.Max(khuThe.PreferredSize.Height, UITheme.Scale(24, dpi));
                boCuc.RowStyles[0].Height = caoKhuThe + khuThe.Margin.Vertical;
                int caoDieuHuong = UITheme.Scale(52, dpi);
                boCuc.RowStyles[1].Height = theDieuHuong.Visible
                    ? caoDieuHuong + theDieuHuong.Margin.Vertical : 0F;
                int caoToiThieu = boCuc.Padding.Vertical + (int)boCuc.RowStyles[0].Height +
                    (int)boCuc.RowStyles[1].Height + theNoiDung.Padding.Vertical +
                    (int)noiDung.RowStyles[0].Height + (int)noiDung.RowStyles[1].Height +
                    (int)noiDung.RowStyles[2].Height + UITheme.Scale(320, dpi);
                boCuc.Height = Math.Max(caoToiThieu, pnlTrang.ClientSize.Height);
            }
            finally
            {
                dangSapXep = false;
            }
        }

        private async Task ChayAsync(Func<CancellationToken, Task> thaoTac)
        {
            if (!ConHienThi || dangBan || daMatQuyen)
            {
                return;
            }

            CancellationToken token = vongDoi.Token;
            dangBan = true;
            CapNhatNut();
            try
            {
                KiemTraPhien();
                await thaoTac(token);
                if (ConHienThi && !daMatQuyen)
                {
                    KiemTraPhien();
                }
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
                // Đã rời màn hình hoặc phiên đã bị khóa.
            }
            catch (UnauthorizedAccessException ex)
            {
                MatQuyen(ex.Message);
            }
            catch (LoiXacMinhBacSiException ex)
            {
                if (ConHienThi)
                {
                    try
                    {
                        KiemTraPhien();
                        XuLyXacMinh(ex);
                    }
                    catch (UnauthorizedAccessException exPhien)
                    {
                        MatQuyen(exPhien.Message);
                    }
                }
            }
            catch (LoiBuoiKham ex)
            {
                if (ConHienThi)
                {
                    try
                    {
                        KiemTraPhien();
                        XuLyLoi(ex.Message);
                    }
                    catch (UnauthorizedAccessException exPhien)
                    {
                        MatQuyen(exPhien.Message);
                    }
                }
            }
            finally
            {
                dangBan = false;
                if (ConHienThi)
                {
                    CapNhatNut();
                }
            }
        }

        private void KiemTraPhien()
        {
            if (!ReferenceEquals(phienBanDau, TaiKhoanBLL.YeuCauVaiTro(TaiKhoanBLL.VaiTroBacSi)))
            {
                throw new UnauthorizedAccessException("Phiên đăng nhập đã thay đổi.");
            }
        }

        private async Task TaiAsync(BoLoc boLoc, CancellationToken token)
        {
            BaoTrangThai("Đang tải buổi khám…");
            if (!coKetQua)
            {
                HienDangTaiTatCa();
            }
            else
            {
                lblTrangThaiThe.ForeColor = UITheme.Muted;
                lblTrangThaiThe.Text = "Đang làm mới số liệu buổi khám…";
                goiY.SetToolTip(lblTrangThaiThe, lblTrangThaiThe.Text);
            }

            try
            {
                DanhSachBuoiKhamBacSiDTO duLieu = await QuanLyBuoiKhamBLL.TaiAsync(boLoc.TuKhoa, boLoc.NgayKham,
                    boLoc.TrangThai, token);
                if (!ConHienThi || token.IsCancellationRequested)
                {
                    return;
                }

                KiemTraPhien();
                HienThiDuLieu(duLieu, boLoc);
            }
            catch (LoiBuoiKham ex)
            {
                if (ConHienThi)
                {
                    KiemTraPhien();
                    XuLyLoi(ex.Message);
                }
            }
        }

        private void HienThiDuLieu(DanhSachBuoiKhamBacSiDTO duLieu, BoLoc boLoc)
        {
            if (duLieu == null)
            {
                XuLyLoi("Không thể tải danh sách buổi khám.");
                return;
            }

            theChoKham.ValueText = duLieu.ChoKham.ToString("N0", DinhDangVietNam);
            theDaHoanThanh.ValueText = duLieu.DaHoanThanh.ToString("N0", DinhDangVietNam);
            theTongLuotKham.ValueText = duLieu.TongLuotKham.ToString("N0", DinhDangVietNam);
            lblTrangThaiThe.ForeColor = UITheme.Muted;
            lblTrangThaiThe.Text = string.Empty;
            goiY.SetToolTip(lblTrangThaiThe, string.Empty);

            boLocDaApDung = boLoc;
            duLieuHienTai = duLieu;
            loiLanTaiGanNhat = null;
            lblBacSi.Text = GiaoDienLichKham.MoTaBacSi(duLieu.BacSi);
            if (duLieu.BacSi != null)
            {
                DaXacMinhBacSi?.Invoke(duLieu.BacSi);
            }

            coKetQua = true;
            DatHover(-1);
            DatLuaChonTrangThai(boLoc.TrangThai);
            SapXepTrang();
            bangBuoiKham.DataSource = duLieu.DanhSach;
            bangBuoiKham.ClearSelection();
            bool rong = duLieu.DanhSach.Count == 0;
            bool coLoc = boLoc.TuKhoa.Length > 0 || boLoc.NgayKham.HasValue || boLoc.TrangThai != null;
            if (rong)
            {
                HienTrangThaiRong(coLoc ? UIIcon.Search : UIIcon.MedicalRecord,
                    coLoc ? "Không tìm thấy buổi khám phù hợp." : "Chưa có buổi khám nào được phân công.");
            }
            else
            {
                pnlRong.Visible = false;
                bangBuoiKham.Visible = true;
            }

            ChonLichHenMucTieuNeuCo();
            BaoTrangThai($"{duLieu.DanhSach.Count:N0} buổi khám");
        }

        private async Task CapNhatDieuHuongAsync(CancellationToken token)
        {
            if (!maLichHenCanBatDau.HasValue)
            {
                return;
            }

            try
            {
                DieuHuongBuoiKhamBacSiDTO dieuHuong = await QuanLyBuoiKhamBLL.TaiDieuHuongBuoiKhamAsync(
                    maLichHenCanBatDau.Value, token);
                if (!ConHienThi || token.IsCancellationRequested)
                {
                    return;
                }

                KiemTraPhien();
                dieuHuongHienTai = dieuHuong;
                HienThiDieuHuong();
                ChonLichHenMucTieuNeuCo();
            }
            catch (LoiBuoiKham ex)
            {
                if (!ConHienThi)
                {
                    return;
                }

                KiemTraPhien();
                HienDieuHuongLoi(ex.Message);
            }
        }

        private static string MoTaLichHen(BuoiKhamBacSiDTO lich)
        {
            string benhNhan = string.IsNullOrWhiteSpace(lich.TenBenhNhan) ? "Chưa cập nhật" : lich.TenBenhNhan.Trim();
            string moTa = $"Lịch hẹn #{lich.MaLichHen} · {benhNhan}";
            if (!string.IsNullOrWhiteSpace(lich.SoDienThoaiBenhNhan))
            {
                moTa += " (" + lich.SoDienThoaiBenhNhan.Trim() + ")";
            }

            moTa += " · " + GiaoDienLichLamViec.Ngay(lich.NgayKham) + " " + GiaoDienLichLamViec.Gio(lich.GioKham);
            if (!string.IsNullOrWhiteSpace(lich.LyDoKham))
            {
                moTa += " · Lý do: " + lich.LyDoKham.Trim();
            }

            return moTa;
        }

        private void HienThiDieuHuong()
        {
            if (dieuHuongHienTai == null || dieuHuongHienTai.LichHen == null)
            {
                theDieuHuong.Visible = false;
                SapXepTrang();
                return;
            }

            BuoiKhamBacSiDTO lich = dieuHuongHienTai.LichHen;
            string moTa = MoTaLichHen(lich);
            string goiYNoiDung = moTa;
            lblDieuHuong.ForeColor = UITheme.Navy;
            btnDieuHuongChinh.Visible = true;
            if (dieuHuongHienTai.CoTheBatDau)
            {
                lblDieuHuong.Text = moTa + " — Đủ điều kiện bắt đầu khám.";
                goiYNoiDung = lblDieuHuong.Text;
                btnDieuHuongChinh.Text = "Bắt đầu khám";
                btnDieuHuongChinh.Icon = UIIcon.MedicalRecord;
                btnDieuHuongChinh.Tone = ModernButtonTone.Primary;
            }
            else if (lich.MaPhieuKham.HasValue)
            {
                lblDieuHuong.Text = moTa + " — Đã có phiếu khám #" + lich.MaPhieuKham.Value + ".";
                lblDieuHuong.ForeColor = lich.TrangThai == TrangThaiLichHen.HoanThanh
                    ? UITheme.Navy : UITheme.WarningInk;
                goiYNoiDung = lblDieuHuong.Text + " " + (dieuHuongHienTai.LyDoKhongTheBatDau ?? string.Empty);
                btnDieuHuongChinh.Text = "Xem phiếu khám";
                btnDieuHuongChinh.Icon = UIIcon.Prescription;
                btnDieuHuongChinh.Tone = ModernButtonTone.Neutral;
            }
            else
            {
                lblDieuHuong.Text = moTa + " — " + (dieuHuongHienTai.LyDoKhongTheBatDau ?? "Không đủ điều kiện bắt đầu khám.");
                lblDieuHuong.ForeColor = lich.TrangThai == TrangThaiLichHen.DaXacNhan
                    ? UITheme.WarningInk : UITheme.Danger;
                goiYNoiDung = lblDieuHuong.Text;
                btnDieuHuongChinh.Text = "Bắt đầu khám";
                btnDieuHuongChinh.Icon = UIIcon.MedicalRecord;
                btnDieuHuongChinh.Tone = ModernButtonTone.Primary;
            }

            goiY.SetToolTip(lblDieuHuong, goiYNoiDung);
            int dpi = DeviceDpi;
            GiaoDienLichLamViec.DatRongNut(btnDieuHuongChinh, dpi);
            theDieuHuong.Visible = true;
            SapXepTrang();
            CapNhatNut();
        }

        private void HienDieuHuongLoi(string thongBao)
        {
            dieuHuongHienTai = null;
            lblDieuHuong.ForeColor = UITheme.Danger;
            lblDieuHuong.Text = "Không thể mở theo lịch hẹn: " +
                (string.IsNullOrWhiteSpace(thongBao) ? "lịch hẹn không hợp lệ." : thongBao);
            goiY.SetToolTip(lblDieuHuong, lblDieuHuong.Text);
            btnDieuHuongChinh.Visible = false;
            theDieuHuong.Visible = true;
            SapXepTrang();
            CapNhatNut();
            BaoTrangThai(lblDieuHuong.Text, true);
        }

        private void AnDieuHuong()
        {
            dieuHuongHienTai = null;
            if (theDieuHuong != null)
            {
                theDieuHuong.Visible = false;
            }

            SapXepTrang();
        }

        private void ChonLichHenMucTieuNeuCo()
        {
            if (!ConHienThi || !maLichHenCanBatDau.HasValue || bangBuoiKham == null ||
                !bangBuoiKham.Visible || bangBuoiKham.Rows.Count == 0)
            {
                return;
            }

            int maLichHen = maLichHenCanBatDau.Value;
            foreach (DataGridViewRow dong in bangBuoiKham.Rows)
            {
                if (dong.DataBoundItem is BuoiKhamBacSiDTO muc && muc.MaLichHen == maLichHen)
                {
                    bangBuoiKham.ClearSelection();
                    if (colNgay != null && colNgay.Index >= 0)
                    {
                        bangBuoiKham.CurrentCell = dong.Cells[colNgay.Index];
                    }

                    dong.Selected = true;
                    return;
                }
            }
        }

        private void HienDangTaiTatCa()
        {
            theChoKham.ValueText = "…";
            theDaHoanThanh.ValueText = "…";
            theTongLuotKham.ValueText = "…";
            lblTrangThaiThe.ForeColor = UITheme.Muted;
            lblTrangThaiThe.Text = "Đang tải số liệu buổi khám…";
            goiY.SetToolTip(lblTrangThaiThe, lblTrangThaiThe.Text);
            lblBacSi.Text = "Đang xác minh tài khoản…";
            DatHover(-1);
            bangBuoiKham.DataSource = null;
            HienTrangThaiRong(UIIcon.Schedule, "Đang tải buổi khám…");
        }

        private void XuLyLoi(string thongBao)
        {
            string moTa = string.IsNullOrWhiteSpace(thongBao) ? "Không thể tải danh sách buổi khám." : thongBao;
            loiLanTaiGanNhat = moTa;
            if (!coKetQua)
            {
                theChoKham.ValueText = "—";
                theDaHoanThanh.ValueText = "—";
                theTongLuotKham.ValueText = "—";
                lblTrangThaiThe.ForeColor = UITheme.Danger;
                lblTrangThaiThe.Text = "Không thể tải số liệu buổi khám.";
                goiY.SetToolTip(lblTrangThaiThe, lblTrangThaiThe.Text);
                lblBacSi.Text = "Không thể tải buổi khám";
                HienTrangThaiRong(UIIcon.Report, "Không thể tải danh sách buổi khám. Hãy bấm Làm mới.");
                BaoTrangThai(moTa, true);
                return;
            }

            lblTrangThaiThe.ForeColor = UITheme.Danger;
            lblTrangThaiThe.Text = "Không thể làm mới số liệu. Đang hiển thị kết quả lần trước.";
            goiY.SetToolTip(lblTrangThaiThe, lblTrangThaiThe.Text);
            BaoTrangThai(moTa + " Đang hiển thị kết quả lần trước.", true);
        }

        private void XuLyXacMinh(LoiXacMinhBacSiException ex)
        {
            switch (ex.LyDo)
            {
                case LyDoXacMinhBacSi.ThieuHoSoBacSi:
                case LyDoXacMinhBacSi.TrungHoSoBacSi:
                    HienLoiLienKetHoSo(ex);
                    break;
                case LyDoXacMinhBacSi.SaiVaiTro:
                    MatQuyen(ex.Message, "Không có quyền truy cập số liệu buổi khám.", "Không có quyền truy cập");
                    break;
                default:
                    MatQuyen(ex.Message, "Tài khoản bác sĩ không hoạt động hoặc không hợp lệ.",
                        "Tài khoản bác sĩ không hoạt động");
                    break;
            }
        }

        private void HienLoiLienKetHoSo(LoiXacMinhBacSiException ex)
        {
            coKetQua = false;
            loiLanTaiGanNhat = ex.Message;
            AnDieuHuong();
            DatHover(-1);
            bangBuoiKham.DataSource = null;
            theChoKham.ValueText = "—";
            theDaHoanThanh.ValueText = "—";
            theTongLuotKham.ValueText = "—";
            lblTrangThaiThe.ForeColor = UITheme.Danger;
            lblTrangThaiThe.Text = ex.LyDo == LyDoXacMinhBacSi.ThieuHoSoBacSi
                ? "Chưa liên kết hồ sơ bác sĩ."
                : "Liên kết hồ sơ bác sĩ không hợp lệ.";
            goiY.SetToolTip(lblTrangThaiThe, ex.Message);
            lblBacSi.Text = ex.LyDo == LyDoXacMinhBacSi.ThieuHoSoBacSi
                ? "Chưa liên kết hồ sơ bác sĩ"
                : "Liên kết hồ sơ bác sĩ không hợp lệ";
            HienTrangThaiRong(UIIcon.Doctor, ex.Message);
            BaoTrangThai(ex.Message, true);
            CapNhatNut();
        }

        private void MatQuyen(string thongBao, string thongBaoThe = "Không có quyền truy cập số liệu buổi khám.",
            string nhanBacSi = "Không có quyền truy cập")
        {
            if (!ConHienThi || daMatQuyen)
            {
                return;
            }

            daMatQuyen = true;
            coKetQua = false;
            vongDoi.Cancel();
            loiLanTaiGanNhat = thongBao;
            AnDieuHuong();
            XoaHienThi();
            theChoKham.ValueText = "—";
            theDaHoanThanh.ValueText = "—";
            theTongLuotKham.ValueText = "—";
            lblTrangThaiThe.ForeColor = UITheme.Danger;
            lblTrangThaiThe.Text = string.IsNullOrWhiteSpace(thongBaoThe)
                ? "Không có quyền truy cập số liệu buổi khám."
                : thongBaoThe;
            goiY.SetToolTip(lblTrangThaiThe, lblTrangThaiThe.Text);
            lblBacSi.Text = string.IsNullOrWhiteSpace(nhanBacSi) ? "Không có quyền truy cập" : nhanBacSi;
            string moTa = string.IsNullOrWhiteSpace(thongBao)
                ? "Bạn không có quyền truy cập khu vực bác sĩ."
                : thongBao;
            HienTrangThaiRong(UIIcon.Appointment, moTa);
            BaoTrangThai(moTa, true);
            SapXepTrang();
            CapNhatNut();
        }

        private void XoaHienThi()
        {
            DatHover(-1);
            bangBuoiKham.DataSource = null;
            bangBuoiKham.Visible = pnlRong.Visible = false;
            lblRong.Text = string.Empty;
        }

        private void HienTrangThaiRong(UIIcon icon, string thongBao)
        {
            iconRong.Icon = icon;
            lblRong.Text = thongBao;
            goiY.SetToolTip(lblRong, thongBao ?? string.Empty);
            pnlRong.Visible = true;
            bangBuoiKham.Visible = false;
            pnlRong.BringToFront();
        }

        private void BaoTrangThai(string thongBao, bool laLoi = false)
        {
            lblTrangThai.Text = thongBao;
            lblTrangThai.ForeColor = laLoi ? UITheme.Danger : UITheme.Muted;
            goiY.SetToolTip(lblTrangThai, thongBao ?? string.Empty);
        }

        private bool ThuDocBoLoc(out BoLoc boLoc)
        {
            boLoc = null;
            DateTime? ngay = null;
            string chuNgay = txtNgay.Text.Trim();
            if (chuNgay.Length > 0)
            {
                if (!GiaoDienLichLamViec.DocNgay(chuNgay, out DateTime ngayKham))
                {
                    BaoTrangThai("Nhập ngày khám hợp lệ (dd/MM/yyyy).", true);
                    txtNgay.FocusInput();
                    return false;
                }

                ngay = ngayKham.Date;
            }

            boLoc = new BoLoc
            {
                TuKhoa = txtTuKhoa.Text.Trim(),
                NgayKham = ngay,
                TrangThai = cboTrangThai.SelectedIndex > 0 ? cboTrangThai.SelectedItem as string : null
            };
            return true;
        }

        private void DatBoLoc(BoLoc boLoc)
        {
            txtTuKhoa.Text = boLoc.TuKhoa ?? string.Empty;
            txtNgay.Text = boLoc.NgayKham.HasValue ? GiaoDienLichLamViec.Ngay(boLoc.NgayKham.Value) : string.Empty;
            DatLuaChonTrangThai(boLoc.TrangThai);
        }

        private void DatLuaChonTrangThai(string trangThai)
        {
            cboTrangThai.SelectedIndex = trangThai == null
                ? 0 : Math.Max(0, cboTrangThai.Items.IndexOf(trangThai));
        }

        private async void Tim_Click(object sender, EventArgs e)
        {
            await TimTheoNhapAsync();
        }

        private async void TuKhoa_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await TimTheoNhapAsync();
            }
        }

        private async void Loc_SelectionChangeCommitted(object sender, EventArgs e)
        {
            await TimTheoNhapAsync();
        }

        private Task TimTheoNhapAsync()
        {
            return ChayAsync(token =>
            {
                if (!ThuDocBoLoc(out BoLoc boLoc))
                {
                    return Task.CompletedTask;
                }

                return TaiAsync(boLoc, token);
            });
        }

        private async void LamMoi_Click(object sender, EventArgs e)
        {
            await ChayAsync(async token =>
            {
                DatBoLoc(boLocDaApDung);
                coKetQua = false;
                XoaHienThi();
                await TaiAsync(boLocDaApDung, token);
                if (maLichHenCanBatDau.HasValue && ConHienThi && !daMatQuyen && !token.IsCancellationRequested)
                {
                    await CapNhatDieuHuongAsync(token);
                }
            });
        }

        private void CapNhatNut()
        {
            bool sanSang = !dangBan && !daMatQuyen;
            txtTuKhoa.Enabled = txtNgay.Enabled = cboTrangThai.Enabled = btnTim.Enabled = btnLamMoi.Enabled = sanSang;
            if (btnDieuHuongChinh != null)
            {
                bool coMucTieu = dieuHuongHienTai != null && dieuHuongHienTai.LichHen != null;
                bool coHanhDong = coMucTieu &&
                    (dieuHuongHienTai.CoTheBatDau || dieuHuongHienTai.LichHen.MaPhieuKham.HasValue);
                btnDieuHuongChinh.Enabled = sanSang && coHanhDong;
            }

            bangBuoiKham.Enabled = !daMatQuyen;
            if (colThaoTac.Index >= 0)
            {
                bangBuoiKham.InvalidateColumn(colThaoTac.Index);
            }
        }

        private void DatHover(int dong)
        {
            if (!ConHienThi || dongHover == dong)
            {
                return;
            }

            int dongCu = dongHover;
            dongHover = dong;
            if (colThaoTac == null || colThaoTac.Index < 0)
            {
                return;
            }

            if (dongCu >= 0 && dongCu < bangBuoiKham.Rows.Count)
            {
                bangBuoiKham.InvalidateCell(colThaoTac.Index, dongCu);
            }

            if (dong >= 0 && dong < bangBuoiKham.Rows.Count)
            {
                bangBuoiKham.InvalidateCell(colThaoTac.Index, dong);
            }
        }

        private static bool CoTheXemPhieu(BuoiKhamBacSiDTO muc)
        {
            return muc != null && muc.TrangThai == TrangThaiLichHen.HoanThanh && muc.MaPhieuKham.HasValue;
        }

        private static string LayNhanThaoTac(BuoiKhamBacSiDTO muc)
        {
            if (muc == null)
            {
                return "—";
            }

            if (muc.DuDieuKienBatDau)
            {
                return "Bắt đầu khám";
            }

            if (CoTheXemPhieu(muc))
            {
                return "Xem phiếu";
            }

            if (muc.TrangThai == TrangThaiLichHen.HoanThanh)
            {
                return "Chưa có phiếu";
            }

            if (muc.TrangThai == TrangThaiLichHen.DaXacNhan)
            {
                return muc.MaPhieuKham.HasValue ? "Đã có phiếu" : "Chưa đến giờ";
            }

            return "—";
        }

        private async void Bang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colThaoTac.Index || dangBan || daMatQuyen || !ConHienThi ||
                !(bangBuoiKham.Rows[e.RowIndex].DataBoundItem is BuoiKhamBacSiDTO muc))
            {
                return;
            }

            if (muc.DuDieuKienBatDau)
            {
                await MoBatDauKhamAsync(muc);
            }
            else if (CoTheXemPhieu(muc))
            {
                await MoChiTietPhieuKhamAsync(muc.MaPhieuKham.Value);
            }
        }

        private async void btnDieuHuongChinh_Click(object sender, EventArgs e)
        {
            if (dangBan || daMatQuyen || !ConHienThi || dieuHuongHienTai == null ||
                dieuHuongHienTai.LichHen == null)
            {
                return;
            }

            if (dieuHuongHienTai.CoTheBatDau)
            {
                await MoBatDauKhamAsync(dieuHuongHienTai.LichHen);
            }
            else if (dieuHuongHienTai.LichHen.MaPhieuKham.HasValue)
            {
                await MoChiTietPhieuKhamAsync(dieuHuongHienTai.LichHen.MaPhieuKham.Value);
            }
        }

        private async Task MoBatDauKhamAsync(BuoiKhamBacSiDTO muc)
        {
            await ChayAsync(async token =>
            {
                using (var dialog = new FrmBatDauKham(muc))
                {
                    dialog.ShowDialog((IWin32Window)FindForm() ?? this);
                    if (dialog.LoiQuyen != null)
                    {
                        MatQuyen(dialog.LoiQuyen);
                        return;
                    }

                    if (dialog.LoiXacMinh != null)
                    {
                        XuLyXacMinh(dialog.LoiXacMinh);
                        return;
                    }

                    PhieuKhamDTO ketQua = dialog.KetQua;
                    bool canTaiLai = dialog.CanTaiLai;
                    string thongBaoLoi = dialog.ThongBaoLoi;
                    if (ketQua != null)
                    {
                        await TaiAsync(boLocDaApDung, token);
                        if (!ConHienThi || token.IsCancellationRequested)
                        {
                            return;
                        }

                        if (maLichHenCanBatDau.HasValue && ConHienThi && !daMatQuyen)
                        {
                            await CapNhatDieuHuongAsync(token);
                        }

                        DuLieuDaThayDoi?.Invoke();
                        int? maPhieuKhamCanKeDon = null;
                        using (var chiTiet = new FrmChiTietPhieuKhamBacSi(ketQua))
                        {
                            chiTiet.ShowDialog((IWin32Window)FindForm() ?? this);
                            if (chiTiet.LoiQuyen != null)
                            {
                                MatQuyen(chiTiet.LoiQuyen);
                                return;
                            }

                            if (chiTiet.LoiXacMinh != null)
                            {
                                XuLyXacMinh(chiTiet.LoiXacMinh);
                                return;
                            }

                            maPhieuKhamCanKeDon = chiTiet.MaPhieuKhamYeuCauKeDon;
                        }

                        if (ConHienThi && !daMatQuyen && loiLanTaiGanNhat == null)
                        {
                            BaoTrangThai(maPhieuKhamCanKeDon.HasValue
                                ? $"Đã lập phiếu khám #{ketQua.MaPhieuKham}. Đang chuyển sang kê đơn thuốc…"
                                : $"Đã lập phiếu khám #{ketQua.MaPhieuKham}. Mở 'Xem phiếu' để chọn 'Kê đơn thuốc' nếu chưa kê.");
                        }

                        if (maPhieuKhamCanKeDon.HasValue && ConHienThi && !daMatQuyen)
                        {
                            YeuCauKeDonThuoc?.Invoke(maPhieuKhamCanKeDon.Value);
                        }
                    }
                    else if (canTaiLai)
                    {
                        await TaiAsync(boLocDaApDung, token);
                        if (maLichHenCanBatDau.HasValue && ConHienThi && !daMatQuyen && !token.IsCancellationRequested)
                        {
                            await CapNhatDieuHuongAsync(token);
                        }

                        if (ConHienThi && !daMatQuyen && !string.IsNullOrWhiteSpace(thongBaoLoi))
                        {
                            BaoTrangThai(thongBaoLoi, true);
                        }
                    }
                }
            });
        }

        private async Task MoChiTietPhieuKhamAsync(int maPhieuKham)
        {
            await ChayAsync(async token =>
            {
                int? maPhieuKhamCanKeDon = null;
                using (var dialog = new FrmChiTietPhieuKhamBacSi(maPhieuKham))
                {
                    dialog.ShowDialog((IWin32Window)FindForm() ?? this);
                    if (dialog.LoiQuyen != null)
                    {
                        MatQuyen(dialog.LoiQuyen);
                        return;
                    }

                    if (dialog.LoiXacMinh != null)
                    {
                        XuLyXacMinh(dialog.LoiXacMinh);
                        return;
                    }

                    maPhieuKhamCanKeDon = dialog.MaPhieuKhamYeuCauKeDon;
                    if (dialog.CanTaiLai && ConHienThi && !daMatQuyen)
                    {
                        string thongBao = dialog.ThongBaoLoi;
                        await TaiAsync(boLocDaApDung, token);
                        if (maLichHenCanBatDau.HasValue && ConHienThi && !daMatQuyen && !token.IsCancellationRequested)
                        {
                            await CapNhatDieuHuongAsync(token);
                        }

                        if (ConHienThi && !daMatQuyen && !string.IsNullOrWhiteSpace(thongBao))
                        {
                            BaoTrangThai(thongBao, true);
                        }
                    }
                }

                if (maPhieuKhamCanKeDon.HasValue && ConHienThi && !daMatQuyen)
                {
                    BaoTrangThai($"Đang chuyển sang kê đơn thuốc cho phiếu khám #{maPhieuKhamCanKeDon.Value}…");
                    YeuCauKeDonThuoc?.Invoke(maPhieuKhamCanKeDon.Value);
                }
            });
        }

        private void Bang_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || !(bangBuoiKham.Rows[e.RowIndex].DataBoundItem is BuoiKhamBacSiDTO muc))
            {
                return;
            }

            if (e.ColumnIndex == colNgay.Index)
            {
                e.Value = GiaoDienLichLamViec.Ngay(muc.NgayKham);
            }
            else if (e.ColumnIndex == colGio.Index)
            {
                e.Value = GiaoDienLichLamViec.Gio(muc.GioKham);
            }
            else if (e.ColumnIndex == colBenhNhan.Index)
            {
                e.Value = GiaoDienLichKham.MoTaBenhNhan(muc.TenBenhNhan, muc.SoDienThoaiBenhNhan);
            }
            else if (e.ColumnIndex == colLyDo.Index)
            {
                e.Value = string.IsNullOrWhiteSpace(muc.LyDoKham) ? "—" : muc.LyDoKham;
            }
            else if (e.ColumnIndex == colTrangThai.Index)
            {
                e.Value = GiaoDienLichKham.NhanTrangThai(muc.TrangThai).Chu;
            }
            else if (e.ColumnIndex == colThaoTac.Index)
            {
                e.Value = LayNhanThaoTac(muc);
            }
            else
            {
                return;
            }

            e.FormattingApplied = true;
        }

        private void Bang_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || !(bangBuoiKham.Rows[e.RowIndex].DataBoundItem is BuoiKhamBacSiDTO muc))
            {
                return;
            }

            if (e.ColumnIndex == colThaoTac.Index)
            {
                VeNutThaoTac(e, muc);
                return;
            }

            Font font = e.CellStyle.Font ?? bangBuoiKham.Font;
            if (e.ColumnIndex == colBenhNhan.Index)
            {
                e.Paint(e.ClipBounds, e.PaintParts & ~DataGridViewPaintParts.ContentForeground);
                bool chon = (e.State & DataGridViewElementStates.Selected) != 0;
                Color mauChinh = chon ? e.CellStyle.SelectionForeColor : UITheme.Text;
                Color mauPhu = chon ? e.CellStyle.SelectionForeColor : UITheme.Muted;
                GiaoDienLichKham.VeHaiDong(e.Graphics, e.CellBounds, e.ClipBounds, font, DeviceDpi,
                    muc.TenBenhNhan, muc.SoDienThoaiBenhNhan, mauChinh, mauPhu, "Chưa có số điện thoại");
                e.Handled = true;
                return;
            }

            if (e.ColumnIndex != colTrangThai.Index)
            {
                return;
            }

            e.Paint(e.ClipBounds, e.PaintParts & ~DataGridViewPaintParts.ContentForeground);
            GiaoDienLichKham.VeNhan(e.Graphics, e.CellBounds, e.ClipBounds, font, DeviceDpi,
                GiaoDienLichKham.NhanTrangThai(muc.TrangThai), canLe: true);
            e.Handled = true;
        }

        private void VeNutThaoTac(DataGridViewCellPaintingEventArgs e, BuoiKhamBacSiDTO muc)
        {
            e.Paint(e.ClipBounds, e.PaintParts & ~(DataGridViewPaintParts.ContentForeground |
                DataGridViewPaintParts.ContentBackground | DataGridViewPaintParts.Focus));
            int dpi = DeviceDpi;
            int dem = UITheme.Scale(5, dpi);
            Rectangle nut = Rectangle.Inflate(e.CellBounds, -dem, -dem);
            Font font = e.CellStyle.Font ?? bangBuoiKham.Font;
            bool batDau = muc.DuDieuKienBatDau;
            bool xemPhieu = CoTheXemPhieu(muc);
            bool hover = !dangBan && !daMatQuyen && dongHover == e.RowIndex && (batDau || xemPhieu);
            Color nen = Color.Empty;
            Color chu = UITheme.Muted;
            if (batDau)
            {
                nen = hover ? UITheme.TealHover : UITheme.Teal;
                chu = Color.White;
            }
            else if (xemPhieu)
            {
                nen = hover ? UITheme.DetailButtonHover : UITheme.DetailButton;
                chu = UITheme.Navy;
            }

            string nhan = LayNhanThaoTac(muc);
            GraphicsState state = e.Graphics.Save();
            try
            {
                e.Graphics.SetClip(Rectangle.Intersect(e.CellBounds, e.ClipBounds), CombineMode.Intersect);
                if (nen != Color.Empty)
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    using (GraphicsPath path = UITheme.RoundedRect(nut, UITheme.Scale(8, dpi)))
                    using (var brush = new SolidBrush(nen))
                    {
                        e.Graphics.FillPath(brush, path);
                    }
                }

                using (var fontNut = new Font(font.FontFamily, 9F,
                    batDau || xemPhieu ? FontStyle.Bold : FontStyle.Regular))
                {
                    TextRenderer.DrawText(e.Graphics, nhan, fontNut, nut, chu,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
                        TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding |
                        TextFormatFlags.PreserveGraphicsClipping);
                }

                if ((batDau || xemPhieu) && bangBuoiKham.Focused &&
                    bangBuoiKham.CurrentCellAddress == new Point(e.ColumnIndex, e.RowIndex))
                {
                    ControlPaint.DrawFocusRectangle(e.Graphics, Rectangle.Inflate(nut, -2, -2), chu, UITheme.Surface);
                }
            }
            finally
            {
                e.Graphics.Restore(state);
            }

            e.Handled = true;
        }

        private void Bang_CellToolTipTextNeeded(object sender, DataGridViewCellToolTipTextNeededEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.ColumnIndex >= bangBuoiKham.Columns.Count ||
                !(bangBuoiKham.Rows[e.RowIndex].DataBoundItem is BuoiKhamBacSiDTO muc))
            {
                return;
            }

            if (e.ColumnIndex == colNgay.Index || e.ColumnIndex == colGio.Index)
            {
                e.ToolTipText = GiaoDienLichLamViec.Ngay(muc.NgayKham) + " lúc " +
                    GiaoDienLichLamViec.Gio(muc.GioKham);
            }
            else if (e.ColumnIndex == colBenhNhan.Index)
            {
                e.ToolTipText = GiaoDienLichKham.MoTaBenhNhanMotDong(muc.TenBenhNhan, muc.SoDienThoaiBenhNhan);
            }
            else if (e.ColumnIndex == colLyDo.Index)
            {
                e.ToolTipText = string.IsNullOrWhiteSpace(muc.LyDoKham) ? "Chưa có lý do khám" : muc.LyDoKham;
            }
            else if (e.ColumnIndex == colTrangThai.Index)
            {
                e.ToolTipText = GiaoDienLichKham.NhanTrangThai(muc.TrangThai).Chu;
            }
            else if (e.ColumnIndex == colThaoTac.Index)
            {
                if (muc.DuDieuKienBatDau)
                {
                    e.ToolTipText = "Bắt đầu khám và lập phiếu khám";
                }
                else if (CoTheXemPhieu(muc))
                {
                    e.ToolTipText = "Xem chi tiết phiếu khám";
                }
                else if (muc.TrangThai == TrangThaiLichHen.HoanThanh)
                {
                    e.ToolTipText = "Lịch đã hoàn thành nhưng chưa có phiếu khám.";
                }
                else if (muc.MaPhieuKham.HasValue)
                {
                    e.ToolTipText = "Lịch hẹn đã có phiếu khám.";
                }
                else
                {
                    e.ToolTipText = "Chưa đến giờ khám.";
                }
            }
        }

        private sealed class BoLoc
        {
            public string TuKhoa { get; set; }
            public DateTime? NgayKham { get; set; }
            public string TrangThai { get; set; }
        }
    }
}
