using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using LEOCare.BLL;
using LEOCare.Models;
using LoiLichKham = LEOCare.BLL.LichKhamBacSiBLL.LoiLichKhamException;

namespace LEOCare.GUI
{
    public partial class UcLichKhamCuaToi : UserControl
    {
        private readonly CancellationTokenSource vongDoi = new CancellationTokenSource();
        private readonly UserSession phienBanDau;
        private readonly ToolTip goiY = new ToolTip();
        private BoLoc boLocDaApDung = new BoLoc { TuKhoa = string.Empty };
        private bool dangBan;
        private bool daMatQuyen;
        private bool coKetQua;
        private bool dangSapXep;
        private int dongHover = -1;
        private DanhSachLichKhamBacSiDTO duLieuHienTai;
        private TrangThaiLichKhamCuaToi trangThaiKhoiPhuc;

        internal event Action<BacSiLichKhamDTO> DaXacMinhBacSi;
        internal event Action<int> YeuCauBatDauKham;
        internal event Action<int> YeuCauBatDauKhamTuChiTiet;

        internal sealed class TrangThaiLichKhamCuaToi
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
            public DanhSachLichKhamBacSiDTO DuLieu { get; set; }
            public bool CanTaiLai { get; set; }
        }

        public UcLichKhamCuaToi()
            : this(null)
        {
        }

