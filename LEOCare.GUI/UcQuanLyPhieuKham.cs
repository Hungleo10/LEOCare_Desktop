using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using LEOCare.BLL;
using LEOCare.Models;
using LoiPhieuKham = LEOCare.BLL.PhieuKhamBLL.LoiPhieuKhamException;

namespace LEOCare.GUI
{
    public partial class UcQuanLyPhieuKham : UserControl
    {
        private readonly CancellationTokenSource vongDoi = new CancellationTokenSource();
        private readonly UserSession phienBanDau;
        private readonly ToolTip goiY = new ToolTip();
        private BoLoc boLocDaApDung = new BoLoc { TuKhoa = string.Empty };
        private List<BacSiLocPhieuKhamDTO> dsBacSi = new List<BacSiLocPhieuKhamDTO>();
        private bool dangBan;
        private bool daMatQuyen;
        private bool coKetQua;
        private bool dangSapXep;
        private int soCotThe;
        private int dongHover = -1;

        public UcQuanLyPhieuKham()
        {
            phienBanDau = TaiKhoanBLL.PhienHienTai;
            InitializeComponent();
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
            if (bangPhieuKham == null)
            {
                return;
            }

            int dpi = DeviceDpi;
            foreach (ModernButton nut in new[] { btnTim, btnLamMoi })
            {
                GiaoDienLichLamViec.DatRongNut(nut, dpi);
            }

            int gap = UITheme.Scale(14, dpi);
            foreach (Label nhan in new[] { lblLocTuKhoa, lblLocBacSi, lblLocNgay })
            {
                nhan.Margin = new Padding(0, 0, gap, UITheme.Scale(2, dpi));
            }

            txtTuKhoa.Margin = txtNgay.Margin = new Padding(0, 0, gap, 0);
            cboBacSi.Margin = new Padding(0, UITheme.Scale(2, dpi), gap, 0);
            thanhLoc.Margin = new Padding(0, UITheme.Scale(2, dpi), 0, 0);
            khungLoc.Padding = new Padding(UITheme.Scale(14, dpi), UITheme.Scale(8, dpi), UITheme.Scale(14, dpi),
                UITheme.Scale(8, dpi));
            bangLoc.RowStyles[0].Height = UITheme.Scale(18, dpi);
            bangLoc.RowStyles[1].Height = UITheme.Scale(40, dpi);

            var padding = new Padding(UITheme.Scale(10, dpi), 0, UITheme.Scale(6, dpi), 0);
            bangPhieuKham.DefaultCellStyle.Padding = bangPhieuKham.ColumnHeadersDefaultCellStyle.Padding = padding;
            bangPhieuKham.RowTemplate.Height = UITheme.Scale(54, dpi);
            foreach (DataGridViewRow dong in bangPhieuKham.Rows)
            {
                dong.Height = bangPhieuKham.RowTemplate.Height;
            }

            Font fontDau = bangPhieuKham.ColumnHeadersDefaultCellStyle.Font ?? bangPhieuKham.Font;
            foreach (DataGridViewColumn cot in bangPhieuKham.Columns)
            {
                cot.MinimumWidth = TextRenderer.MeasureText(cot.HeaderText, fontDau).Width + UITheme.Scale(26, dpi);
            }

            colMaPhieu.MinimumWidth = Math.Max(colMaPhieu.MinimumWidth, UITheme.Scale(68, dpi));
            colMaLichHen.MinimumWidth = Math.Max(colMaLichHen.MinimumWidth, UITheme.Scale(82, dpi));
            colNgay.MinimumWidth = Math.Max(colNgay.MinimumWidth, UITheme.Scale(132, dpi));
            colBenhNhan.MinimumWidth = Math.Max(colBenhNhan.MinimumWidth, UITheme.Scale(160, dpi));
            colBacSi.MinimumWidth = Math.Max(colBacSi.MinimumWidth, UITheme.Scale(170, dpi));
            colChanDoan.MinimumWidth = Math.Max(colChanDoan.MinimumWidth, UITheme.Scale(130, dpi));
            foreach (DataGridViewColumn cot in new DataGridViewColumn[] { colMaPhieu, colMaLichHen, colNgay })
            {
                cot.Width = cot.MinimumWidth;
            }

            colChiTiet.Width = Math.Max(colChiTiet.MinimumWidth,
                TextRenderer.MeasureText(colChiTiet.Text, bangPhieuKham.Font).Width + UITheme.Scale(28, dpi));
            colChiTiet.MinimumWidth = colChiTiet.Width;
            SapXepTrang();
        }

