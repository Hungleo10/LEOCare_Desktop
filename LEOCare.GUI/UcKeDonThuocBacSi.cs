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
using LoiKeDon = LEOCare.Models.LoiKeDonThuocBacSiException;

namespace LEOCare.GUI
{
    public partial class UcKeDonThuocBacSi : UserControl
    {
        private static readonly CultureInfo DinhDangVietNam = CultureInfo.GetCultureInfo("vi-VN");
        private readonly CancellationTokenSource vongDoi = new CancellationTokenSource();
        private readonly UserSession phienBanDau;
        private readonly ToolTip goiY = new ToolTip();
        private readonly int? maPhieuKhamCanKeDon;
        private BoLoc boLocDaApDung = new BoLoc { TuKhoa = string.Empty };
        private DieuHuongKeDonBacSiDTO dieuHuongHienTai;
        private List<PhieuKhamChoKeDonBacSiDTO> dsPhieuKhamHienTai;
        private DanhSachDonThuocBacSiDTO duLieuDonHienTai;
        private TrangThaiKeDonThuocBacSi trangThaiKhoiPhuc;
        private bool dangBan;
        private bool daMatQuyen;
        private bool coKetQua;
        private bool dangSapXep;
        private bool daMoDonTuDong;
        private int dongHoverPhieuKham = -1;
        private int dongHoverDon = -1;
        private string loiLanTaiGanNhat;

        internal event Action<BacSiLichKhamDTO> DaXacMinhBacSi;
        internal event Action DuLieuDaThayDoi;

        internal sealed class TrangThaiKeDonThuocBacSi
        {
            public string TuKhoa { get; set; }
            public DateTime? NgayKeDon { get; set; }
            public string TrangThai { get; set; }
            public string ChuTuKhoa { get; set; }
            public string ChuNgay { get; set; }
            public int ChiSoTrangThai { get; set; }
            public int? MaPhieuKhamDongDau { get; set; }
            public int? MaPhieuKhamDangChon { get; set; }
            public int DongDauPhieu { get; set; } = -1;
            public int? MaDonThuocDongDau { get; set; }
            public int? MaDonThuocDangChon { get; set; }
            public int DongDauDon { get; set; } = -1;
            public List<PhieuKhamChoKeDonBacSiDTO> DanhSachPhieuKham { get; set; }
            public DanhSachDonThuocBacSiDTO DanhSachDon { get; set; }
            public int? MaPhieuKhamCanKeDon { get; set; }
            public DieuHuongKeDonBacSiDTO DieuHuong { get; set; }
            public bool CoDieuHuongLoi { get; set; }
            public string ThongBaoDieuHuongLoi { get; set; }
            public bool CanTaiLai { get; set; }
        }

        public UcKeDonThuocBacSi()
            : this((int?)null, null)
        {
        }

        internal UcKeDonThuocBacSi(int maPhieuKhamCanKeDon)
            : this((int?)maPhieuKhamCanKeDon, null)
        {
        }

        internal UcKeDonThuocBacSi(TrangThaiKeDonThuocBacSi trangThai)
            : this(null, trangThai)
        {
        }

