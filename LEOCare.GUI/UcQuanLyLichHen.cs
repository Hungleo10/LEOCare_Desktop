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
using LoiLichHen = LEOCare.BLL.LichHenBLL.LoiLichHenException;

namespace LEOCare.GUI
{
    public partial class UcQuanLyLichHen : UserControl
    {
        private const string NhanXacNhan = "Xác nhận";
        private const string NhanChiTiet = "Chi tiết";

        private enum HanhDongThaoTac
        {
            Khong,
            XacNhan,
            ChiTiet
        }

        private readonly CancellationTokenSource vongDoi = new CancellationTokenSource();
        private readonly UserSession phienBanDau;
        private readonly ToolTip goiY = new ToolTip();
        private BoLoc boLocDaApDung = new BoLoc { TuKhoa = string.Empty };
        private List<BacSiChonLichHenDTO> dsBacSiBoLoc = new List<BacSiChonLichHenDTO>();
        private List<BacSiChonLichHenDTO> dsBacSiChonForm = new List<BacSiChonLichHenDTO>();
        private List<BenhNhanChonLichHenDTO> dsBenhNhanChonForm = new List<BenhNhanChonLichHenDTO>();
        private bool dangBan;
        private bool daMatQuyen;
        private bool coKetQua;
        private bool dangSapXep;
        private int soCotThe;
        private int dongHover = -1;
        private HanhDongThaoTac hanhDongHover = HanhDongThaoTac.Khong;

        public UcQuanLyLichHen()
        {
            phienBanDau = TaiKhoanBLL.PhienHienTai;
            InitializeComponent();
            cboTrangThai.Items.Add("Tất cả trạng thái");
            foreach (string trangThai in TrangThaiLichHen.TatCa)
            {
                cboTrangThai.Items.Add(trangThai);
            }

            lblTrangThai.ForeColor = UITheme.Muted;
            lblRong.ForeColor = UITheme.Muted;
            DatBoLoc(boLocDaApDung);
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
        private LichHenHienThiDTO DongDangChon => bangLichHen.SelectedRows.Count == 1
            ? bangLichHen.SelectedRows[0].DataBoundItem as LichHenHienThiDTO : null;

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
            if (bangLichHen == null)
            {
                return;
            }

            int dpi = DeviceDpi;
            foreach (ModernButton nut in new[] { btnTim, btnLamMoi, btnThem, btnSua, btnHuyLich })
            {
                GiaoDienLichLamViec.DatRongNut(nut, dpi);
            }

            int gap = UITheme.Scale(14, dpi);
            foreach (Label nhan in new[] { lblLocTuKhoa, lblLocBacSi, lblLocTrangThai, lblLocTuNgay, lblLocDenNgay })
            {
                nhan.Margin = new Padding(0, 0, gap, UITheme.Scale(2, dpi));
            }

            txtTuKhoa.Margin = txtTuNgay.Margin = txtDenNgay.Margin = new Padding(0, 0, gap, 0);
            cboBacSi.Margin = cboTrangThai.Margin = new Padding(0, UITheme.Scale(2, dpi), gap, 0);
            khungLoc.Padding = new Padding(UITheme.Scale(14, dpi), UITheme.Scale(8, dpi), UITheme.Scale(14, dpi),
                UITheme.Scale(8, dpi));
            bangLoc.RowStyles[0].Height = UITheme.Scale(18, dpi);
            bangLoc.RowStyles[1].Height = UITheme.Scale(40, dpi);
            bangLoc.RowStyles[2].Height = UITheme.Scale(18, dpi);
            bangLoc.RowStyles[3].Height = UITheme.Scale(40, dpi);

            var padding = new Padding(UITheme.Scale(10, dpi), 0, UITheme.Scale(6, dpi), 0);
            bangLichHen.DefaultCellStyle.Padding = bangLichHen.ColumnHeadersDefaultCellStyle.Padding = padding;
            bangLichHen.RowTemplate.Height = UITheme.Scale(54, dpi);
            foreach (DataGridViewRow dong in bangLichHen.Rows)
            {
                dong.Height = bangLichHen.RowTemplate.Height;
            }

            Font fontDau = bangLichHen.ColumnHeadersDefaultCellStyle.Font ?? bangLichHen.Font;
            foreach (DataGridViewColumn cot in bangLichHen.Columns)
            {
                cot.MinimumWidth = TextRenderer.MeasureText(cot.HeaderText, fontDau).Width + UITheme.Scale(26, dpi);
            }

            colMa.MinimumWidth = Math.Max(colMa.MinimumWidth, UITheme.Scale(52, dpi));
            colNgay.MinimumWidth = Math.Max(colNgay.MinimumWidth, UITheme.Scale(94, dpi));
            colGio.MinimumWidth = Math.Max(colGio.MinimumWidth, UITheme.Scale(62, dpi));
            colBenhNhan.MinimumWidth = Math.Max(colBenhNhan.MinimumWidth, UITheme.Scale(150, dpi));
            colBacSi.MinimumWidth = Math.Max(colBacSi.MinimumWidth, UITheme.Scale(160, dpi));
            colLyDo.MinimumWidth = Math.Max(colLyDo.MinimumWidth, UITheme.Scale(120, dpi));
            colTrangThai.MinimumWidth = Math.Max(colTrangThai.MinimumWidth,
                RongNhan(TrangThaiLichHen.TatCa.Select(trangThai => GiaoDienLichHen.NhanTrangThai(trangThai).Chu), dpi));
            foreach (DataGridViewColumn cot in new DataGridViewColumn[] { colMa, colNgay, colGio, colTrangThai })
            {
                cot.Width = cot.MinimumWidth;
            }

            colChiTiet.Width = Math.Max(colChiTiet.MinimumWidth, RongVungThaoTac(bangLichHen.Font, dpi));
            colChiTiet.MinimumWidth = colChiTiet.Width;
            SapXepTrang();
        }