        private void SapXepTrang()
        {
            if (!ConHienThi || dangSapXep || pnlTrang == null || bangThe == null || bangPhieuKham == null)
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
                    (int)bangLoc.RowStyles[1].Height;
                noiDung.RowStyles[1].Height = caoKhungLoc + khungLoc.Margin.Bottom;
                noiDung.RowStyles[2].Height = UITheme.Scale(26, dpi);
                int caoToiThieu = boCuc.Padding.Vertical + (int)boCuc.RowStyles[0].Height + theDanhSach.Padding.Vertical +
                    (int)noiDung.RowStyles[0].Height + (int)noiDung.RowStyles[1].Height +
                    (int)noiDung.RowStyles[2].Height + UITheme.Scale(190, dpi);
                boCuc.Height = Math.Max(caoToiThieu, pnlTrang.ClientSize.Height);
            }
            finally
            {
                dangSapXep = false;
            }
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

        private void DatThongKe(DanhSachPhieuKhamDTO duLieu)
        {
            cacThe[0].GiaTri = duLieu?.TongSo.ToString("N0", GiaoDienLichLamViec.TiengViet) ?? "—";
            cacThe[1].GiaTri = duLieu?.HomNay.ToString("N0", GiaoDienLichLamViec.TiengViet) ?? "—";
            cacThe[2].GiaTri = duLieu?.TrongThang.ToString("N0", GiaoDienLichLamViec.TiengViet) ?? "—";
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
            catch (LoiPhieuKham ex)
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

        private async Task TaiAsync(BoLoc boLoc, CancellationToken token)
        {
            BaoTrangThai("Đang tải danh sách phiếu khám…");
            if (!coKetQua)
            {
                HienDangTai();
            }

            try
            {
                DanhSachPhieuKhamDTO duLieu = await PhieuKhamBLL.TaiAsync(boLoc.TuKhoa, boLoc.MaBacSi,
                    boLoc.NgayKham, token);
                if (!ConHienThi || token.IsCancellationRequested)
                {
                    return;
                }

                KiemTraPhien();
                boLocDaApDung = boLoc;
                dsBacSi = new List<BacSiLocPhieuKhamDTO>(duLieu.BacSi);
                coKetQua = true;
                DatThongKe(duLieu);
                DatHover(-1);
                DatLuaChonBacSi(boLoc.MaBacSi);
                SapXepTrang();
                bangPhieuKham.DataSource = duLieu.DanhSach;
                bangPhieuKham.ClearSelection();
                bool rong = duLieu.DanhSach.Count == 0;
                bool coLoc = boLoc.TuKhoa.Length > 0 || boLoc.NgayKham.HasValue || boLoc.MaBacSi.HasValue;
                if (rong)
                {
                    HienTrangThaiRong(coLoc ? UIIcon.Search : UIIcon.MedicalRecord,
                        coLoc ? "Không tìm thấy phiếu khám phù hợp." : "Chưa có phiếu khám nào.");
                }
                else
                {
                    pnlRong.Visible = false;
                    bangPhieuKham.Visible = true;
                }

                BaoTrangThai($"{duLieu.DanhSach.Count:N0} phiếu khám");
            }
            catch (LoiPhieuKham ex)
            {
                if (ConHienThi)
                {
                    KiemTraPhien();
                    if (bangPhieuKham.DataSource != null)
                    {
                        BaoTrangThai($"{ex.Message} Đang hiển thị kết quả lần trước.", true);
                    }
                    else
                    {
                        BaoTrangThai(ex.Message, true);
                        HienTrangThaiRong(UIIcon.Search, "Không thể tải danh sách phiếu khám. Hãy bấm Làm mới.");
                    }
                }
            }
        }

        private void HienDangTai()
        {
            HienTrangThaiRong(UIIcon.MedicalRecord, "Đang tải danh sách phiếu khám…");
        }

        private void HienTrangThaiRong(UIIcon icon, string thongBao)
        {
            iconRong.Icon = icon;
            lblRong.Text = thongBao;
            pnlRong.Visible = true;
            bangPhieuKham.Visible = false;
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
            dsBacSi = new List<BacSiLocPhieuKhamDTO>();
            boLocDaApDung = new BoLoc { TuKhoa = string.Empty };
            DatBoLoc(boLocDaApDung);
            SapXepTrang();
            CapNhatNut();
            BaoTrangThai(thongBao, true);
        }

        private void XoaHienThi()
        {
            DatHover(-1);
            bangPhieuKham.DataSource = null;
            bangPhieuKham.Visible = pnlRong.Visible = false;
            lblRong.Text = string.Empty;
            DatThongKe(null);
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
                if (!GiaoDienLichLamViec.DocNgay(chuNgay, out DateTime ngayLoc))
                {
                    BaoTrangThai("Nhập ngày khám hợp lệ (dd/MM/yyyy).", true);
                    txtNgay.FocusInput();
                    return false;
                }

                ngay = ngayLoc.Date;
            }

            boLoc = new BoLoc
            {
                TuKhoa = txtTuKhoa.Text.Trim(),
                MaBacSi = (cboBacSi.SelectedItem as BacSiLocPhieuKhamDTO)?.MaBacSi,
                NgayKham = ngay
            };
            return true;
        }

