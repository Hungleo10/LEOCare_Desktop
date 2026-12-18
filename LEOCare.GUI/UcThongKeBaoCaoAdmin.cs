using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using LEOCare.BLL;
using LEOCare.Models;
using LoiBaoCao = LEOCare.BLL.BaoCaoAdminBLL.LoiBaoCaoException;

namespace LEOCare.GUI
{
    public partial class UcThongKeBaoCaoAdmin : UserControl
    {
        private static readonly Font FontChuGiai = new Font("Segoe UI", 8.25F);

        private readonly CancellationTokenSource vongDoi = new CancellationTokenSource();
        private readonly UserSession phienBanDau;
        private readonly ToolTip goiY = new ToolTip();
        private BoLoc boLocDaApDung;
        private List<BacSiLocBaoCaoDTO> dsBacSi = new List<BacSiLocBaoCaoDTO>();
        private List<ChuyenKhoaBaoCaoDTO> dsChuyenKhoa = new List<ChuyenKhoaBaoCaoDTO>();
        private bool dangBan;
        private bool daMatQuyen;
        private bool dangSapXep;
        private bool dangXepDoc;
        private bool daKhoiTaoBoCuc;

        public UcThongKeBaoCaoAdmin()
        {
            phienBanDau = TaiKhoanBLL.PhienHienTai;
            InitializeComponent();

            DateTime homNay = BaoCaoAdminBLL.HomNay;
            boLocDaApDung = new BoLoc
            {
                TuNgay = homNay.AddDays(-(BaoCaoAdminBLL.SoNgayMacDinh - 1)),
                DenNgay = homNay
            };
            lblTrangThai.ForeColor = UITheme.Muted;
            DatBoLoc(boLocDaApDung);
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

        internal Task TaiLanDauAsync() => ChayAsync(token => TaiAsync(boLocDaApDung, token));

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
            if (boCuc == null || btnTim == null)
            {
                return;
            }

            int dpi = DeviceDpi;
            GiaoDienLichLamViec.DatRongNut(btnTim, dpi);
            GiaoDienLichLamViec.DatRongNut(btnLamMoi, dpi);

            int gap = UITheme.Scale(14, dpi);
            foreach (Label nhan in new[] { lblTuNgay, lblDenNgay, lblBacSi, lblChuyenKhoa })
            {
                nhan.Margin = new Padding(0, 0, gap, UITheme.Scale(2, dpi));
            }

            txtTuNgay.Margin = txtDenNgay.Margin = new Padding(0, 0, gap, 0);
            cboBacSi.Margin = cboChuyenKhoa.Margin = new Padding(0, UITheme.Scale(2, dpi), gap, 0);
            thanhLoc.Margin = new Padding(0, UITheme.Scale(2, dpi), 0, 0);
            theLoc.Padding = new Padding(UITheme.Scale(14, dpi), UITheme.Scale(10, dpi), UITheme.Scale(14, dpi),
                UITheme.Scale(10, dpi));
            bangLoc.RowStyles[0].Height = UITheme.Scale(18, dpi);
            bangLoc.RowStyles[1].Height = UITheme.Scale(40, dpi);

            dgvThoiGian.ColumnHeadersHeight = UITheme.Scale(46, dpi);
            dgvThoiGian.RowTemplate.Height = UITheme.Scale(32, dpi);
            foreach (DataGridViewRow dong in dgvThoiGian.Rows)
            {
                dong.Height = dgvThoiGian.RowTemplate.Height;
            }

            SapXepTrang();
        }

