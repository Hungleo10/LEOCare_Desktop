using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using LEOCare.BLL;
using LEOCare.Models;

namespace LEOCare.GUI
{
    internal sealed class KetQuaXuatPhieuKhamPdf
    {
        internal bool DaHuy { get; private set; }
        internal bool ThanhCong { get; private set; }
        internal string DuongDan { get; private set; }
        internal string ThongBao { get; private set; }

        internal static KetQuaXuatPhieuKhamPdf Huy()
        {
            return new KetQuaXuatPhieuKhamPdf { DaHuy = true };
        }

        internal static KetQuaXuatPhieuKhamPdf ThatBai(string thongBao)
        {
            return new KetQuaXuatPhieuKhamPdf { ThongBao = thongBao };
        }

        internal static KetQuaXuatPhieuKhamPdf TaoThanhCong(string duongDan)
        {
            return new KetQuaXuatPhieuKhamPdf { ThanhCong = true, DuongDan = duongDan };
        }
    }

    internal static class InPhieuKhamBacSi
    {
        internal const string ThongBaoInTrucTiep =
            "Chức năng in trực tiếp chưa được hỗ trợ. Bạn có thể xuất PDF và in từ tệp đã lưu.";

        private const string TenMayInPdf = "Microsoft Print to PDF";
        private const int SoLanChoPdf = 80;
        private const int ThoiGianChoPdfMs = 250;

        internal sealed class LoiInPhieuKhamException : InvalidOperationException
        {
            internal LoiInPhieuKhamException(string thongBao) : base(thongBao)
            {
            }
        }

        internal static async Task<PhieuKhamInBacSi> TaiDuLieuAsync(int maPhieuKham, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            if (maPhieuKham <= 0)
            {
                throw new LoiInPhieuKhamException("Mã phiếu khám không hợp lệ.");
            }

            LichSuKhamBacSiDTO chiTiet = await LichSuKhamBacSiBLL.TaiChiTietAsync(maPhieuKham, token)
                .ConfigureAwait(false);
            token.ThrowIfCancellationRequested();
            DieuHuongKeDonBacSiDTO dieuHuong = await KeDonThuocBacSiBLL
                .TaiDieuHuongKeDonAsync(maPhieuKham, token).ConfigureAwait(false);
            token.ThrowIfCancellationRequested();

            DonThuocBacSiChiTietDTO donThuoc = null;
            if (dieuHuong != null && dieuHuong.MaDonThuoc.HasValue &&
                string.Equals(dieuHuong.TrangThaiDon, TrangThaiDonThuoc.HoanTat, StringComparison.Ordinal))
            {
                DonThuocBacSiChiTietDTO tam = await KeDonThuocBacSiBLL
                    .TaiChiTietDonAsync(dieuHuong.MaDonThuoc.Value, token).ConfigureAwait(false);
                if (CoDuaDonVaoTaiLieu(dieuHuong, tam, maPhieuKham))
                {
                    donThuoc = tam;
                }
            }

            return TaoModelIn(chiTiet, donThuoc);
        }

        internal static bool CoDuaDonVaoTaiLieu(DieuHuongKeDonBacSiDTO dieuHuong,
            DonThuocBacSiChiTietDTO chiTiet, int maPhieuKham)
        {
            return dieuHuong != null && dieuHuong.MaDonThuoc.HasValue &&
                string.Equals(dieuHuong.TrangThaiDon, TrangThaiDonThuoc.HoanTat, StringComparison.Ordinal) &&
                chiTiet != null && chiTiet.DonThuoc != null &&
                string.Equals(chiTiet.DonThuoc.TrangThai, TrangThaiDonThuoc.HoanTat, StringComparison.Ordinal) &&
                chiTiet.DonThuoc.MaPhieuKham == maPhieuKham;
        }