        private void DatBoLoc(BoLoc boLoc)
        {
            txtTuKhoa.Text = boLoc.TuKhoa ?? string.Empty;
            txtNgay.Text = boLoc.NgayKham.HasValue ? GiaoDienLichLamViec.Ngay(boLoc.NgayKham.Value) : string.Empty;
            DatLuaChonBacSi(boLoc.MaBacSi);
        }

        private void DatLuaChonBacSi(int? ma)
        {
            cboBacSi.BeginUpdate();
            try
            {
                cboBacSi.Items.Clear();
                cboBacSi.Items.Add("Tất cả bác sĩ");
                foreach (BacSiLocPhieuKhamDTO bacSi in dsBacSi)
                {
                    cboBacSi.Items.Add(bacSi);
                }

                object chon = cboBacSi.Items[0];
                if (ma.HasValue)
                {
                    BacSiLocPhieuKhamDTO tim = dsBacSi.FirstOrDefault(bacSi => bacSi.MaBacSi == ma.Value);
                    if (tim == null)
                    {
                        tim = new BacSiLocPhieuKhamDTO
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

        private async void Bang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colChiTiet.Index || dangBan || daMatQuyen || !ConHienThi ||
                !(bangPhieuKham.Rows[e.RowIndex].DataBoundItem is PhieuKhamDTO muc))
            {
                return;
            }

            await ChayAsync(token =>
            {
                using (var dialog = new FrmChiTietPhieuKham(muc.MaPhieuKham))
                {
                    dialog.ShowDialog((IWin32Window)FindForm() ?? this);
                    if (dialog.LoiQuyen != null)
                    {
                        MatQuyen(dialog.LoiQuyen);
                    }
                }

                return Task.CompletedTask;
            });
        }

        private void CapNhatNut()
        {
            bool sanSang = !dangBan && !daMatQuyen;
            txtTuKhoa.Enabled = txtNgay.Enabled = cboBacSi.Enabled = btnTim.Enabled = btnLamMoi.Enabled = sanSang;
            bangPhieuKham.Enabled = !daMatQuyen;
            if (colChiTiet.Index >= 0)
            {
                bangPhieuKham.InvalidateColumn(colChiTiet.Index);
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
            if (dongCu >= 0 && dongCu < bangPhieuKham.Rows.Count)
            {
                bangPhieuKham.InvalidateCell(colChiTiet.Index, dongCu);
            }

            if (dong >= 0 && dong < bangPhieuKham.Rows.Count)
            {
                bangPhieuKham.InvalidateCell(colChiTiet.Index, dong);
            }
        }

        private void Bang_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || !(bangPhieuKham.Rows[e.RowIndex].DataBoundItem is PhieuKhamDTO muc))
            {
                return;
            }

            if (e.ColumnIndex == colNgay.Index)
            {
                e.Value = GiaoDienPhieuKham.NgayGio(muc.NgayKham);
            }
            else if (e.ColumnIndex == colBenhNhan.Index)
            {
                e.Value = GiaoDienPhieuKham.MoTaBenhNhan(muc.TenBenhNhan, muc.SoDienThoaiBenhNhan);
            }
            else if (e.ColumnIndex == colBacSi.Index)
            {
                e.Value = GiaoDienPhieuKham.MoTaBacSi(muc.TenBacSi, muc.TenChuyenKhoa);
            }
            else if (e.ColumnIndex == colChanDoan.Index)
            {
                e.Value = string.IsNullOrWhiteSpace(muc.ChanDoan) ? "—" : muc.ChanDoan;
            }
            else
            {
                return;
            }

            e.FormattingApplied = true;
        }

        private void Bang_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || !(bangPhieuKham.Rows[e.RowIndex].DataBoundItem is PhieuKhamDTO muc))
            {
                return;
            }

