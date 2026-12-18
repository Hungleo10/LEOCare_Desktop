using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;

namespace LEOCare.BLL
{
    public sealed class ThayDoiAnhBacSi
    {
        internal ThayDoiAnhBacSi(byte[] duLieu, string phanMoRong)
        {
            DuLieu = duLieu;
            PhanMoRong = phanMoRong;
        }

        public static ThayDoiAnhBacSi GoAnh { get; } = new ThayDoiAnhBacSi(null, null);
        internal byte[] DuLieu { get; }
        internal string PhanMoRong { get; }

        public Bitmap TaoAnhXemTruoc()
        {
            try
            {
                return DuLieu == null ? null : LuuTruAnhBacSi.GiaiMa(DuLieu, PhanMoRong, 512);
            }
            catch (Exception ex) when (LuuTruAnhBacSi.LaLoiAnh(ex))
            {
                throw new BacSiBLL.LoiBacSiException("Không thể tạo ảnh xem trước.", ex);
            }
        }
    }

    internal static class LuuTruAnhBacSi
    {
        private const int DungLuongToiDa = 5 * 1024 * 1024;
        private const int CanhToiDa = 4096;
        private const string TienTo = "Images/BacSi/";
        private static readonly byte[] ChuKyPng = { 137, 80, 78, 71, 13, 10, 26, 10 };

        internal static ThayDoiAnhBacSi DocAnhMoi(string tep)
        {
            string phanMoRong = LayPhanMoRong(tep);
            using (Bitmap anh = GiaiMa(DocTep(tep), phanMoRong, 512))
            using (var stream = new MemoryStream())
            {
                anh.Save(stream, phanMoRong == ".png" ? ImageFormat.Png : ImageFormat.Jpeg);
                return new ThayDoiAnhBacSi(stream.ToArray(), phanMoRong);
            }
        }

        internal static string TaoDuongDan(ThayDoiAnhBacSi anh)
        {
            return TienTo + Guid.NewGuid().ToString("N") + anh.PhanMoRong;
        }