        private static PhieuKhamInBacSi TaoModelIn(LichSuKhamBacSiDTO chiTiet, DonThuocBacSiChiTietDTO donThuoc)
        {
            var model = new PhieuKhamInBacSi
            {
                MaPhieuKham = chiTiet.MaPhieuKham,
                MaLichHen = chiTiet.MaLichHen,
                MaBenhNhan = chiTiet.MaBenhNhan,
                TenBenhNhan = chiTiet.TenBenhNhan,
                NgaySinhBenhNhan = chiTiet.NgaySinhBenhNhan,
                GioiTinhBenhNhan = chiTiet.GioiTinhBenhNhan,
                SoDienThoaiBenhNhan = chiTiet.SoDienThoaiBenhNhan,
                DiaChiBenhNhan = chiTiet.DiaChiBenhNhan,
                TenBacSi = chiTiet.TenBacSi,
                TenChuyenKhoa = chiTiet.TenChuyenKhoa,
                NgayKham = chiTiet.NgayLapPhieuKham,
                LyDoKham = chiTiet.LyDoKham,
                TrieuChung = chiTiet.TrieuChung,
                ChanDoan = chiTiet.ChanDoan,
                GhiChu = chiTiet.GhiChu
            };

            if (donThuoc != null && donThuoc.DonThuoc != null)
            {
                var donIn = new DonThuocInBacSi
                {
                    MaDonThuoc = donThuoc.DonThuoc.MaDonThuoc,
                    NgayKeDon = donThuoc.DonThuoc.NgayKeDon,
                    GhiChu = donThuoc.DonThuoc.GhiChu
                };
                foreach (ChiTietDonThuocDTO dong in donThuoc.ChiTiet)
                {
                    donIn.Thuoc.Add(new ThuocInBacSi
                    {
                        TenThuoc = dong.TenThuoc,
                        DonViTinh = dong.DonViTinh,
                        SoLuong = dong.SoLuong,
                        CachDung = dong.CachDung
                    });
                }

                model.DonThuoc = donIn;
            }

            return model;
        }

        internal static async Task<string> XemTruocAsync(IWin32Window chuSoHuu, int maPhieuKham,
            CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            PrinterSettings mayIn = TimMayInChoXemTruoc();
            if (mayIn == null)
            {
                return "Không có trình điều khiển in hỗ trợ khổ A4 để dựng bản xem trước.";
            }

            PhieuKhamInBacSi duLieu = await TaiDuLieuAsync(maPhieuKham, token);
            token.ThrowIfCancellationRequested();
            UserSession phien = TaiKhoanBLL.PhienHienTai;
            Action kiemTraPhien = TaoKiemTraPhien(phien);
            kiemTraPhien();

            try
            {
                using (var trinhBay = new TrinhBayPhieuKhamBacSi(duLieu))
                using (PrintDocument taiLieu = TaoTaiLieu(mayIn, trinhBay, kiemTraPhien, token, true))
                using (var xemTruoc = new FrmXemTruocPhieuKhamBacSi(taiLieu, trinhBay))
                {
                    kiemTraPhien();
                    xemTruoc.ShowDialog(chuSoHuu);
                }

                return null;
            }
            catch (InvalidPrinterException)
            {
                return "Máy in không còn khả dụng để dựng bản xem trước.";
            }
            catch (Win32Exception)
            {
                return "Windows không thể dựng bản xem trước. Hãy kiểm tra trình điều khiển in.";
            }
            catch (ExternalException)
            {
                return "Không thể dựng bản xem trước trên thiết bị in hiện tại.";
            }
            catch (LoiInPhieuKhamException ex)
            {
                return ex.Message;
            }
            catch (InvalidOperationException ex)
            {
                return ex.Message;
            }
        }

        internal static async Task<KetQuaXuatPhieuKhamPdf> XuatPdfAsync(IWin32Window chuSoHuu, int maPhieuKham,
            CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            PrinterSettings mayIn = TaoMayInPdf();
            if (mayIn == null)
            {
                return KetQuaXuatPhieuKhamPdf.ThatBai(
                    "Microsoft Print to PDF không khả dụng hoặc không hỗ trợ khổ A4. Hãy bật máy in PDF trong Windows rồi thử lại.");
            }

            string dich;
            using (var dialog = new SaveFileDialog
            {
                Title = "Xuất phiếu khám sang PDF",
                Filter = "Tệp PDF (*.pdf)|*.pdf",
                DefaultExt = "pdf",
                AddExtension = true,
                OverwritePrompt = true,
                FileName = "LEOCare-Phieu-kham-" + maPhieuKham.ToString() + ".pdf"
            })
            {
                if (dialog.ShowDialog(chuSoHuu) != DialogResult.OK)
                {
                    return KetQuaXuatPhieuKhamPdf.Huy();
                }

                dich = dialog.FileName;
            }

            PhieuKhamInBacSi duLieu = await TaiDuLieuAsync(maPhieuKham, token);
            token.ThrowIfCancellationRequested();
            UserSession phien = TaiKhoanBLL.PhienHienTai;
            Action kiemTraPhien = TaoKiemTraPhien(phien);
            kiemTraPhien();
            return await XuatModelRaPdfAsync(duLieu, dich, kiemTraPhien, token);
        }

