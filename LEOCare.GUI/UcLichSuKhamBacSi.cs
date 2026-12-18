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
using LoiLichSuKham = LEOCare.BLL.LichSuKhamBacSiBLL.LoiLichSuKhamException;

namespace LEOCare.GUI
{
    public partial class UcLichSuKhamBacSi : UserControl
    {
        private static readonly CultureInfo DinhDangVietNam = CultureInfo.GetCultureInfo("vi-VN");
        private readonly CancellationTokenSource vongDoi = new CancellationTokenSource();
        private readonly UserSession phienBanDau;
        private readonly ToolTip goiY = new ToolTip();
        private BoLoc boLocDaApDung = new BoLoc { TuKhoa = string.Empty };
        private bool dangBan;
        private bool daMatQuyen;
        private bool coKetQua;
        private bool dangSapXep;
        private int dongHover = -1;
        private string loiLanTaiGanNhat;
        private TrangThaiLichSuKham trangThaiKhoiPhuc;
        private DanhSachLichSuKhamBacSiDTO duLieuHienTai;

        internal event Action<BacSiLichKhamDTO> DaXacMinhBacSi;
        internal event Action<int> YeuCauKeDonThuoc;

        internal sealed class TrangThaiLichSuKham
        {
            public string TuKhoa { get; set; }
            public DateTime? TuNgay { get; set; }
            public DateTime? DenNgay { get; set; }
            public string ChuTuKhoa { get; set; }
            public string ChuTuNgay { get; set; }
            public string ChuDenNgay { get; set; }
            public int? DongDau { get; set; }
            public int? MaPhieuKhamDongDau { get; set; }
            public int? MaPhieuKhamDangChon { get; set; }
            public DanhSachLichSuKhamBacSiDTO DuLieu { get; set; }
            public bool CanTaiLai { get; set; }
        }

        public UcLichSuKhamBacSi()
            : this(null)
        {
        }

        internal UcLichSuKhamBacSi(TrangThaiLichSuKham trangThai)
        {
            phienBanDau = TaiKhoanBLL.PhienHienTai;
            InitializeComponent();
            txtTuKhoa.MaxLength = LichSuKhamBacSiBLL.DoDaiTuKhoa;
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
                    TuNgay = trangThai.TuNgay,
                    DenNgay = trangThai.DenNgay
                };
                txtTuKhoa.Text = trangThai.ChuTuKhoa ?? boLocDaApDung.TuKhoa;
                txtTuNgay.Text = trangThai.ChuTuNgay ??
                    (trangThai.TuNgay.HasValue ? GiaoDienLichLamViec.Ngay(trangThai.TuNgay.Value) : string.Empty);
                txtDenNgay.Text = trangThai.ChuDenNgay ??
                    (trangThai.DenNgay.HasValue ? GiaoDienLichLamViec.Ngay(trangThai.DenNgay.Value) : string.Empty);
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
            TrangThaiLichSuKham trangThai = trangThaiKhoiPhuc;
            trangThaiKhoiPhuc = null;
            if (trangThai != null && !trangThai.CanTaiLai && trangThai.DuLieu != null)
            {
                KiemTraPhien();
                HienThiDuLieu(trangThai.DuLieu, boLocDaApDung);
                KhoiPhucViTriDanhSach(trangThai);
                return;
            }