        private int RongNhan(IEnumerable<string> nhan, int dpi)
        {
            int rong = 0;
            foreach (string chu in nhan)
            {
                rong = Math.Max(rong, TextRenderer.MeasureText(chu, bangLichHen.Font).Width);
            }

            return rong + UITheme.Scale(40, dpi);
        }

        private void SapXepTrang()
        {
            if (!ConHienThi || dangSapXep || pnlTrang == null || bangThe == null || bangLichHen == null)
            {
                return;
            }

            dangSapXep = true;
            try
            {
                int dpi = DeviceDpi;
                int rongTrang = Math.Max(1, pnlTrang.ClientSize.Width - SystemInformation.VerticalScrollBarWidth -
                    boCuc.Padding.Horizontal);
                int rongOT = UITheme.Scale(118, dpi);
                int cotThe = rongTrang >= rongOT * cacThe.Length ? cacThe.Length
                    : rongTrang >= rongOT * 3 ? 3
                    : rongTrang >= rongOT * 2 ? 2 : 1;
                if (soCotThe != cotThe)
                {
                    DatTheThongKe(cotThe);
                    soCotThe = cotThe;
                }

                int soHangThe = (cacThe.Length + cotThe - 1) / cotThe;
                int caoThe = theThongKe.Padding.Vertical + UITheme.Scale(72, dpi) * soHangThe;
                boCuc.RowStyles[0].Height = caoThe + theThongKe.Margin.Bottom;

                noiDung.RowStyles[0].Height = UITheme.Scale(36, dpi);
                int caoKhungLoc = khungLoc.Padding.Vertical + (int)bangLoc.RowStyles[0].Height +
                    (int)bangLoc.RowStyles[1].Height + (int)bangLoc.RowStyles[2].Height +
                    (int)bangLoc.RowStyles[3].Height;
                noiDung.RowStyles[1].Height = caoKhungLoc + khungLoc.Margin.Bottom;
                int rongDanhSach = Math.Max(1, rongTrang - theDanhSach.Padding.Horizontal);
                int caoNut = DoCaoThanh(thanhNut, rongDanhSach);
                noiDung.RowStyles[2].Height = caoNut + thanhNut.Margin.Top + thanhNut.Margin.Bottom;
                noiDung.RowStyles[3].Height = UITheme.Scale(26, dpi);
                int caoToiThieu = boCuc.Padding.Vertical + (int)boCuc.RowStyles[0].Height + theDanhSach.Padding.Vertical +
                    (int)noiDung.RowStyles[0].Height + (int)noiDung.RowStyles[1].Height + (int)noiDung.RowStyles[2].Height +
                    (int)noiDung.RowStyles[3].Height + UITheme.Scale(190, dpi);
                boCuc.Height = Math.Max(caoToiThieu, pnlTrang.ClientSize.Height);
            }
            finally
            {
                dangSapXep = false;
            }
        }

        private static int DoCaoThanh(FlowLayoutPanel thanh, int rong)
        {
            int cao = 0;
            int rongHang = 0;
            int caoHang = 0;
            foreach (Control ctl in thanh.Controls)
            {
                int kichThuoc = ctl.Width + ctl.Margin.Horizontal;
                if (rongHang > 0 && rongHang + kichThuoc > rong)
                {
                    cao += caoHang;
                    rongHang = caoHang = 0;
                }

                rongHang += kichThuoc;
                caoHang = Math.Max(caoHang, ctl.Height + ctl.Margin.Vertical);
            }

            return cao + caoHang;
        }

        private void DatTheThongKe(int cot)
        {
            bangThe.SuspendLayout();
            bangThe.Controls.Clear();
            bangThe.ColumnStyles.Clear();
            bangThe.RowStyles.Clear();
            int soHang = (cacThe.Length + cot - 1) / cot;
            bangThe.ColumnCount = cot;
            bangThe.RowCount = soHang;
            for (int i = 0; i < cot; i++)
            {
                bangThe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / cot));
            }

            for (int i = 0; i < soHang; i++)
            {
                bangThe.RowStyles.Add(new RowStyle(SizeType.Percent, 100F / soHang));
            }

            for (int i = 0; i < cacThe.Length; i++)
            {
                int cotMuc = i % cot;
                cacThe[i].VeVachPhai = cotMuc < cot - 1 && i + 1 < cacThe.Length;
                cacThe[i].Margin = new Padding(0);
                bangThe.Controls.Add(cacThe[i], cotMuc, i / cot);
            }