        internal static async Task<KetQuaXuatPhieuKhamPdf> XuatModelRaPdfAsync(PhieuKhamInBacSi duLieu,
            string dich, Action kiemTraPhien, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            kiemTraPhien = kiemTraPhien ?? (() => { });
            PrinterSettings mayIn = TaoMayInPdf();
            if (mayIn == null)
            {
                return KetQuaXuatPhieuKhamPdf.ThatBai(
                    "Microsoft Print to PDF không khả dụng hoặc không hỗ trợ khổ A4. Hãy bật máy in PDF trong Windows rồi thử lại.");
            }

            FileInfo tepDich;
            bool thayThe;
            long doDaiCu;
            DateTime mocCu;
            string tepTam = null;
            try
            {
                tepDich = new FileInfo(dich);
                thayThe = tepDich.Exists;
                doDaiCu = thayThe ? tepDich.Length : 0L;
                mocCu = thayThe ? tepDich.LastWriteTimeUtc : DateTime.MinValue;
                tepTam = Path.Combine(tepDich.DirectoryName, "LEOCare-" + Guid.NewGuid().ToString("N") + ".pdf");
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException ||
                ex is ArgumentException || ex is NotSupportedException)
            {
                return KetQuaXuatPhieuKhamPdf.ThatBai(
                    "Không thể truy cập đường dẫn PDF đã chọn. Hãy chọn thư mục khác.");
            }

            try
            {
                kiemTraPhien();
                mayIn.PrintToFile = true;
                mayIn.PrintFileName = tepTam;
                using (var trinhBay = new TrinhBayPhieuKhamBacSi(duLieu))
                using (PrintDocument taiLieu = TaoTaiLieu(mayIn, trinhBay, kiemTraPhien, token, false))
                {
                    token.ThrowIfCancellationRequested();
                    kiemTraPhien();
                    taiLieu.Print();
                }

                bool coPdf = false;
                for (int i = 0; i < SoLanChoPdf; i++)
                {
                    token.ThrowIfCancellationRequested();
                    if (DaLaPdfHopLe(tepTam))
                    {
                        coPdf = true;
                        break;
                    }

                    await Task.Delay(ThoiGianChoPdfMs, token);
                }

                if (!coPdf)
                {
                    return KetQuaXuatPhieuKhamPdf.ThatBai(
                        "Chưa xác nhận được tệp PDF tại vị trí tạm. Hãy kiểm tra Microsoft Print to PDF và thử lại.");
                }

                kiemTraPhien();
                try
                {
                    tepDich.Refresh();
                    if (thayThe)
                    {
                        if (!tepDich.Exists || tepDich.Length != doDaiCu || tepDich.LastWriteTimeUtc != mocCu)
                        {
                            return KetQuaXuatPhieuKhamPdf.ThatBai(
                                "Tệp đích đã thay đổi trong quá trình xuất nên không ghi đè. Hãy chọn tên tệp khác.");
                        }

                        File.Replace(tepTam, dich, null);
                    }
                    else
                    {
                        if (tepDich.Exists)
                        {
                            return KetQuaXuatPhieuKhamPdf.ThatBai(
                                "Tệp đích đã phát sinh trong quá trình xuất nên không ghi đè. Hãy chọn tên tệp khác.");
                        }

                        File.Move(tepTam, dich);
                    }
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException ||
                    ex is NotSupportedException || ex is ArgumentException)
                {
                    return KetQuaXuatPhieuKhamPdf.ThatBai(
                        "Không thể lưu tệp PDF vào đường dẫn đã chọn. Hãy kiểm tra quyền ghi và thử lại.");
                }

                if (!DaLaPdfHopLe(dich))
                {
                    return KetQuaXuatPhieuKhamPdf.ThatBai(
                        "Tệp đã được lưu nhưng chưa xác nhận được định dạng PDF: " + dich);
                }

                return KetQuaXuatPhieuKhamPdf.TaoThanhCong(dich);
            }
            catch (InvalidPrinterException)
            {
                return KetQuaXuatPhieuKhamPdf.ThatBai(
                    "Máy in PDF không còn khả dụng. Hãy kiểm tra Microsoft Print to PDF và thử lại.");
            }
            catch (Win32Exception ex) when (ex.NativeErrorCode == 1223 || ex.NativeErrorCode == 63)
            {
                return KetQuaXuatPhieuKhamPdf.Huy();
            }
            catch (Win32Exception)
            {
                return KetQuaXuatPhieuKhamPdf.ThatBai(
                    "Windows không thể thực hiện lệnh xuất PDF. Hãy kiểm tra Microsoft Print to PDF và thử lại.");
            }
            catch (ExternalException)
            {
                return KetQuaXuatPhieuKhamPdf.ThatBai(
                    "Không thể dùng Microsoft Print to PDF ở thời điểm hiện tại. Hãy thử lại.");
            }
            catch (LoiInPhieuKhamException ex)
            {
                return KetQuaXuatPhieuKhamPdf.ThatBai(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return KetQuaXuatPhieuKhamPdf.ThatBai(ex.Message);
            }
            finally
            {
                XoaTepTam(tepTam);
            }
        }

        private static Action TaoKiemTraPhien(UserSession phien)
        {
            return () =>
            {
                UserSession hienTai = TaiKhoanBLL.YeuCauVaiTro(TaiKhoanBLL.VaiTroBacSi);
                if (!ReferenceEquals(phien, hienTai))
                {
                    throw new UnauthorizedAccessException("Phiên đăng nhập đã thay đổi.");
                }
            };
        }

        private static PrintDocument TaoTaiLieu(PrinterSettings mayIn, TrinhBayPhieuKhamBacSi trinhBay,
            Action kiemTraPhien, CancellationToken token, bool choXemTruoc)
        {
            if (mayIn == null || !mayIn.IsValid)
            {
                throw new LoiInPhieuKhamException("Máy in không hợp lệ.");
            }

            PaperSize kho = TimKhoA4(mayIn);
            if (kho == null)
            {
                throw new LoiInPhieuKhamException("Trình điều khiển in không hỗ trợ khổ A4.");
            }

            var taiLieu = new PrintDocument
            {
                DocumentName = "LEOCare - Phiếu khám bệnh",
                PrinterSettings = mayIn,
                DefaultPageSettings = TaoTrang(mayIn, kho),
                OriginAtMargins = true,
                PrintController = new StandardPrintController()
            };
            taiLieu.BeginPrint += (sender, e) =>
            {
                // Bản xem trước chỉ được phép vẽ bằng PreviewPrintController, không được gọi in thật.
                if (choXemTruoc && !taiLieu.PrintController.IsPreview)
                {
                    e.Cancel = true;
                    return;
                }

                token.ThrowIfCancellationRequested();
                kiemTraPhien();
                trinhBay.BatDau();
            };
            taiLieu.PrintPage += (sender, e) =>
            {
                token.ThrowIfCancellationRequested();
                kiemTraPhien();
                try
                {
                    trinhBay.VeTrang(e);
                }
                catch (InvalidOperationException ex)
                {
                    throw new LoiInPhieuKhamException(ex.Message);
                }
            };
            return taiLieu;
        }

        private static PageSettings TaoTrang(PrinterSettings mayIn, PaperSize kho)
        {
            const int le = 47;
            var trang = new PageSettings(mayIn) { Landscape = false, PaperSize = kho };
            RectangleF inDuoc = trang.PrintableArea;
            Rectangle giay = trang.Bounds;
            bool kichThuocKhop = inDuoc.Width > 0 && inDuoc.Height > 0 &&
                inDuoc.Right <= giay.Width + 2 && inDuoc.Bottom <= giay.Height + 2;
            trang.Margins = kichThuocKhop
                ? new Margins(TinhLe(inDuoc.Left), TinhLe(giay.Width - inDuoc.Right),
                    TinhLe(inDuoc.Top), TinhLe(giay.Height - inDuoc.Bottom))
                : new Margins(le, le, le, le);
            return trang;

            int TinhLe(float leVatLy) => Math.Max(le, (int)Math.Ceiling(leVatLy) + 3);
        }

        private static PaperSize TimKhoA4(PrinterSettings mayIn)
        {
            return mayIn.PaperSizes.Cast<PaperSize>().FirstOrDefault(kho => kho.Kind == PaperKind.A4)
                ?? mayIn.PaperSizes.Cast<PaperSize>().FirstOrDefault(kho =>
                    Math.Abs(kho.Width - 827) <= 2 && Math.Abs(kho.Height - 1169) <= 2);
        }

        private static PrinterSettings TaoMayInPdf()
        {
            var mayIn = new PrinterSettings { PrinterName = TenMayInPdf };
            return mayIn.IsValid && TimKhoA4(mayIn) != null ? mayIn : null;
        }

        private static PrinterSettings TimMayInChoXemTruoc()
        {
            PrinterSettings mayPdf = TaoMayInPdf();
            if (mayPdf != null)
            {
                return mayPdf;
            }

            var macDinh = new PrinterSettings();
            if (macDinh.IsValid && TimKhoA4(macDinh) != null)
            {
                return macDinh;
            }

            return PrinterSettings.InstalledPrinters.Cast<string>()
                .Select(ten => new PrinterSettings { PrinterName = ten })
                .FirstOrDefault(may => may.IsValid && TimKhoA4(may) != null);
        }

        private static void XoaTepTam(string duongDan)
        {
            if (string.IsNullOrEmpty(duongDan))
            {
                return;
            }

            try
            {
                if (File.Exists(duongDan))
                {
                    File.Delete(duongDan);
                }
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                // Bỏ qua lỗi dọn tệp tạm để không che thông báo chính.
            }
        }

        private static bool DaLaPdfHopLe(string duongDan)
        {
            try
            {
                using (var tep = new FileStream(duongDan, FileMode.Open, FileAccess.Read, FileShare.None))
                {
                    if (tep.Length < 12)
                    {
                        return false;
                    }

                    using (var doc = new BinaryReader(tep, Encoding.ASCII, leaveOpen: true))
                    {
                        if (Encoding.ASCII.GetString(doc.ReadBytes(5)) != "%PDF-")
                        {
                            return false;
                        }

                        int soByte = (int)Math.Min(tep.Length, 1024);
                        tep.Seek(-soByte, SeekOrigin.End);
                        string cuoi = Encoding.ASCII.GetString(doc.ReadBytes(soByte))
                            .TrimEnd('\0', '\t', '\r', '\n', ' ');
                        return cuoi.EndsWith("%%EOF", StringComparison.Ordinal);
                    }
                }
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                return false;
            }
        }
    }