        internal UcLichKhamCuaToi(TrangThaiLichKhamCuaToi trangThai)
        {
            phienBanDau = TaiKhoanBLL.PhienHienTai;
            InitializeComponent();
            txtTuKhoa.MaxLength = LichKhamBacSiBLL.DoDaiTuKhoa;
            cboTrangThai.Items.Add("Tất cả trạng thái");
            foreach (string trangThaiItem in TrangThaiLichHen.TatCa)
            {
                cboTrangThai.Items.Add(trangThaiItem);
            }

            lblTrangThai.ForeColor = UITheme.Muted;
            lblRong.ForeColor = UITheme.Muted;
            lblRong.AutoEllipsis = true;
            lblBacSi.ForeColor = UITheme.Muted;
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

            HienDangTai();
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
            TrangThaiLichKhamCuaToi trangThai = trangThaiKhoiPhuc;
            trangThaiKhoiPhuc = null;
            if (trangThai != null && !trangThai.CanTaiLai && trangThai.DuLieu != null)
            {
                KiemTraPhien();
                HienThiKetQua(trangThai.DuLieu, boLocDaApDung);
                KhoiPhucViTriDanhSach(trangThai);
                return;
            }

            await TaiAsync(boLocDaApDung, token);
            if (trangThai != null && ConHienThi && !daMatQuyen && !token.IsCancellationRequested)
            {
                KhoiPhucViTriDanhSach(trangThai);
            }
        });

        internal TrangThaiLichKhamCuaToi LayTrangThai()
        {
            var trangThai = new TrangThaiLichKhamCuaToi
            {
                TuKhoa = boLocDaApDung.TuKhoa,
                NgayKham = boLocDaApDung.NgayKham,
                TrangThai = boLocDaApDung.TrangThai,
                ChuTuKhoa = txtTuKhoa.Text,
                ChuNgay = txtNgay.Text,
                ChiSoTrangThai = cboTrangThai.SelectedIndex,
                DuLieu = duLieuHienTai
            };
            if (bangLichKham != null)
            {
                try
                {
                    if (bangLichKham.Rows.Count > 0)
                    {
                        int dongDau = bangLichKham.FirstDisplayedScrollingRowIndex;
                        if (dongDau >= 0 && dongDau < bangLichKham.Rows.Count)
                        {
                            trangThai.DongDau = dongDau;
                            if (bangLichKham.Rows[dongDau].DataBoundItem is LichKhamBacSiDTO mucDau)
                            {
                                trangThai.MaLichHenDongDau = mucDau.MaLichHen;
                            }
                        }

                        if (bangLichKham.CurrentRow != null &&
                            bangLichKham.CurrentRow.DataBoundItem is LichKhamBacSiDTO mucChon)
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

        private void KhoiPhucViTriDanhSach(TrangThaiLichKhamCuaToi trangThai)
        {
            if (trangThai == null || bangLichKham == null || !bangLichKham.Visible ||
                bangLichKham.Rows.Count == 0)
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
                    dongDau = Math.Max(0, Math.Min(trangThai.DongDau, bangLichKham.Rows.Count - 1));
                }

                if (dongChon.HasValue)
                {
                    DataGridViewRow dong = bangLichKham.Rows[dongChon.Value];
                    bangLichKham.ClearSelection();
                    if (colChiTiet != null && colChiTiet.Index >= 0)
                    {
                        bangLichKham.CurrentCell = dong.Cells[colChiTiet.Index];
                    }

                    dong.Selected = true;
                }

                if (dongDau.HasValue && dongDau.Value >= 0 && dongDau.Value < bangLichKham.Rows.Count)
                {
                    bangLichKham.FirstDisplayedScrollingRowIndex = dongDau.Value;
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

        private int? TimDongTheoMaLichHen(int? maLichHen)
        {
            if (!maLichHen.HasValue || bangLichKham == null)
            {
                return null;
            }

            foreach (DataGridViewRow dong in bangLichKham.Rows)
            {
                if (dong.DataBoundItem is LichKhamBacSiDTO muc && muc.MaLichHen == maLichHen.Value)
                {
                    return dong.Index;
                }
            }

            return null;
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
            if (bangLichKham == null)
            {
                return;
            }

            int dpi = DeviceDpi;
            foreach (ModernButton nut in new[] { btnTim, btnLamMoi })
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
            bangLichKham.DefaultCellStyle.Padding = bangLichKham.ColumnHeadersDefaultCellStyle.Padding = padding;
            bangLichKham.RowTemplate.Height = UITheme.Scale(54, dpi);
            foreach (DataGridViewRow dong in bangLichKham.Rows)
            {
                dong.Height = bangLichKham.RowTemplate.Height;
            }

            Font fontDau = bangLichKham.ColumnHeadersDefaultCellStyle.Font ?? bangLichKham.Font;
            foreach (DataGridViewColumn cot in bangLichKham.Columns)
            {
                cot.MinimumWidth = TextRenderer.MeasureText(cot.HeaderText, fontDau).Width + UITheme.Scale(26, dpi);
            }

            colNgay.MinimumWidth = Math.Max(colNgay.MinimumWidth, UITheme.Scale(96, dpi));
            colGio.MinimumWidth = Math.Max(colGio.MinimumWidth, UITheme.Scale(66, dpi));
            colBenhNhan.MinimumWidth = Math.Max(colBenhNhan.MinimumWidth, UITheme.Scale(160, dpi));
            colLyDo.MinimumWidth = Math.Max(colLyDo.MinimumWidth, UITheme.Scale(150, dpi));
            colTrangThai.MinimumWidth = Math.Max(colTrangThai.MinimumWidth,
                RongNhan(TrangThaiLichHen.TatCa.Select(trangThai => GiaoDienLichKham.NhanTrangThai(trangThai).Chu), dpi));
            foreach (DataGridViewColumn cot in new DataGridViewColumn[] { colNgay, colGio, colTrangThai })
            {
                cot.Width = cot.MinimumWidth;
            }

            colBatDau.Width = Math.Max(colBatDau.MinimumWidth,
                TextRenderer.MeasureText("Bắt đầu khám", bangLichKham.Font).Width + UITheme.Scale(32, dpi));
            colBatDau.MinimumWidth = colBatDau.Width;
            colChiTiet.Width = Math.Max(colChiTiet.MinimumWidth,
                TextRenderer.MeasureText(colChiTiet.Text, bangLichKham.Font).Width + UITheme.Scale(28, dpi));
            colChiTiet.MinimumWidth = colChiTiet.Width;
            SapXepTrang();
        }

        private int RongNhan(IEnumerable<string> nhan, int dpi)
        {
            int rong = 0;
            foreach (string chu in nhan)
            {
                rong = Math.Max(rong, TextRenderer.MeasureText(chu, bangLichKham.Font).Width);
            }

            return rong + UITheme.Scale(40, dpi);
        }

        private void SapXepTrang()
        {
            if (!ConHienThi || dangSapXep || pnlTrang == null || boCuc == null || bangLichKham == null)
            {
                return;
            }

            dangSapXep = true;
            try
            {
                int dpi = DeviceDpi;
                boCuc.RowStyles[0].Height = UITheme.Scale(36, dpi);
                int caoKhungLoc = khungLoc.Padding.Vertical + (int)bangLoc.RowStyles[0].Height +
                    (int)bangLoc.RowStyles[1].Height;
                noiDung.RowStyles[0].Height = UITheme.Scale(36, dpi);
                noiDung.RowStyles[1].Height = caoKhungLoc + khungLoc.Margin.Bottom;
                noiDung.RowStyles[2].Height = UITheme.Scale(26, dpi);
                int caoToiThieu = boCuc.Padding.Vertical + theNoiDung.Padding.Vertical +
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
            catch (LoiLichKham ex)
            {
                if (ConHienThi)
                {
                    BaoTrangThai(ex.Message, true);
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
            BaoTrangThai("Đang tải lịch khám…");
            if (!coKetQua)
            {
                HienDangTai();
            }

            try
            {
                DanhSachLichKhamBacSiDTO duLieu = await LichKhamBacSiBLL.TaiAsync(boLoc.TuKhoa, boLoc.NgayKham,
                    boLoc.TrangThai, token);
                if (!ConHienThi || token.IsCancellationRequested)
                {
                    return;
                }

                KiemTraPhien();
                HienThiKetQua(duLieu, boLoc);
            }
            catch (LoiLichKham ex)
            {
                if (ConHienThi)
                {
                    KiemTraPhien();
                    if (bangLichKham.DataSource != null)
                    {
                        BaoTrangThai($"{ex.Message} Đang hiển thị kết quả lần trước.", true);
                    }
                    else
                    {
                        BaoTrangThai(ex.Message, true);
                        lblBacSi.Text = "Không thể tải lịch khám";
                        HienTrangThaiRong(UIIcon.Search, "Không thể tải lịch khám. Hãy bấm Làm mới.");
                    }
                }
            }
        }

        private void HienThiKetQua(DanhSachLichKhamBacSiDTO duLieu, BoLoc boLoc)
        {
            boLocDaApDung = boLoc;
            duLieuHienTai = duLieu;
            lblBacSi.Text = GiaoDienLichKham.MoTaBacSi(duLieu.BacSi);
            if (duLieu.BacSi != null)
            {
                DaXacMinhBacSi?.Invoke(duLieu.BacSi);
            }

            coKetQua = true;
            DatHover(-1);
            DatLuaChonTrangThai(boLoc.TrangThai);
            SapXepTrang();
            bangLichKham.DataSource = null;
            bangLichKham.DataSource = duLieu.DanhSach;
            bangLichKham.ClearSelection();
            bool rong = duLieu.DanhSach.Count == 0;
            bool coLoc = boLoc.TuKhoa.Length > 0 || boLoc.NgayKham.HasValue || boLoc.TrangThai != null;
            if (rong)
            {
                HienTrangThaiRong(coLoc ? UIIcon.Search : UIIcon.Appointment,
                    coLoc ? "Không tìm thấy lịch khám phù hợp." : "Chưa có lịch khám nào được phân công.");
            }
            else
            {
                pnlRong.Visible = false;
                bangLichKham.Visible = true;
            }

            BaoTrangThai($"{duLieu.DanhSach.Count:N0} lịch khám");
        }

        private void HienDangTai()
        {
            lblBacSi.Text = "Đang xác minh tài khoản…";
            HienTrangThaiRong(UIIcon.Schedule, "Đang tải lịch khám…");
        }

        private void HienTrangThaiRong(UIIcon icon, string thongBao)
        {
            iconRong.Icon = icon;
            lblRong.Text = thongBao;
            goiY.SetToolTip(lblRong, thongBao ?? string.Empty);
            pnlRong.Visible = true;
            bangLichKham.Visible = false;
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
                    MatQuyen(ex.Message, "Không có quyền truy cập");
                    break;
                default:
                    MatQuyen(ex.Message, "Tài khoản bác sĩ không hoạt động");
                    break;
            }
        }

        private void HienLoiLienKetHoSo(LoiXacMinhBacSiException ex)
        {
            coKetQua = false;
            DatHover(-1);
            bangLichKham.DataSource = null;
            lblBacSi.Text = ex.LyDo == LyDoXacMinhBacSi.ThieuHoSoBacSi
                ? "Chưa liên kết hồ sơ bác sĩ"
                : "Liên kết hồ sơ bác sĩ không hợp lệ";
            HienTrangThaiRong(UIIcon.Doctor, ex.Message);
            BaoTrangThai(ex.Message, true);
            CapNhatNut();
        }

        private void MatQuyen(string thongBao, string nhanBacSi = "Không có quyền truy cập")
        {
            if (!ConHienThi || daMatQuyen)
            {
                return;
            }

            daMatQuyen = true;
            coKetQua = false;
            vongDoi.Cancel();
            XoaHienThi();
            boLocDaApDung = new BoLoc { TuKhoa = string.Empty };
            DatBoLoc(boLocDaApDung);
            lblBacSi.Text = string.IsNullOrWhiteSpace(nhanBacSi) ? "Không có quyền truy cập" : nhanBacSi;
            HienTrangThaiRong(UIIcon.Appointment,
                string.IsNullOrWhiteSpace(thongBao) ? "Bạn không có quyền truy cập khu vực bác sĩ." : thongBao);
            BaoTrangThai("Không thể truy cập lịch khám.", true);
            SapXepTrang();
            CapNhatNut();
        }

        private void XoaHienThi()
        {
            DatHover(-1);
            bangLichKham.DataSource = null;
            bangLichKham.Visible = pnlRong.Visible = false;
            lblRong.Text = string.Empty;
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
            await ChayAsync(token =>
            {
                DatBoLoc(boLocDaApDung);
                coKetQua = false;
                XoaHienThi();
                return TaiAsync(boLocDaApDung, token);
            });
        }

        private async void Bang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dangBan || daMatQuyen || !ConHienThi ||
                !(bangLichKham.Rows[e.RowIndex].DataBoundItem is LichKhamBacSiDTO muc))
            {
                return;
            }

            if (e.ColumnIndex == colBatDau.Index)
            {
                if (muc.DuDieuKienBatDau && muc.MaLichHen > 0)
                {
                    BaoTrangThai($"Đang chuyển đến bắt đầu khám lịch hẹn #{muc.MaLichHen}…");
                    YeuCauBatDauKham?.Invoke(muc.MaLichHen);
                }
                else if (CanXemPhieuNhanh(muc))
                {
                    int maPhieuKham = muc.MaPhieuKham.Value;
                    await ChayAsync(token => MoPhieuKhamAsync(maPhieuKham, token));
                }

                return;
            }

            if (e.ColumnIndex != colChiTiet.Index)
            {
                return;
            }

            await ChayAsync(token =>
            {
                int? maLichHenCanBatDau = null;
                using (var dialog = new FrmChiTietLichKhamCuaToi(muc.MaLichHen))
                {
                    dialog.ShowDialog((IWin32Window)FindForm() ?? this);
                    if (dialog.LoiQuyen != null)
                    {
                        MatQuyen(dialog.LoiQuyen);
                    }
                    else if (dialog.LoiXacMinh != null)
                    {
                        XuLyXacMinh(dialog.LoiXacMinh);
                    }
                    else
                    {
                        maLichHenCanBatDau = dialog.MaLichHenYeuCauBatDau;
                    }
                }

                if (maLichHenCanBatDau.HasValue && ConHienThi && !daMatQuyen)
                {
                    BaoTrangThai($"Đang chuyển đến bắt đầu khám lịch hẹn #{maLichHenCanBatDau.Value}…");
                    YeuCauBatDauKhamTuChiTiet?.Invoke(maLichHenCanBatDau.Value);
                }

                return Task.CompletedTask;
            });
        }

        private async Task MoPhieuKhamAsync(int maPhieuKham, CancellationToken token)
        {
            using (var dialog = new FrmChiTietPhieuKhamBacSi(maPhieuKham, false))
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

                if (dialog.CanTaiLai && ConHienThi && !daMatQuyen && !string.IsNullOrWhiteSpace(dialog.ThongBaoLoi))
                {
                    BaoTrangThai(dialog.ThongBaoLoi, true);
                }
            }

            await Task.CompletedTask;
        }

        private static bool CoTheBatDauNhanh(LichKhamBacSiDTO muc)
        {
            return muc != null && muc.DuDieuKienBatDau;
        }

        private static bool CanXemPhieuNhanh(LichKhamBacSiDTO muc)
        {
            return muc != null && !muc.DuDieuKienBatDau &&
                muc.TrangThai == TrangThaiLichHen.HoanThanh && muc.MaPhieuKham.HasValue;
        }

        private static string LayNhanNhanh(LichKhamBacSiDTO muc)
        {
            if (CoTheBatDauNhanh(muc))
            {
                return "Bắt đầu khám";
            }

            return CanXemPhieuNhanh(muc) ? "Xem phiếu" : null;
        }

        private void CapNhatNut()
        {
            bool sanSang = !dangBan && !daMatQuyen;
            txtTuKhoa.Enabled = txtNgay.Enabled = cboTrangThai.Enabled = btnTim.Enabled = btnLamMoi.Enabled = sanSang;
            bangLichKham.Enabled = !daMatQuyen;
            if (colBatDau.Index >= 0)
            {
                bangLichKham.InvalidateColumn(colBatDau.Index);
            }

            if (colChiTiet.Index >= 0)
            {
                bangLichKham.InvalidateColumn(colChiTiet.Index);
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
            if (dongCu >= 0 && dongCu < bangLichKham.Rows.Count)
            {
                if (colBatDau.Index >= 0)
                {
                    bangLichKham.InvalidateCell(colBatDau.Index, dongCu);
                }

                bangLichKham.InvalidateCell(colChiTiet.Index, dongCu);
            }

            if (dong >= 0 && dong < bangLichKham.Rows.Count)
            {
                if (colBatDau.Index >= 0)
                {
                    bangLichKham.InvalidateCell(colBatDau.Index, dong);
                }

                bangLichKham.InvalidateCell(colChiTiet.Index, dong);
            }
        }

        private void Bang_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || !(bangLichKham.Rows[e.RowIndex].DataBoundItem is LichKhamBacSiDTO muc))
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
            else
            {
                return;
            }

            e.FormattingApplied = true;
        }

        private void Bang_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || !(bangLichKham.Rows[e.RowIndex].DataBoundItem is LichKhamBacSiDTO muc))
            {
                return;
            }

            if (e.ColumnIndex == colBatDau.Index)
            {
                VeNutNhanh(e, muc);
                return;
            }

            if (e.ColumnIndex == colChiTiet.Index)
            {
                VeNutChiTiet(e);
                return;
            }

            Font font = e.CellStyle.Font ?? bangLichKham.Font;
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

        private void Bang_CellToolTipTextNeeded(object sender, DataGridViewCellToolTipTextNeededEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.ColumnIndex >= bangLichKham.Columns.Count ||
                !(bangLichKham.Rows[e.RowIndex].DataBoundItem is LichKhamBacSiDTO muc))
            {
                return;
            }

            if (e.ColumnIndex == colNgay.Index || e.ColumnIndex == colGio.Index)
            {
                e.ToolTipText = GiaoDienLichLamViec.Ngay(muc.NgayKham) + " lúc " + GiaoDienLichLamViec.Gio(muc.GioKham);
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
            else if (e.ColumnIndex == colBatDau.Index)
            {
                if (muc.DuDieuKienBatDau)
                {
                    e.ToolTipText = "Bắt đầu khám cho lịch hẹn này";
                }
                else if (muc.TrangThai == TrangThaiLichHen.HoanThanh && muc.MaPhieuKham.HasValue)
                {
                    e.ToolTipText = "Xem phiếu khám";
                }
                else if (muc.TrangThai == TrangThaiLichHen.DaHuy)
                {
                    e.ToolTipText = "Lịch hẹn đã bị hủy, không thể bắt đầu khám.";
                }
                else if (muc.TrangThai == TrangThaiLichHen.ChoXacNhan)
                {
                    e.ToolTipText = "Lịch hẹn chưa được xác nhận, không thể bắt đầu khám.";
                }
                else if (muc.TrangThai == TrangThaiLichHen.HoanThanh)
                {
                    e.ToolTipText = "Lịch hẹn đã hoàn thành nhưng chưa có phiếu khám.";
                }
                else if (muc.MaPhieuKham.HasValue)
                {
                    e.ToolTipText = "Lịch hẹn đã có phiếu khám, không thể bắt đầu khám lại.";
                }
                else
                {
                    e.ToolTipText = "Chưa đến giờ khám. Chỉ có thể bắt đầu khám khi đã đến ngày giờ hẹn.";
                }
            }
            else if (e.ColumnIndex == colChiTiet.Index)
            {
                e.ToolTipText = "Xem chi tiết lịch hẹn";
            }
        }

        private void VeNutNhanh(DataGridViewCellPaintingEventArgs e, LichKhamBacSiDTO muc)
        {
            e.Paint(e.ClipBounds, e.PaintParts & ~(DataGridViewPaintParts.ContentForeground |
                DataGridViewPaintParts.ContentBackground | DataGridViewPaintParts.Focus));
            int dpi = DeviceDpi;
            int dem = UITheme.Scale(6, dpi);
            Rectangle nut = Rectangle.Inflate(e.CellBounds, -dem, -dem);
            Font font = e.CellStyle.Font ?? bangLichKham.Font;
            string nhan = LayNhanNhanh(muc);
            GraphicsState state = e.Graphics.Save();
            try
            {
                e.Graphics.SetClip(Rectangle.Intersect(e.CellBounds, e.ClipBounds), CombineMode.Intersect);
                if (nhan == null)
                {
                    TextRenderer.DrawText(e.Graphics, "—", font, nut, UITheme.Muted,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
                        TextFormatFlags.NoPrefix | TextFormatFlags.PreserveGraphicsClipping);
                    e.Handled = true;
                    return;
                }

                bool batDau = CoTheBatDauNhanh(muc);
                bool hover = !dangBan && !daMatQuyen && dongHover == e.RowIndex;
                Color nen;
                Color chu;
                if (dangBan || daMatQuyen)
                {
                    nen = UITheme.NeutralButton;
                    chu = UITheme.Muted;
                }
                else if (batDau)
                {
                    nen = hover ? UITheme.TealHover : UITheme.Teal;
                    chu = Color.White;
                }
                else
                {
                    nen = hover ? UITheme.DetailButtonHover : UITheme.DetailButton;
                    chu = UITheme.Navy;
                }

                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath path = UITheme.RoundedRect(nut, UITheme.Scale(8, dpi)))
                using (var brush = new SolidBrush(nen))
                {
                    e.Graphics.FillPath(brush, path);
                }

                using (var fontNut = new Font(font.FontFamily, 9F, FontStyle.Bold))
                {
                    TextRenderer.DrawText(e.Graphics, nhan, fontNut, nut, chu,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
                        TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding |
                        TextFormatFlags.PreserveGraphicsClipping);
                }

                if (bangLichKham.Focused &&
                    bangLichKham.CurrentCellAddress == new Point(e.ColumnIndex, e.RowIndex))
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

        private void VeNutChiTiet(DataGridViewCellPaintingEventArgs e)
        {
            e.Paint(e.ClipBounds, e.PaintParts & ~(DataGridViewPaintParts.ContentForeground |
                DataGridViewPaintParts.ContentBackground | DataGridViewPaintParts.Focus));
            int dpi = DeviceDpi;
            int dem = UITheme.Scale(6, dpi);
            Rectangle nut = Rectangle.Inflate(e.CellBounds, -dem, -dem);
            Font font = e.CellStyle.Font ?? bangLichKham.Font;
            bool hover = !dangBan && dongHover == e.RowIndex;
            Color mauChu = dangBan ? UITheme.Muted : UITheme.Navy;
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

                TextRenderer.DrawText(e.Graphics, colChiTiet.Text, font, nut, mauChu,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
                    TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding |
                    TextFormatFlags.PreserveGraphicsClipping);
                if (bangLichKham.Focused && bangLichKham.CurrentCellAddress == new Point(e.ColumnIndex, e.RowIndex))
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

        private sealed class BoLoc
        {
            public string TuKhoa { get; set; }
            public DateTime? NgayKham { get; set; }
            public string TrangThai { get; set; }
        }
    }

    internal static class GiaoDienLichKham
    {
        internal static (string Chu, Color Nen, Color MauChu) NhanTrangThai(string trangThai)
        {
            switch (trangThai)
            {
                case TrangThaiLichHen.ChoXacNhan:
                    return ("Chờ xác nhận", UITheme.WarningLight, UITheme.WarningInk);
                case TrangThaiLichHen.DaXacNhan:
                    return ("Đã xác nhận", Color.FromArgb(229, 239, 254), Color.FromArgb(35, 76, 143));
                case TrangThaiLichHen.HoanThanh:
                    return ("Hoàn thành", UITheme.TealLight, UITheme.Teal);
                case TrangThaiLichHen.DaHuy:
                    return ("Đã hủy", UITheme.DangerLight, UITheme.Danger);
                default:
                    return (string.IsNullOrWhiteSpace(trangThai) ? "Chưa cập nhật" : trangThai,
                        UITheme.NeutralButton, UITheme.Muted);
            }
        }

        internal static string MoTaBacSi(BacSiLichKhamDTO bacSi)
        {
            if (bacSi == null)
            {
                return "Bác sĩ";
            }

            string moTa = string.IsNullOrWhiteSpace(bacSi.HoTen) ? "Bác sĩ" : bacSi.HoTen.Trim();
            if (!string.IsNullOrWhiteSpace(bacSi.TenChuyenKhoa))
            {
                moTa += " - " + bacSi.TenChuyenKhoa.Trim();
            }

            return moTa;
        }

        internal static string MoTaBenhNhan(string hoTenBenhNhan, string soDienThoai)
        {
            return string.IsNullOrWhiteSpace(soDienThoai)
                ? hoTenBenhNhan ?? string.Empty
                : (hoTenBenhNhan ?? string.Empty) + "\n" + soDienThoai;
        }

        internal static string MoTaBenhNhanMotDong(string hoTenBenhNhan, string soDienThoai)
        {
            string hoTen = string.IsNullOrWhiteSpace(hoTenBenhNhan) ? "Chưa cập nhật" : hoTenBenhNhan;
            return string.IsNullOrWhiteSpace(soDienThoai) ? hoTen : hoTen + " - " + soDienThoai;
        }

        internal static string NoiDung(string giaTri)
        {
            return string.IsNullOrWhiteSpace(giaTri) ? "Không có thông tin" : giaTri.Trim();
        }

        internal static void VeHaiDong(Graphics graphics, Rectangle o, Rectangle clip, Font font, int dpi,
            string dong1, string dong2, Color mauChinh, Color mauPhu, string thayThe)
        {
            int le = UITheme.Scale(10, dpi);
            int phai = UITheme.Scale(6, dpi);
            int rong = o.Width - le - phai;
            if (rong <= 0)
            {
                return;
            }

            dong1 = string.IsNullOrWhiteSpace(dong1) ? "—" : dong1;
            dong2 = string.IsNullOrWhiteSpace(dong2) ? thayThe : dong2;
            int caoDong = (int)Math.Ceiling(font.GetHeight(graphics));
            int tong = caoDong * 2;
            int y = o.Top + Math.Max(0, (o.Height - tong) / 2);
            const TextFormatFlags flags = TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix |
                TextFormatFlags.NoPadding | TextFormatFlags.PreserveGraphicsClipping;
            GraphicsState state = graphics.Save();
            try
            {
                graphics.SetClip(Rectangle.Intersect(o, clip), CombineMode.Intersect);
                TextRenderer.DrawText(graphics, dong1, font, new Rectangle(o.Left + le, y, rong, caoDong), mauChinh, flags);
                TextRenderer.DrawText(graphics, dong2, font, new Rectangle(o.Left + le, y + caoDong, rong, caoDong),
                    mauPhu, flags);
            }
            finally
            {
                graphics.Restore(state);
            }
        }

        internal static void VeNhan(Graphics graphics, Rectangle o, Rectangle clip, Font font, int dpi,
            (string Chu, Color Nen, Color MauChu) nhan, bool canLe)
        {
            int dem = UITheme.Scale(9, dpi);
            int le = UITheme.Scale(10, dpi);
            int cao = Math.Min(o.Height - 2, UITheme.Scale(24, dpi));
            int benTrai = canLe ? o.Left + le : o.Left;
            int rongToiDa = canLe ? Math.Max(0, o.Right - dem - benTrai) : Math.Max(0, o.Right - benTrai);
            int rong = Math.Min(rongToiDa, TextRenderer.MeasureText(nhan.Chu, font).Width + 2 * dem);
            if (cao <= 2 || rong <= 2 * dem)
            {
                return;
            }

            var vung = new Rectangle(benTrai, o.Top + (o.Height - cao) / 2, rong, cao);
            GraphicsState state = graphics.Save();
            try
            {
                graphics.SetClip(Rectangle.Intersect(o, clip), CombineMode.Intersect);
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath path = UITheme.RoundedRect(vung, cao / 2F))
                using (var brush = new SolidBrush(nhan.Nen))
                {
                    graphics.FillPath(brush, path);
                }

                TextRenderer.DrawText(graphics, nhan.Chu, font, Rectangle.Inflate(vung, -dem, 0), nhan.MauChu,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
                    TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.PreserveGraphicsClipping);
            }
            finally
            {
                graphics.Restore(state);
            }
        }

        internal static void TaoKhungDoc(Form form, string tieuDe, string moTa, Control noiDung, Label thongBao,
            ModernButton nutDong, ModernButton nutPhu = null, ModernButton nutPhu2 = null)
        {
            form.SuspendLayout();
            form.Font = new Font("Segoe UI", 9F);
            form.AutoScaleDimensions = new SizeF(7F, 15F);
            form.AutoScaleMode = AutoScaleMode.Font;
            form.Text = tieuDe;
            form.BackColor = UITheme.Surface;
            form.ClientSize = new Size(640, 600);
            form.MinimumSize = new Size(520, 480);
            form.StartPosition = FormStartPosition.CenterParent;
            form.MinimizeBox = form.MaximizeBox = form.ShowInTaskbar = false;

            var khung = GiaoDienLichLamViec.MotCot();
            khung.Padding = new Padding(20, 16, 20, 14);
            khung.RowCount = 4;
            khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
            khung.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));

            var dau = new TableLayoutPanel
            {
                ColumnCount = 2, RowCount = 2, Dock = DockStyle.Fill, Margin = new Padding(0)
            };
            dau.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 56F));
            dau.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            dau.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            dau.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            var icon = new ModernIconBadge
            {
                Icon = UIIcon.Appointment, Size = new Size(44, 44), Anchor = AnchorStyles.Left,
                BackColor = UITheme.Surface
            };
            dau.Controls.Add(icon, 0, 0);
            dau.SetRowSpan(icon, 2);
            Label nhanTieuDe = GiaoDienLichLamViec.Nhan(tieuDe, true);
            nhanTieuDe.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            dau.Controls.Add(nhanTieuDe, 1, 0);
            Label nhanMoTa = GiaoDienLichLamViec.Nhan(moTa);
            nhanMoTa.ForeColor = UITheme.Muted;
            dau.Controls.Add(nhanMoTa, 1, 1);

            var chan = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, WrapContents = false,
                Margin = new Padding(0), BackColor = UITheme.Surface
            };
            nutDong.DialogResult = DialogResult.Cancel;
            nutDong.Margin = new Padding(0);
            chan.Controls.Add(nutDong);
            if (nutPhu != null)
            {
                nutPhu.Margin = new Padding(0, 0, 8, 0);
                chan.Controls.Add(nutPhu);
            }

            if (nutPhu2 != null)
            {
                nutPhu2.Margin = new Padding(0, 0, 8, 0);
                chan.Controls.Add(nutPhu2);
            }

            form.CancelButton = nutDong;
            form.AcceptButton = nutDong;

            khung.Controls.Add(dau, 0, 0);
            khung.Controls.Add(noiDung, 0, 1);
            khung.Controls.Add(thongBao, 0, 2);
            khung.Controls.Add(chan, 0, 3);
            form.Controls.Add(khung);
            EventHandler datNut = (sender, e) =>
            {
                GiaoDienLichLamViec.DatRongNut(nutDong, form.DeviceDpi);
                if (nutPhu != null)
                {
                    GiaoDienLichLamViec.DatRongNut(nutPhu, form.DeviceDpi);
                }

                if (nutPhu2 != null)
                {
                    GiaoDienLichLamViec.DatRongNut(nutPhu2, form.DeviceDpi);
                }
            };
            form.Load += (sender, e) =>
            {
                datNut(sender, e);
                Rectangle vungLamViec = Screen.FromControl(form.Owner ?? form).WorkingArea;
                if (form.Height > vungLamViec.Height)
                {
                    form.Height = vungLamViec.Height;
                    form.Top = vungLamViec.Top;
                }
            };
            form.DpiChanged += (sender, e) => datNut(sender, e);
            datNut(form, EventArgs.Empty);
            form.ResumeLayout(true);
        }
    }
}
