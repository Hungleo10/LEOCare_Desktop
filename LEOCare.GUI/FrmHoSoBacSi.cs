using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using LEOCare.BLL;
using LEOCare.Models;
using CanhBaoBacSiException = LEOCare.BLL.BacSiBLL.CanhBaoBacSiException;
using LoiBacSiException = LEOCare.BLL.BacSiBLL.LoiBacSiException;

namespace LEOCare.GUI
{
    public partial class FrmHoSoBacSi : Form
    {
        private readonly BacSiDTO hoSoBanDau;
        private readonly CancellationTokenSource vongDoiAnh = new CancellationTokenSource();
        private CancellationTokenSource yeuCauTaiTaiKhoan;
        private ThayDoiAnhBacSi thayDoiAnh;
        private DateTime? ngaySinhNgoaiKhoang;
        private string trangThaiTaiTaiKhoan;
        private bool dangLuu;
        private bool dangDocAnhMoi;
        private readonly HashSet<ModernTextField> truongMoRongDaSua = new HashSet<ModernTextField>();

        public FrmHoSoBacSi()
        {
            InitializeComponent();
            BackColor = UITheme.Surface;
            ForeColor = UITheme.Text;
            iconTieuDe.BackColor = UITheme.Surface;
            avatarBacSi.BackColor = UITheme.Surface;
            Disposed += (sender, e) =>
            {
                vongDoiAnh.Cancel();
                vongDoiAnh.Dispose();
            };
            lblMoTa.ForeColor = UITheme.Muted;
            lblTrangThai.ForeColor = UITheme.Muted;
            lblNhomCaNhan.BackColor = UITheme.Background;
            lblNhomChuyenMon.BackColor = UITheme.Background;
            lblNhomTaiKhoan.BackColor = UITheme.Background;
            cboTrangThaiLamViec.SelectedIndex = 0;
            cboGioiTinh.Items.Add("Không cung cấp");
            foreach (string gioiTinh in BacSiBLL.CacGioiTinh)
            {
                cboGioiTinh.Items.Add(gioiTinh);
            }
            cboGioiTinh.SelectedIndex = 0;
            dtpNgaySinh.Value = DateTime.UtcNow.AddHours(7).Date;
            dtpNgaySinh.Checked = false;
            DatTaiKhoan(Array.Empty<TaiKhoanLienKetBacSiDTO>(), null);
        }

