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

namespace LEOCare.GUI
{
    internal enum ThaoTacInLich
    {
        XemTruoc,
        XuatPdf,
        In
    }

    internal static class InLichLamViec
    {
        private const string TenMayInPdf = "Microsoft Print to PDF";
        private const string KhongCoCa = "Không có ca làm việc trong phạm vi đã chọn.";

        internal static async Task<string> ThucHienAsync(ThaoTacInLich thaoTac, IWin32Window chuSoHuu,
            Func<Task<BaoCaoLichLamViec>> taiBaoCao, Action kiemTraPhien, CancellationToken token)
        {
            kiemTraPhien();
            try
            {
                switch (thaoTac)
                {
                    case ThaoTacInLich.XemTruoc:
                        return await XemTruocAsync(chuSoHuu, taiBaoCao, kiemTraPhien, token);
                    case ThaoTacInLich.XuatPdf:
                        return await XuatPdfAsync(chuSoHuu, taiBaoCao, kiemTraPhien, token);
                    default:
                        return await InGiayAsync(chuSoHuu, taiBaoCao, kiemTraPhien, token);
                }
            }
            catch (InvalidPrinterException)
            {
                return "Máy in không còn khả dụng. Hãy kiểm tra thiết bị và thử lại.";
            }
            catch (Win32Exception ex) when (ex.NativeErrorCode == 1223 || ex.NativeErrorCode == 63)
            {
                return null;
            }
            catch (Win32Exception)
            {
                return "Windows không thể thực hiện lệnh in. Hãy kiểm tra máy in và hàng đợi in.";
            }
            catch (ExternalException)
            {
                return "Không thể dựng bản in trên thiết bị đã chọn. Hãy thử máy in khác.";
            }
            catch (LoiVungIn ex)
            {
                return ex.Message;
            }
        }

