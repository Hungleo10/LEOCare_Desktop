using System;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using LEOCare.BLL;
using LEOCare.Models;
using LoiLich = LEOCare.BLL.LichLamViecBLL.LoiLichLamViecException;
using Timer = System.Windows.Forms.Timer;

namespace LEOCare.GUI
{
    public partial class UcQuanLyLichLamViec : UserControl
    {
        private readonly UserSession phienBanDau;
        private readonly Timer choTim = new Timer { Interval = 400 };
        private readonly ToolTip goiY = new ToolTip();
        private DateTime dauTuan;
        private DanhSachLichLamViecDTO duLieu;
        private CancellationTokenSource yeuCauDoc;
        private CancellationTokenSource yeuCauIn;
        private (bool LichTuan, DateTime Tuan, DateTime Tu, DateTime Den, string TuKhoa, int? Khoa, int? BacSi) phamViDaApDung;
        private long soHieuTai;
        private bool xemTuan = true;
        private bool dangGanLoc;
        private bool dangMo;
        private bool coKetQua;
        private bool daMatQuyen;
        private int dongHover = -1;

        public UcQuanLyLichLamViec()
        {
            phienBanDau = TaiKhoanBLL.PhienHienTai;
            dauTuan = LichLamViecBLL.DauTuan(LichLamViecBLL.HomNay);
            InitializeComponent();
            dangGanLoc = true;
            txtTuNgay.Text = GiaoDienLichLamViec.Ngay(dauTuan);
            txtDenNgay.Text = GiaoDienLichLamViec.Ngay(dauTuan.AddDays(6));
            DatLuaChon(null, null);
            dangGanLoc = false;
            DatCheDo();
            CapNhatNut();
            choTim.Tick += async (sender, e) => await TaiMoiAsync();
            Disposed += (sender, e) =>
            {
                HuyTai();
                yeuCauIn?.Cancel();
                menuInLich.Dispose();
                choTim.Dispose();
                goiY.Dispose();
            };
        }

        private bool ConHienThi => !IsDisposed && !Disposing;
        private bool CoTheMo => ConHienThi && coKetQua && !dangMo && !daMatQuyen;
        private int? KhoaDangLoc => (cboChuyenKhoa.SelectedItem as ChuyenKhoaDTO)?.MaChuyenKhoa;
        private int? BacSiDangLoc => (cboBacSi.SelectedItem as BacSiChonLichDTO)?.MaBacSi;
        private IWin32Window ChuSoHuu => (IWin32Window)FindForm() ?? this;

        internal Task TaiLanDauAsync() => TaiMoiAsync();

        private void HuyTai()
        {
            soHieuTai++;
            choTim.Stop();
            CancellationTokenSource cu = yeuCauDoc;
            yeuCauDoc = null;
            cu?.Cancel();
        }

        private void LichNhap_Changed(object sender, EventArgs e)
        {
            if (dangGanLoc || dangMo || daMatQuyen || !ConHienThi)
            {
                return;
            }

            HuyTai();
            coKetQua = false;
            CapNhatNut();
            BaoTrangThai("Đang chờ tìm kiếm…");
            choTim.Start();
        }

