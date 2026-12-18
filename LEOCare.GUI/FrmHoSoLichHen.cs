using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using LEOCare.BLL;
using LEOCare.Models;
using LoiLichHen = LEOCare.BLL.LichHenBLL.LoiLichHenException;

namespace LEOCare.GUI
{
    public partial class FrmHoSoLichHen : Form
    {
        private const string ThongBaoChonBacSiNgay = "Chọn bác sĩ và ngày khám";
        private const string ThongBaoChonBacSiNgayDayDu = "Chọn bác sĩ và ngày khám để xem khung giờ khả dụng.";
        private const string ThongBaoDangTai = "Đang tải khung giờ…";
        private const string ThongBaoKhongCoCa = "Bác sĩ không có lịch làm việc";
        private const string ThongBaoKhongCoCaDayDu = "Bác sĩ không có lịch làm việc trong ngày này.";
        private const string ThongBaoHetKhung = "Không còn khung giờ trống";
        private const string ThongBaoHetKhungDayDu = "Không còn khung giờ khả dụng trong ngày này.";
        private const string ThongBaoChonGio = "Chọn giờ khám";
        private const string ThongBaoChonGioDayDu = "Chọn khung giờ khám còn trống trong ca làm việc của bác sĩ.";
        private const string ThongBaoNgaySai = "Ngày khám không hợp lệ";
        private const string ThongBaoNgaySaiDayDu = "Nhập ngày khám hợp lệ (dd/MM/yyyy) để xem khung giờ khả dụng.";
        private const string ThongBaoGioCuKhongKhaDung = "Giờ khám hiện tại không còn khả dụng. Vui lòng chọn khung giờ khác.";

        private readonly LichHenHienThiDTO banGoc;
        private CancellationTokenSource yeuCauKhungGio;
        private bool daTaiKhungGioLanDau;
        private bool dangTaiKhungGio;
        private bool dangLuu;
        private string loiGioHienTai;
        internal string LoiQuyen { get; private set; }

        public FrmHoSoLichHen()
            : this(Array.Empty<BacSiChonLichHenDTO>(), Array.Empty<BenhNhanChonLichHenDTO>(), null, DateTime.MinValue)
        {
        }

        internal FrmHoSoLichHen(IEnumerable<BacSiChonLichHenDTO> bacSi, IEnumerable<BenhNhanChonLichHenDTO> benhNhan,
            DateTime ngayMacDinh)
            : this(bacSi, benhNhan, null, ngayMacDinh)
        {
        }

        internal FrmHoSoLichHen(IEnumerable<BacSiChonLichHenDTO> bacSi, IEnumerable<BenhNhanChonLichHenDTO> benhNhan,
            LichHenHienThiDTO banGoc)
            : this(bacSi, benhNhan, banGoc, DateTime.MinValue)
        {
        }

        private FrmHoSoLichHen(IEnumerable<BacSiChonLichHenDTO> bacSi, IEnumerable<BenhNhanChonLichHenDTO> benhNhan,
            LichHenHienThiDTO banGoc, DateTime ngayMacDinh)
        {
            this.banGoc = banGoc;
            InitializeComponent();

            var dsBacSi = new List<BacSiChonLichHenDTO>();
            if (bacSi != null)
            {
                dsBacSi.AddRange(bacSi.Where(muc => muc.DangLamViec || muc.MaBacSi == banGoc?.Ca.MaBacSi));
            }

            if (banGoc != null && !dsBacSi.Any(muc => muc.MaBacSi == banGoc.Ca.MaBacSi))
            {
                dsBacSi.Insert(0, TaoBacSiTuBanGoc(banGoc));
            }

            cboBacSi.Items.AddRange(dsBacSi.ToArray());
            if (dsBacSi.Count == 0)
            {
                cboBacSi.PlaceholderText = "Chưa có bác sĩ đang làm việc";
                cboBacSi.Enabled = false;
            }

            var dsBenhNhan = new List<BenhNhanChonLichHenDTO>();
            if (benhNhan != null)
            {
                dsBenhNhan.AddRange(benhNhan);
            }

            if (banGoc != null && !dsBenhNhan.Any(muc => muc.MaBenhNhan == banGoc.Ca.MaBenhNhan))
            {
                dsBenhNhan.Insert(0, new BenhNhanChonLichHenDTO
                {
                    MaBenhNhan = banGoc.Ca.MaBenhNhan, HoTen = banGoc.TenBenhNhan,
                    SoDienThoai = banGoc.SoDienThoaiBenhNhan
                });
            }

            cboBenhNhan.Items.AddRange(dsBenhNhan.ToArray());
            if (dsBenhNhan.Count == 0)
            {
                cboBenhNhan.PlaceholderText = "Chưa có bệnh nhân";
                cboBenhNhan.Enabled = false;
            }

            DateTime homNay = LichHenBLL.HomNay;
            DateTime ngay = banGoc != null
                ? banGoc.Ca.NgayKham
                : (ngayMacDinh.Date < homNay ? homNay : ngayMacDinh.Date);
            txtNgay.Text = GiaoDienLichLamViec.Ngay(ngay);
            HienThongBaoKhungGio(ThongBaoChonBacSiNgay, ThongBaoChonBacSiNgayDayDu);
            if (banGoc == null)
            {
                return;
            }

            cboBacSi.SelectedItem = dsBacSi.FirstOrDefault(muc => muc.MaBacSi == banGoc.Ca.MaBacSi);
            cboBenhNhan.SelectedItem = dsBenhNhan.FirstOrDefault(muc => muc.MaBenhNhan == banGoc.Ca.MaBenhNhan);
            txtLyDo.Text = banGoc.Ca.LyDoKham ?? string.Empty;
            txtGhiChu.Text = banGoc.Ca.GhiChu ?? string.Empty;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            cboBacSi.SelectedIndexChanged += ChonLoc_Changed;
            cboBenhNhan.SelectedIndexChanged += ChonLoc_Changed;
            txtNgay.TextChanged += ChonLoc_Changed;
            cboGio.SelectionChangeCommitted += ChonGio_SelectionChangeCommitted;
            LenLichTaiKhungGio();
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
            if (yeuCauKhungGio != null)
            {
                yeuCauKhungGio.Cancel();
                yeuCauKhungGio = null;
            }

            base.OnFormClosed(e);
        }

