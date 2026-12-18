using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using LEOCare.BLL;
using LEOCare.Models;

namespace LEOCare.GUI
{
    public partial class FrmBacSi : Form
    {
        private enum LoaiDieuHuong
        {
            Menu,
            NguCanh
        }

        private sealed class ManhDuongDan
        {
            public string Nhan { get; set; }
            public bool LaMenu { get; set; }
            public bool LaHienTai { get; set; }
            public DieuHuongEntry EntryDich { get; set; }

            public ManhDuongDan SaoChep()
            {
                return new ManhDuongDan
                {
                    Nhan = Nhan,
                    LaMenu = LaMenu,
                    LaHienTai = LaHienTai,
                    EntryDich = EntryDich
                };
            }
        }

        private sealed class DieuHuongEntry
        {
            public ModernButton Menu { get; set; }
            public string TieuDe { get; set; }
            public LoaiDieuHuong Loai { get; set; }
            public UserControl NoiDung { get; set; }
            public List<ManhDuongDan> DuongDan { get; } = new List<ManhDuongDan>();
            public UcLichKhamCuaToi.TrangThaiLichKhamCuaToi TrangThaiLichKham { get; set; }
            public UcQuanLyBuoiKham.TrangThaiQuanLyBuoiKham TrangThaiQuanLy { get; set; }
            public UcLichSuKhamBacSi.TrangThaiLichSuKham TrangThaiLichSu { get; set; }
            public UcKeDonThuocBacSi.TrangThaiKeDonThuocBacSi TrangThaiKeDon { get; set; }
        }

        private readonly CancellationTokenSource vongDoi = new CancellationTokenSource();
        private readonly ToolTip goiYBreadcrumb = new ToolTip();
        private readonly List<DieuHuongEntry> lichSuManHinh = new List<DieuHuongEntry>();
        private ModernButton menuHienTai;
        private UserControl noiDungHienTai;
        private bool dangDieuHuongKeDon;
        private bool dangDieuHuongBatDauKham;
        private bool dangXuLyBreadcrumb;

        internal event EventHandler DangXuat;

        public FrmBacSi()
        {
            InitializeComponent();
            DoubleBuffered = true;
            DatKichThuocBreadcrumb();
            Load += (sender, e) => DatKichThuocBreadcrumb();
            DpiChanged += (sender, e) => DatKichThuocBreadcrumb();
        }

        internal void NapPhien()
        {
            TaiKhoanBLL.YeuCauVaiTro(TaiKhoanBLL.VaiTroBacSi);
            lblNguoiDung.Text = "Xin chào, Bác sĩ";
            lblChuyenKhoa.Text = "Đang xác minh hồ sơ…";
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            CapNhatNgayHienTai();
        }

        protected override async void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (DesignMode)
            {
                return;
            }

            CapNhatNgayHienTai();
            tmrNgayHienTai.Start();
            btnTongQuan.PerformClick();
            try
            {
                await TaiHoSoBacSiAsync();
            }
            catch (Exception ex)
            {
                // Không để lỗi ngoài dự kiến làm sập form; ghi log để không che giấu ngoại lệ.
                System.Diagnostics.Trace.TraceError(ex.ToString());
            }
        }

        private void tmrNgayHienTai_Tick(object sender, EventArgs e)
        {
            CapNhatNgayHienTai();
        }

        private void CapNhatNgayHienTai()
        {
            DateTime homNay = DateTime.UtcNow.AddHours(7);
            lblNgayHienTai.Text = homNay.ToString("dddd, dd/MM/yyyy", CultureInfo.GetCultureInfo("vi-VN"));
        }

        private void DatKichThuocBreadcrumb()
        {
            if (btnQuayLai == null)
            {
                return;
            }

            GiaoDienLichLamViec.DatRongNut(btnQuayLai, DeviceDpi);
        }