        private async Task TaiMoiAsync(string thongBaoGhi = null)
        {
            if (!ConHienThi || daMatQuyen)
            {
                return;
            }

            HuyTai();
            coKetQua = false;
            CapNhatNut();
            DateTime tuan = dauTuan;
            bool lichTuan = xemTuan;
            DateTime tu = tuan;
            DateTime den = tuan.AddDays(6);
            if (!lichTuan && (!GiaoDienLichLamViec.DocNgay(txtTuNgay.Text, out tu) ||
                !GiaoDienLichLamViec.DocNgay(txtDenNgay.Text, out den) || tu > den))
            {
                BaoTrangThai("Nhập khoảng ngày danh sách hợp lệ (dd/MM/yyyy); ngày đến không được trước ngày từ.", true);
                return;
            }

            string tuKhoa = txtTuKhoa.Text.Trim();
            int? khoa = KhoaDangLoc;
            int? bacSi = BacSiDangLoc;
            long phienTai = soHieuTai;
            var yeuCau = new CancellationTokenSource();
            yeuCauDoc = yeuCau;
            CancellationToken token = yeuCau.Token;
            BaoTrangThai("Đang tải lịch làm việc…");
            try
            {
                KiemTraPhien();
                var ketQua = await LichLamViecBLL.TaiAsync(tuKhoa, khoa, bacSi, tu, den, tuan, token);
                if (!ConHienThi || daMatQuyen || phienTai != soHieuTai || token.IsCancellationRequested)
                {
                    return;
                }

                KiemTraPhien();
                duLieu = ketQua;
                phamViDaApDung = (lichTuan, tuan, tu, den, tuKhoa, khoa, bacSi);
                coKetQua = true;
                DatLuaChon(khoa, bacSi);
                DatThongKe();
                HienThiKetQua();
                string soCa = duLieu.DanhSach.Count == 0 ? "Không có ca trong khoảng đang xem."
                    : $"{duLieu.DanhSach.Count:N0} ca làm việc";
                BaoTrangThai(thongBaoGhi == null ? soCa : $"{thongBaoGhi} {soCa}");
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
                // Nguồn dữ liệu hoặc bộ lọc đã thay đổi.
            }
            catch (UnauthorizedAccessException ex)
            {
                MatQuyen(ex.Message);
            }
            catch (LoiLich ex)
            {
                if (ConHienThi && phienTai == soHieuTai)
                {
                    if (thongBaoGhi != null)
                    {
                        XoaKhungKetQua();
                        duLieu = null;
                        DatThongKe();
                    }

                    BaoTrangThai(thongBaoGhi == null ? ex.Message : $"{thongBaoGhi} {ex.Message} Hãy bấm Làm mới.", true);
                }
            }
            finally
            {
                if (ReferenceEquals(yeuCauDoc, yeuCau))
                {
                    yeuCauDoc = null;
                }

                yeuCau.Dispose();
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

        private async void Tim_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !dangMo)
            {
                e.SuppressKeyPress = true;
                await TaiMoiAsync();
            }
        }

        private async void LocKhoa_SelectionChangeCommitted(object sender, EventArgs e)
        {
            DatLuaChonBacSi(BacSiDangLoc, giuLoc: false);
            await TaiMoiAsync();
        }

        private async void LocBacSi_SelectionChangeCommitted(object sender, EventArgs e) => await TaiMoiAsync();
        private async void LamMoi_Click(object sender, EventArgs e) => await TaiMoiAsync();
        private async void DanhSach_Click(object sender, EventArgs e) => await DoiCheDoAsync(false, dauTuan);
        private async void LichTuan_Click(object sender, EventArgs e) => await DoiCheDoAsync(true, dauTuan);
        private async void TuanTruoc_Click(object sender, EventArgs e) => await DoiCheDoAsync(true, dauTuan.AddDays(-7));
        private async void TuanSau_Click(object sender, EventArgs e) => await DoiCheDoAsync(true, dauTuan.AddDays(7));
        private async void TuanHienTai_Click(object sender, EventArgs e)
            => await DoiCheDoAsync(true, LichLamViecBLL.DauTuan(LichLamViecBLL.HomNay));

        private Task DoiCheDoAsync(bool lichTuan, DateTime tuan)
        {
            if (dangMo || daMatQuyen || (lichTuan == xemTuan && tuan == dauTuan && coKetQua))
            {
                return Task.CompletedTask;
            }

            HuyTai();
            coKetQua = false;
            if (lichTuan != xemTuan || tuan != dauTuan)
            {
                XoaKhungKetQua();
            }

            xemTuan = lichTuan;
            dauTuan = tuan;
            DatCheDo();
            return TaiMoiAsync();
        }

        private void InLich_Click(object sender, EventArgs e)
        {
            if (CoTheMo)
            {
                menuInLich.Show(btnInLich, new Point(0, btnInLich.Height));
            }
        }