            if (e.ColumnIndex == colChiTiet.Index)
            {
                VeNutChiTiet(e);
                return;
            }

            Font font = e.CellStyle.Font ?? bangPhieuKham.Font;
            if (e.ColumnIndex == colBenhNhan.Index || e.ColumnIndex == colBacSi.Index)
            {
                e.Paint(e.ClipBounds, e.PaintParts & ~DataGridViewPaintParts.ContentForeground);
                bool chon = (e.State & DataGridViewElementStates.Selected) != 0;
                Color mauChinh = chon ? e.CellStyle.SelectionForeColor : UITheme.Text;
                Color mauPhu = chon ? e.CellStyle.SelectionForeColor : UITheme.Muted;
                if (e.ColumnIndex == colBenhNhan.Index)
                {
                    GiaoDienPhieuKham.VeHaiDong(e.Graphics, e.CellBounds, e.ClipBounds, font, DeviceDpi,
                        muc.TenBenhNhan, muc.SoDienThoaiBenhNhan, mauChinh, mauPhu, "Chưa có số điện thoại");
                }
                else
                {
                    GiaoDienPhieuKham.VeHaiDong(e.Graphics, e.CellBounds, e.ClipBounds, font, DeviceDpi,
                        muc.TenBacSi, muc.TenChuyenKhoa, mauChinh, mauPhu, "Chưa có chuyên khoa");
                }

                e.Handled = true;
                return;
            }

            if (e.ColumnIndex != colChanDoan.Index)
            {
                return;
            }

            e.Paint(e.ClipBounds, e.PaintParts & ~DataGridViewPaintParts.ContentForeground);
            bool chonChanDoan = (e.State & DataGridViewElementStates.Selected) != 0;
            Color mauChanDoan = chonChanDoan ? e.CellStyle.SelectionForeColor : UITheme.Muted;
            GiaoDienPhieuKham.VeMotDong(e.Graphics, e.CellBounds, e.ClipBounds, font, DeviceDpi,
                muc.ChanDoan, mauChanDoan);
            e.Handled = true;
        }

        private void Bang_CellToolTipTextNeeded(object sender, DataGridViewCellToolTipTextNeededEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.ColumnIndex >= bangPhieuKham.Columns.Count ||
                !(bangPhieuKham.Rows[e.RowIndex].DataBoundItem is PhieuKhamDTO muc))
            {
                return;
            }