        private void ChonLoc_Changed(object sender, EventArgs e)
        {
            LenLichTaiKhungGio();
        }

        private void ChonGio_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (!(cboGio.SelectedItem is TimeSpan))
            {
                return;
            }

            cboGio.CoLoi = false;
            if (loiGioHienTai != null && lblThongBao.Text == loiGioHienTai)
            {
                lblThongBao.Text = string.Empty;
                lblThongBao.ForeColor = UITheme.Muted;
            }

            loiGioHienTai = null;
        }

        private void LenLichTaiKhungGio()
        {
            if (yeuCauKhungGio != null)
            {
                yeuCauKhungGio.Cancel();
                yeuCauKhungGio = null;
            }

            dangTaiKhungGio = false;
            if (dangLuu || LoiQuyen != null || IsDisposed || Disposing)
            {
                CapNhatNutLuu();
                return;
            }

            cboGio.CoLoi = false;
            if (lblThongBao.Text == ThongBaoGioCuKhongKhaDung)
            {
                lblThongBao.Text = string.Empty;
                lblThongBao.ForeColor = UITheme.Muted;
                loiGioHienTai = null;
            }

            BacSiChonLichHenDTO bacSi = cboBacSi.SelectedItem as BacSiChonLichHenDTO;
            if (bacSi == null)
            {
                HienThongBaoKhungGio(ThongBaoChonBacSiNgay, ThongBaoChonBacSiNgayDayDu);
                CapNhatNutLuu();
                return;
            }

            if (!GiaoDienLichLamViec.DocNgay(txtNgay.Text, out DateTime ngay))
            {
                HienThongBaoKhungGio(ThongBaoNgaySai, ThongBaoNgaySaiDayDu);
                CapNhatNutLuu();
                return;
            }

            var yeuCau = new CancellationTokenSource();
            yeuCauKhungGio = yeuCau;
            dangTaiKhungGio = true;
            HienThongBaoKhungGio(ThongBaoDangTai);
            CapNhatNutLuu();
            _ = TaiKhungGioAsync(yeuCau, bacSi.MaBacSi, ngay,
                (cboBenhNhan.SelectedItem as BenhNhanChonLichHenDTO)?.MaBenhNhan ?? 0, yeuCau.Token);
        }

        private async Task TaiKhungGioAsync(CancellationTokenSource yeuCau, int maBacSi, DateTime ngay, int maBenhNhan,
            CancellationToken token)
        {
            try
            {
                KhungGioKhaDungDTO ketQua = await LichHenBLL.TaiKhungGioKhaDungAsync(maBacSi, maBenhNhan, ngay,
                    banGoc?.Ca.MaLichHen, token);
                if (token.IsCancellationRequested || IsDisposed || Disposing || !ReferenceEquals(yeuCauKhungGio, yeuCau))
                {
                    return;
                }

                HienKhungGio(ketQua);
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
                // Đã có yêu cầu mới hoặc hộp thoại đã đóng.
            }
            catch (UnauthorizedAccessException ex)
            {
                if (!IsDisposed && !Disposing && ReferenceEquals(yeuCauKhungGio, yeuCau))
                {
                    MatQuyen(ex.Message);
                }
            }
            catch (LoiLichHen ex)
            {
                if (!token.IsCancellationRequested && !IsDisposed && !Disposing && ReferenceEquals(yeuCauKhungGio, yeuCau))
                {
                    HienThongBaoKhungGio(ex.Message, ex.Message);
                }
            }
            finally
            {
                if (ReferenceEquals(yeuCauKhungGio, yeuCau))
                {
                    yeuCauKhungGio = null;
                    dangTaiKhungGio = false;
                    if (!IsDisposed && !Disposing)
                    {
                        CapNhatNutLuu();
                    }
                }

                yeuCau.Dispose();
            }
        }