        internal FrmHoSoBacSi(List<ChuyenKhoaDTO> chuyenKhoa, BacSiDTO bacSi) : this()
        {
            hoSoBanDau = bacSi;
            cboChuyenKhoa.Items.AddRange(chuyenKhoa.ToArray());
            if (bacSi == null)
            {
                return;
            }

            Text = "Sửa hồ sơ bác sĩ";
            lblTieuDe.Text = Text;
            lblMoTa.Text = "Cập nhật thông tin hồ sơ, chuyên khoa và tài khoản liên kết.";
            txtHoTen.Text = bacSi.HoTen;
            txtDienThoai.Text = bacSi.SoDienThoai ?? string.Empty;
            txtEmail.Text = bacSi.Email ?? string.Empty;
            txtDiaChi.Text = bacSi.DiaChi ?? string.Empty;
            txtHocVi.Text = bacSi.HocVi ?? string.Empty;
            txtKinhNghiem.Text = bacSi.SoNamKinhNghiem?.ToString(CultureInfo.InvariantCulture) ?? string.Empty;
            txtGiayPhep.Text = bacSi.SoGiayPhepHanhNghe ?? string.Empty;
            txtGioiThieu.Text = bacSi.GioiThieu ?? string.Empty;
            txtQuaTrinhCongTac.Text = bacSi.QuaTrinhCongTac ?? string.Empty;
            cboTrangThaiLamViec.SelectedIndex = bacSi.TrangThaiLamViec ? 0 : 1;
            cboChuyenKhoa.SelectedIndex = chuyenKhoa.FindIndex(muc => muc.MaChuyenKhoa == bacSi.MaChuyenKhoa);
            if (!string.IsNullOrEmpty(bacSi.GioiTinh))
            {
                int viTri = cboGioiTinh.Items.IndexOf(bacSi.GioiTinh);
                // Giữ giá trị cũ nếu hồ sơ được tạo với danh mục giới tính khác.
                cboGioiTinh.SelectedIndex = viTri > 0 ? viTri : cboGioiTinh.Items.Add(bacSi.GioiTinh);
            }

            if (bacSi.NgaySinh.HasValue)
            {
                DateTime ngay = bacSi.NgaySinh.Value;
                if (ngay >= dtpNgaySinh.MinDate && ngay <= dtpNgaySinh.MaxDate)
                {
                    dtpNgaySinh.Value = ngay;
                    dtpNgaySinh.Checked = true;
                }
                else
                {
                    dtpNgaySinh.Value = ngay < dtpNgaySinh.MinDate ? dtpNgaySinh.MinDate : dtpNgaySinh.MaxDate;
                    dtpNgaySinh.Checked = true;
                    ngaySinhNgoaiKhoang = ngay;
                    dtpNgaySinh.CustomFormat = "'" + ngay.ToString("dd/MM/yyyy") + "'";
                }
            }

            DatTaiKhoan(Array.Empty<TaiKhoanLienKetBacSiDTO>(), bacSi.MaTaiKhoan);
        }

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
            CapNhatNutAnh();
            _ = TaiAnhBanDauAsync(vongDoiAnh.Token);
            dtpNgaySinh.ValueChanged += NgaySinh_ValueChanged;
            txtHoTen.TextChanged += (sender, args) => KiemTraTruong(nameof(BacSiDTO.HoTen), txtHoTen);
            txtDienThoai.TextChanged += (sender, args) => KiemTraTruong(nameof(BacSiDTO.SoDienThoai), txtDienThoai);
            txtEmail.TextChanged += (sender, args) => KiemTraTruong(nameof(BacSiDTO.Email), txtEmail);
            txtDiaChi.TextChanged += (sender, args) => KiemTraTruongMoRong(nameof(BacSiDTO.DiaChi), txtDiaChi);
            txtHocVi.TextChanged += (sender, args) => KiemTraTruongMoRong(nameof(BacSiDTO.HocVi), txtHocVi);
            txtKinhNghiem.TextChanged += (sender, args) => KiemTraTruong(nameof(BacSiDTO.SoNamKinhNghiem), txtKinhNghiem);
            txtGiayPhep.TextChanged += (sender, args) => KiemTraTruongMoRong(nameof(BacSiDTO.SoGiayPhepHanhNghe), txtGiayPhep);
            txtGioiThieu.TextChanged += (sender, args) => truongMoRongDaSua.Add(txtGioiThieu);
            txtQuaTrinhCongTac.TextChanged += (sender, args) => truongMoRongDaSua.Add(txtQuaTrinhCongTac);
            cboGioiTinh.SelectedIndexChanged += (sender, args) => KiemTraTruong(nameof(BacSiDTO.GioiTinh), cboGioiTinh);
            cboChuyenKhoa.SelectedIndexChanged += (sender, args) => KiemTraTruong(nameof(BacSiDTO.MaChuyenKhoa), cboChuyenKhoa);
            if (hoSoBanDau != null)
            {
                HienThiLoi(KiemTraDuLieu(DocHoSoNhap(docNoiDungDai: false)), chuyenFocus: false);
            }