        internal static void GhiAnh(string duongDan, ThayDoiAnhBacSi anh)
        {
            string tep = GiaiDuongDan(duongDan, taoThuMuc: true);
            string tepTam = tep + "." + Guid.NewGuid().ToString("N") + ".tmp";
            bool daTaoTepTam = false;
            try
            {
                using (var stream = new FileStream(tepTam, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    daTaoTepTam = true;
                    stream.Write(anh.DuLieu, 0, anh.DuLieu.Length);
                    stream.Flush(true);
                }

                File.Move(tepTam, tep);
            }
            finally
            {
                if (daTaoTepTam)
                {
                    ThuXoaTep(tepTam);
                }
            }
        }

        internal static Bitmap DocAnhDaLuu(string duongDan, int canh)
        {
            if (!LaAnhDoUngDungTao(duongDan))
            {
                return null;
            }

            try
            {
                string tep = GiaiDuongDan(duongDan, taoThuMuc: false);
                return GiaiMa(DocTep(tep), LayPhanMoRong(tep), Math.Max(1, Math.Min(canh, 512)));
            }
            catch (Exception ex) when (LaLoiAnh(ex))
            {
                return null;
            }
        }

        internal static bool LaAnhDoUngDungTao(string duongDan)
        {
            if (string.IsNullOrEmpty(duongDan) || !duongDan.StartsWith(TienTo, StringComparison.Ordinal))
            {
                return false;
            }

            string ten = duongDan.Substring(TienTo.Length);
            return ten.Length == 36 && (ten.EndsWith(".jpg", StringComparison.Ordinal) ||
                ten.EndsWith(".png", StringComparison.Ordinal)) && Guid.TryParseExact(ten.Substring(0, 32), "N", out _);
        }

        internal static void XoaAnhDaLuu(string duongDan)
        {
            if (LaAnhDoUngDungTao(duongDan))
            {
                ThuXoaTep(GiaiDuongDan(duongDan, taoThuMuc: false));
            }
        }

        internal static bool LaLoiAnh(Exception ex)
        {
            return ex is IOException || ex is InvalidDataException || ex is UnauthorizedAccessException || ex is ArgumentException ||
                ex is NotSupportedException || ex is ExternalException || ex is OutOfMemoryException ||
                ex is System.Security.SecurityException;
        }

        private static void ThuXoaTep(string tep)
        {
            try
            {
                File.Delete(tep);
            }
            catch (Exception ex) when (LaLoiAnh(ex))
            {
                // Không làm thất bại giao dịch đã commit chỉ vì không dọn được tệp.
            }
        }

        private static string GiaiDuongDan(string duongDan, bool taoThuMuc)
        {
            string tuongDoi = duongDan.Replace('\\', '/');
            if (!tuongDoi.StartsWith(TienTo, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidDataException("Đường dẫn ảnh không thuộc thư mục ảnh bác sĩ.");
            }

            string tenTep = tuongDoi.Substring(TienTo.Length);
            if (tenTep.Length == 0 || tenTep.IndexOf('/') >= 0 ||
                tenTep.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            {
                throw new InvalidDataException("Tên tệp ảnh không hợp lệ.");
            }

            LayPhanMoRong(tenTep);
            string goc = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            if (string.IsNullOrEmpty(goc))
            {
                throw new DirectoryNotFoundException("Không tìm thấy thư mục dữ liệu cục bộ.");
            }

            KiemTraKhongChuyenHuong(goc);
            foreach (string thuMuc in new[] { "LEOCare Desktop", "Images", "BacSi" })
            {
                goc = Path.Combine(goc, thuMuc);
                KiemTraKhongChuyenHuong(goc);
                if (taoThuMuc)
                {
                    Directory.CreateDirectory(goc);
                    KiemTraKhongChuyenHuong(goc);
                }
            }

            string tep = Path.GetFullPath(Path.Combine(goc, tenTep));
            if (!string.Equals(Path.GetDirectoryName(tep), Path.GetFullPath(goc), StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidDataException("Đường dẫn ảnh nằm ngoài thư mục lưu trữ.");
            }

            KiemTraKhongChuyenHuong(tep);
            return tep;
        }

        private static void KiemTraKhongChuyenHuong(string duongDan)
        {
            try
            {
                if ((File.GetAttributes(duongDan) & FileAttributes.ReparsePoint) != 0)
                {
                    throw new InvalidDataException("Không sử dụng đường dẫn chuyển hướng cho ảnh bác sĩ.");
                }
            }
            catch (FileNotFoundException)
            {
                // Có thể đang chuẩn bị tạo tệp mới.
            }
            catch (DirectoryNotFoundException)
            {
                // Có thể đang chuẩn bị tạo thư mục ảnh.
            }
        }

        private static string LayPhanMoRong(string tep)
        {
            string duoi = Path.GetExtension(tep).ToLowerInvariant();
            if (duoi == ".jpeg" || duoi == ".jpg")
            {
                return ".jpg";
            }

            if (duoi != ".png")
            {
                throw new InvalidDataException("Chỉ chấp nhận ảnh JPG, JPEG hoặc PNG.");
            }

            return duoi;
        }

        private static byte[] DocTep(string tep)
        {
            using (var stream = new FileStream(tep, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete))
            {
                long soByte = stream.Length;
                if (soByte <= 0 || soByte > DungLuongToiDa)
                {
                    throw new InvalidDataException("Ảnh phải có dung lượng lớn hơn 0 và không quá 5 MB.");
                }

                var duLieu = new byte[(int)soByte];
                int viTri = 0;
                while (viTri < duLieu.Length)
                {
                    int daDoc = stream.Read(duLieu, viTri, duLieu.Length - viTri);
                    if (daDoc == 0)
                    {
                        throw new InvalidDataException("Tệp ảnh đã thay đổi trong khi đọc.");
                    }

                    viTri += daDoc;
                }

                if (stream.ReadByte() != -1)
                {
                    throw new InvalidDataException("Tệp ảnh đã thay đổi trong khi đọc.");
                }

                return duLieu;
            }
        }

        internal static Bitmap GiaiMa(byte[] duLieu, string phanMoRong, int canhDich)
        {
            Size kichThuoc = phanMoRong == ".png" ? DocKichThuocPng(duLieu) : DocKichThuocJpeg(duLieu);
            if (kichThuoc.Width <= 0 || kichThuoc.Height <= 0)
            {
                throw new InvalidDataException("Nội dung ảnh không hợp lệ hoặc không khớp phần mở rộng.");
            }

            if (kichThuoc.Width > CanhToiDa || kichThuoc.Height > CanhToiDa)
            {
                throw new InvalidDataException("Ảnh không được vượt quá 4096 × 4096 pixel.");
            }

            using (var stream = new MemoryStream(duLieu, writable: false))
            using (Image goc = DocAnhGdi(stream))
            {
                Guid dinhDang = phanMoRong == ".png" ? ImageFormat.Png.Guid : ImageFormat.Jpeg.Guid;
                if (goc.RawFormat.Guid != dinhDang || goc.Size != kichThuoc)
                {
                    throw new InvalidDataException("Không thể xác nhận định dạng hoặc kích thước ảnh.");
                }

                if (phanMoRong == ".jpg")
                {
                    ChinhHuongJpeg(goc);
                }

                double tyLe = Math.Min(1D, canhDich / (double)Math.Max(goc.Width, goc.Height));
                int rong = Math.Max(1, (int)Math.Round(goc.Width * tyLe));
                int cao = Math.Max(1, (int)Math.Round(goc.Height * tyLe));
                var anh = new Bitmap(rong, cao, PixelFormat.Format32bppArgb);
                try
                {
                    using (Graphics graphics = Graphics.FromImage(anh))
                    {
                        graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                        if (phanMoRong == ".jpg")
                        {
                            graphics.Clear(Color.White);
                        }

                        graphics.DrawImage(goc, new Rectangle(0, 0, rong, cao));
                    }

                    return anh;
                }
                catch
                {
                    anh.Dispose();
                    throw;
                }
            }
        }

        private static Image DocAnhGdi(Stream stream)
        {
            try
            {
                return Image.FromStream(stream, useEmbeddedColorManagement: false, validateImageData: true);
            }
            catch (Exception ex) when (ex is ArgumentException || ex is ExternalException || ex is OutOfMemoryException)
            {
                // GDI+ cũng có thể báo OutOfMemory khi không nhận dạng được dữ liệu ảnh.
                throw new InvalidDataException("Không thể giải mã nội dung ảnh.", ex);
            }
        }

        private static void ChinhHuongJpeg(Image anh)
        {
            const int MaHuongExif = 0x0112;
            if (Array.IndexOf(anh.PropertyIdList, MaHuongExif) < 0)
            {
                return;
            }

            byte[] giaTri = anh.GetPropertyItem(MaHuongExif).Value;
            if (giaTri == null || giaTri.Length < 2)
            {
                return;
            }

            switch (giaTri[0] == 0 ? giaTri[1] : giaTri[0])
            {
                case 2: anh.RotateFlip(RotateFlipType.RotateNoneFlipX); break;
                case 3: anh.RotateFlip(RotateFlipType.Rotate180FlipNone); break;
                case 4: anh.RotateFlip(RotateFlipType.Rotate180FlipX); break;
                case 5: anh.RotateFlip(RotateFlipType.Rotate90FlipX); break;
                case 6: anh.RotateFlip(RotateFlipType.Rotate90FlipNone); break;
                case 7: anh.RotateFlip(RotateFlipType.Rotate270FlipX); break;
                case 8: anh.RotateFlip(RotateFlipType.Rotate270FlipNone); break;
            }
        }

        private static Size DocKichThuocPng(byte[] duLieu)
        {
            int iend = duLieu.Length - 12;
            if (duLieu.Length < 45 || DocSo32(duLieu, 8) != 13 || DocSo32(duLieu, 12) != 0x49484452 ||
                DocSo32(duLieu, iend) != 0 || DocSo32(duLieu, iend + 4) != 0x49454e44 ||
                DocSo32(duLieu, iend + 8) != unchecked((int)0xae426082))
            {
                return Size.Empty;
            }

            for (int i = 0; i < ChuKyPng.Length; i++)
            {
                if (duLieu[i] != ChuKyPng[i])
                {
                    return Size.Empty;
                }
            }

            return new Size(DocSo32(duLieu, 16), DocSo32(duLieu, 20));
        }

        private static Size DocKichThuocJpeg(byte[] duLieu)
        {
            int cuoi = duLieu.Length - 1;
            if (duLieu.Length < 4 || duLieu[0] != 0xff || duLieu[1] != 0xd8 ||
                duLieu[cuoi - 1] != 0xff || duLieu[cuoi] != 0xd9)
            {
                return Size.Empty;
            }

            int viTri = 2;
            while (viTri < duLieu.Length && duLieu[viTri] == 0xff)
            {
                do
                {
                    viTri++;
                }
                while (viTri < duLieu.Length && duLieu[viTri] == 0xff);

                if (viTri >= duLieu.Length - 2)
                {
                    break;
                }

                int marker = duLieu[viTri++];
                if (marker == 0xda || marker == 0xd9 || marker == 0)
                {
                    break;
                }

                if (marker == 0x01 || (marker >= 0xd0 && marker <= 0xd7))
                {
                    continue;
                }

                int doDai = DocSo16(duLieu, viTri);
                if (doDai < 2 || doDai > duLieu.Length - viTri)
                {
                    break;
                }

                if (marker >= 0xc0 && marker <= 0xcf && marker != 0xc4 && marker != 0xc8 && marker != 0xcc)
                {
                    return doDai < 8 ? Size.Empty
                        : new Size(DocSo16(duLieu, viTri + 5), DocSo16(duLieu, viTri + 3));
                }

                viTri += doDai;
            }

            return Size.Empty;
        }

        private static int DocSo16(byte[] duLieu, int viTri)
        {
            return (duLieu[viTri] << 8) | duLieu[viTri + 1];
        }

        private static int DocSo32(byte[] duLieu, int viTri)
        {
            return (DocSo16(duLieu, viTri) << 16) | DocSo16(duLieu, viTri + 2);
        }
    }
}