        private void HienKhungGio(KhungGioKhaDungDTO ketQua)
        {
            TimeSpan? muonChon = cboGio.SelectedItem is TimeSpan dangChon ? dangChon : (TimeSpan?)null;
            bool lanDau = !daTaiKhungGioLanDau;
            if (lanDau && banGoc != null)
            {
                muonChon = banGoc.Ca.GioKham;
            }

            daTaiKhungGioLanDau = true;
            cboGio.BeginUpdate();
            try
            {
                cboGio.Items.Clear();
                cboGio.SelectedIndex = -1;
                cboGio.CoLoi = false;
                if (!ketQua.CoLichLamViec)
                {
                    cboGio.PlaceholderText = ThongBaoKhongCoCa;
                    cboGio.AccessibleDescription = ThongBaoKhongCoCaDayDu;
                    cboGio.Enabled = false;
                    goiY.SetToolTip(cboGio, ThongBaoKhongCoCaDayDu);
                    return;
                }

                if (ketQua.KhungGio.Count == 0)
                {
                    cboGio.PlaceholderText = ThongBaoHetKhung;
                    cboGio.AccessibleDescription = ThongBaoHetKhungDayDu;
                    cboGio.Enabled = false;
                    goiY.SetToolTip(cboGio, ThongBaoHetKhungDayDu);
                    return;
                }

                cboGio.PlaceholderText = ThongBaoChonGio;
                cboGio.AccessibleDescription = ThongBaoChonGioDayDu;
                goiY.SetToolTip(cboGio, ThongBaoChonGioDayDu);
                foreach (TimeSpan gio in ketQua.KhungGio)
                {
                    cboGio.Items.Add(gio);
                }

                cboGio.Enabled = true;
                cboGio.SelectedIndex = -1;
                bool timThay = false;
                if (muonChon.HasValue)
                {
                    for (int i = 0; i < cboGio.Items.Count; i++)
                    {
                        if (cboGio.Items[i] is TimeSpan gio && gio == muonChon.Value)
                        {
                            cboGio.SelectedIndex = i;
                            timThay = true;
                            break;
                        }
                    }
                }

                if (lanDau && banGoc != null && !timThay)
                {
                    lblThongBao.Text = ThongBaoGioCuKhongKhaDung;
                    lblThongBao.ForeColor = UITheme.WarningInk;
                    loiGioHienTai = ThongBaoGioCuKhongKhaDung;
                }
            }
            finally
            {
                cboGio.EndUpdate();
            }
        }

        private void HienThongBaoKhungGio(string thongBao, string moTaDayDu = null)
        {
            cboGio.BeginUpdate();
            try
            {
                cboGio.Items.Clear();
                cboGio.SelectedIndex = -1;
                cboGio.PlaceholderText = thongBao ?? string.Empty;
                cboGio.CoLoi = false;
                cboGio.Enabled = false;
                string moTa = moTaDayDu ?? thongBao ?? string.Empty;
                cboGio.AccessibleDescription = moTa;
                goiY.SetToolTip(cboGio, moTa);
            }
            finally
            {
                cboGio.EndUpdate();
            }
        }

        private void CapNhatNutLuu()
        {
            btnLuu.Enabled = !dangLuu && !dangTaiKhungGio && LoiQuyen == null;
        }

        private void MatQuyen(string thongBao)
        {
            LoiQuyen = thongBao;
            bangTruong.Visible = false;
            loiNhap.Clear();
            CapNhatNutLuu();
            DialogResult = DialogResult.Abort;
        }

        private static BacSiChonLichHenDTO TaoBacSiTuBanGoc(LichHenHienThiDTO hoSo)
        {
            return new BacSiChonLichHenDTO
            {
                MaBacSi = hoSo.Ca.MaBacSi, HoTen = hoSo.TenBacSi, TenChuyenKhoa = hoSo.TenChuyenKhoa,
                DangLamViec = hoSo.BacSiDangLamViec
            };
        }