        private async Task ThucHienInAsync(ThaoTacInLich thaoTac)
        {
            if (!CoTheMo)
            {
                return;
            }

            var phamVi = phamViDaApDung;
            using (var yeuCau = new CancellationTokenSource())
            {
                yeuCauIn = yeuCau;
                CancellationToken token = yeuCau.Token;
                dangMo = true;
                CapNhatNut();
                try
                {
                    string thongBao = await InLichLamViec.ThucHienAsync(thaoTac, ChuSoHuu, async () =>
                    {
                        KiemTraPhienIn();
                        var duLieuIn = await LichLamViecBLL.TaiAsync(phamVi.TuKhoa, phamVi.Khoa, phamVi.BacSi,
                            phamVi.Tu, phamVi.Den, phamVi.Tuan, token);
                        KiemTraPhienIn();
                        return new BaoCaoLichLamViec(duLieuIn, phamVi.LichTuan, phamVi.Tu, phamVi.Den,
                            phamVi.TuKhoa, phamVi.Khoa, phamVi.BacSi, LichLamViecBLL.HomNay, phienBanDau.TenDangNhap);
                    }, KiemTraPhienIn, token);
                    if (ConHienThi && !daMatQuyen && thongBao != null)
                    {
                        MessageBox.Show(ChuSoHuu, thongBao, "In / Xuất lịch", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (UnauthorizedAccessException ex)
                {
                    MatQuyen(ex.Message);
                }
                catch (OperationCanceledException) when (token.IsCancellationRequested)
                {
                    // Người dùng đã rời màn hình hoặc phiên không còn quyền.
                }
                catch (LoiLich ex)
                {
                    if (ConHienThi)
                    {
                        BaoTrangThai(ex.Message, true);
                    }
                }
                finally
                {
                    yeuCauIn = null;
                    dangMo = false;
                    if (ConHienThi)
                    {
                        CapNhatNut();
                    }
                }

                void KiemTraPhienIn()
                {
                    token.ThrowIfCancellationRequested();
                    KiemTraPhien();
                }
            }
        }

        private async Task MoTacVuAsync(Func<string> thaoTac)
        {
            if (!CoTheMo)
            {
                return;
            }

            dangMo = true;
            CapNhatNut();
            try
            {
                KiemTraPhien();
                string thongBao = thaoTac();
                if (ConHienThi && !daMatQuyen)
                {
                    KiemTraPhien();
                    if (thongBao != null)
                    {
                        await TaiMoiAsync(thongBao);
                    }
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                MatQuyen(ex.Message);
            }
            finally
            {
                dangMo = false;
                if (ConHienThi)
                {
                    CapNhatNut();
                }
            }
        }

        private async void Them_Click(object sender, EventArgs e)
        {
            DateTime ngay = dauTuan;
            if (!xemTuan && GiaoDienLichLamViec.DocNgay(txtTuNgay.Text, out DateTime tu))
            {
                ngay = tu;
            }

            await MoTacVuAsync(() => ThemCa(BacSiDangLoc, ngay));
        }

        private string ThemCa(int? maBacSi, DateTime ngay)
        {
            using (var dialog = new FrmHoSoLichLamViec(null, duLieu.BacSi, ngay, maBacSi))
            {
                DialogResult ketQua = dialog.ShowDialog(ChuSoHuu);
                if (dialog.LoiQuyen != null)
                {
                    MatQuyen(dialog.LoiQuyen);
                }

                return ketQua == DialogResult.OK ? "Đã thêm ca làm việc." : null;
            }
        }

        private string MoChiTiet(int ma)
        {
            using (var dialog = new FrmChiTietLichLamViec(ma, duLieu.BacSi))
            {
                dialog.ShowDialog(ChuSoHuu);
                if (dialog.LoiQuyen != null)
                {
                    MatQuyen(dialog.LoiQuyen);
                    return null;
                }

                return dialog.DaXoa ? "Đã xóa ca làm việc." : dialog.DaChinhSua ? "Đã cập nhật ca làm việc." : null;
            }
        }

        private string ChonCa(LichLamViecHienThiDTO[] cacCa)
        {
            var dau = cacCa[0];
            using (var form = new Form
            {
                Text = "Các ca trong ngày", StartPosition = FormStartPosition.CenterParent, ShowInTaskbar = false,
                MinimizeBox = false, MaximizeBox = false, BackColor = UITheme.Surface, Font = Font,
                ClientSize = new Size(UITheme.Scale(460, DeviceDpi), UITheme.Scale(330, DeviceDpi))
            })
            {
                var khung = GiaoDienLichLamViec.MotCot();
                khung.Padding = new Padding(14);
                khung.RowCount = 3;
                khung.RowStyles.Add(new RowStyle(SizeType.Absolute, UITheme.Scale(45, DeviceDpi)));
                khung.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
                khung.RowStyles.Add(new RowStyle(SizeType.Absolute, UITheme.Scale(43, DeviceDpi)));
                khung.Controls.Add(GiaoDienLichLamViec.Nhan($"{dau.TenBacSi} · {GiaoDienLichLamViec.Ngay(dau.NgayLam)}", true), 0, 0);
                var danhSach = new ListBox { Dock = DockStyle.Fill, AccessibleName = "Danh sách ca trong ngày" };
                danhSach.Items.AddRange(cacCa.Select(ca => $"{GiaoDienLichLamViec.Gio(ca.GioBatDau)} – " +
                    GiaoDienLichLamViec.Gio(ca.GioKetThuc)).ToArray());
                danhSach.SelectedIndex = 0;
                danhSach.DoubleClick += (sender, e) =>
                {
                    if (danhSach.SelectedIndex >= 0)
                    {
                        form.DialogResult = DialogResult.OK;
                    }
                };
                khung.Controls.Add(danhSach, 0, 1);
                var thanh = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
                var xem = GiaoDienLichLamViec.Nut("Xem chi tiết", UIIcon.Eye, ModernButtonTone.Primary);
                xem.DialogResult = DialogResult.OK;
                var dong = GiaoDienLichLamViec.Nut("Đóng");
                dong.DialogResult = DialogResult.Cancel;
                GiaoDienLichLamViec.DatRongNut(xem, DeviceDpi);
                GiaoDienLichLamViec.DatRongNut(dong, DeviceDpi);
                thanh.Controls.AddRange(new Control[] { xem, dong });
                khung.Controls.Add(thanh, 0, 2);
                form.Controls.Add(khung);
                form.AcceptButton = xem;
                form.CancelButton = dong;
                if (form.ShowDialog(ChuSoHuu) != DialogResult.OK || danhSach.SelectedIndex < 0)
                {
                    return null;
                }

                KiemTraPhien();
                return MoChiTiet(cacCa[danhSach.SelectedIndex].MaLichLamViec);
            }
        }

        private async void Bang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == colChiTiet.Index &&
                bangLich.Rows[e.RowIndex].DataBoundItem is LichLamViecHienThiDTO ca)
            {
                await MoTacVuAsync(() => MoChiTiet(ca.MaLichLamViec));
            }
        }

        private void MatQuyen(string thongBao)
        {
            if (!ConHienThi || daMatQuyen)
            {
                return;
            }

            daMatQuyen = true;
            coKetQua = false;
            HuyTai();
            yeuCauIn?.Cancel();
            duLieu = null;
            XoaKhungKetQua();
            txtTuKhoa.Text = string.Empty;
            DatLuaChon(null, null);
            DatThongKe();
            CapNhatNut();
            BaoTrangThai(thongBao, true);
        }

        private void XoaKhungKetQua()
        {
            bangLich.DataSource = null;
            bangTuan.XoaDuLieu();
            bangLich.Visible = bangTuan.Visible = lblRong.Visible = false;
        }

        private void HienThiKetQua()
        {
            if (xemTuan)
            {
                bangLich.Visible = false;
                bangLich.DataSource = null;
                bangTuan.DatDuLieu(duLieu, dauTuan);
                bangTuan.Visible = bangTuan.RowCount != 0;
                lblRong.Visible = !bangTuan.Visible;
                lblRong.Text = "Không có bác sĩ phù hợp với bộ lọc.";
            }
            else
            {
                bangTuan.Visible = false;
                bangLich.DataSource = duLieu.DanhSach;
                bangLich.ClearSelection();
                bangLich.Visible = duLieu.DanhSach.Count != 0;
                lblRong.Visible = !bangLich.Visible;
                lblRong.Text = "Không có ca phù hợp trong khoảng ngày của danh sách.";
            }
        }

        private void DatCheDo()
        {
            thanhNgay.Visible = !xemTuan;
            thanhDieuHuong.Visible = xemTuan;
            btnDanhSach.Tone = xemTuan ? ModernButtonTone.Neutral : ModernButtonTone.Primary;
            btnLichTuan.Tone = xemTuan ? ModernButtonTone.Primary : ModernButtonTone.Neutral;
            lblKhoangTuan.Text = $"Tuần thống kê: {GiaoDienLichLamViec.Ngay(dauTuan)} – " +
                GiaoDienLichLamViec.Ngay(dauTuan.AddDays(6));
            lblTuanDanhSach.Visible = !xemTuan;
            lblTuanDanhSach.Text = lblKhoangTuan.Text;
            SapXepTrang();
        }

        private void DatLuaChon(int? maKhoa, int? maBacSi)
        {
            cboChuyenKhoa.BeginUpdate();
            try
            {
                cboChuyenKhoa.Items.Clear();
                cboChuyenKhoa.Items.Add("Mọi chuyên khoa");
                if (duLieu != null)
                {
                    cboChuyenKhoa.Items.AddRange(duLieu.ChuyenKhoa.ToArray());
                }

                var khoa = cboChuyenKhoa.Items.OfType<ChuyenKhoaDTO>().FirstOrDefault(muc => muc.MaChuyenKhoa == maKhoa);
                if (khoa == null && maKhoa.HasValue)
                {
                    khoa = new ChuyenKhoaDTO { MaChuyenKhoa = maKhoa.Value, TenChuyenKhoa = $"Chuyên khoa #{maKhoa} không còn" };
                    cboChuyenKhoa.Items.Add(khoa);
                }

                cboChuyenKhoa.SelectedItem = (object)khoa ?? cboChuyenKhoa.Items[0];
            }
            finally
            {
                cboChuyenKhoa.EndUpdate();
            }

            DatLuaChonBacSi(maBacSi, giuLoc: true);
        }

        private void DatLuaChonBacSi(int? ma, bool giuLoc)
        {
            int? khoa = KhoaDangLoc;
            cboBacSi.BeginUpdate();
            try
            {
                cboBacSi.Items.Clear();
                cboBacSi.Items.Add("Mọi bác sĩ");
                if (duLieu != null)
                {
                    cboBacSi.Items.AddRange(duLieu.BacSi.Where(b => !khoa.HasValue || b.MaChuyenKhoa == khoa.Value).ToArray());
                }

                var bacSi = cboBacSi.Items.OfType<BacSiChonLichDTO>().FirstOrDefault(b => b.MaBacSi == ma);
                if (bacSi == null && giuLoc && ma.HasValue)
                {
                    bacSi = new BacSiChonLichDTO { MaBacSi = ma.Value, HoTen = "Bác sĩ không thuộc bộ lọc hiện tại" };
                    cboBacSi.Items.Add(bacSi);
                }

                cboBacSi.SelectedItem = (object)bacSi ?? cboBacSi.Items[0];
            }
            finally
            {
                cboBacSi.EndUpdate();
            }
        }

        private void DatThongKe()
        {
            theBacSi.ValueText = duLieu?.SoBacSiTrongTuan.ToString("N0", GiaoDienLichLamViec.TiengViet) ?? "—";
            theCaTuan.ValueText = duLieu?.SoCaTrongTuan.ToString("N0", GiaoDienLichLamViec.TiengViet) ?? "—";
            theHomNay.ValueText = duLieu?.SoCaHomNay.ToString("N0", GiaoDienLichLamViec.TiengViet) ?? "—";
        }

        private void BaoTrangThai(string chu, bool laLoi = false)
        {
            lblTrangThai.Text = chu;
            lblTrangThai.ForeColor = laLoi ? UITheme.Danger : UITheme.Muted;
            goiY.SetToolTip(lblTrangThai, chu);
        }

        private void CapNhatNut()
        {
            bool sanSang = !dangMo && !daMatQuyen;
            txtTuKhoa.Enabled = txtTuNgay.Enabled = txtDenNgay.Enabled = cboBacSi.Enabled = cboChuyenKhoa.Enabled =
                btnLamMoi.Enabled = btnDanhSach.Enabled = btnLichTuan.Enabled = btnTuanNay.Enabled = sanSang;
            btnTuanTruoc.Enabled = sanSang && dauTuan >= DateTime.MinValue.AddDays(7);
            btnTuanSau.Enabled = sanSang && dauTuan <= DateTime.MaxValue.Date.AddDays(-13);
            btnThem.Enabled = sanSang && coKetQua && duLieu != null && duLieu.BacSi.Any(b => b.DangLamViec);
            btnInLich.Enabled = sanSang && coKetQua;
            bangTuan.Enabled = bangLich.Enabled = sanSang && coKetQua;
        }

        private void Bang_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == colNgay.Index && e.Value is DateTime ngay)
            {
                e.Value = GiaoDienLichLamViec.Ngay(ngay);
                e.FormattingApplied = true;
            }
            else if ((e.ColumnIndex == colBatDau.Index || e.ColumnIndex == colKetThuc.Index) && e.Value is TimeSpan gio)
            {
                e.Value = GiaoDienLichLamViec.Gio(gio);
                e.FormattingApplied = true;
            }
        }