        private UcKeDonThuocBacSi(int? maPhieuKhamCanKeDon, TrangThaiKeDonThuocBacSi trangThai)
        {
            this.maPhieuKhamCanKeDon = maPhieuKhamCanKeDon ??
                (trangThai == null ? (int?)null : trangThai.MaPhieuKhamCanKeDon);
            phienBanDau = TaiKhoanBLL.PhienHienTai;
            InitializeComponent();
            theDieuHuong.Visible = false;
            txtTuKhoa.MaxLength = KeDonThuocBacSiBLL.DoDaiTuKhoa;
            cboTrangThai.Items.Add("Tất cả trạng thái");
            cboTrangThai.Items.Add("Bản nháp");
            cboTrangThai.Items.Add("Hoàn tất");
            lblTrangThai.ForeColor = UITheme.Muted;
            lblTrangThaiThe.ForeColor = UITheme.Muted;
            lblTrangThaiDon.ForeColor = UITheme.Muted;
            lblTrangThaiPhieuKham.ForeColor = UITheme.Muted;
            lblMoTaPhieuKham.ForeColor = UITheme.Muted;
            lblMoTaDon.ForeColor = UITheme.Muted;
            if (trangThai != null)
            {
                boLocDaApDung = new BoLoc
                {
                    TuKhoa = (trangThai.TuKhoa ?? string.Empty).Trim(),
                    NgayKeDon = trangThai.NgayKeDon,
                    TrangThai = trangThai.TrangThai
                };
                DatBoLoc(boLocDaApDung);
                txtTuKhoa.Text = trangThai.ChuTuKhoa ?? boLocDaApDung.TuKhoa;
                txtNgay.Text = trangThai.ChuNgay ??
                    (trangThai.NgayKeDon.HasValue ? GiaoDienLichLamViec.Ngay(trangThai.NgayKeDon.Value) : string.Empty);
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
            TrangThaiKeDonThuocBacSi trangThai = trangThaiKhoiPhuc;
            trangThaiKhoiPhuc = null;
            if (trangThai != null && !trangThai.CanTaiLai && trangThai.DanhSachDon != null &&
                trangThai.DanhSachPhieuKham != null)
            {
                KiemTraPhien();
                HienThiPhieuKham(trangThai.DanhSachPhieuKham);
                HienThiDanhSachDon(trangThai.DanhSachDon, boLocDaApDung);
                if (maPhieuKhamCanKeDon.HasValue)
                {
                    daMoDonTuDong = true;
                    if (trangThai.CoDieuHuongLoi)
                    {
                        dieuHuongHienTai = null;
                        HienDieuHuongLoi(trangThai.ThongBaoDieuHuongLoi ??
                            "Không tìm thấy phiếu khám hoặc phiếu khám không thuộc bác sĩ đang đăng nhập.");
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

                    ChonPhieuKhamMucTieuNeuCo();
                    ChonDonMucTieuNeuCo();
                }

                if (!ConHienThi || daMatQuyen || token.IsCancellationRequested)
                {
                    return;
                }

                KhoiPhucViTriPhieuKham(trangThai);
                KhoiPhucViTriDonThuoc(trangThai);
                return;
            }

            await TaiDanhSachAsync(boLocDaApDung, token);
            await TaiPhieuKhamAsync(token);
            if (maPhieuKhamCanKeDon.HasValue && ConHienThi && !daMatQuyen && !token.IsCancellationRequested)
            {
                await XuLyDieuHuongBanDauAsync(token);
            }

            if (trangThai != null && ConHienThi && !daMatQuyen && !token.IsCancellationRequested)
            {
                KhoiPhucViTriPhieuKham(trangThai);
                KhoiPhucViTriDonThuoc(trangThai);
            }
        });

        internal TrangThaiKeDonThuocBacSi LayTrangThai()
        {
            bool coLoiDieuHuong = maPhieuKhamCanKeDon.HasValue && dieuHuongHienTai == null &&
                theDieuHuong != null && theDieuHuong.Visible;
            var trangThai = new TrangThaiKeDonThuocBacSi
            {
                TuKhoa = boLocDaApDung.TuKhoa,
                NgayKeDon = boLocDaApDung.NgayKeDon,
                TrangThai = boLocDaApDung.TrangThai,
                ChuTuKhoa = txtTuKhoa.Text,
                ChuNgay = txtNgay.Text,
                ChiSoTrangThai = cboTrangThai.SelectedIndex,
                DanhSachPhieuKham = dsPhieuKhamHienTai,
                DanhSachDon = duLieuDonHienTai,
                MaPhieuKhamCanKeDon = maPhieuKhamCanKeDon,
                DieuHuong = dieuHuongHienTai,
                CoDieuHuongLoi = coLoiDieuHuong,
                ThongBaoDieuHuongLoi = coLoiDieuHuong ? lblDieuHuong.Text : null
            };
            if (dgvPhieuKham != null && dgvPhieuKham.Rows.Count > 0)
            {
                try
                {
                    int dongDau = dgvPhieuKham.FirstDisplayedScrollingRowIndex;
                    if (dongDau >= 0 && dongDau < dgvPhieuKham.Rows.Count)
                    {
                        trangThai.DongDauPhieu = dongDau;
                        if (dgvPhieuKham.Rows[dongDau].DataBoundItem is PhieuKhamChoKeDonBacSiDTO mucDau)
                        {
                            trangThai.MaPhieuKhamDongDau = mucDau.MaPhieuKham;
                        }
                    }

                    if (dgvPhieuKham.CurrentRow != null &&
                        dgvPhieuKham.CurrentRow.DataBoundItem is PhieuKhamChoKeDonBacSiDTO mucChon)
                    {
                        trangThai.MaPhieuKhamDangChon = mucChon.MaPhieuKham;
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

            if (dgvDonThuoc != null && dgvDonThuoc.Rows.Count > 0)
            {
                try
                {
                    int dongDau = dgvDonThuoc.FirstDisplayedScrollingRowIndex;
                    if (dongDau >= 0 && dongDau < dgvDonThuoc.Rows.Count)
                    {
                        trangThai.DongDauDon = dongDau;
                        if (dgvDonThuoc.Rows[dongDau].DataBoundItem is DonThuocDTO mucDau)
                        {
                            trangThai.MaDonThuocDongDau = mucDau.MaDonThuoc;
                        }
                    }

                    if (dgvDonThuoc.CurrentRow != null &&
                        dgvDonThuoc.CurrentRow.DataBoundItem is DonThuocDTO mucChon)
                    {
                        trangThai.MaDonThuocDangChon = mucChon.MaDonThuoc;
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

        private int? TimDongPhieuKham(int? maPhieuKham)
        {
            if (!maPhieuKham.HasValue || dgvPhieuKham == null)
            {
                return null;
            }

            foreach (DataGridViewRow dong in dgvPhieuKham.Rows)
            {
                if (dong.DataBoundItem is PhieuKhamChoKeDonBacSiDTO muc && muc.MaPhieuKham == maPhieuKham.Value)
                {
                    return dong.Index;
                }
            }

            return null;
        }

        private int? TimDongDonThuoc(int? maDonThuoc)
        {
            if (!maDonThuoc.HasValue || dgvDonThuoc == null)
            {
                return null;
            }

            foreach (DataGridViewRow dong in dgvDonThuoc.Rows)
            {
                if (dong.DataBoundItem is DonThuocDTO muc && muc.MaDonThuoc == maDonThuoc.Value)
                {
                    return dong.Index;
                }
            }

            return null;
        }

        private void KhoiPhucViTriPhieuKham(TrangThaiKeDonThuocBacSi trangThai)
        {
            if (trangThai == null || dgvPhieuKham == null || !dgvPhieuKham.Visible ||
                dgvPhieuKham.Rows.Count == 0)
            {
                return;
            }

            try
            {
                int? dongDau = TimDongPhieuKham(trangThai.MaPhieuKhamDongDau)
                    ?? TimDongPhieuKham(trangThai.MaPhieuKhamDangChon);
                int? dongChon = TimDongPhieuKham(trangThai.MaPhieuKhamDangChon);
                if (!dongDau.HasValue && trangThai.DongDauPhieu >= 0)
                {
                    dongDau = Math.Max(0, Math.Min(trangThai.DongDauPhieu, dgvPhieuKham.Rows.Count - 1));
                }

                if (dongChon.HasValue)
                {
                    DataGridViewRow dong = dgvPhieuKham.Rows[dongChon.Value];
                    dgvPhieuKham.ClearSelection();
                    if (colPkMa != null && colPkMa.Index >= 0)
                    {
                        dgvPhieuKham.CurrentCell = dong.Cells[colPkMa.Index];
                    }

                    dong.Selected = true;
                }

                if (dongDau.HasValue && dongDau.Value >= 0 && dongDau.Value < dgvPhieuKham.Rows.Count)
                {
                    dgvPhieuKham.FirstDisplayedScrollingRowIndex = dongDau.Value;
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

        private void KhoiPhucViTriDonThuoc(TrangThaiKeDonThuocBacSi trangThai)
        {
            if (trangThai == null || dgvDonThuoc == null || !dgvDonThuoc.Visible ||
                dgvDonThuoc.Rows.Count == 0)
            {
                return;
            }

            try
            {
                int? dongDau = TimDongDonThuoc(trangThai.MaDonThuocDongDau)
                    ?? TimDongDonThuoc(trangThai.MaDonThuocDangChon);
                int? dongChon = TimDongDonThuoc(trangThai.MaDonThuocDangChon);
                if (!dongDau.HasValue && trangThai.DongDauDon >= 0)
                {
                    dongDau = Math.Max(0, Math.Min(trangThai.DongDauDon, dgvDonThuoc.Rows.Count - 1));
                }

                if (dongChon.HasValue)
                {
                    DataGridViewRow dong = dgvDonThuoc.Rows[dongChon.Value];
                    dgvDonThuoc.ClearSelection();
                    if (colDonMa != null && colDonMa.Index >= 0)
                    {
                        dgvDonThuoc.CurrentCell = dong.Cells[colDonMa.Index];
                    }

                    dong.Selected = true;
                }

                if (dongDau.HasValue && dongDau.Value >= 0 && dongDau.Value < dgvDonThuoc.Rows.Count)
                {
                    dgvDonThuoc.FirstDisplayedScrollingRowIndex = dongDau.Value;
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
            if (dgvDonThuoc == null)
            {
                return;
            }

            int dpi = DeviceDpi;
            foreach (ModernButton nut in new[] { btnTim, btnLamMoi, btnDieuHuongChinh, btnXemPhieuKham })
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

            var paddingDon = new Padding(UITheme.Scale(9, dpi), 0, UITheme.Scale(5, dpi), 0);
            dgvDonThuoc.DefaultCellStyle.Padding = dgvDonThuoc.ColumnHeadersDefaultCellStyle.Padding = paddingDon;
            dgvDonThuoc.RowTemplate.Height = UITheme.Scale(52, dpi);
            foreach (DataGridViewRow dong in dgvDonThuoc.Rows)
            {
                dong.Height = dgvDonThuoc.RowTemplate.Height;
            }

            var paddingPk = new Padding(UITheme.Scale(8, dpi), 0, UITheme.Scale(4, dpi), 0);
            dgvPhieuKham.DefaultCellStyle.Padding = dgvPhieuKham.ColumnHeadersDefaultCellStyle.Padding = paddingPk;
            dgvPhieuKham.RowTemplate.Height = UITheme.Scale(42, dpi);
            foreach (DataGridViewRow dong in dgvPhieuKham.Rows)
            {
                dong.Height = dgvPhieuKham.RowTemplate.Height;
            }

            Font fontDauDon = dgvDonThuoc.ColumnHeadersDefaultCellStyle.Font ?? dgvDonThuoc.Font;
            foreach (DataGridViewColumn cot in dgvDonThuoc.Columns)
            {
                cot.MinimumWidth = TextRenderer.MeasureText(cot.HeaderText, fontDauDon).Width + UITheme.Scale(22, dpi);
            }

            colDonMa.MinimumWidth = Math.Max(colDonMa.MinimumWidth, UITheme.Scale(70, dpi));
            colDonBenhNhan.MinimumWidth = Math.Max(colDonBenhNhan.MinimumWidth, UITheme.Scale(130, dpi));
            colDonSdt.MinimumWidth = Math.Max(colDonSdt.MinimumWidth, UITheme.Scale(102, dpi));
            colDonMaPhieu.MinimumWidth = Math.Max(colDonMaPhieu.MinimumWidth, UITheme.Scale(90, dpi));
            colDonNgay.MinimumWidth = Math.Max(colDonNgay.MinimumWidth, UITheme.Scale(134, dpi));
            colDonTrangThai.MinimumWidth = Math.Max(colDonTrangThai.MinimumWidth, UITheme.Scale(102, dpi));
            foreach (DataGridViewColumn cot in new DataGridViewColumn[]
                     {
                         colDonMa, colDonSdt, colDonMaPhieu, colDonNgay, colDonTrangThai
                     })
            {
                cot.Width = cot.MinimumWidth;
            }

            colDonThaoTac.Width = Math.Max(colDonThaoTac.MinimumWidth,
                Math.Max(TextRenderer.MeasureText("Tiếp tục", dgvDonThuoc.Font).Width,
                    TextRenderer.MeasureText("Xem đơn", dgvDonThuoc.Font).Width) + UITheme.Scale(28, dpi));
            colDonThaoTac.MinimumWidth = colDonThaoTac.Width;

            Font fontDauPk = dgvPhieuKham.ColumnHeadersDefaultCellStyle.Font ?? dgvPhieuKham.Font;
            foreach (DataGridViewColumn cot in dgvPhieuKham.Columns)
            {
                cot.MinimumWidth = TextRenderer.MeasureText(cot.HeaderText, fontDauPk).Width + UITheme.Scale(20, dpi);
            }

            colPkMa.MinimumWidth = Math.Max(colPkMa.MinimumWidth, UITheme.Scale(74, dpi));
            colPkBenhNhan.MinimumWidth = Math.Max(colPkBenhNhan.MinimumWidth, UITheme.Scale(130, dpi));
            colPkSdt.MinimumWidth = Math.Max(colPkSdt.MinimumWidth, UITheme.Scale(102, dpi));
            colPkNgay.MinimumWidth = Math.Max(colPkNgay.MinimumWidth, UITheme.Scale(134, dpi));
            colPkChanDoan.MinimumWidth = Math.Max(colPkChanDoan.MinimumWidth, UITheme.Scale(120, dpi));
            foreach (DataGridViewColumn cot in new DataGridViewColumn[] { colPkMa, colPkSdt, colPkNgay })
            {
                cot.Width = cot.MinimumWidth;
            }

            colPkTaoDon.Width = Math.Max(colPkTaoDon.MinimumWidth,
                TextRenderer.MeasureText("Tạo đơn", dgvPhieuKham.Font).Width + UITheme.Scale(26, dpi));
            colPkTaoDon.MinimumWidth = colPkTaoDon.Width;
            SapXepTrang();
        }

        private void SapXepTrang()
        {
            if (!ConHienThi || dangSapXep || pnlTrang == null || boCuc == null || khuThe == null ||
                theDieuHuong == null || thePhieuKham == null || theDonThuoc == null || noiDungDon == null)
            {
                return;
            }

            dangSapXep = true;
            try
            {
                int dpi = DeviceDpi;
                int caoKhuThe = Math.Max(khuThe.PreferredSize.Height, UITheme.Scale(24, dpi));
                boCuc.RowStyles[0].Height = caoKhuThe + khuThe.Margin.Vertical;
                int caoDieuHuong = UITheme.Scale(52, dpi);
                boCuc.RowStyles[1].Height = theDieuHuong.Visible
                    ? caoDieuHuong + theDieuHuong.Margin.Vertical : 0F;
                thePhieuKham.Height = UITheme.Scale(188, dpi);
                boCuc.RowStyles[2].Height = thePhieuKham.Height + thePhieuKham.Margin.Vertical;
                noiDungDon.RowStyles[0].Height = UITheme.Scale(32, dpi);
                int caoKhungLoc = khungLoc.Padding.Vertical + (int)bangLoc.RowStyles[0].Height +
                    (int)bangLoc.RowStyles[1].Height;
                noiDungDon.RowStyles[1].Height = caoKhungLoc + khungLoc.Margin.Bottom;
                noiDungDon.RowStyles[2].Height = UITheme.Scale(24, dpi);
                int caoToiThieu = boCuc.Padding.Vertical + (int)boCuc.RowStyles[0].Height +
                    (int)boCuc.RowStyles[1].Height + (int)boCuc.RowStyles[2].Height + theDonThuoc.Padding.Vertical +
                    (int)noiDungDon.RowStyles[0].Height + (int)noiDungDon.RowStyles[1].Height +
                    (int)noiDungDon.RowStyles[2].Height + UITheme.Scale(290, dpi);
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
                MatQuyen(ex.Message, "Không có quyền truy cập số liệu đơn thuốc.", "Không có quyền truy cập");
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
                        MatQuyen(exPhien.Message, "Không có quyền truy cập số liệu đơn thuốc.", "Không có quyền truy cập");
                    }
                }
            }
            catch (LoiKeDon ex)
            {
                if (ConHienThi)
                {
                    try
                    {
                        KiemTraPhien();
                        XuLyLoiDon(ex.Message);
                    }
                    catch (UnauthorizedAccessException exPhien)
                    {
                        MatQuyen(exPhien.Message, "Không có quyền truy cập số liệu đơn thuốc.", "Không có quyền truy cập");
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

        private async Task TaiDanhSachAsync(BoLoc boLoc, CancellationToken token)
        {
            BaoTrangThaiDon("Đang tải danh sách đơn thuốc…");
            if (!coKetQua)
            {
                HienDangTaiDon();
            }
            else
            {
                lblTrangThaiThe.ForeColor = UITheme.Muted;
                lblTrangThaiThe.Text = "Đang làm mới số liệu đơn thuốc…";
                goiY.SetToolTip(lblTrangThaiThe, lblTrangThaiThe.Text);
            }

            try
            {
                DanhSachDonThuocBacSiDTO duLieu = await KeDonThuocBacSiBLL.TaiDanhSachAsync(boLoc.TuKhoa,
                    boLoc.NgayKeDon, boLoc.TrangThai, token);
                if (!ConHienThi || token.IsCancellationRequested)
                {
                    return;
                }

                KiemTraPhien();
                HienThiDanhSachDon(duLieu, boLoc);
            }
            catch (LoiKeDon ex)
            {
                if (ConHienThi)
                {
                    KiemTraPhien();
                    XuLyLoiDon(ex.Message);
                }
            }
        }

        private async Task TaiPhieuKhamAsync(CancellationToken token)
        {
            HienPhieuKhamTrong(UIIcon.Schedule, "Đang tải phiếu khám đủ điều kiện…", false);
            lblMoTaPhieuKham.Text = string.Empty;
            try
            {
                List<PhieuKhamChoKeDonBacSiDTO> danhSach = await KeDonThuocBacSiBLL.TaiPhieuKhamChoKeDonAsync(token);
                if (!ConHienThi || token.IsCancellationRequested)
                {
                    return;
                }

                KiemTraPhien();
                HienThiPhieuKham(danhSach);
            }
            catch (LoiKeDon ex)
            {
                if (ConHienThi)
                {
                    KiemTraPhien();
                    lblMoTaPhieuKham.Text = string.Empty;
                    HienPhieuKhamTrong(UIIcon.Report, "Không thể tải phiếu khám đủ điều kiện.", true);
                    goiY.SetToolTip(lblTrangThaiPhieuKham, ex.Message);
                }
            }
        }

        private void HienThiPhieuKham(List<PhieuKhamChoKeDonBacSiDTO> danhSach)
        {
            DatHoverPhieuKham(-1);
            dsPhieuKhamHienTai = danhSach ?? new List<PhieuKhamChoKeDonBacSiDTO>();
            dgvPhieuKham.DataSource = null;
            dgvPhieuKham.DataSource = danhSach;
            dgvPhieuKham.ClearSelection();
            int soPhieu = danhSach == null ? 0 : danhSach.Count;
            lblMoTaPhieuKham.Text = soPhieu.ToString("N0", DinhDangVietNam) + " phiếu khám";
            if (soPhieu == 0)
            {
                HienPhieuKhamTrong(UIIcon.MedicalRecord, "Không có phiếu khám nào chờ kê đơn.", false);
                return;
            }

            pnlPhieuKhamTrong.Visible = false;
            dgvPhieuKham.Visible = true;
            dgvPhieuKham.BringToFront();
            ChonPhieuKhamMucTieuNeuCo();
        }

        private async Task CapNhatDieuHuongAsync(CancellationToken token)
        {
            if (!maPhieuKhamCanKeDon.HasValue)
            {
                return;
            }

            try
            {
                DieuHuongKeDonBacSiDTO dieuHuong = await KeDonThuocBacSiBLL.TaiDieuHuongKeDonAsync(
                    maPhieuKhamCanKeDon.Value, token);
                if (!ConHienThi || token.IsCancellationRequested)
                {
                    return;
                }

                KiemTraPhien();
                dieuHuongHienTai = dieuHuong;
                HienThiDieuHuong();
                ChonPhieuKhamMucTieuNeuCo();
                ChonDonMucTieuNeuCo();
            }
            catch (LoiKeDon ex)
            {
                if (!ConHienThi)
                {
                    return;
                }

                KiemTraPhien();
                HienDieuHuongLoi(ex.Message);
            }
        }

        private async Task XuLyDieuHuongBanDauAsync(CancellationToken token)
        {
            await CapNhatDieuHuongAsync(token);
            if (!ConHienThi || token.IsCancellationRequested || daMatQuyen || dieuHuongHienTai == null)
            {
                return;
            }

            if (dieuHuongHienTai.CoDon)
            {
                if (daMoDonTuDong)
                {
                    return;
                }

                daMoDonTuDong = true;
                await MoDonThuocTrongAsync(dieuHuongHienTai.MaDonThuoc.Value, token);
                return;
            }

            if (!ChonPhieuKhamMucTieuNeuCo())
            {
                // Danh sách và trạng thái đơn có thể vừa thay đổi: đọc lại trạng thái một lần rồi xử lý tiếp.
                await CapNhatDieuHuongAsync(token);
                if (!ConHienThi || token.IsCancellationRequested || daMatQuyen || dieuHuongHienTai == null)
                {
                    return;
                }

                if (dieuHuongHienTai.CoDon)
                {
                    if (!daMoDonTuDong)
                    {
                        daMoDonTuDong = true;
                        await MoDonThuocTrongAsync(dieuHuongHienTai.MaDonThuoc.Value, token);
                    }

                    return;
                }

                if (!ChonPhieuKhamMucTieuNeuCo())
                {
                    BaoTrangThaiDon("Không tìm thấy phiếu khám đủ điều kiện trong danh sách. Hãy bấm Làm mới.", true);
                    return;
                }
            }

            BaoTrangThaiDon($"Đã chọn Phiếu khám #{maPhieuKhamCanKeDon.Value}. Bấm 'Tạo đơn' để lập đơn thuốc.");
        }

        private void HienThiDieuHuong()
        {
            if (dieuHuongHienTai == null || dieuHuongHienTai.PhieuKham == null)
            {
                theDieuHuong.Visible = false;
                SapXepTrang();
                return;
            }

            PhieuKhamChoKeDonBacSiDTO phieu = dieuHuongHienTai.PhieuKham;
            string benhNhan = string.IsNullOrWhiteSpace(phieu.TenBenhNhan)
                ? "Chưa cập nhật" : phieu.TenBenhNhan.Trim();
            lblDieuHuong.ForeColor = UITheme.Navy;
            btnDieuHuongChinh.Visible = true;
            btnXemPhieuKham.Visible = true;
            if (!dieuHuongHienTai.CoDon)
            {
                lblDieuHuong.Text = $"Phiếu khám #{phieu.MaPhieuKham} · {benhNhan} — chưa có đơn thuốc. " +
                    "Bấm 'Tạo đơn thuốc' để lập đơn.";
                btnDieuHuongChinh.Text = "Tạo đơn thuốc";
                btnDieuHuongChinh.Icon = UIIcon.Add;
                btnDieuHuongChinh.Tone = ModernButtonTone.Primary;
            }
            else if (dieuHuongHienTai.TrangThaiDon == TrangThaiDonThuoc.BanNhap)
            {
                lblDieuHuong.Text = $"Phiếu khám #{phieu.MaPhieuKham} · {benhNhan} — đơn thuốc " +
                    $"#{dieuHuongHienTai.MaDonThuoc} đang ở bản nháp.";
                btnDieuHuongChinh.Text = "Mở đơn nháp";
                btnDieuHuongChinh.Icon = UIIcon.Prescription;
                btnDieuHuongChinh.Tone = ModernButtonTone.Primary;
            }
            else
            {
                lblDieuHuong.Text = $"Phiếu khám #{phieu.MaPhieuKham} · {benhNhan} — đơn thuốc " +
                    $"#{dieuHuongHienTai.MaDonThuoc} đã hoàn tất (chỉ xem).";
                btnDieuHuongChinh.Text = "Xem đơn thuốc";
                btnDieuHuongChinh.Icon = UIIcon.Prescription;
                btnDieuHuongChinh.Tone = ModernButtonTone.Neutral;
            }

            goiY.SetToolTip(lblDieuHuong, lblDieuHuong.Text);
            int dpi = DeviceDpi;
            GiaoDienLichLamViec.DatRongNut(btnDieuHuongChinh, dpi);
            GiaoDienLichLamViec.DatRongNut(btnXemPhieuKham, dpi);
            theDieuHuong.Visible = true;
            SapXepTrang();
            CapNhatNut();
        }

        private void HienDieuHuongLoi(string thongBao)
        {
            dieuHuongHienTai = null;
            lblDieuHuong.ForeColor = UITheme.Danger;
            lblDieuHuong.Text = "Không thể mở theo phiếu khám: " +
                (string.IsNullOrWhiteSpace(thongBao) ? "phiếu khám không hợp lệ." : thongBao);
            goiY.SetToolTip(lblDieuHuong, lblDieuHuong.Text);
            btnDieuHuongChinh.Visible = false;
            btnXemPhieuKham.Visible = false;
            theDieuHuong.Visible = true;
            SapXepTrang();
            CapNhatNut();
            BaoTrangThaiDon(lblDieuHuong.Text, true);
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

        private bool ChonPhieuKhamMucTieuNeuCo()
        {
            if (!ConHienThi || !maPhieuKhamCanKeDon.HasValue || dieuHuongHienTai == null ||
                dieuHuongHienTai.CoDon || dgvPhieuKham == null || !dgvPhieuKham.Visible)
            {
                return false;
            }

            int maPhieuKham = maPhieuKhamCanKeDon.Value;
            foreach (DataGridViewRow dong in dgvPhieuKham.Rows)
            {
                if (dong.DataBoundItem is PhieuKhamChoKeDonBacSiDTO muc && muc.MaPhieuKham == maPhieuKham)
                {
                    dgvPhieuKham.ClearSelection();
                    if (colPkMa != null && colPkMa.Index >= 0)
                    {
                        dgvPhieuKham.CurrentCell = dong.Cells[colPkMa.Index];
                    }

                    dong.Selected = true;
                    return true;
                }
            }

            return false;
        }

        private bool ChonDonMucTieuNeuCo()
        {
            if (!ConHienThi || dieuHuongHienTai == null || !dieuHuongHienTai.MaDonThuoc.HasValue ||
                dgvDonThuoc == null || !dgvDonThuoc.Visible)
            {
                return false;
            }

            int maDonThuoc = dieuHuongHienTai.MaDonThuoc.Value;
            foreach (DataGridViewRow dong in dgvDonThuoc.Rows)
            {
                if (dong.DataBoundItem is DonThuocDTO muc && muc.MaDonThuoc == maDonThuoc)
                {
                    dgvDonThuoc.ClearSelection();
                    if (colDonMa != null && colDonMa.Index >= 0)
                    {
                        dgvDonThuoc.CurrentCell = dong.Cells[colDonMa.Index];
                    }

                    dong.Selected = true;
                    return true;
                }
            }

            return false;
        }

        private void HienThiDanhSachDon(DanhSachDonThuocBacSiDTO duLieu, BoLoc boLoc)
        {
            if (duLieu == null)
            {
                XuLyLoiDon("Không thể tải danh sách đơn thuốc.");
                return;
            }

            theTongDon.ValueText = duLieu.TongSo.ToString("N0", DinhDangVietNam);
            theBanNhap.ValueText = duLieu.BanNhap.ToString("N0", DinhDangVietNam);
            theHoanTat.ValueText = duLieu.HoanTat.ToString("N0", DinhDangVietNam);
            lblTrangThaiThe.ForeColor = UITheme.Muted;
            lblTrangThaiThe.Text = string.Empty;
            goiY.SetToolTip(lblTrangThaiThe, string.Empty);
            if (duLieu.BacSi != null)
            {
                DaXacMinhBacSi?.Invoke(duLieu.BacSi);
            }

            boLocDaApDung = boLoc;
            duLieuDonHienTai = duLieu;
            loiLanTaiGanNhat = null;
            coKetQua = true;
            DatHoverDon(-1);
            dgvDonThuoc.DataSource = null;
            dgvDonThuoc.DataSource = duLieu.DanhSach;
            dgvDonThuoc.ClearSelection();
            lblMoTaDon.Text = duLieu.DanhSach.Count.ToString("N0", DinhDangVietNam) + " đơn";
            bool rong = duLieu.DanhSach.Count == 0;
            bool coLoc = boLoc.TuKhoa.Length > 0 || boLoc.NgayKeDon.HasValue || boLoc.TrangThai != null;
            if (rong)
            {
                HienDonTrong(coLoc ? UIIcon.Search : UIIcon.Prescription,
                    coLoc ? "Không tìm thấy đơn thuốc phù hợp." : "Chưa có đơn thuốc nào.", false);
            }
            else
            {
                pnlDonTrong.Visible = false;
                dgvDonThuoc.Visible = true;
                dgvDonThuoc.BringToFront();
                ChonDonMucTieuNeuCo();
            }

            BaoTrangThaiDon($"{duLieu.DanhSach.Count:N0} đơn thuốc");
        }

        private void HienDangTaiTatCa()
        {
            theTongDon.ValueText = "…";
            theBanNhap.ValueText = "…";
            theHoanTat.ValueText = "…";
            lblTrangThaiThe.ForeColor = UITheme.Muted;
            lblTrangThaiThe.Text = "Đang tải số liệu đơn thuốc…";
            lblMoTaPhieuKham.Text = string.Empty;
            lblMoTaDon.Text = string.Empty;
            DatHoverPhieuKham(-1);
            DatHoverDon(-1);
            dgvPhieuKham.DataSource = null;
            dgvDonThuoc.DataSource = null;
            HienPhieuKhamTrong(UIIcon.Schedule, "Đang tải phiếu khám đủ điều kiện…", false);
            HienDonTrong(UIIcon.Schedule, "Đang tải danh sách đơn thuốc…", false);
            BaoTrangThaiDon("Đang tải đơn thuốc…");
        }

        private void HienDangTaiDon()
        {
            theTongDon.ValueText = "…";
            theBanNhap.ValueText = "…";
            theHoanTat.ValueText = "…";
            lblTrangThaiThe.ForeColor = UITheme.Muted;
            lblTrangThaiThe.Text = "Đang tải số liệu đơn thuốc…";
            goiY.SetToolTip(lblTrangThaiThe, lblTrangThaiThe.Text);
            DatHoverDon(-1);
            dgvDonThuoc.DataSource = null;
            HienDonTrong(UIIcon.Schedule, "Đang tải danh sách đơn thuốc…", false);
        }

        private void XuLyLoiDon(string thongBao)
        {
            string moTa = string.IsNullOrWhiteSpace(thongBao) ? "Không thể tải danh sách đơn thuốc." : thongBao;
            loiLanTaiGanNhat = moTa;
            if (!coKetQua)
            {
                theTongDon.ValueText = "—";
                theBanNhap.ValueText = "—";
                theHoanTat.ValueText = "—";
                lblTrangThaiThe.ForeColor = UITheme.Danger;
                lblTrangThaiThe.Text = "Không thể tải số liệu đơn thuốc.";
                goiY.SetToolTip(lblTrangThaiThe, lblTrangThaiThe.Text);
                HienDonTrong(UIIcon.Report, "Không thể tải danh sách đơn thuốc. Hãy bấm Làm mới.", false);
                BaoTrangThaiDon(moTa, true);
                return;
            }

            lblTrangThaiThe.ForeColor = UITheme.Danger;
            lblTrangThaiThe.Text = "Không thể làm mới số liệu. Đang hiển thị kết quả lần trước.";
            goiY.SetToolTip(lblTrangThaiThe, lblTrangThaiThe.Text);
            BaoTrangThaiDon(moTa + " Đang hiển thị kết quả lần trước.", true);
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
                    MatQuyen(ex.Message, "Không có quyền truy cập số liệu đơn thuốc.", "Không có quyền truy cập");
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
            DatHoverPhieuKham(-1);
            DatHoverDon(-1);
            dgvPhieuKham.DataSource = null;
            dgvDonThuoc.DataSource = null;
            theTongDon.ValueText = "—";
            theBanNhap.ValueText = "—";
            theHoanTat.ValueText = "—";
            lblTrangThaiThe.ForeColor = UITheme.Danger;
            lblTrangThaiThe.Text = ex.LyDo == LyDoXacMinhBacSi.ThieuHoSoBacSi
                ? "Chưa liên kết hồ sơ bác sĩ."
                : "Liên kết hồ sơ bác sĩ không hợp lệ.";
            goiY.SetToolTip(lblTrangThaiThe, ex.Message);
            lblMoTaPhieuKham.Text = string.Empty;
            lblMoTaDon.Text = string.Empty;
            HienPhieuKhamTrong(UIIcon.Doctor, ex.Message, false);
            HienDonTrong(UIIcon.Doctor, ex.Message, false);
            BaoTrangThaiDon(ex.Message, true);
            CapNhatNut();
        }

        private void MatQuyen(string thongBao, string thongBaoThe, string nhanTrangThai)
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
            DatHoverPhieuKham(-1);
            DatHoverDon(-1);
            dgvPhieuKham.DataSource = null;
            dgvDonThuoc.DataSource = null;
            theTongDon.ValueText = "—";
            theBanNhap.ValueText = "—";
            theHoanTat.ValueText = "—";
            lblTrangThaiThe.ForeColor = UITheme.Danger;
            lblTrangThaiThe.Text = string.IsNullOrWhiteSpace(thongBaoThe)
                ? "Không có quyền truy cập số liệu đơn thuốc."
                : thongBaoThe;
            goiY.SetToolTip(lblTrangThaiThe, lblTrangThaiThe.Text);
            lblMoTaPhieuKham.Text = string.Empty;
            lblMoTaDon.Text = string.Empty;
            string moTa = string.IsNullOrWhiteSpace(thongBao)
                ? "Bạn không có quyền truy cập khu vực bác sĩ."
                : thongBao;
            HienPhieuKhamTrong(UIIcon.Appointment, moTa, false);
            HienDonTrong(UIIcon.Appointment, moTa, false);
            BaoTrangThaiDon(moTa, true);
            SapXepTrang();
            CapNhatNut();
        }

        private void HienPhieuKhamTrong(UIIcon icon, string thongBao, bool laLoi)
        {
            iconPhieuKhamTrong.Icon = icon;
            lblTrangThaiPhieuKham.Text = thongBao;
            lblTrangThaiPhieuKham.ForeColor = laLoi ? UITheme.Danger : UITheme.Muted;
            goiY.SetToolTip(lblTrangThaiPhieuKham, thongBao ?? string.Empty);
            pnlPhieuKhamTrong.Visible = true;
            dgvPhieuKham.Visible = false;
            pnlPhieuKhamTrong.BringToFront();
        }

        private void HienDonTrong(UIIcon icon, string thongBao, bool laLoi)
        {
            iconDonTrong.Icon = icon;
            lblTrangThaiDon.Text = thongBao;
            lblTrangThaiDon.ForeColor = laLoi ? UITheme.Danger : UITheme.Muted;
            goiY.SetToolTip(lblTrangThaiDon, thongBao ?? string.Empty);
            pnlDonTrong.Visible = true;
            dgvDonThuoc.Visible = false;
            pnlDonTrong.BringToFront();
        }

        private void BaoTrangThaiDon(string thongBao, bool laLoi = false)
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
                if (!GiaoDienLichLamViec.DocNgay(chuNgay, out DateTime ngayKeDon))
                {
                    BaoTrangThaiDon("Nhập ngày kê đơn hợp lệ (dd/MM/yyyy).", true);
                    txtNgay.FocusInput();
                    return false;
                }

                ngay = ngayKeDon.Date;
            }

            string trangThai = cboTrangThai.SelectedIndex == 1 ? TrangThaiDonThuoc.BanNhap
                : cboTrangThai.SelectedIndex == 2 ? TrangThaiDonThuoc.HoanTat : null;
            boLoc = new BoLoc
            {
                TuKhoa = txtTuKhoa.Text.Trim(),
                NgayKeDon = ngay,
                TrangThai = trangThai
            };
            return true;
        }

        private void DatBoLoc(BoLoc boLoc)
        {
            txtTuKhoa.Text = boLoc.TuKhoa ?? string.Empty;
            txtNgay.Text = boLoc.NgayKeDon.HasValue ? GiaoDienLichLamViec.Ngay(boLoc.NgayKeDon.Value) : string.Empty;
            cboTrangThai.SelectedIndex = boLoc.TrangThai == TrangThaiDonThuoc.BanNhap ? 1
                : boLoc.TrangThai == TrangThaiDonThuoc.HoanTat ? 2 : 0;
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

                return TaiDanhSachAsync(boLoc, token);
            });
        }

        private async void LamMoi_Click(object sender, EventArgs e)
        {
            await ChayAsync(async token =>
            {
                DatBoLoc(boLocDaApDung);
                coKetQua = false;
                HienDangTaiTatCa();
                await TaiDanhSachAsync(boLocDaApDung, token);
                await TaiPhieuKhamAsync(token);
                if (maPhieuKhamCanKeDon.HasValue && ConHienThi && !daMatQuyen && !token.IsCancellationRequested)
                {
                    await CapNhatDieuHuongAsync(token);
                }
            });
        }

        private void CapNhatNut()
        {
            bool sanSang = !dangBan && !daMatQuyen;
            txtTuKhoa.Enabled = txtNgay.Enabled = cboTrangThai.Enabled = btnTim.Enabled = btnLamMoi.Enabled = sanSang;
            bool coMucTieu = dieuHuongHienTai != null && dieuHuongHienTai.PhieuKham != null;
            if (btnDieuHuongChinh != null)
            {
                btnDieuHuongChinh.Enabled = sanSang && coMucTieu;
                btnXemPhieuKham.Enabled = sanSang && coMucTieu;
            }

            dgvPhieuKham.Enabled = !daMatQuyen;
            dgvDonThuoc.Enabled = !daMatQuyen;
            if (colPkTaoDon.Index >= 0)
            {
                dgvPhieuKham.InvalidateColumn(colPkTaoDon.Index);
            }

            if (colDonThaoTac.Index >= 0)
            {
                dgvDonThuoc.InvalidateColumn(colDonThaoTac.Index);
            }
        }

        private void DatHoverPhieuKham(int dong)
        {
            if (!ConHienThi || dongHoverPhieuKham == dong)
            {
                return;
            }

            int dongCu = dongHoverPhieuKham;
            dongHoverPhieuKham = dong;
            if (colPkTaoDon == null || colPkTaoDon.Index < 0)
            {
                return;
            }

            if (dongCu >= 0 && dongCu < dgvPhieuKham.Rows.Count)
            {
                dgvPhieuKham.InvalidateCell(colPkTaoDon.Index, dongCu);
            }

            if (dong >= 0 && dong < dgvPhieuKham.Rows.Count)
            {
                dgvPhieuKham.InvalidateCell(colPkTaoDon.Index, dong);
            }
        }

        private void DatHoverDon(int dong)
        {
            if (!ConHienThi || dongHoverDon == dong)
            {
                return;
            }

            int dongCu = dongHoverDon;
            dongHoverDon = dong;
            if (colDonThaoTac == null || colDonThaoTac.Index < 0)
            {
                return;
            }

            if (dongCu >= 0 && dongCu < dgvDonThuoc.Rows.Count)
            {
                dgvDonThuoc.InvalidateCell(colDonThaoTac.Index, dongCu);
            }

            if (dong >= 0 && dong < dgvDonThuoc.Rows.Count)
            {
                dgvDonThuoc.InvalidateCell(colDonThaoTac.Index, dong);
            }
        }

        private static string MotDong(string giaTri)
        {
            if (string.IsNullOrWhiteSpace(giaTri))
            {
                return "—";
            }

            return giaTri.Replace("\r", " ").Replace("\n", " ").Replace("\t", " ").Trim();
        }

        private static (string Chu, Color Nen, Color MauChu) NhanTrangThaiDon(string trangThai)
        {
            switch (trangThai)
            {
                case TrangThaiDonThuoc.BanNhap:
                    return ("Bản nháp", UITheme.WarningLight, UITheme.WarningInk);
                case TrangThaiDonThuoc.HoanTat:
                    return ("Hoàn tất", UITheme.TealLight, UITheme.Teal);
                default:
                    return (string.IsNullOrWhiteSpace(trangThai) ? "Chưa cập nhật" : trangThai,
                        UITheme.NeutralButton, UITheme.Muted);
            }
        }

        private static string LayNhanThaoTacDon(DonThuocDTO muc)
        {
            return muc != null && muc.TrangThai == TrangThaiDonThuoc.BanNhap ? "Tiếp tục" : "Xem đơn";
        }

        private async void PhieuKham_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colPkTaoDon.Index || dangBan || daMatQuyen || !ConHienThi ||
                !(dgvPhieuKham.Rows[e.RowIndex].DataBoundItem is PhieuKhamChoKeDonBacSiDTO muc))
            {
                return;
            }

            await TaoVaMoDonAsync(muc);
        }

        private async Task TaoVaMoDonAsync(PhieuKhamChoKeDonBacSiDTO muc)
        {
            await ChayAsync(async token =>
            {
                int maDonThuoc;
                try
                {
                    maDonThuoc = await KeDonThuocBacSiBLL.TaoDonThuocAsync(muc.MaPhieuKham, token);
                }
                catch (LoiKeDon ex)
                {
                    await TaiPhieuKhamAsync(token);
                    if (maPhieuKhamCanKeDon.HasValue && ConHienThi && !daMatQuyen && !token.IsCancellationRequested)
                    {
                        await CapNhatDieuHuongAsync(token);
                    }

                    if (ConHienThi && !daMatQuyen)
                    {
                        BaoTrangThaiDon(ex.Message, true);
                    }

                    return;
                }

                await MoDonThuocTrongAsync(maDonThuoc, token);
                if (ConHienThi && !daMatQuyen)
                {
                    DuLieuDaThayDoi?.Invoke();
                }

                if (ConHienThi && !daMatQuyen && !token.IsCancellationRequested && loiLanTaiGanNhat == null)
                {
                    BaoTrangThaiDon("Đã tạo đơn thuốc bản nháp.");
                }
            });
        }

        private async void btnDieuHuongChinh_Click(object sender, EventArgs e)
        {
            if (dangBan || daMatQuyen || !ConHienThi || dieuHuongHienTai == null ||
                dieuHuongHienTai.PhieuKham == null)
            {
                return;
            }

            DieuHuongKeDonBacSiDTO dieuHuong = dieuHuongHienTai;
            if (dieuHuong.CoDon)
            {
                await MoDonThuocAsync(dieuHuong.MaDonThuoc.Value);
            }
            else
            {
                await TaoVaMoDonAsync(dieuHuong.PhieuKham);
            }
        }

        private async void btnXemPhieuKham_Click(object sender, EventArgs e)
        {
            if (dangBan || daMatQuyen || !ConHienThi || dieuHuongHienTai == null ||
                dieuHuongHienTai.PhieuKham == null)
            {
                return;
            }

            int maPhieuKham = dieuHuongHienTai.PhieuKham.MaPhieuKham;
            await ChayAsync(async token =>
            {
                using (var dialog = new FrmChiTietPhieuKhamBacSi(maPhieuKham, false))
                {
                    dialog.ShowDialog((IWin32Window)FindForm() ?? this);
                    if (dialog.LoiQuyen != null)
                    {
                        MatQuyen(dialog.LoiQuyen, "Không có quyền truy cập số liệu đơn thuốc.",
                            "Không có quyền truy cập");
                        return;
                    }

                    if (dialog.LoiXacMinh != null)
                    {
                        XuLyXacMinh(dialog.LoiXacMinh);
                        return;
                    }

                    if (dialog.CanTaiLai && ConHienThi && !daMatQuyen && !string.IsNullOrWhiteSpace(dialog.ThongBaoLoi))
                    {
                        BaoTrangThaiDon(dialog.ThongBaoLoi, true);
                    }
                }
            });
        }

        private async void DonThuoc_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colDonThaoTac.Index || dangBan || daMatQuyen || !ConHienThi ||
                !(dgvDonThuoc.Rows[e.RowIndex].DataBoundItem is DonThuocDTO muc))
            {
                return;
            }

            await MoDonThuocAsync(muc.MaDonThuoc);
        }

        private async Task MoDonThuocAsync(int maDonThuoc)
        {
            await ChayAsync(token => MoDonThuocTrongAsync(maDonThuoc, token));
        }

        private async Task MoDonThuocTrongAsync(int maDonThuoc, CancellationToken token)
        {
            string thongBao = null;
            bool canTaiLai = false;
            bool coThayDoi = false;
            using (var dialog = new FrmDonThuocBacSi(maDonThuoc))
            {
                dialog.ShowDialog((IWin32Window)FindForm() ?? this);
                if (dialog.LoiQuyen != null)
                {
                    MatQuyen(dialog.LoiQuyen, "Không có quyền truy cập số liệu đơn thuốc.", "Không có quyền truy cập");
                    return;
                }

                if (dialog.LoiXacMinh != null)
                {
                    XuLyXacMinh(dialog.LoiXacMinh);
                    return;
                }

                thongBao = dialog.ThongBaoLoi;
                canTaiLai = dialog.CanTaiLai;
                coThayDoi = dialog.CoThayDoi;
            }

            if (!ConHienThi || token.IsCancellationRequested || daMatQuyen)
            {
                return;
            }

            coKetQua = false;
            await TaiDanhSachAsync(boLocDaApDung, token);
            await TaiPhieuKhamAsync(token);
            if (maPhieuKhamCanKeDon.HasValue && ConHienThi && !daMatQuyen && !token.IsCancellationRequested)
            {
                await CapNhatDieuHuongAsync(token);
            }

            if (coThayDoi && ConHienThi && !daMatQuyen)
            {
                DuLieuDaThayDoi?.Invoke();
            }

            if (ConHienThi && !daMatQuyen && canTaiLai && !string.IsNullOrWhiteSpace(thongBao))
            {
                BaoTrangThaiDon(thongBao, true);
            }
        }

        private void PhieuKham_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || !(dgvPhieuKham.Rows[e.RowIndex].DataBoundItem is PhieuKhamChoKeDonBacSiDTO muc))
            {
                return;
            }

            if (e.ColumnIndex == colPkMa.Index)
            {
                e.Value = muc.MaPhieuKham.ToString(CultureInfo.InvariantCulture);
            }
            else if (e.ColumnIndex == colPkBenhNhan.Index)
            {
                e.Value = string.IsNullOrWhiteSpace(muc.TenBenhNhan) ? "—" : muc.TenBenhNhan.Trim();
            }
            else if (e.ColumnIndex == colPkSdt.Index)
            {
                e.Value = string.IsNullOrWhiteSpace(muc.SoDienThoaiBenhNhan) ? "—" : muc.SoDienThoaiBenhNhan.Trim();
            }
            else if (e.ColumnIndex == colPkNgay.Index)
            {
                e.Value = muc.NgayLapPhieuKham.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
            }
            else if (e.ColumnIndex == colPkChanDoan.Index)
            {
                e.Value = MotDong(muc.ChanDoan);
            }
            else if (e.ColumnIndex == colPkTaoDon.Index)
            {
                e.Value = "Tạo đơn";
            }
            else
            {
                return;
            }

            e.FormattingApplied = true;
        }

        private void PhieuKham_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colPkTaoDon.Index ||
                !(dgvPhieuKham.Rows[e.RowIndex].DataBoundItem is PhieuKhamChoKeDonBacSiDTO))
            {
                return;
            }

            e.Paint(e.ClipBounds, e.PaintParts & ~(DataGridViewPaintParts.ContentForeground |
                DataGridViewPaintParts.ContentBackground | DataGridViewPaintParts.Focus));
            int dpi = DeviceDpi;
            int dem = UITheme.Scale(5, dpi);
            Rectangle nut = Rectangle.Inflate(e.CellBounds, -dem, -dem);
            Font font = e.CellStyle.Font ?? dgvPhieuKham.Font;
            bool hover = !dangBan && !daMatQuyen && dongHoverPhieuKham == e.RowIndex;
            Color nen = dangBan || daMatQuyen ? UITheme.NeutralButton : hover ? UITheme.TealHover : UITheme.Teal;
            Color chu = dangBan || daMatQuyen ? UITheme.Muted : Color.White;
            GraphicsState state = e.Graphics.Save();
            try
            {
                e.Graphics.SetClip(Rectangle.Intersect(e.CellBounds, e.ClipBounds), CombineMode.Intersect);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath path = UITheme.RoundedRect(nut, UITheme.Scale(8, dpi)))
                using (var brush = new SolidBrush(nen))
                {
                    e.Graphics.FillPath(brush, path);
                }

                using (var fontNut = new Font(font.FontFamily, 9F, FontStyle.Bold))
                {
                    TextRenderer.DrawText(e.Graphics, "Tạo đơn", fontNut, nut, chu,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
                        TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding |
                        TextFormatFlags.PreserveGraphicsClipping);
                }
            }
            finally
            {
                e.Graphics.Restore(state);
            }

            e.Handled = true;
        }

        private void PhieuKham_CellToolTipTextNeeded(object sender, DataGridViewCellToolTipTextNeededEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.ColumnIndex >= dgvPhieuKham.Columns.Count ||
                !(dgvPhieuKham.Rows[e.RowIndex].DataBoundItem is PhieuKhamChoKeDonBacSiDTO muc))
            {
                return;
            }

            if (e.ColumnIndex == colPkMa.Index)
            {
                e.ToolTipText = "Mã phiếu khám: " + muc.MaPhieuKham;
            }
            else if (e.ColumnIndex == colPkBenhNhan.Index)
            {
                e.ToolTipText = string.IsNullOrWhiteSpace(muc.TenBenhNhan) ? "Chưa cập nhật" : muc.TenBenhNhan.Trim();
            }
            else if (e.ColumnIndex == colPkSdt.Index)
            {
                e.ToolTipText = string.IsNullOrWhiteSpace(muc.SoDienThoaiBenhNhan)
                    ? "Chưa có số điện thoại"
                    : muc.SoDienThoaiBenhNhan.Trim();
            }
            else if (e.ColumnIndex == colPkNgay.Index)
            {
                e.ToolTipText = "Thời điểm lập phiếu khám: " +
                    muc.NgayLapPhieuKham.ToString("dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
            }
            else if (e.ColumnIndex == colPkChanDoan.Index)
            {
                e.ToolTipText = string.IsNullOrWhiteSpace(muc.ChanDoan) ? "Chưa có chẩn đoán" : muc.ChanDoan.Trim();
            }
            else if (e.ColumnIndex == colPkTaoDon.Index)
            {
                e.ToolTipText = "Tạo đơn thuốc bản nháp cho phiếu khám này";
            }
        }

        private void DonThuoc_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || !(dgvDonThuoc.Rows[e.RowIndex].DataBoundItem is DonThuocDTO muc))
            {
                return;
            }

            if (e.ColumnIndex == colDonMa.Index)
            {
                e.Value = muc.MaDonThuoc.ToString(CultureInfo.InvariantCulture);
            }
            else if (e.ColumnIndex == colDonBenhNhan.Index)
            {
                e.Value = string.IsNullOrWhiteSpace(muc.TenBenhNhan) ? "—" : muc.TenBenhNhan.Trim();
            }
            else if (e.ColumnIndex == colDonSdt.Index)
            {
                e.Value = string.IsNullOrWhiteSpace(muc.SoDienThoaiBenhNhan) ? "—" : muc.SoDienThoaiBenhNhan.Trim();
            }
            else if (e.ColumnIndex == colDonMaPhieu.Index)
            {
                e.Value = muc.MaPhieuKham.ToString(CultureInfo.InvariantCulture);
            }
            else if (e.ColumnIndex == colDonNgay.Index)
            {
                e.Value = muc.NgayKeDon.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
            }
            else if (e.ColumnIndex == colDonTrangThai.Index)
            {
                e.Value = NhanTrangThaiDon(muc.TrangThai).Chu;
            }
            else if (e.ColumnIndex == colDonThaoTac.Index)
            {
                e.Value = LayNhanThaoTacDon(muc);
            }
            else
            {
                return;
            }

            e.FormattingApplied = true;
        }