        private async Task TaiHoSoBacSiAsync()
        {
            try
            {
                BacSiLichKhamDTO hoSo = await LichKhamBacSiBLL.TaiHoSoBacSiAsync(vongDoi.Token);
                if (IsDisposed || Disposing || vongDoi.IsCancellationRequested)
                {
                    return;
                }

                HienThiHoSo(hoSo);
            }
            catch (OperationCanceledException) when (vongDoi.IsCancellationRequested)
            {
                // Form đã đóng.
            }
            catch (LoiXacMinhBacSiException ex)
            {
                if (!IsDisposed && !Disposing && !vongDoi.IsCancellationRequested)
                {
                    HienThiLoiXacMinh(ex);
                }
            }
            catch (UnauthorizedAccessException)
            {
                if (!IsDisposed && !Disposing && !vongDoi.IsCancellationRequested)
                {
                    lblNguoiDung.Text = "Không có quyền truy cập";
                    lblChuyenKhoa.Text = "Phiên đăng nhập không hợp lệ";
                }
            }
            catch (LichKhamBacSiBLL.LoiLichKhamException ex)
            {
                if (!IsDisposed && !Disposing && !vongDoi.IsCancellationRequested)
                {
                    lblNguoiDung.Text = "Không thể tải hồ sơ bác sĩ";
                    lblChuyenKhoa.Text = "Không thể tải chuyên khoa";
                    System.Diagnostics.Trace.TraceError(ex.ToString());
                }
            }
        }

        internal void CapNhatHoSoBacSi(BacSiLichKhamDTO hoSo)
        {
            if (IsDisposed || Disposing || hoSo == null)
            {
                return;
            }

            if (InvokeRequired)
            {
                BeginInvoke(new Action<BacSiLichKhamDTO>(CapNhatHoSoBacSi), hoSo);
                return;
            }

            HienThiHoSo(hoSo);
        }

        private void HienThiHoSo(BacSiLichKhamDTO hoSo)
        {
            string hoTen = hoSo?.HoTen?.Trim();
            lblNguoiDung.Text = string.IsNullOrEmpty(hoTen)
                ? "Xin chào, Bác sĩ"
                : "Xin chào, Bác sĩ " + hoTen;
            string chuyenKhoa = hoSo?.TenChuyenKhoa?.Trim();
            lblChuyenKhoa.Text = string.IsNullOrEmpty(chuyenKhoa)
                ? "Chưa cập nhật chuyên khoa"
                : "Chuyên khoa: " + chuyenKhoa;
        }

        private void HienThiLoiXacMinh(LoiXacMinhBacSiException ex)
        {
            switch (ex.LyDo)
            {
                case LyDoXacMinhBacSi.ThieuHoSoBacSi:
                    lblNguoiDung.Text = "Chưa liên kết hồ sơ bác sĩ";
                    lblChuyenKhoa.Text = "Tài khoản chưa liên kết hồ sơ bác sĩ";
                    break;
                case LyDoXacMinhBacSi.TrungHoSoBacSi:
                    lblNguoiDung.Text = "Liên kết hồ sơ không hợp lệ";
                    lblChuyenKhoa.Text = "Tài khoản liên kết nhiều hồ sơ bác sĩ";
                    break;
                case LyDoXacMinhBacSi.SaiVaiTro:
                    lblNguoiDung.Text = "Không có quyền truy cập";
                    lblChuyenKhoa.Text = "Tài khoản không có vai trò bác sĩ";
                    break;
                default:
                    lblNguoiDung.Text = "Tài khoản bác sĩ không hoạt động";
                    lblChuyenKhoa.Text = "Không thể xác minh tài khoản";
                    break;
            }
        }