            await TaiAsync(boLocDaApDung, token);
            if (trangThai != null && ConHienThi && !daMatQuyen && !token.IsCancellationRequested)
            {
                KhoiPhucViTriDanhSach(trangThai);
            }
        });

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
            if (bangLichSu == null)
            {
                return;
            }

            int dpi = DeviceDpi;
            foreach (ModernButton nut in new[] { btnTim, btnLamMoi })
            {
                GiaoDienLichLamViec.DatRongNut(nut, dpi);
            }

            int gap = UITheme.Scale(14, dpi);
            foreach (Label nhan in new[] { lblLocTuKhoa, lblLocTuNgay, lblLocDenNgay })
            {
                nhan.Margin = new Padding(0, 0, gap, UITheme.Scale(2, dpi));
            }

            txtTuKhoa.Margin = txtTuNgay.Margin = txtDenNgay.Margin = new Padding(0, 0, gap, 0);
            thanhLoc.Margin = new Padding(0, UITheme.Scale(2, dpi), 0, 0);
            khungLoc.Padding = new Padding(UITheme.Scale(14, dpi), UITheme.Scale(8, dpi), UITheme.Scale(14, dpi),
                UITheme.Scale(8, dpi));
            bangLoc.RowStyles[0].Height = UITheme.Scale(18, dpi);
            bangLoc.RowStyles[1].Height = UITheme.Scale(40, dpi);

            var padding = new Padding(UITheme.Scale(9, dpi), 0, UITheme.Scale(5, dpi), 0);
            bangLichSu.DefaultCellStyle.Padding = bangLichSu.ColumnHeadersDefaultCellStyle.Padding = padding;
            bangLichSu.RowTemplate.Height = UITheme.Scale(54, dpi);
            foreach (DataGridViewRow dong in bangLichSu.Rows)
            {
                dong.Height = bangLichSu.RowTemplate.Height;
            }

            Font fontDau = bangLichSu.ColumnHeadersDefaultCellStyle.Font ?? bangLichSu.Font;
            foreach (DataGridViewColumn cot in bangLichSu.Columns)
            {
                cot.MinimumWidth = TextRenderer.MeasureText(cot.HeaderText, fontDau).Width + UITheme.Scale(24, dpi);
            }

            colBenhNhan.MinimumWidth = Math.Max(colBenhNhan.MinimumWidth, UITheme.Scale(140, dpi));
            colSoDienThoai.MinimumWidth = Math.Max(colSoDienThoai.MinimumWidth, UITheme.Scale(104, dpi));
            colNgayGioHen.MinimumWidth = Math.Max(colNgayGioHen.MinimumWidth, UITheme.Scale(144, dpi));
            colThoiDiemLap.MinimumWidth = Math.Max(colThoiDiemLap.MinimumWidth, UITheme.Scale(144, dpi));
            colLyDo.MinimumWidth = Math.Max(colLyDo.MinimumWidth, UITheme.Scale(110, dpi));
            colChanDoan.MinimumWidth = Math.Max(colChanDoan.MinimumWidth, UITheme.Scale(140, dpi));
            foreach (DataGridViewColumn cot in new DataGridViewColumn[] { colSoDienThoai, colNgayGioHen, colThoiDiemLap })
            {
                cot.Width = cot.MinimumWidth;
            }

            colPhieuKham.Width = Math.Max(colPhieuKham.MinimumWidth,
                TextRenderer.MeasureText("Phiếu khám", bangLichSu.Font).Width + UITheme.Scale(30, dpi));
            colPhieuKham.MinimumWidth = colPhieuKham.Width;
            colThaoTac.Width = Math.Max(colThaoTac.MinimumWidth,
                TextRenderer.MeasureText(colThaoTac.Text, bangLichSu.Font).Width + UITheme.Scale(30, dpi));
            colThaoTac.MinimumWidth = colThaoTac.Width;
            SapXepTrang();
        }

        private void SapXepTrang()
        {
            if (!ConHienThi || dangSapXep || pnlTrang == null || boCuc == null || bangLichSu == null ||
                khuThe == null || theNoiDung == null)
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
                int caoToiThieu = boCuc.Padding.Vertical + (int)boCuc.RowStyles[0].Height + theNoiDung.Padding.Vertical +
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
            catch (LoiLichSuKham ex)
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
            BaoTrangThai("Đang tải lịch sử khám…");
            if (!coKetQua)
            {
                HienDangTaiTatCa();
            }
            else
            {
                lblTrangThaiThe.ForeColor = UITheme.Muted;
                lblTrangThaiThe.Text = "Đang làm mới số liệu lịch sử khám…";
                goiY.SetToolTip(lblTrangThaiThe, lblTrangThaiThe.Text);
            }

            try
            {
                DanhSachLichSuKhamBacSiDTO duLieu = await LichSuKhamBacSiBLL.TaiAsync(boLoc.TuKhoa, boLoc.TuNgay,
                    boLoc.DenNgay, token);
                if (!ConHienThi || token.IsCancellationRequested)
                {
                    return;
                }

                KiemTraPhien();
                HienThiDuLieu(duLieu, boLoc);
                if (trangThaiKhoiPhuc != null && ConHienThi && !token.IsCancellationRequested)
                {
                    KhoiPhucViTriDanhSach(trangThaiKhoiPhuc);
                    trangThaiKhoiPhuc = null;
                }
            }
            catch (LoiLichSuKham ex)
            {
                if (ConHienThi)
                {
                    KiemTraPhien();
                    XuLyLoi(ex.Message);
                }
            }
        }

        private void HienThiDuLieu(DanhSachLichSuKhamBacSiDTO duLieu, BoLoc boLoc)
        {
            if (duLieu == null)
            {
                XuLyLoi("Không thể tải lịch sử khám.");
                return;
            }

            theTongLuotKham.ValueText = duLieu.TongLuotKham.ToString("N0", DinhDangVietNam);
            theSoBenhNhan.ValueText = duLieu.SoBenhNhan.ToString("N0", DinhDangVietNam);
            theLuotKhamThang.ValueText = duLieu.LuotKhamTrongThang.ToString("N0", DinhDangVietNam);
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
            SapXepTrang();
            bangLichSu.DataSource = duLieu.DanhSach;
            bangLichSu.ClearSelection();
            bool rong = duLieu.DanhSach.Count == 0;
            bool coLoc = boLoc.TuKhoa.Length > 0 || boLoc.TuNgay.HasValue || boLoc.DenNgay.HasValue;
            if (rong)
            {
                HienTrangThaiRong(coLoc ? UIIcon.Search : UIIcon.MedicalRecord,
                    coLoc ? "Không tìm thấy lịch sử khám phù hợp." : "Chưa có lịch sử khám nào.");
            }
            else
            {
                pnlRong.Visible = false;
                bangLichSu.Visible = true;
            }

            BaoTrangThai($"{duLieu.DanhSach.Count:N0} phiếu khám");
        }

        private void HienDangTaiTatCa()
        {
            theTongLuotKham.ValueText = "…";
            theSoBenhNhan.ValueText = "…";
            theLuotKhamThang.ValueText = "…";
            lblTrangThaiThe.ForeColor = UITheme.Muted;
            lblTrangThaiThe.Text = "Đang tải số liệu lịch sử khám…";
            goiY.SetToolTip(lblTrangThaiThe, lblTrangThaiThe.Text);
            lblBacSi.Text = "Đang xác minh tài khoản…";
            DatHover(-1);
            bangLichSu.DataSource = null;
            HienTrangThaiRong(UIIcon.Schedule, "Đang tải lịch sử khám…");
        }

        private void XuLyLoi(string thongBao)
        {
            string moTa = string.IsNullOrWhiteSpace(thongBao) ? "Không thể tải lịch sử khám." : thongBao;
            loiLanTaiGanNhat = moTa;
            if (!coKetQua)
            {
                theTongLuotKham.ValueText = "—";
                theSoBenhNhan.ValueText = "—";
                theLuotKhamThang.ValueText = "—";
                lblTrangThaiThe.ForeColor = UITheme.Danger;
                lblTrangThaiThe.Text = "Không thể tải số liệu lịch sử khám.";
                goiY.SetToolTip(lblTrangThaiThe, lblTrangThaiThe.Text);
                lblBacSi.Text = "Không thể tải lịch sử khám";
                HienTrangThaiRong(UIIcon.Report, "Không thể tải lịch sử khám. Hãy bấm Làm mới.");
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
                    MatQuyen(ex.Message, "Không có quyền truy cập số liệu lịch sử khám.", "Không có quyền truy cập");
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
            DatHover(-1);
            bangLichSu.DataSource = null;
            theTongLuotKham.ValueText = "—";
            theSoBenhNhan.ValueText = "—";
            theLuotKhamThang.ValueText = "—";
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

        private void MatQuyen(string thongBao, string thongBaoThe = "Không có quyền truy cập số liệu lịch sử khám.",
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
            XoaHienThi();
            theTongLuotKham.ValueText = "—";
            theSoBenhNhan.ValueText = "—";
            theLuotKhamThang.ValueText = "—";
            lblTrangThaiThe.ForeColor = UITheme.Danger;
            lblTrangThaiThe.Text = string.IsNullOrWhiteSpace(thongBaoThe)
                ? "Không có quyền truy cập số liệu lịch sử khám."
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
            bangLichSu.DataSource = null;
            bangLichSu.Visible = pnlRong.Visible = false;
            lblRong.Text = string.Empty;
        }

        private void HienTrangThaiRong(UIIcon icon, string thongBao)
        {
            iconRong.Icon = icon;
            lblRong.Text = thongBao;
            goiY.SetToolTip(lblRong, thongBao ?? string.Empty);
            pnlRong.Visible = true;
            bangLichSu.Visible = false;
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
            DateTime? tuNgay = null;
            DateTime? denNgay = null;
            string chuTu = txtTuNgay.Text.Trim();
            if (chuTu.Length > 0)
            {
                if (!GiaoDienLichLamViec.DocNgay(chuTu, out DateTime ngayBatDau))
                {
                    BaoTrangThai("Nhập ngày bắt đầu hợp lệ (dd/MM/yyyy).", true);
                    txtTuNgay.FocusInput();
                    return false;
                }

                tuNgay = ngayBatDau.Date;
            }

            string chuDen = txtDenNgay.Text.Trim();
            if (chuDen.Length > 0)
            {
                if (!GiaoDienLichLamViec.DocNgay(chuDen, out DateTime ngayKetThuc))
                {
                    BaoTrangThai("Nhập ngày kết thúc hợp lệ (dd/MM/yyyy).", true);
                    txtDenNgay.FocusInput();
                    return false;
                }

                denNgay = ngayKetThuc.Date;
            }

            if (tuNgay.HasValue && denNgay.HasValue && tuNgay.Value > denNgay.Value)
            {
                BaoTrangThai("Khoảng thời gian không hợp lệ: Từ ngày phải nhỏ hơn hoặc bằng Đến ngày.", true);
                txtTuNgay.FocusInput();
                return false;
            }

            boLoc = new BoLoc
            {
                TuKhoa = txtTuKhoa.Text.Trim(),
                TuNgay = tuNgay,
                DenNgay = denNgay
            };
            return true;
        }

        private void DatBoLoc(BoLoc boLoc)
        {
            txtTuKhoa.Text = boLoc.TuKhoa ?? string.Empty;
            txtTuNgay.Text = boLoc.TuNgay.HasValue ? GiaoDienLichLamViec.Ngay(boLoc.TuNgay.Value) : string.Empty;
            txtDenNgay.Text = boLoc.DenNgay.HasValue ? GiaoDienLichLamViec.Ngay(boLoc.DenNgay.Value) : string.Empty;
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
            await ChayAsync(token =>
            {
                DatBoLoc(boLocDaApDung);
                coKetQua = false;
                XoaHienThi();
                return TaiAsync(boLocDaApDung, token);
            });
        }

        internal TrangThaiLichSuKham LayTrangThai()
        {
            var trangThai = new TrangThaiLichSuKham
            {
                TuKhoa = boLocDaApDung.TuKhoa,
                TuNgay = boLocDaApDung.TuNgay,
                DenNgay = boLocDaApDung.DenNgay,
                ChuTuKhoa = txtTuKhoa == null ? null : txtTuKhoa.Text,
                ChuTuNgay = txtTuNgay == null ? null : txtTuNgay.Text,
                ChuDenNgay = txtDenNgay == null ? null : txtDenNgay.Text,
                DuLieu = duLieuHienTai
            };
            if (bangLichSu != null && bangLichSu.Rows.Count > 0)
            {
                try
                {
                    int dongDau = bangLichSu.FirstDisplayedScrollingRowIndex;
                    if (dongDau >= 0 && dongDau < bangLichSu.Rows.Count)
                    {
                        trangThai.DongDau = dongDau;
                        if (bangLichSu.Rows[dongDau].DataBoundItem is LichSuKhamBacSiDTO mucDau)
                        {
                            trangThai.MaPhieuKhamDongDau = mucDau.MaPhieuKham;
                        }
                    }
                }
                catch (InvalidOperationException)
                {
                    // Lưới chưa sẵn sàng cuộn.
                }
                catch (ArgumentOutOfRangeException)
                {
                    // Lưới chưa sẵn sàng cuộn.
                }

                try
                {
                    if (bangLichSu.CurrentRow != null &&
                        bangLichSu.CurrentRow.DataBoundItem is LichSuKhamBacSiDTO mucChon)
                    {
                        trangThai.MaPhieuKhamDangChon = mucChon.MaPhieuKham;
                    }
                }
                catch (InvalidOperationException)
                {
                    // Lưới chưa sẵn sàng.
                }
            }

            return trangThai;
        }

        private void KhoiPhucViTriDanhSach(TrangThaiLichSuKham trangThai)
        {
            if (trangThai == null || bangLichSu == null || !bangLichSu.Visible || bangLichSu.Rows.Count == 0)
            {
                return;
            }

            try
            {
                int? dongDau = null;
                int? dongChon = null;
                if (trangThai.MaPhieuKhamDongDau.HasValue)
                {
                    foreach (DataGridViewRow dong in bangLichSu.Rows)
                    {
                        if (dong.DataBoundItem is LichSuKhamBacSiDTO muc &&
                            muc.MaPhieuKham == trangThai.MaPhieuKhamDongDau.Value)
                        {
                            dongDau = dong.Index;
                            break;
                        }
                    }
                }

                if (trangThai.MaPhieuKhamDangChon.HasValue)
                {
                    foreach (DataGridViewRow dong in bangLichSu.Rows)
                    {
                        if (dong.DataBoundItem is LichSuKhamBacSiDTO muc &&
                            muc.MaPhieuKham == trangThai.MaPhieuKhamDangChon.Value)
                        {
                            dongChon = dong.Index;
                            break;
                        }
                    }
                }

                if (!dongDau.HasValue && trangThai.DongDau.HasValue)
                {
                    dongDau = Math.Max(0, Math.Min(trangThai.DongDau.Value, bangLichSu.Rows.Count - 1));
                }

                if (dongChon.HasValue && dongChon.Value >= 0 && dongChon.Value < bangLichSu.Rows.Count)
                {
                    DataGridViewRow dong = bangLichSu.Rows[dongChon.Value];
                    bangLichSu.ClearSelection();
                    if (colBenhNhan != null && colBenhNhan.Index >= 0)
                    {
                        bangLichSu.CurrentCell = dong.Cells[colBenhNhan.Index];
                    }

                    dong.Selected = true;
                }

                if (dongDau.HasValue && dongDau.Value >= 0 && dongDau.Value < bangLichSu.Rows.Count)
                {
                    bangLichSu.FirstDisplayedScrollingRowIndex = dongDau.Value;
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

        private void CapNhatNut()
        {
            bool sanSang = !dangBan && !daMatQuyen;
            txtTuKhoa.Enabled = txtTuNgay.Enabled = txtDenNgay.Enabled = btnTim.Enabled = btnLamMoi.Enabled = sanSang;
            bangLichSu.Enabled = !daMatQuyen;
            if (colPhieuKham.Index >= 0)
            {
                bangLichSu.InvalidateColumn(colPhieuKham.Index);
            }

            if (colThaoTac.Index >= 0)
            {
                bangLichSu.InvalidateColumn(colThaoTac.Index);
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

            if (dongCu >= 0 && dongCu < bangLichSu.Rows.Count)
            {
                if (colPhieuKham.Index >= 0)
                {
                    bangLichSu.InvalidateCell(colPhieuKham.Index, dongCu);
                }

                bangLichSu.InvalidateCell(colThaoTac.Index, dongCu);
            }

            if (dong >= 0 && dong < bangLichSu.Rows.Count)
            {
                if (colPhieuKham.Index >= 0)
                {
                    bangLichSu.InvalidateCell(colPhieuKham.Index, dong);
                }

                bangLichSu.InvalidateCell(colThaoTac.Index, dong);
            }
        }

        private async void Bang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dangBan || daMatQuyen || !ConHienThi ||
                !(bangLichSu.Rows[e.RowIndex].DataBoundItem is LichSuKhamBacSiDTO muc))
            {
                return;
            }

            if (e.ColumnIndex == colPhieuKham.Index)
            {
                await MoPhieuKhamAsync(muc.MaPhieuKham);
                return;
            }

            if (e.ColumnIndex == colThaoTac.Index)
            {
                await MoChiTietAsync(muc.MaPhieuKham);
            }
        }

        private async Task MoPhieuKhamAsync(int maPhieuKham)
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

        private async Task MoChiTietAsync(int maPhieuKham)
        {
            await ChayAsync(async token =>
            {
                int? maPhieuKhamCanKeDon = null;
                using (var dialog = new FrmChiTietLichSuKhamBacSi(maPhieuKham))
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

        private static string MotDong(string giaTri, string thayThe)
        {
            if (string.IsNullOrWhiteSpace(giaTri))
            {
                return thayThe;
            }

            return giaTri.Replace("\r", " ").Replace("\n", " ").Replace("\t", " ").Trim();
        }

        private static string NgayGioHen(LichSuKhamBacSiDTO muc)
        {
            return GiaoDienLichLamViec.Ngay(muc.NgayHenKham) + " " + GiaoDienLichLamViec.Gio(muc.GioHenKham);
        }

        private static string ThoiDiemLap(LichSuKhamBacSiDTO muc)
        {
            return muc.NgayLapPhieuKham.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
        }

        private void Bang_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || !(bangLichSu.Rows[e.RowIndex].DataBoundItem is LichSuKhamBacSiDTO muc))
            {
                return;
            }

            if (e.ColumnIndex == colBenhNhan.Index)
            {
                e.Value = string.IsNullOrWhiteSpace(muc.TenBenhNhan) ? "—" : muc.TenBenhNhan.Trim();
            }
            else if (e.ColumnIndex == colSoDienThoai.Index)
            {
                e.Value = string.IsNullOrWhiteSpace(muc.SoDienThoaiBenhNhan) ? "—" : muc.SoDienThoaiBenhNhan.Trim();
            }
            else if (e.ColumnIndex == colNgayGioHen.Index)
            {
                e.Value = NgayGioHen(muc);
            }
            else if (e.ColumnIndex == colThoiDiemLap.Index)
            {
                e.Value = ThoiDiemLap(muc);
            }
            else if (e.ColumnIndex == colLyDo.Index)
            {
                e.Value = MotDong(muc.LyDoKham, "—");
            }
            else if (e.ColumnIndex == colChanDoan.Index)
            {
                e.Value = MotDong(muc.ChanDoan, "—");
            }
            else if (e.ColumnIndex == colPhieuKham.Index)
            {
                e.Value = "Phiếu khám";
            }
            else if (e.ColumnIndex == colThaoTac.Index)
            {
                e.Value = "Chi tiết";
            }
            else
            {
                return;
            }

            e.FormattingApplied = true;
        }

        private void Bang_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            bool laPhieuKham = e.ColumnIndex == colPhieuKham.Index;
            bool laChiTiet = e.ColumnIndex == colThaoTac.Index;
            if (e.RowIndex < 0 || (!laPhieuKham && !laChiTiet) ||
                !(bangLichSu.Rows[e.RowIndex].DataBoundItem is LichSuKhamBacSiDTO))
            {
                return;
            }

            e.Paint(e.ClipBounds, e.PaintParts & ~(DataGridViewPaintParts.ContentForeground |
                DataGridViewPaintParts.ContentBackground | DataGridViewPaintParts.Focus));
            int dpi = DeviceDpi;
            int dem = UITheme.Scale(5, dpi);
            Rectangle nut = Rectangle.Inflate(e.CellBounds, -dem, -dem);
            Font font = e.CellStyle.Font ?? bangLichSu.Font;
            bool hover = !dangBan && !daMatQuyen && dongHover == e.RowIndex;
            Color mauChu = dangBan || daMatQuyen ? UITheme.Muted : UITheme.Navy;
            string nhan = laPhieuKham ? "Phiếu khám" : "Chi tiết";
            GraphicsState state = e.Graphics.Save();
            try
            {
                e.Graphics.SetClip(Rectangle.Intersect(e.CellBounds, e.ClipBounds), CombineMode.Intersect);
                if (hover)
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    using (GraphicsPath vien = UITheme.RoundedRect(nut, UITheme.Scale(8, dpi)))
                    using (var nen = new SolidBrush(UITheme.DetailButton))
                    {
                        e.Graphics.FillPath(nen, vien);
                    }
                }

                TextRenderer.DrawText(e.Graphics, nhan, font, nut, mauChu,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
                    TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding |
                    TextFormatFlags.PreserveGraphicsClipping);
                if (bangLichSu.Focused && bangLichSu.CurrentCellAddress == new Point(e.ColumnIndex, e.RowIndex))
                {
                    ControlPaint.DrawFocusRectangle(e.Graphics, Rectangle.Inflate(nut, -2, -2), mauChu, UITheme.Surface);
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
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.ColumnIndex >= bangLichSu.Columns.Count ||
                !(bangLichSu.Rows[e.RowIndex].DataBoundItem is LichSuKhamBacSiDTO muc))
            {
                return;
            }

            if (e.ColumnIndex == colBenhNhan.Index)
            {
                e.ToolTipText = string.IsNullOrWhiteSpace(muc.TenBenhNhan) ? "Chưa cập nhật" : muc.TenBenhNhan.Trim();
            }
            else if (e.ColumnIndex == colSoDienThoai.Index)
            {
                e.ToolTipText = string.IsNullOrWhiteSpace(muc.SoDienThoaiBenhNhan)
                    ? "Chưa có số điện thoại"
                    : muc.SoDienThoaiBenhNhan.Trim();
            }
            else if (e.ColumnIndex == colNgayGioHen.Index)
            {
                e.ToolTipText = "Hẹn khám: " + GiaoDienLichLamViec.Ngay(muc.NgayHenKham) + " lúc " +
                    GiaoDienLichLamViec.Gio(muc.GioHenKham);
            }
            else if (e.ColumnIndex == colThoiDiemLap.Index)
            {
                e.ToolTipText = "Thời điểm lập phiếu khám: " +
                    muc.NgayLapPhieuKham.ToString("dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
            }
            else if (e.ColumnIndex == colLyDo.Index)
            {
                e.ToolTipText = string.IsNullOrWhiteSpace(muc.LyDoKham) ? "Chưa có lý do khám" : muc.LyDoKham.Trim();
            }
            else if (e.ColumnIndex == colChanDoan.Index)
            {
                e.ToolTipText = string.IsNullOrWhiteSpace(muc.ChanDoan) ? "Chưa có chẩn đoán" : muc.ChanDoan.Trim();
            }
            else if (e.ColumnIndex == colPhieuKham.Index)
            {
                e.ToolTipText = "Mở chi tiết phiếu khám và kê đơn thuốc cho phiếu khám này";
            }
            else if (e.ColumnIndex == colThaoTac.Index)
            {
                e.ToolTipText = "Xem chi tiết phiếu khám và lịch sử khám của bệnh nhân";
            }
        }

        private sealed class BoLoc
        {
            public string TuKhoa { get; set; }
            public DateTime? TuNgay { get; set; }
            public DateTime? DenNgay { get; set; }
        }
    }
}