        private void DonThuoc_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || !(dgvDonThuoc.Rows[e.RowIndex].DataBoundItem is DonThuocDTO muc))
            {
                return;
            }

            if (e.ColumnIndex == colDonTrangThai.Index)
            {
                Font fontNhan = e.CellStyle.Font ?? dgvDonThuoc.Font;
                e.Paint(e.ClipBounds, e.PaintParts & ~DataGridViewPaintParts.ContentForeground);
                GiaoDienLichKham.VeNhan(e.Graphics, e.CellBounds, e.ClipBounds, fontNhan, DeviceDpi,
                    NhanTrangThaiDon(muc.TrangThai), canLe: true);
                e.Handled = true;
                return;
            }

            if (e.ColumnIndex != colDonThaoTac.Index)
            {
                return;
            }

            e.Paint(e.ClipBounds, e.PaintParts & ~(DataGridViewPaintParts.ContentForeground |
                DataGridViewPaintParts.ContentBackground | DataGridViewPaintParts.Focus));
            int dpi = DeviceDpi;
            int dem = UITheme.Scale(5, dpi);
            Rectangle nut = Rectangle.Inflate(e.CellBounds, -dem, -dem);
            Font font = e.CellStyle.Font ?? dgvDonThuoc.Font;
            bool hover = !dangBan && !daMatQuyen && dongHoverDon == e.RowIndex;
            Color nen = dangBan || daMatQuyen ? UITheme.NeutralButton
                : hover ? UITheme.DetailButtonHover : UITheme.DetailButton;
            Color chu = dangBan || daMatQuyen ? UITheme.Muted : UITheme.Navy;
            string nhan = LayNhanThaoTacDon(muc);
            GraphicsState state = e.Graphics.Save();
            try
            {
                e.Graphics.SetClip(Rectangle.Intersect(e.CellBounds, e.ClipBounds), CombineMode.Intersect);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath path = UITheme.RoundedRect(nut, UITheme.Scale(8, dpi)))
                using (var brush = new SolidBrush(nen))
                {
                    e.Graphics.FillPath(brush, path);
                }