    internal sealed class FrmXemTruocPhieuKhamBacSi : Form
    {
        private readonly TrinhBayPhieuKhamBacSi trinhBay;
        private readonly PrintPreviewControl xemTruoc;
        private readonly ModernButton btnTruoc;
        private readonly ModernButton btnSau;
        private readonly Label lblTrang;

        internal FrmXemTruocPhieuKhamBacSi(PrintDocument taiLieu, TrinhBayPhieuKhamBacSi trinhBay)
        {
            this.trinhBay = trinhBay ?? throw new ArgumentNullException(nameof(trinhBay));
            if (taiLieu == null)
            {
                throw new ArgumentNullException(nameof(taiLieu));
            }

            SuspendLayout();
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = UITheme.Background;
            ClientSize = new Size(940, 1000);
            Font = new Font("Segoe UI", 9F);
            KeyPreview = true;
            MinimumSize = new Size(720, 600);
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Xem trước phiếu khám";

            var thanh = new TableLayoutPanel
            {
                BackColor = UITheme.Surface,
                ColumnCount = 2,
                Dock = DockStyle.Top,
                Height = 56,
                Margin = new Padding(0),
                Padding = new Padding(12, 8, 12, 8),
                RowCount = 1
            };
            thanh.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            thanh.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            thanh.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var nhomTrai = new FlowLayoutPanel
            {
                BackColor = UITheme.Surface,
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                Margin = new Padding(0),
                WrapContents = false
            };
            btnTruoc = GiaoDienLichLamViec.Nut("Trang trước");
            btnTruoc.Size = new Size(112, 36);
            btnTruoc.Margin = new Padding(0);
            btnSau = GiaoDienLichLamViec.Nut("Trang sau");
            btnSau.Size = new Size(112, 36);
            btnSau.Margin = new Padding(0);
            lblTrang = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = UITheme.Text,
                Margin = new Padding(12, 9, 12, 0),
                Text = "Trang 1 / 1",
                UseMnemonic = false
            };
            nhomTrai.Controls.Add(btnTruoc);
            nhomTrai.Controls.Add(lblTrang);
            nhomTrai.Controls.Add(btnSau);