        private static async Task<string> XemTruocAsync(IWin32Window chuSoHuu, Func<Task<BaoCaoLichLamViec>> taiBaoCao,
            Action kiemTraPhien, CancellationToken token)
        {
            PrinterSettings mayIn = TimMayInMacDinh(canA4: true);
            if (mayIn == null)
            {
                return "Không có máy in hỗ trợ A4 để dựng bản xem trước.";
            }

            BaoCaoLichLamViec baoCao = await taiBaoCao();
            token.ThrowIfCancellationRequested();
            if (baoCao.SoCa == 0)
            {
                return KhongCoCa;
            }

            using (var mau = new TrinhBayLichLamViec(baoCao))
            using (PrintDocument taiLieu = TaoTaiLieu(mayIn, mau, kiemTraPhien, token, chiXem: true))
            using (var dialog = new PrintPreviewDialog
            {
                Document = taiLieu,
                Text = "Xem trước lịch làm việc — dùng menu In / Xuất lịch để in",
                StartPosition = FormStartPosition.CenterParent,
                WindowState = FormWindowState.Maximized,
                UseAntiAlias = true
            })
            {
                taiLieu.BeginPrint += (sender, e) =>
                {
                    if (!taiLieu.PrintController.IsPreview)
                    {
                        MessageBox.Show(dialog, "Đóng bản xem trước và chọn In trực tiếp hoặc Xuất PDF từ menu.",
                            "LEOCare", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                };
                kiemTraPhien();
                dialog.ShowDialog(chuSoHuu);
            }

            return null;
        }

        private static async Task<string> InGiayAsync(IWin32Window chuSoHuu, Func<Task<BaoCaoLichLamViec>> taiBaoCao,
            Action kiemTraPhien, CancellationToken token)
        {
            PrinterSettings mayIn = TimMayInMacDinh(canA4: false);
            if (mayIn == null)
            {
                return "Không có máy in khả dụng.";
            }

            using (var caiDat = new PrintDocument { PrinterSettings = mayIn })
            using (var dialog = new PrintDialog
            {
                Document = caiDat,
                UseEXDialog = true,
                AllowSelection = false,
                AllowSomePages = false,
                AllowCurrentPage = false,
                AllowPrintToFile = false
            })
            {
                if (TimKhoA4(mayIn) is PaperSize kho)
                {
                    caiDat.DefaultPageSettings = TaoTrang(mayIn, kho);
                }

                if (dialog.ShowDialog(chuSoHuu) != DialogResult.OK)
                {
                    return null;
                }

                mayIn = dialog.PrinterSettings;
            }

            if (!mayIn.IsValid || TimKhoA4(mayIn) == null)
            {
                return "Máy in đã chọn không khả dụng hoặc không hỗ trợ khổ A4.";
            }

            BaoCaoLichLamViec baoCao = await taiBaoCao();
            token.ThrowIfCancellationRequested();
            if (baoCao.SoCa == 0)
            {
                return KhongCoCa;
            }

            mayIn.PrintToFile = false;
            GuiLenhIn(mayIn, baoCao, kiemTraPhien, token);
            return "Đã gửi lịch làm việc đến hàng đợi in.";
        }

        private static async Task<string> XuatPdfAsync(IWin32Window chuSoHuu, Func<Task<BaoCaoLichLamViec>> taiBaoCao,
            Action kiemTraPhien, CancellationToken token)
        {
            var mayIn = new PrinterSettings { PrinterName = TenMayInPdf };
            if (!mayIn.IsValid || TimKhoA4(mayIn) == null)
            {
                return "Microsoft Print to PDF không khả dụng. Hãy bật máy in PDF trong Windows hoặc chọn In trực tiếp.";
            }

            string dich;
            using (var dialog = new SaveFileDialog
            {
                Title = "Xuất lịch làm việc sang PDF",
                Filter = "Tệp PDF (*.pdf)|*.pdf",
                DefaultExt = "pdf",
                AddExtension = true,
                OverwritePrompt = true,
                FileName = "LEOCare-Lich-lam-viec.pdf"
            })
            {
                if (dialog.ShowDialog(chuSoHuu) != DialogResult.OK)
                {
                    return null;
                }

                dich = dialog.FileName;
            }

            FileInfo tepDich;
            bool thayThe;
            long doDaiCu;
            DateTime mocCu;
            string tepTam;
            try
            {
                tepDich = new FileInfo(dich);
                thayThe = tepDich.Exists;
                doDaiCu = thayThe ? tepDich.Length : 0;
                mocCu = thayThe ? tepDich.LastWriteTimeUtc : DateTime.MinValue;
                // Dùng tên mới để tệp cũ tại đường dẫn đích không bị nhận nhầm là PDF vừa tạo.
                tepTam = Path.Combine(tepDich.DirectoryName, $"LEOCare-{Guid.NewGuid():N}.pdf");
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException)
            {
                return "Không thể truy cập đường dẫn PDF đã chọn. Hãy chọn thư mục khác.";
            }
            BaoCaoLichLamViec baoCao = await taiBaoCao();
            token.ThrowIfCancellationRequested();
            if (baoCao.SoCa == 0)
            {
                return KhongCoCa;
            }

            mayIn.PrintToFile = true;
            mayIn.PrintFileName = tepTam;
            GuiLenhIn(mayIn, baoCao, kiemTraPhien, token);
            for (int i = 0; i < 24; i++)
            {
                token.ThrowIfCancellationRequested();
                if (DaGhiPdf(tepTam))
                {
                    kiemTraPhien();
                    try
                    {
                        if (thayThe)
                        {
                            tepDich.Refresh();
                            if (!tepDich.Exists || tepDich.Length != doDaiCu || tepDich.LastWriteTimeUtc != mocCu)
                            {
                                return $"Tệp đích đã thay đổi, không ghi đè. Bản PDF đã xác nhận nằm tại: {tepTam}";
                            }

                            File.Replace(tepTam, dich, null);
                        }
                        else
                        {
                            File.Move(tepTam, dich);
                        }

                        return DaGhiPdf(dich) ? $"Đã xuất PDF: {dich}" : $"Đã chuyển tệp nhưng chưa xác nhận được PDF tại: {dich}";
                    }
                    catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is NotSupportedException)
                    {
                        return $"Không thể lưu vào đường dẫn đã chọn. Bản PDF đã xác nhận nằm tại: {tepTam}";
                    }
                }

                await Task.Delay(250, token);
            }

            return $"Chưa xác nhận được tệp PDF tại đường dẫn đã chọn. Kiểm tra hàng đợi in hoặc cửa sổ lưu của Windows. " +
                $"Nếu driver tiếp tục ghi theo đường dẫn tạm, kiểm tra: {tepTam}";
        }

        private static bool DaGhiPdf(string duongDan)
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
                        string cuoi = Encoding.ASCII.GetString(doc.ReadBytes(soByte)).TrimEnd('\0', '\t', '\r', '\n', ' ');
                        return cuoi.EndsWith("%%EOF", StringComparison.Ordinal);
                    }
                }
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                return false;
            }
        }

        private static void GuiLenhIn(PrinterSettings mayIn, BaoCaoLichLamViec baoCao, Action kiemTraPhien,
            CancellationToken token)
        {
            using (var mau = new TrinhBayLichLamViec(baoCao))
            using (PrintDocument taiLieu = TaoTaiLieu(mayIn, mau, kiemTraPhien, token, chiXem: false))
            {
                token.ThrowIfCancellationRequested();
                kiemTraPhien();
                taiLieu.Print();
            }
        }

        private static PrintDocument TaoTaiLieu(PrinterSettings mayIn, TrinhBayLichLamViec mau,
            Action kiemTraPhien, CancellationToken token, bool chiXem)
        {
            if (!mayIn.IsValid)
            {
                throw new LoiVungIn("Máy in đã chọn không còn khả dụng.");
            }

            PaperSize kho = TimKhoA4(mayIn);
            if (kho == null)
            {
                throw new LoiVungIn("Máy in đã chọn không hỗ trợ khổ A4.");
            }

            PageSettings trang = TaoTrang(mayIn, kho);
            var taiLieu = new PrintDocument
            {
                DocumentName = "LEOCare - Lịch làm việc bác sĩ",
                PrinterSettings = mayIn,
                DefaultPageSettings = trang,
                OriginAtMargins = true,
                PrintController = new StandardPrintController()
            };
            taiLieu.BeginPrint += (sender, e) =>
            {
                // Nút in tích hợp của PrintPreviewDialog cũng gọi Print(); chặn trước khi vào hàng đợi.
                if (chiXem && !taiLieu.PrintController.IsPreview)
                {
                    e.Cancel = true;
                    return;
                }

                token.ThrowIfCancellationRequested();
                kiemTraPhien();
                mau.BatDau();
            };
            taiLieu.PrintPage += (sender, e) =>
            {
                token.ThrowIfCancellationRequested();
                kiemTraPhien();
                try
                {
                    mau.VeTrang(e);
                }
                catch (InvalidOperationException ex)
                {
                    throw new LoiVungIn(ex.Message);
                }
            };
            return taiLieu;
        }

        private static PageSettings TaoTrang(PrinterSettings mayIn, PaperSize kho)
        {
            const int le = 47;
            var trang = new PageSettings(mayIn) { Landscape = true, PaperSize = kho };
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
            => mayIn.PaperSizes.Cast<PaperSize>().FirstOrDefault(kho => kho.Kind == PaperKind.A4)
                ?? mayIn.PaperSizes.Cast<PaperSize>().FirstOrDefault(kho =>
                    Math.Abs(kho.Width - 827) <= 2 && Math.Abs(kho.Height - 1169) <= 2);

        private static PrinterSettings TimMayInMacDinh(bool canA4)
        {
            var macDinh = new PrinterSettings();
            if (macDinh.IsValid && (!canA4 || TimKhoA4(macDinh) != null))
            {
                return macDinh;
            }

            return PrinterSettings.InstalledPrinters.Cast<string>().Select(ten => new PrinterSettings { PrinterName = ten })
                .FirstOrDefault(may => may.IsValid && (!canA4 || TimKhoA4(may) != null));
        }

        private sealed class LoiVungIn : InvalidOperationException
        {
            internal LoiVungIn(string thongBao) : base(thongBao)
            {
            }
        }
    }
}