            var yeuCau = new CancellationTokenSource();
            yeuCauTaiTaiKhoan = yeuCau;
            trangThaiTaiTaiKhoan = "Đang tải tài khoản có thể liên kết…";
            DatTrangThaiLienKet();
            try
            {
                List<TaiKhoanLienKetBacSiDTO> taiKhoan = await BacSiBLL.TaiTaiKhoanChuaGanAsync(yeuCau.Token);
                if (!yeuCau.IsCancellationRequested && !IsDisposed && !Disposing)
                {
                    trangThaiTaiTaiKhoan = taiKhoan.Count == 0 ? "Không có tài khoản mới đủ điều kiện." : null;
                    DatTaiKhoan(taiKhoan, (cboTaiKhoan.SelectedItem as TuyChonTaiKhoan)?.Ma);
                }
            }
            catch (OperationCanceledException) when (yeuCau.IsCancellationRequested)
            {
                // Hộp thoại đã đóng.
            }
            catch (Exception ex) when (ex is LoiBacSiException || ex is UnauthorizedAccessException)
            {
                if (!yeuCau.IsCancellationRequested && !IsDisposed && !Disposing)
                {
                    trangThaiTaiTaiKhoan = ex.Message;
                    DatTrangThaiLienKet();
                }
            }
            finally
            {
                yeuCauTaiTaiKhoan = null;
                yeuCau.Dispose();
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (dangLuu)
            {
                e.Cancel = true;
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            yeuCauTaiTaiKhoan?.Cancel();
            vongDoiAnh.Cancel();
            base.OnFormClosed(e);
        }

        private async Task TaiAnhBanDauAsync(CancellationToken token)
        {
            string duongDan = hoSoBanDau?.AnhDaiDien;
            if (string.IsNullOrEmpty(duongDan))
            {
                return;
            }

            try
            {
                Bitmap anh = await Task.Run(() => BacSiBLL.DocAnhDaiDien(duongDan, 512), token);
                if (token.IsCancellationRequested || IsDisposed || thayDoiAnh != null)
                {
                    anh?.Dispose();
                }
                else
                {
                    avatarBacSi.DatAnh(anh);
                }
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
                // Hộp thoại đã đóng.
            }
            catch (UnauthorizedAccessException)
            {
                // Giữ avatar mặc định nếu phiên quản trị không còn hợp lệ.
            }
        }

        private async void ChonAnh_Click(object sender, EventArgs e)
        {
            string tep;
            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "Chọn ảnh đại diện bác sĩ";
                dialog.Filter = "Ảnh JPG, JPEG, PNG (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";
                dialog.CheckFileExists = true;
                dialog.RestoreDirectory = true;
                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                tep = dialog.FileName;
            }

            CancellationToken token = vongDoiAnh.Token;
            dangDocAnhMoi = true;
            CapNhatNutAnh();
            lblTrangThai.ForeColor = UITheme.Muted;
            lblTrangThai.Text = "Đang kiểm tra ảnh…";
            try
            {
                ThayDoiAnhBacSi anhMoi = await BacSiBLL.DocAnhMoiAsync(tep, token);
                Bitmap anhXemTruoc = await Task.Run(anhMoi.TaoAnhXemTruoc, token);
                if (token.IsCancellationRequested || IsDisposed)
                {
                    anhXemTruoc?.Dispose();
                    return;
                }

                thayDoiAnh = anhMoi;
                avatarBacSi.DatAnh(anhXemTruoc);
                lblTrangThai.Text = "Ảnh sẽ được cập nhật khi lưu hồ sơ.";
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
                // Hộp thoại đã đóng.
            }
            catch (Exception ex) when (ex is LoiBacSiException || ex is UnauthorizedAccessException)
            {
                if (!token.IsCancellationRequested && !IsDisposed)
                {
                    lblTrangThai.ForeColor = UITheme.Danger;
                    lblTrangThai.Text = ex.Message;
                }
            }
            finally
            {
                dangDocAnhMoi = false;
                if (!token.IsCancellationRequested && !IsDisposed)
                {
                    CapNhatNutAnh();
                }
            }
        }

        private void GoAnh_Click(object sender, EventArgs e)
        {
            thayDoiAnh = ThayDoiAnhBacSi.GoAnh;
            avatarBacSi.DatAnh(null);
            CapNhatNutAnh();
            lblTrangThai.ForeColor = UITheme.Muted;
            lblTrangThai.Text = "Ảnh sẽ được gỡ khi lưu hồ sơ.";
        }

        private void CapNhatNutAnh()
        {
            bool coAnh = thayDoiAnh == null ? !string.IsNullOrEmpty(hoSoBanDau?.AnhDaiDien)
                : thayDoiAnh != ThayDoiAnhBacSi.GoAnh;
            bool coTheThaoTac = !dangLuu && !dangDocAnhMoi;
            btnChonAnh.Text = coAnh ? "Thay đổi ảnh" : "Chọn ảnh";
            btnChonAnh.Icon = coAnh ? UIIcon.Edit : UIIcon.Add;
            btnChonAnh.Enabled = coTheThaoTac;
            btnGoAnh.Enabled = coTheThaoTac && coAnh;
            btnLuu.Enabled = coTheThaoTac;
        }