        private void Bang_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colChiTiet.Index)
            {
                return;
            }

            e.Paint(e.ClipBounds, e.PaintParts & ~(DataGridViewPaintParts.ContentForeground |
                DataGridViewPaintParts.ContentBackground | DataGridViewPaintParts.Focus));
            int le = UITheme.Scale(5, DeviceDpi);
            int cao = Math.Min(e.CellBounds.Height - 2 * le, UITheme.Scale(33, DeviceDpi));
            var vung = new Rectangle(e.CellBounds.Left + le, e.CellBounds.Top + (e.CellBounds.Height - cao) / 2,
                e.CellBounds.Width - 2 * le, cao);
            var state = e.Graphics.Save();
            try
            {
                e.Graphics.SetClip(Rectangle.Intersect(e.ClipBounds, bangLich.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, true)),
                    System.Drawing.Drawing2D.CombineMode.Intersect);
                Color nen = !bangLich.Enabled ? UITheme.Line : e.RowIndex == dongHover ? UITheme.DetailButtonHover : UITheme.DetailButton;
                GiaoDienLichLamViec.VeNut(e.Graphics, vung, bangLich.Font, colChiTiet.Text, nen, UITheme.Navy, UIIcon.Eye);
                if (bangLich.Focused && bangLich.CurrentCellAddress == new Point(e.ColumnIndex, e.RowIndex))
                {
                    ControlPaint.DrawFocusRectangle(e.Graphics, Rectangle.Inflate(vung, -2, -2));
                }
            }
            finally
            {
                e.Graphics.Restore(state);
            }
            e.Handled = true;
        }

        private void DatHover(int dong)
        {
            int cu = dongHover;
            dongHover = dong;
            if (cu >= 0 && cu < bangLich.Rows.Count)
            {
                bangLich.InvalidateCell(colChiTiet.Index, cu);
            }
            if (dong >= 0 && dong < bangLich.Rows.Count)
            {
                bangLich.InvalidateCell(colChiTiet.Index, dong);
            }
        }
    }
}