            var nhomPhai = new FlowLayoutPanel
            {
                AutoSize = true,
                BackColor = UITheme.Surface,
                FlowDirection = FlowDirection.RightToLeft,
                Margin = new Padding(0),
                WrapContents = false
            };
            var btnDong = GiaoDienLichLamViec.Nut("Đóng", UIIcon.None, ModernButtonTone.Neutral);
            btnDong.Size = new Size(96, 36);
            btnDong.Margin = new Padding(0);
            nhomPhai.Controls.Add(btnDong);
            thanh.Controls.Add(nhomTrai, 0, 0);
            thanh.Controls.Add(nhomPhai, 1, 0);

            xemTruoc = new PrintPreviewControl
            {
                AutoZoom = true,
                BackColor = UITheme.Background,
                Columns = 1,
                Dock = DockStyle.Fill,
                Document = taiLieu,
                Margin = new Padding(0),
                Rows = 1,
                StartPage = 0,
                UseAntiAlias = true
            };

            btnTruoc.Click += (sender, e) => ChuyenTrang(-1);
            btnSau.Click += (sender, e) => ChuyenTrang(1);
            btnDong.Click += (sender, e) => Close();
            taiLieu.PrintPage += (sender, e) => LenLichCapNhatTrang();

            Controls.Add(xemTruoc);
            Controls.Add(thanh);
            ResumeLayout(true);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            CapNhatThongTinTrang();
            LenLichCapNhatTrang();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                Close();
                return true;
            }