                TextRenderer.DrawText(e.Graphics, nhan, font, nut, chu,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
                    TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding |
                    TextFormatFlags.PreserveGraphicsClipping);
            }
            finally
            {
                e.Graphics.Restore(state);
            }

            e.Handled = true;
        }

        private void DonThuoc_CellToolTipTextNeeded(object sender, DataGridViewCellToolTipTextNeededEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.ColumnIndex >= dgvDonThuoc.Columns.Count ||
                !(dgvDonThuoc.Rows[e.RowIndex].DataBoundItem is DonThuocDTO muc))
            {
                return;
            }

            if (e.ColumnIndex == colDonMa.Index)
            {
                e.ToolTipText = "Mã đơn thuốc: " + muc.MaDonThuoc;
            }
            else if (e.ColumnIndex == colDonBenhNhan.Index)
            {
                e.ToolTipText = string.IsNullOrWhiteSpace(muc.TenBenhNhan) ? "Chưa cập nhật" : muc.TenBenhNhan.Trim();
            }
            else if (e.ColumnIndex == colDonSdt.Index)
            {
                e.ToolTipText = string.IsNullOrWhiteSpace(muc.SoDienThoaiBenhNhan)
                    ? "Chưa có số điện thoại"
                    : muc.SoDienThoaiBenhNhan.Trim();
            }
            else if (e.ColumnIndex == colDonMaPhieu.Index)
            {
                e.ToolTipText = "Mã phiếu khám: " + muc.MaPhieuKham;
            }
            else if (e.ColumnIndex == colDonNgay.Index)
            {
                e.ToolTipText = "Ngày kê đơn: " + muc.NgayKeDon.ToString("dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
            }
            else if (e.ColumnIndex == colDonTrangThai.Index)
            {
                e.ToolTipText = NhanTrangThaiDon(muc.TrangThai).Chu;
            }
            else if (e.ColumnIndex == colDonThaoTac.Index)
            {
                e.ToolTipText = muc.TrangThai == TrangThaiDonThuoc.BanNhap
                    ? "Tiếp tục kê đơn thuốc bản nháp"
                    : "Xem chi tiết đơn thuốc";
            }
        }

        private sealed class BoLoc
        {
            public string TuKhoa { get; set; }
            public DateTime? NgayKeDon { get; set; }
            public string TrangThai { get; set; }
        }
    }
}