        private static void HuyTaiDuLieuNoiDung(UserControl uc)
        {
            if (uc is UcDashboardBacSi dashboard)
            {
                dashboard.HuyTaiDuLieu();
            }
            else if (uc is UcQuanLyBuoiKham buoiKham)
            {
                buoiKham.HuyTaiDuLieu();
            }
            else if (uc is UcLichSuKhamBacSi lichSu)
            {
                lichSu.HuyTaiDuLieu();
            }
            else if (uc is UcKeDonThuocBacSi keDon)
            {
                keDon.HuyTaiDuLieu();
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (!e.Cancel)
            {
                foreach (DieuHuongEntry entry in lichSuManHinh)
                {
                    if (entry.NoiDung != null)
                    {
                        HuyTaiDuLieuNoiDung(entry.NoiDung);
                    }
                }

                vongDoi.Cancel();
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            tmrNgayHienTai.Stop();
            pnlNoiDung.Controls.Clear();
            foreach (DieuHuongEntry entry in lichSuManHinh)
            {
                if (entry.NoiDung != null)
                {
                    if (!entry.NoiDung.IsDisposed)
                    {
                        entry.NoiDung.Dispose();
                    }

                    entry.NoiDung = null;
                }
            }

            lichSuManHinh.Clear();
            noiDungHienTai = null;
            goiYBreadcrumb.Dispose();
            vongDoi.Dispose();
            base.OnFormClosed(e);
        }

        private DieuHuongEntry LayEntryHienTai()
        {
            return lichSuManHinh.Count == 0 ? null : lichSuManHinh[lichSuManHinh.Count - 1];
        }

        private int TimViTriEntryTheoMenu(ModernButton menu)
        {
            for (int i = lichSuManHinh.Count - 1; i >= 0; i--)
            {
                if (ReferenceEquals(lichSuManHinh[i].Menu, menu))
                {
                    return i;
                }
            }

            return -1;
        }

        private void LuuTrangThaiManHinhHienTai()
        {
            DieuHuongEntry entry = LayEntryHienTai();
            UserControl uc = noiDungHienTai;
            if (entry == null || uc == null || uc.IsDisposed)
            {
                return;
            }

            if (uc is UcLichKhamCuaToi lichKham)
            {
                entry.TrangThaiLichKham = lichKham.LayTrangThai();
            }
            else if (uc is UcQuanLyBuoiKham buoiKham)
            {
                entry.TrangThaiQuanLy = buoiKham.LayTrangThai();
            }
            else if (uc is UcLichSuKhamBacSi lichSu)
            {
                entry.TrangThaiLichSu = lichSu.LayTrangThai();
            }
            else if (uc is UcKeDonThuocBacSi keDon)
            {
                entry.TrangThaiKeDon = keDon.LayTrangThai();
            }
        }

        private void GiaiPhongNoiDungCuaEntry(DieuHuongEntry entry)
        {
            if (entry == null || entry.NoiDung == null)
            {
                return;
            }

            UserControl uc = entry.NoiDung;
            entry.NoiDung = null;
            if (pnlNoiDung.Controls.Contains(uc))
            {
                pnlNoiDung.Controls.Remove(uc);
            }

            HuyTaiDuLieuNoiDung(uc);
            if (!uc.IsDisposed)
            {
                uc.Dispose();
            }

            if (ReferenceEquals(noiDungHienTai, uc))
            {
                noiDungHienTai = null;
            }
        }

        private void ChuanBiRoiManHinhHienTai()
        {
            LuuTrangThaiManHinhHienTai();
            DieuHuongEntry hienTai = LayEntryHienTai();
            if (hienTai != null)
            {
                GiaiPhongNoiDungCuaEntry(hienTai);
            }

            noiDungHienTai = null;
        }

        private UserControl TaoNoiDungTuMenu(ModernButton menu)
        {
            if (menu == btnTongQuan)
            {
                return new UcDashboardBacSi();
            }

            if (menu == btnLichKham)
            {
                return new UcLichKhamCuaToi();
            }

            if (menu == btnQuanLyBuoiKham)
            {
                return new UcQuanLyBuoiKham();
            }

            if (menu == btnLichSuKham)
            {
                return new UcLichSuKhamBacSi();
            }

            if (menu == btnKeDonThuoc)
            {
                return new UcKeDonThuocBacSi();
            }

            return TaoTrangDangPhatTrien();
        }

        private UserControl TaoNoiDungTuEntry(DieuHuongEntry entry)
        {
            if (entry.Menu == btnLichKham && entry.TrangThaiLichKham != null)
            {
                return new UcLichKhamCuaToi(entry.TrangThaiLichKham);
            }

            if (entry.Menu == btnQuanLyBuoiKham && entry.TrangThaiQuanLy != null)
            {
                return new UcQuanLyBuoiKham(entry.TrangThaiQuanLy);
            }

            if (entry.Menu == btnLichSuKham && entry.TrangThaiLichSu != null)
            {
                return new UcLichSuKhamBacSi(entry.TrangThaiLichSu);
            }

            if (entry.Menu == btnKeDonThuoc && entry.TrangThaiKeDon != null)
            {
                return new UcKeDonThuocBacSi(entry.TrangThaiKeDon);
            }

            return TaoNoiDungTuMenu(entry.Menu);
        }

        private void HienThiNoiDung(DieuHuongEntry entry)
        {
            if (entry == null)
            {
                return;
            }

            for (int i = pnlNoiDung.Controls.Count - 1; i >= 0; i--)
            {
                Control c = pnlNoiDung.Controls[i];
                if (!ReferenceEquals(c, entry.NoiDung))
                {
                    pnlNoiDung.Controls.Remove(c);
                }
            }

            noiDungHienTai = entry.NoiDung;
            if (noiDungHienTai != null && !pnlNoiDung.Controls.Contains(noiDungHienTai))
            {
                noiDungHienTai.Dock = DockStyle.Fill;
                pnlNoiDung.Controls.Add(noiDungHienTai);
            }

            foreach (ModernButton nut in new[]
                     {
                         btnTongQuan, btnLichKham, btnQuanLyBuoiKham, btnLichSuKham, btnKeDonThuoc
                     })
            {
                nut.Active = ReferenceEquals(nut, entry.Menu);
            }

            menuHienTai = entry.Menu;
            lblTieuDe.Text = string.IsNullOrEmpty(entry.TieuDe)
                ? (entry.Menu == null ? string.Empty : entry.Menu.Text)
                : entry.TieuDe;
            CapNhatBreadcrumb(entry);
        }

        private void DangKyQuanLyBuoiKham(UcQuanLyBuoiKham buoiKham, DieuHuongEntry entry)
        {
            buoiKham.DaXacMinhBacSi += CapNhatHoSoBacSi;
            buoiKham.YeuCauKeDonThuoc += MoKeDonTuPhieuKham;
            buoiKham.DuLieuDaThayDoi += () => DanhDauDuLieuThayDoi(entry, false);
        }

        private void DangKyKeDon(UcKeDonThuocBacSi keDon, DieuHuongEntry entry)
        {
            keDon.DaXacMinhBacSi += CapNhatHoSoBacSi;
            keDon.DuLieuDaThayDoi += () => DanhDauDuLieuThayDoi(entry, true);
        }

        private async Task DangKyVaTaiAsync(DieuHuongEntry entry)
        {
            if (entry == null || entry.NoiDung == null)
            {
                return;
            }

            if (entry.NoiDung is UcDashboardBacSi dashboard)
            {
                dashboard.DaXacMinhBacSi += CapNhatHoSoBacSi;
                dashboard.YeuCauBatDauKham += ma => MoBatDauKhamTuLichHen(ma, true);
                await dashboard.TaiLanDauAsync();
            }
            else if (entry.NoiDung is UcLichKhamCuaToi lichKham)
            {
                lichKham.DaXacMinhBacSi += CapNhatHoSoBacSi;
                lichKham.YeuCauBatDauKham += ma => MoBatDauKhamTuLichHen(ma, false);
                lichKham.YeuCauBatDauKhamTuChiTiet += ma => MoBatDauKhamTuLichHen(ma, true);
                await lichKham.TaiLanDauAsync();
            }
            else if (entry.NoiDung is UcQuanLyBuoiKham buoiKham)
            {
                DangKyQuanLyBuoiKham(buoiKham, entry);
                await buoiKham.TaiLanDauAsync();
            }
            else if (entry.NoiDung is UcLichSuKhamBacSi lichSu)
            {
                lichSu.DaXacMinhBacSi += CapNhatHoSoBacSi;
                lichSu.YeuCauKeDonThuoc += MoKeDonTuPhieuKham;
                await lichSu.TaiLanDauAsync();
            }
            else if (entry.NoiDung is UcKeDonThuocBacSi keDon)
            {
                DangKyKeDon(keDon, entry);
                await keDon.TaiLanDauAsync();
            }
        }

        private void DanhDauDuLieuThayDoi(DieuHuongEntry nguon, bool chiKeDon)
        {
            if (IsDisposed || Disposing)
            {
                return;
            }

            foreach (DieuHuongEntry entry in lichSuManHinh)
            {
                if (ReferenceEquals(entry, nguon))
                {
                    continue;
                }

                if (chiKeDon && !ReferenceEquals(entry.Menu, btnKeDonThuoc))
                {
                    continue;
                }

                if (entry.TrangThaiLichKham != null)
                {
                    entry.TrangThaiLichKham.CanTaiLai = true;
                }

                if (entry.TrangThaiQuanLy != null)
                {
                    entry.TrangThaiQuanLy.CanTaiLai = true;
                }

                if (entry.TrangThaiLichSu != null)
                {
                    entry.TrangThaiLichSu.CanTaiLai = true;
                }

                if (entry.TrangThaiKeDon != null)
                {
                    entry.TrangThaiKeDon.CanTaiLai = true;
                }
            }
        }

        private List<ManhDuongDan> TaoDuongDanTuNguon(DieuHuongEntry nguon)
        {
            var duongDan = new List<ManhDuongDan>();
            if (nguon == null)
            {
                return duongDan;
            }

            foreach (ManhDuongDan manh in nguon.DuongDan)
            {
                duongDan.Add(manh.SaoChep());
            }

            if (duongDan.Count == 0)
            {
                duongDan.Add(new ManhDuongDan
                {
                    Nhan = nguon.TieuDe,
                    LaMenu = true,
                    LaHienTai = false,
                    EntryDich = nguon
                });
            }
            else
            {
                ManhDuongDan cuoi = duongDan[duongDan.Count - 1];
                cuoi.LaHienTai = false;
                cuoi.EntryDich = nguon;
            }

            return duongDan;
        }

        private List<ManhDuongDan> TaoDuongDanNguCanh(DieuHuongEntry nguon, string nhanTrungGian, string nhanDich)
        {
            List<ManhDuongDan> duongDan = TaoDuongDanTuNguon(nguon);
            if (!string.IsNullOrEmpty(nhanTrungGian))
            {
                duongDan.Add(new ManhDuongDan
                {
                    Nhan = nhanTrungGian,
                    LaMenu = false,
                    LaHienTai = false,
                    EntryDich = nguon
                });
            }

            duongDan.Add(new ManhDuongDan
            {
                Nhan = nhanDich,
                LaMenu = false,
                LaHienTai = true,
                EntryDich = null
            });
            return duongDan;
        }

        private void CapNhatBreadcrumb(DieuHuongEntry entry)
        {
            if (thanhBreadcrumb == null)
            {
                return;
            }

            thanhBreadcrumb.SuspendLayout();
            try
            {
                while (thanhBreadcrumb.Controls.Count > 0)
                {
                    Control cu = thanhBreadcrumb.Controls[0];
                    thanhBreadcrumb.Controls.RemoveAt(0);
                    cu.Dispose();
                }

                if (entry != null && entry.DuongDan != null)
                {
                    for (int i = 0; i < entry.DuongDan.Count; i++)
                    {
                        ManhDuongDan manh = entry.DuongDan[i];
                        if (i > 0)
                        {
                            thanhBreadcrumb.Controls.Add(new Label
                            {
                                AutoSize = true,
                                Text = "›",
                                ForeColor = UITheme.Muted,
                                BackColor = UITheme.Surface,
                                Font = new Font("Segoe UI", 9F),
                                Margin = new Padding(7, 5, 7, 0),
                                UseMnemonic = false
                            });
                        }

                        bool coTheBam = !manh.LaHienTai && manh.EntryDich != null &&
                            lichSuManHinh.Contains(manh.EntryDich);
                        if (coTheBam)
                        {
                            var link = new LinkLabel
                            {
                                AutoSize = true,
                                Text = manh.Nhan ?? string.Empty,
                                Font = new Font("Segoe UI", 9F, manh.LaMenu ? FontStyle.Bold : FontStyle.Regular),
                                LinkColor = manh.LaMenu ? UITheme.Navy : UITheme.Teal,
                                ActiveLinkColor = manh.LaMenu ? UITheme.Teal : UITheme.TealHover,
                                VisitedLinkColor = manh.LaMenu ? UITheme.Navy : UITheme.Teal,
                                LinkBehavior = LinkBehavior.HoverUnderline,
                                BackColor = UITheme.Surface,
                                Margin = new Padding(0, 4, 0, 0),
                                UseMnemonic = false,
                                TabStop = true
                            };
                            if (link.Text.Length > 0)
                            {
                                link.LinkArea = new LinkArea(0, link.Text.Length);
                            }

                            DieuHuongEntry dich = manh.EntryDich;
                            link.LinkClicked += (sender, e) =>
                            {
                                if (!dangXuLyBreadcrumb)
                                {
                                    _ = QuayLaiBreadcrumbAsync(dich);
                                }
                            };
                            goiYBreadcrumb.SetToolTip(link, manh.LaMenu
                                ? "Màn hình menu: " + manh.Nhan
                                : "Ngữ cảnh: " + manh.Nhan + " — quay lại màn hình cha");
                            thanhBreadcrumb.Controls.Add(link);
                        }
                        else
                        {
                            var nhan = new Label
                            {
                                AutoSize = true,
                                Text = manh.Nhan ?? string.Empty,
                                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                                ForeColor = UITheme.Navy,
                                BackColor = UITheme.Surface,
                                Margin = new Padding(0, 4, 0, 0),
                                UseMnemonic = false
                            };
                            goiYBreadcrumb.SetToolTip(nhan, manh.Nhan ?? string.Empty);
                            thanhBreadcrumb.Controls.Add(nhan);
                        }
                    }
                }
            }
            finally
            {
                thanhBreadcrumb.ResumeLayout(true);
            }

            bool laNguCanh = entry != null && entry.Loai == LoaiDieuHuong.NguCanh;
            if (lblLoaiDieuHuong != null)
            {
                lblLoaiDieuHuong.Text = laNguCanh ? "Ngữ cảnh" : "Menu";
                lblLoaiDieuHuong.ForeColor = laNguCanh ? UITheme.Teal : UITheme.Navy;
                lblLoaiDieuHuong.BackColor = laNguCanh ? UITheme.TealLight : UITheme.NeutralButton;
                goiYBreadcrumb.SetToolTip(lblLoaiDieuHuong, laNguCanh
                    ? "Điều hướng theo ngữ cảnh nghiệp vụ"
                    : "Điều hướng qua menu bên trái");
            }

            if (btnQuayLai != null)
            {
                btnQuayLai.Enabled = lichSuManHinh.Count > 1 && !dangXuLyBreadcrumb;
                goiYBreadcrumb.SetToolTip(btnQuayLai, lichSuManHinh.Count > 1
                    ? "Quay lại " + lichSuManHinh[lichSuManHinh.Count - 2].TieuDe
                    : "Không có màn hình trước đó");
            }
        }

        private async void btnMenu_Click(object sender, EventArgs e)
        {
            var menu = sender as ModernButton;
            if (menu == null || dangXuLyBreadcrumb || dangDieuHuongKeDon || dangDieuHuongBatDauKham)
            {
                return;
            }

            if (ReferenceEquals(menu, menuHienTai))
            {
                return;
            }

            int viTriDaCo = TimViTriEntryTheoMenu(menu);
            if (viTriDaCo >= 0 && viTriDaCo < lichSuManHinh.Count - 1)
            {
                await QuayLaiDenEntryAsync(lichSuManHinh[viTriDaCo]);
                return;
            }

            var entry = new DieuHuongEntry
            {
                Menu = menu,
                TieuDe = menu.Text,
                Loai = LoaiDieuHuong.Menu
            };
            entry.DuongDan.Add(new ManhDuongDan
            {
                Nhan = menu.Text,
                LaMenu = true,
                LaHienTai = true,
                EntryDich = null
            });
            entry.NoiDung = TaoNoiDungTuMenu(menu);
            ChuanBiRoiManHinhHienTai();
            lichSuManHinh.Add(entry);
            HienThiNoiDung(entry);
            await DangKyVaTaiAsync(entry);
        }

        private async void btnQuayLai_Click(object sender, EventArgs e)
        {
            if (dangXuLyBreadcrumb || dangDieuHuongKeDon || dangDieuHuongBatDauKham)
            {
                return;
            }

            if (lichSuManHinh.Count <= 1)
            {
                return;
            }

            await QuayLaiDenEntryAsync(lichSuManHinh[lichSuManHinh.Count - 2]);
        }

        private async Task QuayLaiBreadcrumbAsync(DieuHuongEntry dich)
        {
            if (dangXuLyBreadcrumb || dangDieuHuongKeDon || dangDieuHuongBatDauKham)
            {
                return;
            }

            await QuayLaiDenEntryAsync(dich);
        }

        private async Task QuayLaiDenEntryAsync(DieuHuongEntry dich)
        {
            if (dich == null || dangXuLyBreadcrumb)
            {
                return;
            }

            int viTri = lichSuManHinh.IndexOf(dich);
            if (viTri < 0 || viTri >= lichSuManHinh.Count - 1)
            {
                return;
            }

            dangXuLyBreadcrumb = true;
            CapNhatBreadcrumb(LayEntryHienTai());
            try
            {
                for (int i = lichSuManHinh.Count - 1; i > viTri; i--)
                {
                    DieuHuongEntry bo = lichSuManHinh[i];
                    lichSuManHinh.RemoveAt(i);
                    GiaiPhongNoiDungCuaEntry(bo);
                }

                noiDungHienTai = null;
                if (dich.NoiDung == null)
                {
                    dich.NoiDung = TaoNoiDungTuEntry(dich);
                }

                HienThiNoiDung(dich);
                await DangKyVaTaiAsync(dich);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
            }
            finally
            {
                dangXuLyBreadcrumb = false;
                if (!IsDisposed && !Disposing)
                {
                    CapNhatBreadcrumb(LayEntryHienTai());
                }
            }
        }

        private void MoBatDauKhamTuLichHen(int maLichHen, bool coChiTietLich)
        {
            if (IsDisposed || Disposing || !IsHandleCreated || maLichHen <= 0)
            {
                return;
            }

            BeginInvoke(new Action(() => MoQuanLyBuoiKhamTheoLichHenAsync(maLichHen, coChiTietLich)));
        }

        private async void MoQuanLyBuoiKhamTheoLichHenAsync(int maLichHen, bool coChiTietLich)
        {
            if (IsDisposed || Disposing || maLichHen <= 0 || dangDieuHuongKeDon ||
                dangDieuHuongBatDauKham || dangXuLyBreadcrumb)
            {
                return;
            }

            DieuHuongEntry nguon = LayEntryHienTai();
            if (nguon == null)
            {
                return;
            }

            dangDieuHuongBatDauKham = true;
            try
            {
                var buoiKham = new UcQuanLyBuoiKham(maLichHen);
                var entry = new DieuHuongEntry
                {
                    Menu = btnQuanLyBuoiKham,
                    TieuDe = btnQuanLyBuoiKham.Text,
                    Loai = LoaiDieuHuong.NguCanh,
                    NoiDung = buoiKham
                };
                entry.DuongDan.AddRange(TaoDuongDanNguCanh(nguon,
                    coChiTietLich ? "Chi tiết lịch hẹn" : null, btnQuanLyBuoiKham.Text));
                DangKyQuanLyBuoiKham(buoiKham, entry);
                ChuanBiRoiManHinhHienTai();
                lichSuManHinh.Add(entry);
                HienThiNoiDung(entry);
                await buoiKham.TaiLanDauAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
            }
            finally
            {
                dangDieuHuongBatDauKham = false;
            }
        }

        private void MoKeDonTuPhieuKham(int maPhieuKham)
        {
            if (IsDisposed || Disposing || !IsHandleCreated || maPhieuKham <= 0)
            {
                return;
            }

            BeginInvoke(new Action(() => MoKeDonThuocTheoPhieuKhamAsync(maPhieuKham)));
        }

        private async void MoKeDonThuocTheoPhieuKhamAsync(int maPhieuKham)
        {
            if (IsDisposed || Disposing || maPhieuKham <= 0 || dangDieuHuongKeDon ||
                dangDieuHuongBatDauKham || dangXuLyBreadcrumb)
            {
                return;
            }

            DieuHuongEntry nguon = LayEntryHienTai();
            if (nguon == null)
            {
                return;
            }

            dangDieuHuongKeDon = true;
            try
            {
                var keDon = new UcKeDonThuocBacSi(maPhieuKham);
                var entry = new DieuHuongEntry
                {
                    Menu = btnKeDonThuoc,
                    TieuDe = btnKeDonThuoc.Text,
                    Loai = LoaiDieuHuong.NguCanh,
                    NoiDung = keDon
                };
                entry.DuongDan.AddRange(TaoDuongDanNguCanh(nguon, "Chi tiết Phiếu khám", btnKeDonThuoc.Text));
                DangKyKeDon(keDon, entry);
                ChuanBiRoiManHinhHienTai();
                lichSuManHinh.Add(entry);
                HienThiNoiDung(entry);
                await keDon.TaiLanDauAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
            }
            finally
            {
                dangDieuHuongKeDon = false;
            }
        }

        private static UserControl TaoTrangDangPhatTrien()
        {
            var trang = new UserControl { BackColor = UITheme.Background };
            trang.Controls.Add(new Label
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                UseMnemonic = false,
                ForeColor = UITheme.Muted,
                BackColor = Color.Transparent,
                Text = "Chức năng đang phát triển."
            });
            return trang;
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            DangXuat?.Invoke(this, e);
        }
    }
}