        private async void Luu_Click(object sender, EventArgs e)
        {
            if (dangLuu || dangTaiKhungGio || LoiQuyen != null)
            {
                return;
            }

            bool taiLaiKhungGio = false;
            try
            {
                var loi = new Dictionary<string, string>();
                LichHenDTO lichHen = DocNhap(loi);
                foreach (var muc in LichHenBLL.KiemTraNhap(lichHen))
                {
                    if (!loi.ContainsKey(muc.Key))
                    {
                        loi.Add(muc.Key, muc.Value);
                    }
                }

                HienThiLoi(loi, string.Empty);
                if (loi.Count != 0)
                {
                    return;
                }

                dangLuu = true;
                bangTruong.Enabled = btnHuy.Enabled = false;
                CapNhatNutLuu();
                lblThongBao.ForeColor = UITheme.Muted;
                lblThongBao.Text = "Đang lưu lịch hẹn…";
                if (banGoc == null)
                {
                    await LichHenBLL.ThemAsync(lichHen, CancellationToken.None);
                }
                else
                {
                    await LichHenBLL.SuaAsync(banGoc.Ca, lichHen, CancellationToken.None);
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                LoiQuyen = ex.Message;
                bangTruong.Visible = false;
                loiNhap.Clear();
                return;
            }
            catch (LoiLichHen ex)
            {
                bangTruong.Enabled = true;
                taiLaiKhungGio = true;
                HienThiLoi(ex.LoiTheoTruong, ex.Message);
                return;
            }
            finally
            {
                dangLuu = false;
                if (LoiQuyen != null)
                {
                    DialogResult = DialogResult.Abort;
                }
                else
                {
                    bangTruong.Enabled = btnHuy.Enabled = true;
                    CapNhatNutLuu();
                    if (taiLaiKhungGio)
                    {
                        LenLichTaiKhungGio();
                    }
                }
            }

            DialogResult = DialogResult.OK;
        }

        private LichHenDTO DocNhap(Dictionary<string, string> loi)
        {
            DateTime ngay = default(DateTime);
            if (!GiaoDienLichLamViec.DocNgay(txtNgay.Text, out ngay))
            {
                loi.Add(nameof(LichHenDTO.NgayKham), "Nhập ngày hợp lệ theo định dạng dd/MM/yyyy.");
            }

            TimeSpan gio = default(TimeSpan);
            if (!(cboGio.SelectedItem is TimeSpan gioChon))
            {
                loi.Add(nameof(LichHenDTO.GioKham), "Vui lòng chọn giờ khám từ danh sách khung giờ khả dụng.");
            }
            else
            {
                gio = gioChon;
            }

            return new LichHenDTO
            {
                MaBacSi = (cboBacSi.SelectedItem as BacSiChonLichHenDTO)?.MaBacSi ?? 0,
                MaBenhNhan = (cboBenhNhan.SelectedItem as BenhNhanChonLichHenDTO)?.MaBenhNhan ?? 0,
                NgayKham = ngay,
                GioKham = gio,
                LyDoKham = txtLyDo.Text,
                GhiChu = txtGhiChu.Text
            };
        }

        private void HienThiLoi(IReadOnlyDictionary<string, string> loi, string thongBao)
        {
            var cacTruong = new (string Ten, Control Truong)[]
            {
                (nameof(LichHenDTO.MaBacSi), cboBacSi), (nameof(LichHenDTO.MaBenhNhan), cboBenhNhan),
                (nameof(LichHenDTO.NgayKham), txtNgay), (nameof(LichHenDTO.GioKham), cboGio),
                (nameof(LichHenDTO.LyDoKham), txtLyDo), (nameof(LichHenDTO.GhiChu), txtGhiChu)
            };
            loiNhap.Clear();
            foreach (var muc in cacTruong)
            {
                if (muc.Truong is OLuaChonLichHen chon)
                {
                    chon.CoLoi = false;
                }
            }

            loiGioHienTai = null;
            Control truongDau = null;
            foreach (var muc in cacTruong)
            {
                if (loi != null && loi.TryGetValue(muc.Ten, out string chu))
                {
                    if (muc.Truong is OLuaChonLichHen chon)
                    {
                        chon.CoLoi = true;
                    }
                    else
                    {
                        loiNhap.SetError(muc.Truong, chu);
                    }

                    if (muc.Ten == nameof(LichHenDTO.GioKham))
                    {
                        loiGioHienTai = chu;
                    }

                    if (truongDau == null)
                    {
                        truongDau = muc.Truong;
                        thongBao = chu;
                    }
                }
            }

            bool coLoi = !string.IsNullOrEmpty(thongBao);
            lblThongBao.ForeColor = coLoi ? UITheme.Danger : UITheme.Muted;
            lblThongBao.Text = thongBao ?? string.Empty;
            if (truongDau != null)
            {
                pnlCuon.ScrollControlIntoView(truongDau);
                if (truongDau is ModernTextField txt)
                {
                    txt.FocusInput();
                }
                else
                {
                    truongDau.Focus();
                }
            }
        }
    }
}