            bangThe.ResumeLayout(true);
        }

        private void DatThongKe(DanhSachLichHenDTO duLieu)
        {
            cacThe[0].GiaTri = duLieu?.TongSo.ToString("N0", GiaoDienLichLamViec.TiengViet) ?? "—";
            cacThe[1].GiaTri = duLieu?.ChoXacNhan.ToString("N0", GiaoDienLichLamViec.TiengViet) ?? "—";
            cacThe[2].GiaTri = duLieu?.DaXacNhan.ToString("N0", GiaoDienLichLamViec.TiengViet) ?? "—";
            cacThe[3].GiaTri = duLieu?.HoanThanh.ToString("N0", GiaoDienLichLamViec.TiengViet) ?? "—";
            cacThe[4].GiaTri = duLieu?.DaHuy.ToString("N0", GiaoDienLichLamViec.TiengViet) ?? "—";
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
            catch (LoiLichHen ex)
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
            if (!ReferenceEquals(phienBanDau, TaiKhoanBLL.YeuCauVaiTro(TaiKhoanBLL.VaiTroAdmin)))
            {
                throw new UnauthorizedAccessException("Phiên quản trị đã thay đổi.");
            }
        }

        private async Task TaiAsync(BoLoc boLoc, CancellationToken token, string thongBaoGhi = null)
        {
            BaoTrangThai("Đang tải danh sách lịch hẹn…");
            if (!coKetQua)
            {
                HienDangTai();
            }

            try
            {
                DanhSachLichHenDTO duLieu = await LichHenBLL.TaiAsync(boLoc.TuKhoa, boLoc.TuNgay, boLoc.DenNgay,
                    boLoc.MaBacSi, boLoc.TrangThai, token);
                if (!ConHienThi || token.IsCancellationRequested)
                {
                    return;
                }

                KiemTraPhien();
                boLocDaApDung = boLoc;
                dsBacSiBoLoc = new List<BacSiChonLichHenDTO>(duLieu.BacSi);
                dsBacSiChonForm = duLieu.BacSi.Where(bacSi => bacSi.DangLamViec).ToList();
                dsBenhNhanChonForm = new List<BenhNhanChonLichHenDTO>(duLieu.BenhNhan);
                coKetQua = true;
                DatThongKe(duLieu);
                DatHover(-1);
                DatLuaChonBacSi(boLoc.MaBacSi);
                SapXepTrang();
                bangLichHen.DataSource = duLieu.DanhSach;
                bangLichHen.ClearSelection();
                bool rong = duLieu.DanhSach.Count == 0;
                bool coLoc = boLoc.TuKhoa.Length > 0 || boLoc.TuNgay.HasValue || boLoc.DenNgay.HasValue ||
                    boLoc.MaBacSi.HasValue || boLoc.TrangThai != null;
                if (rong)
                {
                    HienTrangThaiRong(coLoc ? UIIcon.Search : UIIcon.Appointment,
                        coLoc ? "Không tìm thấy lịch hẹn phù hợp." :
                            "Chưa có lịch hẹn nào. Bấm “Thêm lịch hẹn” để tạo lịch đầu tiên.");
                }
                else
                {
                    pnlRong.Visible = false;
                    bangLichHen.Visible = true;
                }

                string soKetQua = $"{duLieu.DanhSach.Count:N0} kết quả";
                BaoTrangThai(thongBaoGhi == null ? soKetQua : $"{thongBaoGhi} · {soKetQua}", false, thongBaoGhi != null);
            }
            catch (LoiLichHen ex)
            {
                if (ConHienThi)
                {
                    KiemTraPhien();
                    if (thongBaoGhi != null)
                    {
                        BaoTrangThai($"{thongBaoGhi} {ex.Message} Hãy bấm Làm mới.", true);
                    }
                    else if (bangLichHen.DataSource != null)
                    {
                        BaoTrangThai($"{ex.Message} Đang hiển thị kết quả lần trước.", true);
                    }
                    else
                    {
                        BaoTrangThai(ex.Message, true);
                        HienTrangThaiRong(UIIcon.Search, "Không thể tải danh sách lịch hẹn. Hãy bấm Làm mới.");
                    }
                }
            }
        }

        private void HienDangTai()
        {
            HienTrangThaiRong(UIIcon.Schedule, "Đang tải danh sách lịch hẹn…");
        }

        private void HienTrangThaiRong(UIIcon icon, string thongBao)
        {
            iconRong.Icon = icon;
            lblRong.Text = thongBao;
            pnlRong.Visible = true;
            bangLichHen.Visible = false;
        }

        private Task TaiLaiSauKhiGhiAsync(string thongBao, CancellationToken token)
        {
            KiemTraPhien();
            coKetQua = false;
            XoaHienThi();
            DatBoLoc(boLocDaApDung);
            return TaiAsync(boLocDaApDung, token, thongBao);
        }

        private void MatQuyen(string thongBao)
        {
            if (!ConHienThi || daMatQuyen)
            {
                return;
            }

            daMatQuyen = true;
            coKetQua = false;
            vongDoi.Cancel();
            XoaHienThi();
            dsBacSiBoLoc = new List<BacSiChonLichHenDTO>();
            dsBacSiChonForm = new List<BacSiChonLichHenDTO>();
            dsBenhNhanChonForm = new List<BenhNhanChonLichHenDTO>();
            boLocDaApDung = new BoLoc { TuKhoa = string.Empty };
            DatBoLoc(boLocDaApDung);
            SapXepTrang();
            CapNhatNut();
            BaoTrangThai(thongBao, true);
        }

        private void XoaHienThi()
        {
            DatHover(-1);
            bangLichHen.DataSource = null;
            bangLichHen.Visible = pnlRong.Visible = false;
            lblRong.Text = string.Empty;
            DatThongKe(null);
        }

        private void BaoTrangThai(string thongBao, bool laLoi = false, bool laThanhCong = false)
        {
            lblTrangThai.Text = thongBao;
            lblTrangThai.ForeColor = laLoi ? UITheme.Danger : laThanhCong ? UITheme.Teal : UITheme.Muted;
            goiY.SetToolTip(lblTrangThai, thongBao ?? string.Empty);
        }

        private bool ThuDocBoLoc(out BoLoc boLoc)
        {
            boLoc = null;
            DateTime? tu = null;
            DateTime? den = null;
            string chuTu = txtTuNgay.Text.Trim();
            if (chuTu.Length > 0)
            {
                if (!GiaoDienLichLamViec.DocNgay(chuTu, out DateTime ngayTu))
                {
                    BaoTrangThai("Nhập ngày bắt đầu hợp lệ (dd/MM/yyyy).", true);
                    txtTuNgay.FocusInput();
                    return false;
                }

                tu = ngayTu;
            }

            string chuDen = txtDenNgay.Text.Trim();
            if (chuDen.Length > 0)
            {
                if (!GiaoDienLichLamViec.DocNgay(chuDen, out DateTime ngayDen))
                {
                    BaoTrangThai("Nhập ngày kết thúc hợp lệ (dd/MM/yyyy).", true);
                    txtDenNgay.FocusInput();
                    return false;
                }

                den = ngayDen;
            }

            if (tu.HasValue && den.HasValue && tu.Value > den.Value)
            {
                BaoTrangThai("Ngày kết thúc phải bằng hoặc sau ngày bắt đầu.", true);
                txtDenNgay.FocusInput();
                return false;
            }

            boLoc = new BoLoc
            {
                TuKhoa = txtTuKhoa.Text.Trim(),
                TuNgay = tu,
                DenNgay = den,
                MaBacSi = (cboBacSi.SelectedItem as BacSiChonLichHenDTO)?.MaBacSi,
                TrangThai = cboTrangThai.SelectedIndex > 0 ? cboTrangThai.SelectedItem as string : null
            };
            return true;
        }

        private void DatBoLoc(BoLoc boLoc)
        {
            txtTuKhoa.Text = boLoc.TuKhoa ?? string.Empty;
            txtTuNgay.Text = boLoc.TuNgay.HasValue ? GiaoDienLichLamViec.Ngay(boLoc.TuNgay.Value) : string.Empty;
            txtDenNgay.Text = boLoc.DenNgay.HasValue ? GiaoDienLichLamViec.Ngay(boLoc.DenNgay.Value) : string.Empty;
            cboTrangThai.SelectedIndex = boLoc.TrangThai == null
                ? 0 : Math.Max(0, cboTrangThai.Items.IndexOf(boLoc.TrangThai));
            DatLuaChonBacSi(boLoc.MaBacSi);
        }

        private void DatLuaChonBacSi(int? ma)
        {
            cboBacSi.BeginUpdate();
            try
            {
                cboBacSi.Items.Clear();
                cboBacSi.Items.Add("Tất cả bác sĩ");
                foreach (BacSiChonLichHenDTO bacSi in dsBacSiBoLoc)
                {
                    cboBacSi.Items.Add(bacSi);
                }

                object chon = cboBacSi.Items[0];
                if (ma.HasValue)
                {
                    BacSiChonLichHenDTO tim = dsBacSiBoLoc.FirstOrDefault(bacSi => bacSi.MaBacSi == ma.Value);
                    if (tim == null)
                    {
                        tim = new BacSiChonLichHenDTO
                        {
                            MaBacSi = ma.Value, HoTen = "Không còn trong danh mục"
                        };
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

        private async void Them_Click(object sender, EventArgs e)
        {
            await ChayAsync(token => MoHoSoAsync(null, token));
        }

        private async void Sua_Click(object sender, EventArgs e)
        {
            LichHenHienThiDTO muc = DongDangChon;
            if (muc != null)
            {
                await ChayAsync(token => MoHoSoAsync(muc, token));
            }
        }

        private async Task MoHoSoAsync(LichHenHienThiDTO muc, CancellationToken token)
        {
            LichHenHienThiDTO banGoc = null;
            if (muc != null)
            {
                banGoc = await LichHenBLL.TaiChiTietAsync(muc.MaLichHen, token);
                if (!ConHienThi || token.IsCancellationRequested)
                {
                    return;
                }

                KiemTraPhien();
            }

            using (var dialog = banGoc == null
                ? new FrmHoSoLichHen(dsBacSiChonForm, dsBenhNhanChonForm, LichHenBLL.HomNay)
                : new FrmHoSoLichHen(dsBacSiChonForm, dsBenhNhanChonForm, banGoc))
            {
                DialogResult ketQua = dialog.ShowDialog((IWin32Window)FindForm() ?? this);
                if (dialog.LoiQuyen != null)
                {
                    MatQuyen(dialog.LoiQuyen);
                    return;
                }

                if (ketQua != DialogResult.OK || !ConHienThi)
                {
                    return;
                }
            }

            await TaiLaiSauKhiGhiAsync(banGoc == null ? "Đã thêm lịch hẹn." : "Đã cập nhật lịch hẹn.", token);
        }

        private async void HuyLich_Click(object sender, EventArgs e)
        {
            LichHenHienThiDTO muc = DongDangChon;
            if (muc == null)
            {
                return;
            }

            await ChayAsync(async token =>
            {
                using (var xacNhan = FrmXacNhanLichHen.HuyLich(muc))
                {
                    if (xacNhan.ShowDialog((IWin32Window)FindForm() ?? this) != DialogResult.OK)
                    {
                        return;
                    }
                }

                BaoTrangThai("Đang hủy lịch hẹn…");
                await LichHenBLL.DoiTrangThaiAsync(muc.Ca, TrangThaiLichHen.DaHuy, token);
                if (ConHienThi)
                {
                    await TaiLaiSauKhiGhiAsync($"Đã hủy lịch hẹn của {muc.TenBenhNhan}.", token);
                }
            });
        }

        private async Task MoXacNhanAsync(LichHenHienThiDTO muc, CancellationToken token)
        {
            if (muc == null || muc.TrangThai != TrangThaiLichHen.ChoXacNhan)
            {
                return;
            }

            using (var xacNhan = FrmXacNhanLichHen.XacNhan(muc))
            {
                if (xacNhan.ShowDialog((IWin32Window)FindForm() ?? this) != DialogResult.OK)
                {
                    return;
                }
            }

            BaoTrangThai("Đang xác nhận lịch hẹn…");
            await LichHenBLL.DoiTrangThaiAsync(muc.Ca, TrangThaiLichHen.DaXacNhan, token);
            if (ConHienThi)
            {
                await TaiLaiSauKhiGhiAsync($"Đã xác nhận lịch hẹn của {muc.TenBenhNhan}.", token);
            }
        }

        private async Task MoChiTietAsync(LichHenHienThiDTO muc, CancellationToken token)
        {
            using (var dialog = new FrmChiTietLichHen(muc.MaLichHen, dsBacSiChonForm, dsBenhNhanChonForm))
            {
                dialog.ShowDialog((IWin32Window)FindForm() ?? this);
                if (dialog.LoiQuyen != null)
                {
                    MatQuyen(dialog.LoiQuyen);
                    return;
                }

                if (!ConHienThi || !dialog.DaChinhSua)
                {
                    return;
                }
            }

            await TaiLaiSauKhiGhiAsync("Đã cập nhật lịch hẹn.", token);
        }

        private async void Bang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colChiTiet.Index || dangBan || daMatQuyen || !ConHienThi ||
                !(bangLichHen.Rows[e.RowIndex].DataBoundItem is LichHenHienThiDTO muc))
            {
                return;
            }

            Point diem = bangLichHen.PointToClient(Cursor.Position);
            Rectangle o = bangLichHen.GetCellDisplayRectangle(colChiTiet.Index, e.RowIndex, false);
            HanhDongThaoTac hanhDong = LayHanhDongTaiDiem(e.RowIndex, diem, out _, out _);
            if (hanhDong == HanhDongThaoTac.Khong && !o.Contains(diem))
            {
                // Kích hoạt bằng bàn phím (Enter/Space): dùng hành động chính của dòng.
                hanhDong = muc.TrangThai == TrangThaiLichHen.ChoXacNhan
                    ? HanhDongThaoTac.XacNhan : HanhDongThaoTac.ChiTiet;
            }

            if (hanhDong == HanhDongThaoTac.XacNhan && muc.TrangThai == TrangThaiLichHen.ChoXacNhan)
            {
                await ChayAsync(token => MoXacNhanAsync(muc, token));
            }
            else if (hanhDong == HanhDongThaoTac.ChiTiet)
            {
                await ChayAsync(token => MoChiTietAsync(muc, token));
            }
        }

        private void CapNhatNut()
        {
            bool sanSang = !dangBan && !daMatQuyen;
            txtTuKhoa.Enabled = txtTuNgay.Enabled = txtDenNgay.Enabled = cboBacSi.Enabled = cboTrangThai.Enabled =
                btnTim.Enabled = btnLamMoi.Enabled = sanSang;
            btnThem.Enabled = sanSang && coKetQua;
            LichHenHienThiDTO muc = DongDangChon;
            bool coMuc = sanSang && coKetQua && muc != null;
            btnSua.Enabled = coMuc && LichHenBLL.LaTrangThaiHieuLuc(muc.TrangThai) &&
                !LichHenBLL.KhungGioDaKetThuc(muc.NgayKham, muc.GioKham, LichHenBLL.BayGio);
            btnHuyLich.Enabled = coMuc && LichHenBLL.CoTheChuyenTrangThai(muc.TrangThai, TrangThaiLichHen.DaHuy);
            bangLichHen.Enabled = !daMatQuyen;
            if (colChiTiet.Index >= 0)
            {
                bangLichHen.InvalidateColumn(colChiTiet.Index);
            }
        }

        private void DatHover(int dong, HanhDongThaoTac hanhDong = HanhDongThaoTac.Khong)
        {
            if (!ConHienThi)
            {
                return;
            }

            if (dong < 0)
            {
                hanhDong = HanhDongThaoTac.Khong;
            }

            if (dongHover == dong && hanhDongHover == hanhDong)
            {
                return;
            }

            int dongCu = dongHover;
            dongHover = dong;
            hanhDongHover = hanhDong;
            if (dongCu >= 0 && dongCu < bangLichHen.Rows.Count)
            {
                bangLichHen.InvalidateCell(colChiTiet.Index, dongCu);
            }

            if (dongHover >= 0 && dongHover < bangLichHen.Rows.Count)
            {
                bangLichHen.InvalidateCell(colChiTiet.Index, dongHover);
            }

            bangLichHen.Cursor = dongHover >= 0 && hanhDongHover != HanhDongThaoTac.Khong
                ? Cursors.Hand : Cursors.Default;
        }

        private void Bang_CellMouseMove(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colChiTiet.Index || dangBan || daMatQuyen)
            {
                DatHover(-1);
                return;
            }

            Point diem = bangLichHen.PointToClient(Cursor.Position);
            HanhDongThaoTac hanhDong = LayHanhDongTaiDiem(e.RowIndex, diem, out Rectangle _, out Rectangle _);
            if (hanhDong == HanhDongThaoTac.Khong)
            {
                DatHover(-1);
            }
            else
            {
                DatHover(e.RowIndex, hanhDong);
            }
        }

        private void Bang_CellToolTipTextNeeded(object sender, DataGridViewCellToolTipTextNeededEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.ColumnIndex >= bangLichHen.Columns.Count ||
                !(bangLichHen.Rows[e.RowIndex].DataBoundItem is LichHenHienThiDTO muc))
            {
                return;
            }

            if (e.ColumnIndex == colBenhNhan.Index)
            {
                e.ToolTipText = GiaoDienLichHen.MoTaBenhNhanMotDong(muc.TenBenhNhan, muc.SoDienThoaiBenhNhan);
            }
            else if (e.ColumnIndex == colBacSi.Index)
            {
                e.ToolTipText = GiaoDienLichHen.MoTaBacSiMotDong(muc.TenBacSi, muc.TenChuyenKhoa);
            }
            else if (e.ColumnIndex == colLyDo.Index)
            {
                e.ToolTipText = string.IsNullOrWhiteSpace(muc.LyDoKham) ? "Chưa có lý do khám" : muc.LyDoKham;
            }
            else if (e.ColumnIndex == colChiTiet.Index)
            {
                e.ToolTipText = muc.TrangThai == TrangThaiLichHen.ChoXacNhan
                    ? "Xác nhận lịch hẹn hoặc xem chi tiết"
                    : "Xem chi tiết lịch hẹn";
            }
        }

        private void Bang_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || !(bangLichHen.Rows[e.RowIndex].DataBoundItem is LichHenHienThiDTO muc))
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
                e.Value = GiaoDienLichHen.MoTaBenhNhan(muc.TenBenhNhan, muc.SoDienThoaiBenhNhan);
            }
            else if (e.ColumnIndex == colBacSi.Index)
            {
                e.Value = GiaoDienLichHen.MoTaBacSi(muc.TenBacSi, muc.TenChuyenKhoa);
            }
            else if (e.ColumnIndex == colLyDo.Index)
            {
                e.Value = string.IsNullOrWhiteSpace(muc.LyDoKham) ? "—" : muc.LyDoKham;
            }
            else if (e.ColumnIndex == colTrangThai.Index)
            {
                e.Value = GiaoDienLichHen.NhanTrangThai(muc.TrangThai).Chu;
            }
            else
            {
                return;
            }

            e.FormattingApplied = true;
        }

        private void Bang_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || !(bangLichHen.Rows[e.RowIndex].DataBoundItem is LichHenHienThiDTO muc))
            {
                return;
            }

            if (e.ColumnIndex == colChiTiet.Index)
            {
                VeOCThaoTac(e, muc);
                return;
            }

            Font font = e.CellStyle.Font ?? bangLichHen.Font;
            if (e.ColumnIndex == colBenhNhan.Index || e.ColumnIndex == colBacSi.Index)
            {
                e.Paint(e.ClipBounds, e.PaintParts & ~DataGridViewPaintParts.ContentForeground);
                bool chon = (e.State & DataGridViewElementStates.Selected) != 0;
                Color mauChinh = chon ? e.CellStyle.SelectionForeColor : UITheme.Text;
                Color mauPhu = chon ? e.CellStyle.SelectionForeColor : UITheme.Muted;
                if (e.ColumnIndex == colBenhNhan.Index)
                {
                    GiaoDienLichHen.VeHaiDong(e.Graphics, e.CellBounds, e.ClipBounds, font, DeviceDpi,
                        muc.TenBenhNhan, muc.SoDienThoaiBenhNhan, mauChinh, mauPhu, "Chưa có số điện thoại");
                }
                else
                {
                    GiaoDienLichHen.VeHaiDong(e.Graphics, e.CellBounds, e.ClipBounds, font, DeviceDpi,
                        muc.TenBacSi, muc.TenChuyenKhoa, mauChinh, mauPhu, "Chưa có chuyên khoa");
                }

                e.Handled = true;
                return;
            }

            if (e.ColumnIndex != colTrangThai.Index)
            {
                return;
            }

            e.Paint(e.ClipBounds, e.PaintParts & ~DataGridViewPaintParts.ContentForeground);
            GiaoDienLichHen.VeNhan(e.Graphics, e.CellBounds, e.ClipBounds, font, DeviceDpi,
                GiaoDienLichHen.NhanTrangThai(muc.TrangThai), canLe: true);
            e.Handled = true;
        }

        private static int DoRongChu(string chu, Font font)
        {
            return TextRenderer.MeasureText(chu, font, new Size(int.MaxValue, int.MaxValue),
                TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine).Width;
        }

        private static int RongVungThaoTac(Font font, int dpi)
        {
            int pad = UITheme.Scale(10, dpi);
            int gap = UITheme.Scale(6, dpi);
            int le = UITheme.Scale(8, dpi);
            int phai = UITheme.Scale(4, dpi);
            return le + phai + DoRongChu(NhanXacNhan, font) + DoRongChu(NhanChiTiet, font) + 4 * pad + gap;
        }

        private static void TinhVungThaoTac(Rectangle o, bool choXacNhan, Font font, int dpi,
            out Rectangle vungXacNhan, out Rectangle vungChiTiet)
        {
            int pad = UITheme.Scale(10, dpi);
            int gap = UITheme.Scale(6, dpi);
            int le = UITheme.Scale(8, dpi);
            int phai = UITheme.Scale(4, dpi);
            int cao = UITheme.Scale(24, dpi);
            int wXacNhan = DoRongChu(NhanXacNhan, font) + 2 * pad;
            int wChiTiet = DoRongChu(NhanChiTiet, font) + 2 * pad;
            int tong = choXacNhan ? wXacNhan + gap + wChiTiet : wChiTiet;
            int vungRong = Math.Max(0, o.Width - le - phai);
            int x = o.Left + le + Math.Max(0, (vungRong - tong) / 2);
            int y = o.Top + Math.Max(0, (o.Height - cao) / 2);
            vungXacNhan = choXacNhan ? new Rectangle(x, y, wXacNhan, cao) : Rectangle.Empty;
            vungChiTiet = new Rectangle(choXacNhan ? x + wXacNhan + gap : x, y, wChiTiet, cao);
        }

        private HanhDongThaoTac LayHanhDongTaiDiem(int rowIndex, Point diemTrongBang,
            out Rectangle vungXacNhan, out Rectangle vungChiTiet)
        {
            vungXacNhan = Rectangle.Empty;
            vungChiTiet = Rectangle.Empty;
            if (rowIndex < 0 || rowIndex >= bangLichHen.Rows.Count ||
                !(bangLichHen.Rows[rowIndex].DataBoundItem is LichHenHienThiDTO muc))
            {
                return HanhDongThaoTac.Khong;
            }

            Rectangle o = bangLichHen.GetCellDisplayRectangle(colChiTiet.Index, rowIndex, false);
            bool choXacNhan = muc.TrangThai == TrangThaiLichHen.ChoXacNhan;
            Font font = bangLichHen.Rows[rowIndex].Cells[colChiTiet.Index].InheritedStyle.Font ?? bangLichHen.Font;
            TinhVungThaoTac(o, choXacNhan, font, DeviceDpi, out vungXacNhan, out vungChiTiet);
            if (choXacNhan && vungXacNhan.Contains(diemTrongBang))
            {
                return HanhDongThaoTac.XacNhan;
            }

            return vungChiTiet.Contains(diemTrongBang) ? HanhDongThaoTac.ChiTiet : HanhDongThaoTac.Khong;
        }

        private void VeOCThaoTac(DataGridViewCellPaintingEventArgs e, LichHenHienThiDTO muc)
        {
            e.Paint(e.ClipBounds, e.PaintParts & ~(DataGridViewPaintParts.ContentForeground |
                DataGridViewPaintParts.ContentBackground | DataGridViewPaintParts.Focus));
            int dpi = DeviceDpi;
            Rectangle o = e.CellBounds;
            bool choXacNhan = muc.TrangThai == TrangThaiLichHen.ChoXacNhan;
            Font font = e.CellStyle.Font ?? bangLichHen.Font;
            TinhVungThaoTac(o, choXacNhan, font, dpi, out Rectangle vungXacNhan, out Rectangle vungChiTiet);
            bool bat = !dangBan && !daMatQuyen;
            GraphicsState state = e.Graphics.Save();
            try
            {
                e.Graphics.SetClip(Rectangle.Intersect(o, e.ClipBounds), CombineMode.Intersect);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                if (choXacNhan)
                {
                    bool hover = bat && dongHover == e.RowIndex && hanhDongHover == HanhDongThaoTac.XacNhan;
                    Color nen = !bat ? UITheme.NeutralButton : hover ? UITheme.Teal : UITheme.TealLight;
                    Color mau = !bat ? UITheme.Muted : hover ? Color.White : UITheme.Teal;
                    using (GraphicsPath vien = UITheme.RoundedRect(vungXacNhan, vungXacNhan.Height / 2F))
                    using (var brush = new SolidBrush(nen))
                    {
                        e.Graphics.FillPath(brush, vien);
                    }

                    VeChuTrongVung(e.Graphics, NhanXacNhan, font, vungXacNhan, mau);
                }

                bool hoverChiTiet = bat && dongHover == e.RowIndex && hanhDongHover == HanhDongThaoTac.ChiTiet;
                if (hoverChiTiet)
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    using (GraphicsPath vien = UITheme.RoundedRect(vungChiTiet, vungChiTiet.Height / 2F))
                    using (var brush = new SolidBrush(UITheme.DetailButton))
                    {
                        e.Graphics.FillPath(brush, vien);
                    }
                }

                VeChuTrongVung(e.Graphics, NhanChiTiet, font, vungChiTiet, bat ? UITheme.Navy : UITheme.Muted);
                if (bangLichHen.Focused && bangLichHen.CurrentCellAddress == new Point(e.ColumnIndex, e.RowIndex))
                {
                    ControlPaint.DrawFocusRectangle(e.Graphics, Rectangle.Inflate(o, -2, -2), UITheme.Navy,
                        UITheme.Surface);
                }
            }
            finally
            {
                e.Graphics.Restore(state);
            }

            e.Handled = true;
        }

        private static void VeChuTrongVung(Graphics graphics, string chu, Font font, Rectangle vung, Color mau)
        {
            TextRenderer.DrawText(graphics, chu, font, vung, mau,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
                TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding | TextFormatFlags.PreserveGraphicsClipping);
        }

        private sealed class BoLoc
        {
            public string TuKhoa { get; set; }
            public DateTime? TuNgay { get; set; }
            public DateTime? DenNgay { get; set; }
            public int? MaBacSi { get; set; }
            public string TrangThai { get; set; }
        }
    }

    internal sealed class OKpiLichHen : Control
    {
        private string tieuDe = string.Empty;
        private string giaTri = "—";
        private bool nhanManh;
        private bool veVachPhai;

        public OKpiLichHen()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.AllPaintingInWmPaint, true);
            TabStop = false;
            AccessibleRole = AccessibleRole.StaticText;
        }

        public string TieuDe
        {
            get => tieuDe;
            set
            {
                tieuDe = value ?? string.Empty;
                AccessibleName = tieuDe;
                Invalidate();
            }
        }

        public string GiaTri
        {
            get => giaTri;
            set
            {
                giaTri = value ?? string.Empty;
                AccessibleDescription = giaTri;
                Invalidate();
            }
        }

        public bool NhanManh
        {
            get => nhanManh;
            set
            {
                if (nhanManh != value)
                {
                    nhanManh = value;
                    Invalidate();
                }
            }
        }

        public bool VeVachPhai
        {
            get => veVachPhai;
            set
            {
                if (veVachPhai != value)
                {
                    veVachPhai = value;
                    Invalidate();
                }
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            int dpi = DeviceDpi;
            int padX = UITheme.Scale(16, dpi);
            int padY = UITheme.Scale(12, dpi);
            int rong = Width - padX * 2;
            if (rong <= 0 || Height < padY * 2)
            {
                return;
            }

            var flags = TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.SingleLine |
                TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding |
                TextFormatFlags.PreserveGraphicsClipping;
            int caoNhan = UITheme.Scale(17, dpi);
            TextRenderer.DrawText(e.Graphics, tieuDe, Font, new Rectangle(padX, padY, rong, caoNhan), UITheme.Muted, flags);
            int ySo = padY + caoNhan + UITheme.Scale(1, dpi);
            using (var fontSo = new Font(Font.FontFamily, 16F, FontStyle.Bold))
            {
                TextRenderer.DrawText(e.Graphics, giaTri, fontSo,
                    new Rectangle(padX, ySo, rong, Math.Max(0, Height - ySo - UITheme.Scale(6, dpi))),
                    nhanManh ? UITheme.Teal : UITheme.Navy, flags);
            }

            if (veVachPhai)
            {
                int le = UITheme.Scale(14, dpi);
                using (var but = new Pen(UITheme.Line))
                {
                    e.Graphics.DrawLine(but, Width - 1, le, Width - 1, Math.Max(le, Height - le));
                }
            }
        }
    }

    internal static class GiaoDienLichHen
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

        internal static string NgayGio(DateTime ngay, TimeSpan gio)
        {
            return GiaoDienLichLamViec.Ngay(ngay) + " lúc " + GiaoDienLichLamViec.Gio(gio);
        }

        internal static string MoTaBacSi(BacSiChonLichHenDTO bacSi)
        {
            string moTa = bacSi.HoTen ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(bacSi.TenChuyenKhoa))
            {
                moTa += " - " + bacSi.TenChuyenKhoa;
            }

            return bacSi.DangLamViec ? moTa : moTa + " · Ngừng làm việc";
        }

        internal static string MoTaBacSi(string hoTenBacSi, string tenChuyenKhoa)
        {
            return (hoTenBacSi ?? string.Empty) + "\n" +
                (string.IsNullOrWhiteSpace(tenChuyenKhoa) ? "Chưa có chuyên khoa" : tenChuyenKhoa);
        }

        internal static string MoTaBacSiMotDong(string hoTenBacSi, string tenChuyenKhoa)
        {
            string hoTen = string.IsNullOrWhiteSpace(hoTenBacSi) ? "Chưa cập nhật" : hoTenBacSi;
            return string.IsNullOrWhiteSpace(tenChuyenKhoa) ? hoTen : hoTen + " - " + tenChuyenKhoa;
        }

        internal static string MoTaBenhNhan(BenhNhanChonLichHenDTO benhNhan)
        {
            string moTa = benhNhan.HoTen ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(benhNhan.SoDienThoai))
            {
                moTa += " - " + benhNhan.SoDienThoai;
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

        // Vẽ hai dòng trong một ô: dòng chính đậm màu hơn, dòng phụ (SĐT / chuyên khoa) màu dịu hơn.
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
    }
}