        internal static string MoTaLienKet(BacSiDTO bacSi)
        {
            if (!bacSi.MaTaiKhoan.HasValue)
            {
                return "Chưa liên kết";
            }

            string ten = bacSi.TenDangNhap ?? $"Mã {bacSi.MaTaiKhoan}";
            switch (bacSi.TrangThaiLienKet)
            {
                case TrangThaiLienKetBacSi.BiKhoa: return ten + " · Bị khóa";
                case TrangThaiLienKetBacSi.DaXoa: return ten + " · Đã xóa mềm";
                case TrangThaiLienKetBacSi.SaiVaiTro: return ten + " · Sai vai trò";
                case TrangThaiLienKetBacSi.KhongTonTai: return ten + " · Không còn tồn tại";
                default: return ten + " · Đang hoạt động";
            }
        }

        private void DatTaiKhoan(IEnumerable<TaiKhoanLienKetBacSiDTO> taiKhoan, int? maDangChon)
        {
            var luaChon = new List<TuyChonTaiKhoan>
            {
                new TuyChonTaiKhoan(null, "Không liên kết")
            };
            if (hoSoBanDau?.MaTaiKhoan != null)
            {
                luaChon.Add(new TuyChonTaiKhoan(hoSoBanDau.MaTaiKhoan, MoTaLienKet(hoSoBanDau)));
            }

            foreach (TaiKhoanLienKetBacSiDTO muc in taiKhoan)
            {
                if (muc.MaTaiKhoan != hoSoBanDau?.MaTaiKhoan)
                {
                    luaChon.Add(new TuyChonTaiKhoan(muc.MaTaiKhoan, muc.TenDangNhap));
                }
            }

            cboTaiKhoan.BeginUpdate();
            try
            {
                cboTaiKhoan.Items.Clear();
                cboTaiKhoan.Items.AddRange(luaChon.ToArray());
                cboTaiKhoan.SelectedIndex = Math.Max(0, luaChon.FindIndex(muc => muc.Ma == maDangChon));
            }
            finally
            {
                cboTaiKhoan.EndUpdate();
            }
            DatTrangThaiLienKet();
        }

        private void cboTaiKhoan_SelectedIndexChanged(object sender, EventArgs e)
        {
            loiNhapLieu.SetError(cboTaiKhoan, string.Empty);
            DatTrangThaiLienKet();
        }

        private void DatTrangThaiLienKet()
        {
            bool giuLienKetLoi = hoSoBanDau?.MaTaiKhoan != null &&
                cboTaiKhoan.SelectedItem is TuyChonTaiKhoan muc && muc.Ma == hoSoBanDau.MaTaiKhoan &&
                hoSoBanDau.TrangThaiLienKet != TrangThaiLienKetBacSi.HoatDong;
            lblLienKet.ForeColor = giuLienKetLoi ? UITheme.Danger : UITheme.Muted;
            lblLienKet.Text = giuLienKetLoi
                ? "Tài khoản hiện tại không còn đủ điều kiện đăng nhập với vai trò bác sĩ. Có thể giữ, đổi hoặc gỡ liên kết."
                : trangThaiTaiTaiKhoan ?? "Chỉ có thể gán tài khoản bác sĩ đang hoạt động và chưa liên kết.";
        }

        private void NgaySinh_ValueChanged(object sender, EventArgs e)
        {
            if (ngaySinhNgoaiKhoang.HasValue)
            {
                ngaySinhNgoaiKhoang = null;
                dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
            }

            KiemTraTruong(nameof(BacSiDTO.NgaySinh), dtpNgaySinh);
        }

