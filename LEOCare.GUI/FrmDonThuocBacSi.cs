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
    public partial class FrmDonThuocBacSi : Form
    {
        private static readonly CultureInfo DinhDangVietNam = CultureInfo.GetCultureInfo("vi-VN");
        private readonly int maDonThuoc;
        private readonly CancellationTokenSource vongDoi = new CancellationTokenSource();
        private readonly ToolTip goiY = new ToolTip();
        private DonThuocBacSiChiTietDTO chiTietDon;
        private List<ThuocDTO> dsThuoc = new List<ThuocDTO>();
        private ChiTietDonThuocDTO dongDangSua;
        private bool dangBan;
        private int hoverCot = -1;
        private int hoverDong = -1;

        internal string LoiQuyen { get; private set; }
        internal LoiXacMinhBacSiException LoiXacMinh { get; private set; }
        internal bool CanTaiLai { get; private set; }
        internal string ThongBaoLoi { get; private set; }
        internal bool CoThayDoi { get; private set; }

        private sealed class LuaChonThuoc
        {
            public LuaChonThuoc(ThuocDTO thuoc)
            {
                Thuoc = thuoc;
            }

            public ThuocDTO Thuoc { get; }

            public override string ToString()
            {
                if (Thuoc == null)
                {
                    return "-- Chọn thuốc --";
                }

                string moTa = Thuoc.TenThuoc + " (" + Thuoc.DonViTinh + ") - Tồn: " +
                    Thuoc.SoLuongTon.ToString("N0", CultureInfo.InvariantCulture);
                if (!Thuoc.TrangThai)
                {
                    moTa += " - Ngừng kinh doanh";
                }

                return moTa;
            }
        }

        public FrmDonThuocBacSi()
            : this(0)
        {
        }

        internal FrmDonThuocBacSi(int maDonThuoc)
        {
            this.maDonThuoc = maDonThuoc;
            InitializeComponent();
            txtCachDung.MaxLength = KeDonThuocBacSiBLL.DoDaiCachDung;
            txtSoLuong.MaxLength = 10;
            btnThemThuoc.Click += btnThemThuoc_Click;
            btnHuySua.Click += btnHuySua_Click;
            btnChotDon.Click += btnChotDon_Click;
            btnMoLai.Click += btnMoLai_Click;
            dgvThuoc.CellContentClick += dgvThuoc_CellContentClick;
            dgvThuoc.CellFormatting += dgvThuoc_CellFormatting;
            dgvThuoc.CellPainting += dgvThuoc_CellPainting;
            dgvThuoc.CellToolTipTextNeeded += dgvThuoc_CellToolTipTextNeeded;
            dgvThuoc.CellMouseEnter += (sender, e) =>
            {
                if (e.ColumnIndex == colSua.Index || e.ColumnIndex == colXoa.Index)
                {
                    DatHover(e.ColumnIndex, e.RowIndex);
                }
            };
            dgvThuoc.CellMouseLeave += (sender, e) =>
            {
                if (e.ColumnIndex == hoverCot && e.RowIndex == hoverDong)
                {
                    DatHover(-1, -1);
                }
            };
            dgvThuoc.Scroll += (sender, e) => DatHover(-1, -1);
            Load += (sender, e) =>
            {
                DatKichThuoc();
                CapNhatRongNoiDung();
            };
            DpiChanged += (sender, e) => DatKichThuoc();
            DatKichThuoc();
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

        private bool ConHienThiVoiToken(CancellationToken token)
        {
            return ConHienThi && !token.IsCancellationRequested;
        }

        protected override async void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (maDonThuoc > 0 && !IsDisposed)
            {
                await TaiDuLieuAsync(vongDoi.Token, true);
            }
            else if (!IsDisposed)
            {
                lblThongBao.ForeColor = UITheme.Danger;
                lblThongBao.Text = "Mã đơn thuốc không hợp lệ.";
            }
        }

        private void DatKichThuoc()
        {
            if (btnThemThuoc == null)
            {
                return;
            }

            int dpi = DeviceDpi;
            GiaoDienLichLamViec.DatRongNut(btnThemThuoc, dpi);
            GiaoDienLichLamViec.DatRongNut(btnHuySua, dpi);
            GiaoDienLichLamViec.DatRongNut(btnChotDon, dpi);
            GiaoDienLichLamViec.DatRongNut(btnMoLai, dpi);
        }

        private void CapNhatRongNoiDung()
        {
            if (pnlCuon == null || khungNoiDung == null || theThongTin == null)
            {
                return;
            }

            int rong = pnlCuon.ClientSize.Width - khungNoiDung.Padding.Horizontal - theThongTin.Padding.Horizontal -
                SystemInformation.VerticalScrollBarWidth - 8;
            rong = Math.Max(180, rong);
            int rongTrai = Math.Max(80, rong - 142 - 8);
            int rongPhai = Math.Max(80, rong - 142 - 118 - 16);
            foreach (Label nhan in new[] { lblBenhNhan, lblMaPhieuKham, lblNgayPhieuKham, lblChanDoan })
            {
                nhan.MaximumSize = new Size(nhan == lblChanDoan ? Math.Max(80, rong - 142 - 8) : rongTrai, 0);
            }

            foreach (Label nhan in new[] { lblSoDienThoai, lblTrangThaiDon, lblNgayKeDon })
            {
                nhan.MaximumSize = new Size(rongPhai, 0);
            }
        }

        private async Task TaiDuLieuAsync(CancellationToken token, bool lanDau)
        {
            if (lanDau)
            {
                pnlCuon.Visible = false;
                lblThongBao.ForeColor = UITheme.Muted;
                lblThongBao.Text = "Đang tải đơn thuốc…";
            }

            try
            {
                DonThuocBacSiChiTietDTO chiTiet = await KeDonThuocBacSiBLL.TaiChiTietDonAsync(maDonThuoc, token);
                List<ThuocDTO> thuoc = await KeDonThuocBacSiBLL.TaiDanhSachThuocAsync(token);
                if (!ConHienThiVoiToken(token))
                {
                    return;
                }

                chiTietDon = chiTiet;
                dsThuoc = thuoc ?? new List<ThuocDTO>();
                HienThiDon();
                CapNhatRongNoiDung();
                if (lanDau)
                {
                    pnlCuon.Visible = true;
                    lblThongBao.Text = string.Empty;
                    goiY.SetToolTip(lblThongBao, string.Empty);
                }
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
                // Cửa sổ đã đóng.
            }
            catch (UnauthorizedAccessException ex)
            {
                if (ConHienThiVoiToken(token))
                {
                    LoiQuyen = ex.Message;
                    pnlCuon.Visible = false;
                    DialogResult = DialogResult.Abort;
                }
            }
            catch (LoiXacMinhBacSiException ex)
            {
                if (ConHienThiVoiToken(token))
                {
                    LoiXacMinh = ex;
                    pnlCuon.Visible = false;
                    DialogResult = DialogResult.Abort;
                }
            }
            catch (LoiKeDon ex)
            {
                if (ConHienThiVoiToken(token))
                {
                    CanTaiLai = true;
                    ThongBaoLoi = ex.Message;
                    lblThongBao.ForeColor = UITheme.Danger;
                    lblThongBao.Text = ex.Message;
                    goiY.SetToolTip(lblThongBao, ex.Message);
                    if (lanDau)
                    {
                        pnlCuon.Visible = false;
                    }
                }
            }
        }

        private static string NoiDung(string giaTri, string thayThe)
        {
            return string.IsNullOrWhiteSpace(giaTri) ? thayThe : giaTri.Trim();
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

        private void HienThiDon()
        {
            if (chiTietDon == null || chiTietDon.DonThuoc == null)
            {
                return;
            }

            DonThuocDTO don = chiTietDon.DonThuoc;
            bool laBanNhap = don.TrangThai == TrangThaiDonThuoc.BanNhap;
            Text = "Đơn thuốc #" + don.MaDonThuoc;
            lblBenhNhan.Text = NoiDung(don.TenBenhNhan, "Chưa cập nhật");
            lblSoDienThoai.Text = NoiDung(don.SoDienThoaiBenhNhan, "Chưa cập nhật");
            lblMaPhieuKham.Text = don.MaPhieuKham.ToString(CultureInfo.InvariantCulture);
            var nhan = NhanTrangThaiDon(don.TrangThai);
            lblTrangThaiDon.Text = nhan.Chu;
            lblTrangThaiDon.ForeColor = nhan.MauChu;
            lblNgayPhieuKham.Text = chiTietDon.NgayLapPhieuKham.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
            lblNgayKeDon.Text = don.NgayKeDon.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
            lblChanDoan.Text = NoiDung(chiTietDon.ChanDoan, "Không có thông tin");

            if (!laBanNhap)
            {
                dongDangSua = null;
                txtSoLuong.Text = string.Empty;
                txtCachDung.Text = string.Empty;
                lblTieuDeNhap.Text = "Thêm thuốc vào đơn";
                btnThemThuoc.Text = "Thêm thuốc";
                btnHuySua.Visible = false;
            }

            DatHover(-1, -1);
            dgvThuoc.DataSource = null;
            dgvThuoc.DataSource = chiTietDon.ChiTiet;
            dgvThuoc.ClearSelection();
            colSua.Visible = laBanNhap;
            colXoa.Visible = laBanNhap;
            if (chiTietDon.ChiTiet.Count == 0)
            {
                HienBangTrong(UIIcon.Prescription, "Đơn thuốc chưa có thuốc nào.", false);
            }
            else
            {
                pnlBangTrong.Visible = false;
                dgvThuoc.Visible = true;
                dgvThuoc.BringToFront();
            }

            string moTaBang = chiTietDon.ChiTiet.Count.ToString("N0", DinhDangVietNam) + " dòng";
            if (chiTietDon.ChiTiet.Count > 0 && chiTietDon.CoDuDonGia && chiTietDon.TongTien.HasValue)
            {
                moTaBang += " · Tổng tiền: " + chiTietDon.TongTien.Value.ToString("N2", DinhDangVietNam) + " đ";
            }

            lblMoTaBang.Text = moTaBang;
            theNhapThuoc.Visible = laBanNhap;
            btnChotDon.Visible = laBanNhap;
            btnMoLai.Visible = !laBanNhap;
            lblHuongDan.Text = laBanNhap
                ? (chiTietDon.ChiTiet.Count == 0
                    ? "Thêm ít nhất một thuốc để có thể chốt đơn."
                    : "Đơn đang ở trạng thái bản nháp. Tồn kho đã được trừ theo các dòng thuốc.")
                : "Đơn đã hoàn tất và bị khóa chỉnh sửa. Có thể mở lại đơn để điều chỉnh.";
            NapDanhSachThuoc();
            CapNhatNut();
        }

        private void NapDanhSachThuoc()
        {
            int maCanChon = 0;
            if (dongDangSua != null)
            {
                maCanChon = dongDangSua.MaThuoc;
            }
            else if (cboThuoc.SelectedItem is LuaChonThuoc daChon && daChon.Thuoc != null)
            {
                maCanChon = daChon.Thuoc.MaThuoc;
            }

            cboThuoc.BeginUpdate();
            try
            {
                cboThuoc.Items.Clear();
                cboThuoc.Items.Add(new LuaChonThuoc(null));
                foreach (ThuocDTO thuoc in dsThuoc)
                {
                    if (thuoc.TrangThai && thuoc.SoLuongTon > 0)
                    {
                        cboThuoc.Items.Add(new LuaChonThuoc(thuoc));
                    }
                }

                if (dongDangSua != null && !CoTrongDanhSachChon(dongDangSua.MaThuoc))
                {
                    ThuocDTO thuocCu = dsThuoc.Find(x => x.MaThuoc == dongDangSua.MaThuoc);
                    if (thuocCu != null)
                    {
                        cboThuoc.Items.Add(new LuaChonThuoc(thuocCu));
                    }
                    else
                    {
                        cboThuoc.Items.Add(new LuaChonThuoc(new ThuocDTO
                        {
                            MaThuoc = dongDangSua.MaThuoc,
                            TenThuoc = dongDangSua.TenThuoc,
                            DonViTinh = dongDangSua.DonViTinh,
                            Gia = dongDangSua.DonGia ?? 0m,
                            SoLuongTon = 0,
                            TrangThai = false
                        }));
                    }
                }

                int viTri = 0;
                if (maCanChon > 0)
                {
                    for (int i = 0; i < cboThuoc.Items.Count; i++)
                    {
                        if (cboThuoc.Items[i] is LuaChonThuoc muc && muc.Thuoc != null &&
                            muc.Thuoc.MaThuoc == maCanChon)
                        {
                            viTri = i;
                            break;
                        }
                    }
                }

                cboThuoc.SelectedIndex = viTri;
            }
            finally
            {
                cboThuoc.EndUpdate();
            }
        }

        private bool CoTrongDanhSachChon(int maThuoc)
        {
            for (int i = 0; i < cboThuoc.Items.Count; i++)
            {
                if (cboThuoc.Items[i] is LuaChonThuoc muc && muc.Thuoc != null && muc.Thuoc.MaThuoc == maThuoc)
                {
                    return true;
                }
            }

            return false;
        }

        private void DatLaiFormThuoc()
        {
            dongDangSua = null;
            txtSoLuong.Text = string.Empty;
            txtCachDung.Text = string.Empty;
            lblTieuDeNhap.Text = "Thêm thuốc vào đơn";
            btnThemThuoc.Text = "Thêm thuốc";
            btnHuySua.Visible = false;
            NapDanhSachThuoc();
            if (cboThuoc.Items.Count > 0)
            {
                cboThuoc.SelectedIndex = 0;
            }

            DatKichThuoc();
            CapNhatNut();
        }

        private void CapNhatNut()
        {
            bool coDon = chiTietDon != null && chiTietDon.DonThuoc != null;
            bool laBanNhap = coDon && chiTietDon.DonThuoc.TrangThai == TrangThaiDonThuoc.BanNhap;
            bool nhapThuoc = !dangBan && laBanNhap;
            cboThuoc.Enabled = txtSoLuong.Enabled = txtCachDung.Enabled = btnThemThuoc.Enabled = nhapThuoc;
            btnHuySua.Enabled = nhapThuoc && dongDangSua != null;
            int soDong = coDon ? chiTietDon.ChiTiet.Count : 0;
            btnChotDon.Enabled = nhapThuoc && soDong > 0;
            btnMoLai.Enabled = !dangBan && coDon && chiTietDon.DonThuoc.TrangThai == TrangThaiDonThuoc.HoanTat;
            dgvThuoc.Enabled = !dangBan;
            if (colSua.Index >= 0)
            {
                dgvThuoc.InvalidateColumn(colSua.Index);
            }

            if (colXoa.Index >= 0)
            {
                dgvThuoc.InvalidateColumn(colXoa.Index);
            }
        }

        private void HienBangTrong(UIIcon icon, string thongBao, bool laLoi)
        {
            iconBangTrong.Icon = icon;
            lblTrangThaiBang.Text = thongBao;
            lblTrangThaiBang.ForeColor = laLoi ? UITheme.Danger : UITheme.Muted;
            goiY.SetToolTip(lblTrangThaiBang, thongBao ?? string.Empty);
            pnlBangTrong.Visible = true;
            dgvThuoc.Visible = false;
            pnlBangTrong.BringToFront();
        }

        private void BaoThongBao(string thongBao, bool laLoi)
        {
            if (!ConHienThi)
            {
                return;
            }

            lblThongBao.ForeColor = laLoi ? UITheme.Danger : UITheme.Teal;
            lblThongBao.Text = thongBao ?? string.Empty;
            goiY.SetToolTip(lblThongBao, thongBao ?? string.Empty);
        }

        private void DatHover(int cot, int dong)
        {
            if (!ConHienThi || (hoverCot == cot && hoverDong == dong))
            {
                return;
            }

            int cotCu = hoverCot;
            int dongCu = hoverDong;
            hoverCot = cot;
            hoverDong = dong;
            if (cotCu >= 0 && dongCu >= 0 && dongCu < dgvThuoc.Rows.Count)
            {
                dgvThuoc.InvalidateCell(cotCu, dongCu);
            }

            if (cot >= 0 && dong >= 0 && dong < dgvThuoc.Rows.Count)
            {
                dgvThuoc.InvalidateCell(cot, dong);
            }
        }

        private async Task ChayThaoTacAsync(Func<CancellationToken, Task> thaoTac, string thongBaoThanhCong,
            bool datLaiForm)
        {
            if (dangBan || !ConHienThi)
            {
                return;
            }

            CancellationToken token = vongDoi.Token;
            dangBan = true;
            CapNhatNut();
            try
            {
                await thaoTac(token);
                if (!ConHienThiVoiToken(token))
                {
                    return;
                }

                CoThayDoi = true;
                CanTaiLai = false;
                ThongBaoLoi = null;
                if (datLaiForm)
                {
                    DatLaiFormThuoc();
                }

                await TaiDuLieuAsync(token, false);
                if (ConHienThiVoiToken(token) && DialogResult == DialogResult.None)
                {
                    BaoThongBao(thongBaoThanhCong, false);
                }
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
                // Cửa sổ đã đóng.
            }
            catch (UnauthorizedAccessException ex)
            {
                if (ConHienThiVoiToken(token))
                {
                    LoiQuyen = ex.Message;
                    DialogResult = DialogResult.Abort;
                }
            }
            catch (LoiXacMinhBacSiException ex)
            {
                if (ConHienThiVoiToken(token))
                {
                    LoiXacMinh = ex;
                    DialogResult = DialogResult.Abort;
                }
            }
            catch (LoiKeDon ex)
            {
                if (ConHienThiVoiToken(token))
                {
                    CanTaiLai = true;
                    ThongBaoLoi = ex.Message;
                    await TaiDuLieuAsync(token, false);
                    if (ConHienThiVoiToken(token) && DialogResult == DialogResult.None)
                    {
                        BaoThongBao(ex.Message, true);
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

        private async void btnThemThuoc_Click(object sender, EventArgs e)
        {
            if (dangBan || chiTietDon == null || chiTietDon.DonThuoc == null ||
                chiTietDon.DonThuoc.TrangThai != TrangThaiDonThuoc.BanNhap)
            {
                return;
            }

            LuaChonThuoc chon = cboThuoc.SelectedItem as LuaChonThuoc;
            if (chon == null || chon.Thuoc == null)
            {
                BaoThongBao("Vui lòng chọn thuốc.", true);
                cboThuoc.Focus();
                return;
            }

            if (!int.TryParse(txtSoLuong.Text.Trim(), out int soLuong) || soLuong <= 0)
            {
                BaoThongBao("Số lượng thuốc phải là số nguyên lớn hơn 0.", true);
                txtSoLuong.FocusInput();
                return;
            }

            string cachDung = txtCachDung.Text.Trim();
            if (cachDung.Length > KeDonThuocBacSiBLL.DoDaiCachDung)
            {
                BaoThongBao($"Cách dùng tối đa {KeDonThuocBacSiBLL.DoDaiCachDung} ký tự.", true);
                txtCachDung.FocusInput();
                return;
            }

            int maDon = chiTietDon.DonThuoc.MaDonThuoc;
            if (dongDangSua == null)
            {
                int maThuoc = chon.Thuoc.MaThuoc;
                await ChayThaoTacAsync(token => KeDonThuocBacSiBLL.ThemDongThuocAsync(maDon, maThuoc, soLuong,
                    cachDung, token), "Đã thêm thuốc vào đơn.", true);
            }
            else
            {
                int maChiTiet = dongDangSua.MaChiTiet;
                int maThuocLucMo = dongDangSua.MaThuoc;
                int maThuocMoi = chon.Thuoc.MaThuoc;
                await ChayThaoTacAsync(token => KeDonThuocBacSiBLL.CapNhatDongThuocAsync(maDon, maChiTiet,
                    maThuocMoi, soLuong, cachDung, maThuocLucMo, token), "Đã cập nhật dòng thuốc.", true);
            }
        }

        private void btnHuySua_Click(object sender, EventArgs e)
        {
            if (dangBan)
            {
                return;
            }

            DatLaiFormThuoc();
            BaoThongBao(string.Empty, false);
        }

        private async void btnChotDon_Click(object sender, EventArgs e)
        {
            if (dangBan || chiTietDon == null || chiTietDon.DonThuoc == null ||
                chiTietDon.DonThuoc.TrangThai != TrangThaiDonThuoc.BanNhap)
            {
                return;
            }

            if (chiTietDon.ChiTiet.Count == 0)
            {
                BaoThongBao("Vui lòng thêm ít nhất một thuốc vào đơn trước khi chốt đơn.", true);
                return;
            }

            int maDon = chiTietDon.DonThuoc.MaDonThuoc;
            await ChayThaoTacAsync(token => KeDonThuocBacSiBLL.ChotDonThuocAsync(maDon, token),
                "Đã hoàn tất đơn thuốc.", true);
        }

        private async void btnMoLai_Click(object sender, EventArgs e)
        {
            if (dangBan || chiTietDon == null || chiTietDon.DonThuoc == null ||
                chiTietDon.DonThuoc.TrangThai != TrangThaiDonThuoc.HoanTat)
            {
                return;
            }

            int maDon = chiTietDon.DonThuoc.MaDonThuoc;
            await ChayThaoTacAsync(token => KeDonThuocBacSiBLL.MoLaiDonThuocAsync(maDon, token),
                "Đã mở lại đơn thuốc ở trạng thái bản nháp.", true);
        }

        private void SuaDong(ChiTietDonThuocDTO muc)
        {
            if (dangBan || chiTietDon == null || chiTietDon.DonThuoc == null ||
                chiTietDon.DonThuoc.TrangThai != TrangThaiDonThuoc.BanNhap)
            {
                return;
            }

            dongDangSua = muc;
            lblTieuDeNhap.Text = "Sửa dòng thuốc";
            btnThemThuoc.Text = "Lưu dòng thuốc";
            btnHuySua.Visible = true;
            NapDanhSachThuoc();
            txtSoLuong.Text = muc.SoLuong.ToString(CultureInfo.InvariantCulture);
            txtCachDung.Text = muc.CachDung ?? string.Empty;
            BaoThongBao(string.Empty, false);
            DatKichThuoc();
            CapNhatNut();
            txtSoLuong.FocusInput();
        }

        private async void dgvThuoc_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dangBan || !ConHienThi || chiTietDon == null || chiTietDon.DonThuoc == null ||
                chiTietDon.DonThuoc.TrangThai != TrangThaiDonThuoc.BanNhap ||
                !(dgvThuoc.Rows[e.RowIndex].DataBoundItem is ChiTietDonThuocDTO muc))
            {
                return;
            }

            if (e.ColumnIndex == colSua.Index)
            {
                SuaDong(muc);
            }
            else if (e.ColumnIndex == colXoa.Index)
            {
                int maDon = chiTietDon.DonThuoc.MaDonThuoc;
                int maChiTiet = muc.MaChiTiet;
                await ChayThaoTacAsync(token => KeDonThuocBacSiBLL.XoaDongThuocAsync(maDon, maChiTiet, token),
                    "Đã xóa thuốc khỏi đơn.", true);
            }
        }

        private void dgvThuoc_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || !(dgvThuoc.Rows[e.RowIndex].DataBoundItem is ChiTietDonThuocDTO muc))
            {
                return;
            }

            if (e.ColumnIndex == colThuoc.Index)
            {
                e.Value = string.IsNullOrWhiteSpace(muc.TenThuoc) ? "—" : muc.TenThuoc.Trim();
            }
            else if (e.ColumnIndex == colDonVi.Index)
            {
                e.Value = string.IsNullOrWhiteSpace(muc.DonViTinh) ? "—" : muc.DonViTinh.Trim();
            }
            else if (e.ColumnIndex == colSoLuong.Index)
            {
                e.Value = muc.SoLuong.ToString("N0", DinhDangVietNam);
            }
            else if (e.ColumnIndex == colCachDung.Index)
            {
                e.Value = MotDong(muc.CachDung);
            }
            else if (e.ColumnIndex == colDonGia.Index)
            {
                e.Value = muc.DonGia.HasValue
                    ? muc.DonGia.Value.ToString("N2", DinhDangVietNam) + " đ"
                    : "Chưa có giá lịch sử";
            }
            else if (e.ColumnIndex == colThanhTien.Index)
            {
                e.Value = muc.ThanhTien.HasValue
                    ? muc.ThanhTien.Value.ToString("N2", DinhDangVietNam) + " đ"
                    : "—";
            }
            else if (e.ColumnIndex == colSua.Index)
            {
                e.Value = "Sửa";
            }
            else if (e.ColumnIndex == colXoa.Index)
            {
                e.Value = "Xóa";
            }
            else
            {
                return;
            }

            e.FormattingApplied = true;
        }

        private void dgvThuoc_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || (e.ColumnIndex != colSua.Index && e.ColumnIndex != colXoa.Index) ||
                !(dgvThuoc.Rows[e.RowIndex].DataBoundItem is ChiTietDonThuocDTO))
            {
                return;
            }

            bool laXoa = e.ColumnIndex == colXoa.Index;
            e.Paint(e.ClipBounds, e.PaintParts & ~(DataGridViewPaintParts.ContentForeground |
                DataGridViewPaintParts.ContentBackground | DataGridViewPaintParts.Focus));
            int dpi = DeviceDpi;
            int dem = UITheme.Scale(4, dpi);
            Rectangle nut = Rectangle.Inflate(e.CellBounds, -dem, -dem);
            Font font = e.CellStyle.Font ?? dgvThuoc.Font;
            bool hover = !dangBan && hoverCot == e.ColumnIndex && hoverDong == e.RowIndex;
            Color nen;
            Color chu;
            if (dangBan)
            {
                nen = UITheme.NeutralButton;
                chu = UITheme.Muted;
            }
            else if (laXoa)
            {
                nen = hover ? UITheme.DangerLight : Color.FromArgb(253, 242, 244);
                chu = UITheme.Danger;
            }
            else
            {
                nen = hover ? UITheme.DetailButtonHover : UITheme.DetailButton;
                chu = UITheme.Navy;
            }

            GraphicsState state = e.Graphics.Save();
            try
            {
                e.Graphics.SetClip(Rectangle.Intersect(e.CellBounds, e.ClipBounds), CombineMode.Intersect);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath path = UITheme.RoundedRect(nut, UITheme.Scale(7, dpi)))
                using (var brush = new SolidBrush(nen))
                {
                    e.Graphics.FillPath(brush, path);
                }

                using (var fontNut = new Font(font.FontFamily, 8.5F, FontStyle.Bold))
                {
                    TextRenderer.DrawText(e.Graphics, laXoa ? "Xóa" : "Sửa", fontNut, nut, chu,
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

        private void dgvThuoc_CellToolTipTextNeeded(object sender, DataGridViewCellToolTipTextNeededEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.ColumnIndex >= dgvThuoc.Columns.Count ||
                !(dgvThuoc.Rows[e.RowIndex].DataBoundItem is ChiTietDonThuocDTO muc))
            {
                return;
            }

            if (e.ColumnIndex == colThuoc.Index)
            {
                e.ToolTipText = string.IsNullOrWhiteSpace(muc.TenThuoc) ? "Chưa cập nhật" : muc.TenThuoc.Trim();
            }
            else if (e.ColumnIndex == colCachDung.Index)
            {
                e.ToolTipText = string.IsNullOrWhiteSpace(muc.CachDung) ? "Chưa có cách dùng" : muc.CachDung.Trim();
            }
            else if (e.ColumnIndex == colDonGia.Index)
            {
                e.ToolTipText = "Đơn giá lưu tại thời điểm kê đơn";
            }
            else if (e.ColumnIndex == colSua.Index)
            {
                e.ToolTipText = "Sửa số lượng, thuốc hoặc cách dùng";
            }
            else if (e.ColumnIndex == colXoa.Index)
            {
                e.ToolTipText = "Xóa dòng thuốc và hoàn lại tồn kho";
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (!e.Cancel)
            {
                vongDoi.Cancel();
            }
        }
    }
}