        private void SapXepTrang()
        {
            if (!ConHienThi || dangSapXep || pnlTrang == null || boCuc == null || bangBieuDo == null)
            {
                return;
            }

            dangSapXep = true;
            try
            {
                int dpi = DeviceDpi;
                int rongTrang = Math.Max(1, pnlTrang.ClientSize.Width - SystemInformation.VerticalScrollBarWidth -
                    boCuc.Padding.Horizontal);
                bool xepDoc = rongTrang < UITheme.Scale(900, dpi);
                if (!daKhoiTaoBoCuc || dangXepDoc != xepDoc)
                {
                    XepLaiCap(bangBieuDo, theBieuDo1, theBieuDo2, xepDoc, 50F, 50F);
                    dangXepDoc = xepDoc;
                    daKhoiTaoBoCuc = true;
                }

                boCuc.RowStyles[0].Height = UITheme.Scale(36, dpi);
                int caoLoc = theLoc.Padding.Vertical + (int)bangLoc.RowStyles[0].Height +
                    (int)bangLoc.RowStyles[1].Height + theLoc.Margin.Bottom;
                boCuc.RowStyles[1].Height = caoLoc;
                boCuc.RowStyles[2].Height = UITheme.Scale(26, dpi);
                boCuc.RowStyles[3].Height = xepDoc ? UITheme.Scale(724, dpi) : UITheme.Scale(392, dpi);
                boCuc.RowStyles[4].Height = UITheme.Scale(320, dpi);

                int tong = boCuc.Padding.Vertical;
                for (int i = 0; i < boCuc.RowStyles.Count; i++)
                {
                    tong += (int)Math.Ceiling(boCuc.RowStyles[i].Height);
                }

                boCuc.Height = Math.Max(tong, pnlTrang.ClientSize.Height);
            }
            finally
            {
                dangSapXep = false;
            }
        }