        private BacSiDTO DocHoSoNhap(bool docNoiDungDai = true)
        {
            ThuDocKinhNghiem(out int? kinhNghiem);
            return new BacSiDTO
            {
                HoTen = txtHoTen.Text,
                NgaySinh = dtpNgaySinh.Checked ? ngaySinhNgoaiKhoang ?? dtpNgaySinh.Value.Date : (DateTime?)null,
                GioiTinh = cboGioiTinh.SelectedIndex > 0 ? cboGioiTinh.SelectedItem as string : null,
                SoDienThoai = txtDienThoai.Text,
                Email = txtEmail.Text,
                MaChuyenKhoa = (cboChuyenKhoa.SelectedItem as ChuyenKhoaDTO)?.MaChuyenKhoa ?? 0,
                MaTaiKhoan = (cboTaiKhoan.SelectedItem as TuyChonTaiKhoan)?.Ma,
                DiaChi = DocVanBan(txtDiaChi, hoSoBanDau?.DiaChi),
                HocVi = DocVanBan(txtHocVi, hoSoBanDau?.HocVi),
                SoNamKinhNghiem = kinhNghiem,
                SoGiayPhepHanhNghe = DocVanBan(txtGiayPhep, hoSoBanDau?.SoGiayPhepHanhNghe),
                GioiThieu = docNoiDungDai ? DocVanBan(txtGioiThieu, hoSoBanDau?.GioiThieu) : null,
                QuaTrinhCongTac = docNoiDungDai ? DocVanBan(txtQuaTrinhCongTac, hoSoBanDau?.QuaTrinhCongTac) : null,
                TrangThaiLamViec = cboTrangThaiLamViec.SelectedIndex == 0
            };
        }

        private string DocVanBan(ModernTextField truong, string giaTriBanDau)
        {
            return truongMoRongDaSua.Contains(truong) ? truong.Text : giaTriBanDau;
        }

        private bool ThuDocKinhNghiem(out int? kinhNghiem)
        {
            string giaTri = txtKinhNghiem.Text.Trim();
            kinhNghiem = null;
            if (giaTri.Length == 0)
            {
                return true;
            }

            if (!int.TryParse(giaTri, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int soNam))
            {
                return false;
            }

            kinhNghiem = soNam;
            return true;
        }

        private IReadOnlyDictionary<string, string> KiemTraDuLieu(BacSiDTO hoSo)
        {
            var loi = BacSiBLL.KiemTraDuLieuNhap(hoSo, cboChuyenKhoa.SelectedItem is ChuyenKhoaDTO);
            if (ThuDocKinhNghiem(out _))
            {
                return loi;
            }

            var loiKemKinhNghiem = new Dictionary<string, string>
            {
                { nameof(BacSiDTO.SoNamKinhNghiem), "Nhập số năm kinh nghiệm là số nguyên từ 0 đến 2.147.483.647 hoặc để trống." }
            };
            foreach (var muc in loi)
            {
                loiKemKinhNghiem.Add(muc.Key, muc.Value);
            }

            return loiKemKinhNghiem;
        }

        private void KiemTraTruong(string tenTruong, Control control)
        {
            KiemTraDuLieu(DocHoSoNhap(docNoiDungDai: false)).TryGetValue(tenTruong, out string loi);
            loiNhapLieu.SetError(control, loi ?? string.Empty);
        }

        private void KiemTraTruongMoRong(string tenTruong, ModernTextField control)
        {
            truongMoRongDaSua.Add(control);
            KiemTraTruong(tenTruong, control);
        }