            if (keyData == (Keys.Control | Keys.P))
            {
                // Bản xem trước không cung cấp chức năng in vật lý.
                return true;
            }

            if (keyData == Keys.PageDown)
            {
                ChuyenTrang(1);
                return true;
            }

            if (keyData == Keys.PageUp)
            {
                ChuyenTrang(-1);
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void LenLichCapNhatTrang()
        {
            if (IsDisposed || Disposing)
            {
                return;
            }

            if (IsHandleCreated)
            {
                try
                {
                    BeginInvoke((Action)CapNhatThongTinTrang);
                }
                catch (InvalidOperationException)
                {
                    // Cửa sổ đang đóng trong lúc bản xem trước hoàn tất.
                }
            }
        }

        private void ChuyenTrang(int buoc)
        {
            if (IsDisposed || Disposing || trinhBay.SoTrang <= 0)
            {
                return;
            }

            int trangMoi = xemTruoc.StartPage + buoc;
            if (trangMoi < 0 || trangMoi >= trinhBay.SoTrang)
            {
                return;
            }

            xemTruoc.StartPage = trangMoi;
            CapNhatThongTinTrang();
        }

        private void CapNhatThongTinTrang()
        {
            if (IsDisposed || Disposing)
            {
                return;
            }

            int tong = Math.Max(1, trinhBay.SoTrang);
            int trang = Math.Max(0, Math.Min(xemTruoc.StartPage, tong - 1));
            lblTrang.Text = "Trang " + (trang + 1).ToString() + " / " + tong.ToString();
            btnTruoc.Enabled = trang > 0;
            btnSau.Enabled = trinhBay.SoTrang > 0 && trang + 1 < tong;
        }
    }
}