            if (e.ColumnIndex == colBenhNhan.Index)
            {
                e.ToolTipText = GiaoDienPhieuKham.MoTaBenhNhanMotDong(muc.TenBenhNhan, muc.SoDienThoaiBenhNhan);
            }
            else if (e.ColumnIndex == colBacSi.Index)
            {
                e.ToolTipText = GiaoDienPhieuKham.MoTaBacSiMotDong(muc.TenBacSi, muc.TenChuyenKhoa);
            }
            else if (e.ColumnIndex == colChanDoan.Index)
            {
                e.ToolTipText = string.IsNullOrWhiteSpace(muc.ChanDoan) ? "Chưa có chẩn đoán" : muc.ChanDoan;
            }
            else if (e.ColumnIndex == colChiTiet.Index)
            {
                e.ToolTipText = "Xem chi tiết phiếu khám";
            }
        }

        private void VeNutChiTiet(DataGridViewCellPaintingEventArgs e)
        {
            e.Paint(e.ClipBounds, e.PaintParts & ~(DataGridViewPaintParts.ContentForeground |
                DataGridViewPaintParts.ContentBackground | DataGridViewPaintParts.Focus));
            int dpi = DeviceDpi;
            int dem = UITheme.Scale(6, dpi);
            Rectangle nut = Rectangle.Inflate(e.CellBounds, -dem, -dem);
            Font font = e.CellStyle.Font ?? bangPhieuKham.Font;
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
                if (bangPhieuKham.Focused && bangPhieuKham.CurrentCellAddress == new Point(e.ColumnIndex, e.RowIndex))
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
            public int? MaBacSi { get; set; }
            public DateTime? NgayKham { get; set; }
        }
    }

    internal sealed class OKpiPhieuKham : Control
    {
        private string tieuDe = string.Empty;
        private string giaTri = "—";
        private bool nhanManh;
        private bool veVachPhai;

        public OKpiPhieuKham()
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

    internal static class GiaoDienPhieuKham
    {
        internal static string NgayGio(DateTime thoiGian)
        {
            return thoiGian.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
        }

        internal static string NoiDung(string giaTri)
        {
            return string.IsNullOrWhiteSpace(giaTri) ? "Không có thông tin" : giaTri.Trim();
        }

        internal static string MoTaBacSi(BacSiLocPhieuKhamDTO bacSi)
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

        internal static void VeMotDong(Graphics graphics, Rectangle o, Rectangle clip, Font font, int dpi,
            string chu, Color mau)
        {
            int le = UITheme.Scale(10, dpi);
            int phai = UITheme.Scale(6, dpi);
            int rong = o.Width - le - phai;
            if (rong <= 0)
            {
                return;
            }

            chu = string.IsNullOrWhiteSpace(chu) ? "—" : chu.Replace("\r", " ").Replace("\n", " ").Trim();
            GraphicsState state = graphics.Save();
            try
            {
                graphics.SetClip(Rectangle.Intersect(o, clip), CombineMode.Intersect);
                TextRenderer.DrawText(graphics, chu, font, new Rectangle(o.Left + le, o.Top, rong, o.Height), mau,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
                    TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding |
                    TextFormatFlags.PreserveGraphicsClipping);
            }
            finally
            {
                graphics.Restore(state);
            }
        }

        internal static void TaoKhungDoc(Form form, string tieuDe, string moTa, Control noiDung, Label thongBao,
            ModernButton nutDong)
        {
            form.SuspendLayout();
            form.Font = new Font("Segoe UI", 9F);
            form.AutoScaleDimensions = new SizeF(7F, 15F);
            form.AutoScaleMode = AutoScaleMode.Font;
            form.Text = tieuDe;
            form.BackColor = UITheme.Surface;
            form.ClientSize = new Size(660, 620);
            form.MinimumSize = new Size(540, 480);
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
                Icon = UIIcon.MedicalRecord, Size = new Size(44, 44), Anchor = AnchorStyles.Left,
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
            form.CancelButton = nutDong;
            form.AcceptButton = nutDong;

            khung.Controls.Add(dau, 0, 0);
            khung.Controls.Add(noiDung, 0, 1);
            khung.Controls.Add(thongBao, 0, 2);
            khung.Controls.Add(chan, 0, 3);
            form.Controls.Add(khung);
            EventHandler datNut = (sender, e) => GiaoDienLichLamViec.DatRongNut(nutDong, form.DeviceDpi);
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