        private string HienThiLoi(IReadOnlyDictionary<string, string> loi, bool chuyenFocus)
        {
            var cacTruong = new[]
            {
                (nameof(BacSiDTO.HoTen), (Control)txtHoTen),
                (nameof(BacSiDTO.NgaySinh), (Control)dtpNgaySinh),
                (nameof(BacSiDTO.GioiTinh), (Control)cboGioiTinh),
                (nameof(BacSiDTO.SoDienThoai), (Control)txtDienThoai),
                (nameof(BacSiDTO.Email), (Control)txtEmail),
                (nameof(BacSiDTO.DiaChi), (Control)txtDiaChi),
                (nameof(BacSiDTO.MaChuyenKhoa), (Control)cboChuyenKhoa),
                (nameof(BacSiDTO.HocVi), (Control)txtHocVi),
                (nameof(BacSiDTO.SoNamKinhNghiem), (Control)txtKinhNghiem),
                (nameof(BacSiDTO.SoGiayPhepHanhNghe), (Control)txtGiayPhep),
                (nameof(BacSiDTO.MaTaiKhoan), (Control)cboTaiKhoan)
            };
            Control truongDauTien = null;
            string loiDauTien = null;
            foreach (var (ten, control) in cacTruong)
            {
                if (loi.TryGetValue(ten, out string thongBao))
                {
                    loiNhapLieu.SetError(control, thongBao);
                    if (truongDauTien == null)
                    {
                        truongDauTien = control;
                        loiDauTien = thongBao;
                    }
                }
                else
                {
                    loiNhapLieu.SetError(control, string.Empty);
                }
            }

            if (chuyenFocus)
            {
                if (truongDauTien != null)
                {
                    pnlCuonTruong.ScrollControlIntoView(truongDauTien);
                }

                if (truongDauTien is ModernTextField oNhap)
                {
                    oNhap.FocusInput();
                }
                else
                {
                    truongDauTien?.Focus();
                }
            }

            return loiDauTien;
        }

        private async void Luu_Click(object sender, EventArgs e)
        {
            if (dangLuu || dangDocAnhMoi)
            {
                return;
            }

            BacSiDTO hoSo = DocHoSoNhap();
            IReadOnlyDictionary<string, string> loi = KiemTraDuLieu(hoSo);
            string loiDauTien = HienThiLoi(loi, chuyenFocus: true);
            if (loi.Count > 0)
            {
                lblTrangThai.ForeColor = UITheme.Danger;
                lblTrangThai.Text = loiDauTien ?? "Kiểm tra lại các trường được đánh dấu.";
                return;
            }

            IReadOnlyDictionary<string, string> loiKhiLuu = null;

            dangLuu = true;
            CapNhatNutAnh();
            btnHuy.Enabled = false;
            pnlTruong.Enabled = false;
            lblTrangThai.ForeColor = UITheme.Muted;
            lblTrangThai.Text = "Đang lưu hồ sơ…";
            try
            {
                CanhBaoBacSiException xacNhan = null;
                while (true)
                {
                    try
                    {
                        if (hoSoBanDau == null)
                        {
                            await BacSiBLL.ThemAsync(hoSo, CancellationToken.None, xacNhan, thayDoiAnh);
                        }
                        else
                        {
                            await BacSiBLL.SuaAsync(hoSoBanDau.MaBacSi, hoSoBanDau.MaTaiKhoan,
                                hoSo, CancellationToken.None, xacNhan, thayDoiAnh, hoSoBanDau.AnhDaiDien);
                        }

                        break;
                    }
                    catch (CanhBaoBacSiException canhBao)
                    {
                        if (MessageBox.Show(this, canhBao.Message + "\r\n\r\nBạn có muốn tiếp tục lưu?",
                            "Cảnh báo khi lưu hồ sơ", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                            MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                        {
                            lblTrangThai.Text = "Chưa lưu hồ sơ. Bạn có thể thay đổi dữ liệu rồi thử lại.";
                            return;
                        }

                        xacNhan = canhBao;
                    }
                }
            }
            catch (Exception ex) when (ex is LoiBacSiException || ex is UnauthorizedAccessException)
            {
                lblTrangThai.ForeColor = UITheme.Danger;
                lblTrangThai.Text = ex.Message;
                loiKhiLuu = (ex as LoiBacSiException)?.LoiTheoTruong;
                return;
            }
            finally
            {
                dangLuu = false;
                CapNhatNutAnh();
                btnHuy.Enabled = true;
                pnlTruong.Enabled = true;
                if (loiKhiLuu != null)
                {
                    HienThiLoi(loiKhiLuu, chuyenFocus: true);
                }
            }

            DialogResult = DialogResult.OK;
        }

        private sealed class TuyChonTaiKhoan
        {
            public TuyChonTaiKhoan(int? ma, string nhan)
            {
                Ma = ma;
                Nhan = nhan;
            }

            public int? Ma { get; }
            public string Nhan { get; }
        }
    }
}