        private static void XepLaiCap(TableLayoutPanel bang, Control trai, Control phai, bool xepDoc, float tiLeTrai,
            float tiLePhai)
        {
            bang.SuspendLayout();
            try
            {
                bang.Controls.Clear();
                bang.ColumnStyles.Clear();
                bang.RowStyles.Clear();
                if (xepDoc)
                {
                    bang.ColumnCount = 1;
                    bang.RowCount = 2;
                    bang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
                    bang.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
                    bang.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
                    trai.Margin = new Padding(0, 0, 0, 12);
                    phai.Margin = new Padding(0, 0, 0, 12);
                    bang.Controls.Add(trai, 0, 0);
                    bang.Controls.Add(phai, 0, 1);
                }
                else
                {
                    bang.ColumnCount = 2;
                    bang.RowCount = 1;
                    bang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, tiLeTrai));
                    bang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, tiLePhai));
                    bang.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
                    trai.Margin = new Padding(0, 0, 12, 12);
                    phai.Margin = new Padding(0, 0, 0, 12);
                    bang.Controls.Add(trai, 0, 0);
                    bang.Controls.Add(phai, 1, 0);
                }
            }
            finally
            {
                bang.ResumeLayout(true);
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
            catch (LoiBaoCao ex)
            {
                if (ConHienThi)
                {
                    HienLoiTatCa(ex.Message);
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
            if (!ReferenceEquals(phienBanDau, TaiKhoanBLL.YeuCauVaiTro(TaiKhoanBLL.VaiTroAdmin)))
            {
                throw new UnauthorizedAccessException("Phiên quản trị đã thay đổi.");
            }
        }

        private async Task TaiAsync(BoLoc boLoc, CancellationToken token)
        {
            BaoTrangThai("Đang tải dữ liệu báo cáo…");
            HienDangTaiTatCa();
            BaoCaoAdminDTO duLieu = await BaoCaoAdminBLL.TaiAsync(boLoc.TuNgay, boLoc.DenNgay, boLoc.MaBacSi,
                boLoc.MaChuyenKhoa, token);
            if (!ConHienThi || token.IsCancellationRequested)
            {
                return;
            }

            KiemTraPhien();
            boLocDaApDung = boLoc;
            dsBacSi = new List<BacSiLocBaoCaoDTO>(duLieu.BacSi);
            dsChuyenKhoa = new List<ChuyenKhoaBaoCaoDTO>(duLieu.ChuyenKhoa);
            DatLuaChonBacSi(boLoc.MaBacSi);
            DatLuaChonChuyenKhoa(boLoc.MaChuyenKhoa);
            HienThiBaoCao(duLieu);
            BaoTrangThai($"Dữ liệu từ {GiaoDienLichLamViec.Ngay(duLieu.TuNgay)} đến " +
                $"{GiaoDienLichLamViec.Ngay(duLieu.DenNgay)} · Nhóm theo {(duLieu.NhomTheoThang ? "tháng" : "ngày")}");
        }

        private void HienDangTaiTatCa()
        {
            foreach (TheBieuDo the in new[] { theBieuDo1, theBieuDo2 })
            {
                the.XoaCanhBao();
                the.HienDangTai();
            }

            HienBangDangTai();
            CapNhatNut();
        }

        private void HienLoiTatCa(string thongBao)
        {
            foreach (TheBieuDo the in new[] { theBieuDo1, theBieuDo2 })
            {
                the.XoaCanhBao();
                the.HienLoi(thongBao);
            }

            HienBangLoi();
            CapNhatNut();
        }

        private void HienBangDangTai()
        {
            dgvThoiGian.DataSource = null;
            dgvThoiGian.Visible = false;
            lblBangTrangThai.Visible = true;
            lblBangTrangThai.ForeColor = UITheme.Muted;
            lblBangTrangThai.Text = "Đang tải dữ liệu…";
        }

        private void HienBangLoi()
        {
            dgvThoiGian.DataSource = null;
            dgvThoiGian.Visible = false;
            lblBangTrangThai.Visible = true;
            lblBangTrangThai.ForeColor = UITheme.Danger;
            lblBangTrangThai.Text = "Không thể tải bảng số liệu. Hãy thử lại.";
        }

        private void MatQuyen(string thongBao)
        {
            if (!ConHienThi || daMatQuyen)
            {
                return;
            }

            daMatQuyen = true;
            vongDoi.Cancel();
            dsBacSi.Clear();
            dsChuyenKhoa.Clear();
            cboBacSi.Items.Clear();
            cboBacSi.Items.Add("Tất cả bác sĩ");
            cboBacSi.SelectedIndex = 0;
            cboChuyenKhoa.Items.Clear();
            cboChuyenKhoa.Items.Add("Tất cả chuyên khoa");
            cboChuyenKhoa.SelectedIndex = 0;
            HienLoiTatCa(thongBao);
            BaoTrangThai(thongBao, true);
            SapXepTrang();
            CapNhatNut();
        }

        private void BaoTrangThai(string thongBao, bool laLoi = false)
        {
            lblTrangThai.Text = thongBao;
            lblTrangThai.ForeColor = laLoi ? UITheme.Danger : UITheme.Muted;
            goiY.SetToolTip(lblTrangThai, thongBao ?? string.Empty);
        }

        private void CapNhatNut()
        {
            if (btnTim == null)
            {
                return;
            }

            bool sanSang = !dangBan && !daMatQuyen;
            txtTuNgay.Enabled = txtDenNgay.Enabled = cboBacSi.Enabled = cboChuyenKhoa.Enabled =
                btnTim.Enabled = btnLamMoi.Enabled = sanSang;
        }

        private bool ThuDocBoLoc(out BoLoc boLoc)
        {
            boLoc = null;
            string chuTu = txtTuNgay.Text.Trim();
            if (chuTu.Length == 0)
            {
                BaoTrangThai("Nhập Từ ngày theo định dạng dd/MM/yyyy.", true);
                txtTuNgay.FocusInput();
                return false;
            }

            if (!GiaoDienLichLamViec.DocNgay(chuTu, out DateTime tuNgay))
            {
                BaoTrangThai("Nhập Từ ngày hợp lệ (dd/MM/yyyy).", true);
                txtTuNgay.FocusInput();
                return false;
            }

            string chuDen = txtDenNgay.Text.Trim();
            if (chuDen.Length == 0)
            {
                BaoTrangThai("Nhập Đến ngày theo định dạng dd/MM/yyyy.", true);
                txtDenNgay.FocusInput();
                return false;
            }

            if (!GiaoDienLichLamViec.DocNgay(chuDen, out DateTime denNgay))
            {
                BaoTrangThai("Nhập Đến ngày hợp lệ (dd/MM/yyyy).", true);
                txtDenNgay.FocusInput();
                return false;
            }

            if (tuNgay.Date > denNgay.Date)
            {
                BaoTrangThai("Từ ngày phải nhỏ hơn hoặc bằng Đến ngày.", true);
                txtDenNgay.FocusInput();
                return false;
            }

            boLoc = new BoLoc
            {
                TuNgay = tuNgay.Date,
                DenNgay = denNgay.Date,
                MaBacSi = (cboBacSi.SelectedItem as BacSiLocBaoCaoDTO)?.MaBacSi,
                MaChuyenKhoa = (cboChuyenKhoa.SelectedItem as ChuyenKhoaBaoCaoDTO)?.MaChuyenKhoa
            };
            return true;
        }

        private void DatBoLoc(BoLoc boLoc)
        {
            txtTuNgay.Text = GiaoDienLichLamViec.Ngay(boLoc.TuNgay);
            txtDenNgay.Text = GiaoDienLichLamViec.Ngay(boLoc.DenNgay);
            DatLuaChonBacSi(boLoc.MaBacSi);
            DatLuaChonChuyenKhoa(boLoc.MaChuyenKhoa);
        }

        private void DatLuaChonBacSi(int? ma)
        {
            cboBacSi.BeginUpdate();
            try
            {
                cboBacSi.Items.Clear();
                cboBacSi.Items.Add("Tất cả bác sĩ");
                foreach (BacSiLocBaoCaoDTO bacSi in dsBacSi)
                {
                    cboBacSi.Items.Add(bacSi);
                }

                object chon = cboBacSi.Items[0];
                if (ma.HasValue)
                {
                    BacSiLocBaoCaoDTO tim = dsBacSi.FirstOrDefault(bacSi => bacSi.MaBacSi == ma.Value);
                    if (tim == null)
                    {
                        tim = new BacSiLocBaoCaoDTO { MaBacSi = ma.Value, HoTen = "Không còn trong danh mục" };
                        cboBacSi.Items.Add(tim);
                    }

                    chon = tim;
                }

                cboBacSi.SelectedItem = chon;
            }
            finally
            {
                cboBacSi.EndUpdate();
            }
        }

        private void DatLuaChonChuyenKhoa(int? ma)
        {
            cboChuyenKhoa.BeginUpdate();
            try
            {
                cboChuyenKhoa.Items.Clear();
                cboChuyenKhoa.Items.Add("Tất cả chuyên khoa");
                foreach (ChuyenKhoaBaoCaoDTO chuyenKhoa in dsChuyenKhoa)
                {
                    cboChuyenKhoa.Items.Add(chuyenKhoa);
                }

                object chon = cboChuyenKhoa.Items[0];
                if (ma.HasValue)
                {
                    ChuyenKhoaBaoCaoDTO tim = dsChuyenKhoa.FirstOrDefault(ck => ck.MaChuyenKhoa == ma.Value);
                    if (tim == null)
                    {
                        tim = new ChuyenKhoaBaoCaoDTO { MaChuyenKhoa = ma.Value, TenChuyenKhoa = "Không còn trong danh mục" };
                        cboChuyenKhoa.Items.Add(tim);
                    }

                    chon = tim;
                }

                cboChuyenKhoa.SelectedItem = chon;
            }
            finally
            {
                cboChuyenKhoa.EndUpdate();
            }
        }

        private async void Ngay_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await TimTheoNhapAsync();
            }
        }

        private async void Tim_Click(object sender, EventArgs e)
        {
            await TimTheoNhapAsync();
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
                return TaiAsync(boLocDaApDung, token);
            });
        }

        private void HienThiBaoCao(BaoCaoAdminDTO duLieu)
        {
            HienBieuDo1(duLieu);
            HienBieuDo2(duLieu);
            HienBang(duLieu);
        }

        private static string DinhDangSo(long giaTri)
        {
            return giaTri.ToString("N0", GiaoDienLichLamViec.TiengViet);
        }

        private static string TyLe(long phan, long tong)
        {
            if (tong <= 0)
            {
                return "0%";
            }

            double tyLe = phan * 100.0 / tong;
            return tyLe.ToString("0.#", GiaoDienLichLamViec.TiengViet) + "%";
        }

        private static void KhoiPhucVungBieuDo(ChartArea area)
        {
            area.AxisX.Enabled = AxisEnabled.True;
            area.AxisX.IsReversed = false;
            area.AxisX.IsMarginVisible = true;
            area.AxisX.Interval = 0;
            area.AxisX.LabelStyle.Angle = 0;
            area.AxisX.Title = string.Empty;
            area.AxisY.Enabled = AxisEnabled.True;
            area.AxisY.Minimum = 0;
            area.AxisY.Maximum = double.NaN;
            area.AxisY.Interval = 0;
            area.AxisY.Title = string.Empty;
        }

        private static Legend TaoChuGiai(Docking docking, LegendStyle kieu)
        {
            return new Legend("ChuGiai")
            {
                Docking = docking, Alignment = StringAlignment.Center, LegendStyle = kieu, Font = FontChuGiai,
                ForeColor = UITheme.Text, BackColor = Color.White, BorderColor = Color.Transparent, BorderWidth = 0
            };
        }

        private void HienBieuDo1(BaoCaoAdminDTO duLieu)
        {
            TheBieuDo the = theBieuDo1;
            Chart chart = the.BieuDo;
            the.XoaCanhBao();
            chart.Series.Clear();
            chart.Legends.Clear();
            ChartArea area = chart.ChartAreas["BieuDo"];
            KhoiPhucVungBieuDo(area);
            bool coDuLieu = duLieu.BieuDoThoiGian.Any(diem => diem.LichHen > 0 || diem.LuotKham > 0);
            if (!coDuLieu)
            {
                the.HienRong("Chưa có lịch hẹn hoặc lượt khám hoàn thành trong khoảng thời gian đã chọn.");
                return;
            }

            area.AxisX.IsMarginVisible = false;
            area.AxisX.Interval = Math.Max(1, (int)Math.Ceiling(duLieu.BieuDoThoiGian.Count / 12.0));
            area.AxisY.Title = "Số lượng";
            long lonNhat = duLieu.BieuDoThoiGian.Max(diem => Math.Max(diem.LichHen, diem.LuotKham));
            area.AxisY.Maximum = lonNhat <= 5 ? 5 : double.NaN;
            area.AxisY.Interval = lonNhat <= 5 ? 1 : 0;
            chart.Legends.Add(TaoChuGiai(Docking.Bottom, LegendStyle.Row));

            var lichHen = new Series("LichHen")
            {
                ChartType = SeriesChartType.Line, Color = UITheme.Navy, BorderWidth = 2,
                MarkerStyle = MarkerStyle.Circle, MarkerSize = 6, MarkerColor = UITheme.Navy,
                MarkerBorderColor = Color.White, LegendText = "Lịch hẹn (ngày khám dự kiến)"
            };
            lichHen.SmartLabelStyle.Enabled = true;
            var luotKham = new Series("LuotKham")
            {
                ChartType = SeriesChartType.Line, Color = UITheme.Teal, BorderWidth = 2,
                MarkerStyle = MarkerStyle.Circle, MarkerSize = 6, MarkerColor = UITheme.Teal,
                MarkerBorderColor = Color.White, LegendText = "Lượt khám hoàn thành (ngày khám thực tế)"
            };
            luotKham.SmartLabelStyle.Enabled = true;

            for (int i = 0; i < duLieu.BieuDoThoiGian.Count; i++)
            {
                DiemBaoCaoThoiGianDTO diem = duLieu.BieuDoThoiGian[i];
                string moc = duLieu.NhomTheoThang ? "Tháng " + diem.Nhan : "Ngày " + diem.Nhan;
                int viTri = lichHen.Points.AddXY(i, diem.LichHen);
                DataPoint p1 = lichHen.Points[viTri];
                p1.AxisLabel = diem.Nhan;
                p1.ToolTip = "Lịch hẹn (ngày khám dự kiến) · " + moc + ": " + DinhDangSo(diem.LichHen) + " lịch hẹn";
                if (diem.LichHen > 0)
                {
                    p1.Label = DinhDangSo(diem.LichHen);
                    p1.LabelForeColor = UITheme.Navy;
                }
                else
                {
                    p1.MarkerStyle = MarkerStyle.None;
                }

                viTri = luotKham.Points.AddXY(i, diem.LuotKham);
                DataPoint p2 = luotKham.Points[viTri];
                p2.ToolTip = "Lượt khám hoàn thành (ngày khám thực tế) · " + moc + ": " +
                    DinhDangSo(diem.LuotKham) + " lượt khám";
                if (diem.LuotKham > 0)
                {
                    p2.Label = DinhDangSo(diem.LuotKham);
                    p2.LabelForeColor = UITheme.Teal;
                }
                else
                {
                    p2.MarkerStyle = MarkerStyle.None;
                }
            }

            chart.Series.Add(lichHen);
            chart.Series.Add(luotKham);
            the.HienBieuDo();
        }

        private void HienBieuDo2(BaoCaoAdminDTO duLieu)
        {
            TheBieuDo the = theBieuDo2;
            Chart chart = the.BieuDo;
            the.XoaCanhBao();
            chart.Series.Clear();
            chart.Legends.Clear();
            ChartArea area = chart.ChartAreas["BieuDo"];
            KhoiPhucVungBieuDo(area);

            if (duLieu.TrangThaiKhongHopLe.Count > 0)
            {
                long tongKhongHopLe = duLieu.TrangThaiKhongHopLe.Sum(muc => muc.SoLuong);
                string chiTiet = string.Join(", ", duLieu.TrangThaiKhongHopLe.Select(muc =>
                    (string.IsNullOrWhiteSpace(muc.TrangThai) ? "Không xác định" : muc.TrangThai) + ": " +
                    DinhDangSo(muc.SoLuong)));
                the.DatCanhBao("Có " + DinhDangSo(tongKhongHopLe) +
                    " lịch hẹn có trạng thái cũ/không hợp lệ: " + chiTiet + ".");
            }

            long tong = duLieu.TrangThaiLichHen.Sum(muc => muc.SoLuong);
            if (tong == 0)
            {
                the.HienRong(duLieu.TrangThaiKhongHopLe.Count > 0
                    ? "Không có lịch hẹn thuộc 4 trạng thái hiện hành trong khoảng thời gian đã chọn."
                    : "Chưa có lịch hẹn trong khoảng thời gian đã chọn.");
                return;
            }

            area.AxisX.Enabled = AxisEnabled.False;
            area.AxisY.Enabled = AxisEnabled.False;
            Legend legend = TaoChuGiai(Docking.Right, LegendStyle.Column);
            chart.Legends.Add(legend);
            var series = new Series("TrangThai")
            {
                ChartType = SeriesChartType.Pie, CustomProperties = "PieLabelStyle=Disabled, PieStartAngle=270",
                IsVisibleInLegend = false
            };
            foreach (TrangThaiBaoCaoDTO muc in duLieu.TrangThaiLichHen)
            {
                long soLuong = muc.SoLuong;
                Color mau = GiaoDienBaoCao.MauTrangThaiLichHen(muc.TrangThai);
                legend.CustomItems.Add(mau, muc.TrangThai + ": " + DinhDangSo(soLuong) + " (" +
                    TyLe(soLuong, tong) + ")");
                if (soLuong <= 0)
                {
                    continue;
                }

                int viTri = series.Points.AddXY(muc.TrangThai, soLuong);
                DataPoint p = series.Points[viTri];
                p.Color = mau;
                p.ToolTip = muc.TrangThai + ": " + DinhDangSo(soLuong) + " lịch hẹn (" + TyLe(soLuong, tong) + ")";
            }

            chart.Series.Add(series);
            the.HienBieuDo();
        }

        private void HienBang(BaoCaoAdminDTO duLieu)
        {
            bool coDuLieu = duLieu.BieuDoThoiGian.Any(diem => diem.LichHen > 0 || diem.LuotKham > 0);
            dgvThoiGian.DataSource = null;
            if (!coDuLieu)
            {
                dgvThoiGian.Visible = false;
                lblBangTrangThai.Visible = true;
                lblBangTrangThai.ForeColor = UITheme.Muted;
                lblBangTrangThai.Text = "Chưa có dữ liệu trong khoảng thời gian đã chọn.";
                return;
            }

            dgvThoiGian.DataSource = duLieu.BieuDoThoiGian;
            dgvThoiGian.ClearSelection();
            dgvThoiGian.Visible = true;
            lblBangTrangThai.Visible = false;
        }

        private sealed class BoLoc
        {
            public DateTime TuNgay { get; set; }
            public DateTime DenNgay { get; set; }
            public int? MaBacSi { get; set; }
            public int? MaChuyenKhoa { get; set; }
        }
    }

    internal static class GiaoDienBaoCao
    {
        internal static string MoTaBacSi(BacSiLocBaoCaoDTO bacSi)
        {
            string moTa = bacSi.HoTen ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(bacSi.TenChuyenKhoa))
            {
                moTa += " - " + bacSi.TenChuyenKhoa;
            }

            return bacSi.DangLamViec ? moTa : moTa + " · Ngừng làm việc";
        }

        internal static Color MauTrangThaiLichHen(string trangThai)
        {
            switch (trangThai)
            {
                case TrangThaiLichHen.ChoXacNhan:
                    return Color.FromArgb(217, 155, 43);
                case TrangThaiLichHen.DaXacNhan:
                    return Color.FromArgb(74, 124, 196);
                case TrangThaiLichHen.HoanThanh:
                    return UITheme.Teal;
                case TrangThaiLichHen.DaHuy:
                    return Color.FromArgb(176, 69, 86);
                default:
                    return UITheme.Muted;
            }
        }
    }
}
