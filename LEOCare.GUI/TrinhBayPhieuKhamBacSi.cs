using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Globalization;

namespace LEOCare.GUI
{
    internal sealed class PhieuKhamInBacSi
    {
        public int MaPhieuKham { get; set; }
        public int MaLichHen { get; set; }
        public int MaBenhNhan { get; set; }
        public string TenBenhNhan { get; set; }
        public DateTime? NgaySinhBenhNhan { get; set; }
        public string GioiTinhBenhNhan { get; set; }
        public string SoDienThoaiBenhNhan { get; set; }
        public string DiaChiBenhNhan { get; set; }
        public string TenBacSi { get; set; }
        public string TenChuyenKhoa { get; set; }
        public DateTime NgayKham { get; set; }
        public string LyDoKham { get; set; }
        public string TrieuChung { get; set; }
        public string ChanDoan { get; set; }
        public string GhiChu { get; set; }
        public DonThuocInBacSi DonThuoc { get; set; }
    }

    internal sealed class DonThuocInBacSi
    {
        public int MaDonThuoc { get; set; }
        public DateTime NgayKeDon { get; set; }
        public string GhiChu { get; set; }
        public List<ThuocInBacSi> Thuoc { get; } = new List<ThuocInBacSi>();
    }

    internal sealed class ThuocInBacSi
    {
        public string TenThuoc { get; set; }
        public string DonViTinh { get; set; }
        public int SoLuong { get; set; }
        public string CachDung { get; set; }
    }

    internal sealed class TrinhBayPhieuKhamBacSi : IDisposable
    {
        private const string KhongCoThongTin = "Không có thông tin";
        private const float ChieuCaoDauTrangTiep = 28F;
        private const float ChieuCaoChanTrang = 30F;
        private const float RongCotNhan = 116F;
        private const float LeOMoiBen = 4F;

        private sealed class PhanTuVe
        {
            public Action<Graphics> Ve { get; set; }
        }

        private sealed class TrangIn
        {
            public List<PhanTuVe> PhanTu { get; } = new List<PhanTuVe>();
        }

        private readonly PhieuKhamInBacSi duLieu;
        private readonly List<TrangIn> cacTrang = new List<TrangIn>();
        private readonly Font fontTieuDe = new Font("Segoe UI", 16F, FontStyle.Bold);
        private readonly Font fontMuc = new Font("Segoe UI", 11F, FontStyle.Bold);
        private readonly Font fontNhan = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        private readonly Font fontChu = new Font("Segoe UI", 10F, FontStyle.Regular);
        private readonly Font fontChuNho = new Font("Segoe UI", 9F, FontStyle.Regular);
        private readonly Font fontChuNghieng = new Font("Segoe UI", 9F, FontStyle.Italic);
        private readonly Font fontBang = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        private readonly Font fontBangDam = new Font("Segoe UI", 9F, FontStyle.Bold);
        private readonly Font fontKyTen = new Font("Segoe UI", 10F, FontStyle.Bold);
        private readonly Font fontChanTrang = new Font("Segoe UI", 8.5F, FontStyle.Regular);
        private readonly SolidBrush brushNavy = new SolidBrush(UITheme.Navy);
        private readonly SolidBrush brushText = new SolidBrush(UITheme.Text);
        private readonly SolidBrush brushMuted = new SolidBrush(UITheme.Muted);
        private readonly SolidBrush brushNenBang = new SolidBrush(Color.FromArgb(241, 245, 249));
        private readonly Pen butMong = new Pen(Color.FromArgb(190, 202, 214), 0.7F);
        private readonly Pen butNavy = new Pen(UITheme.Navy, 1.1F);
        private readonly StringFormat fmtTrai;
        private readonly StringFormat fmtGiua;
        private readonly StringFormat fmtPhai;

        private TrangIn trangHienTai;
        private float yHienTai;
        private float yBatDauTrang;
        private float rongNoiDung;
        private float caoNoiDung;
        private bool daLap;
        private int chiSoTrang;

        internal TrinhBayPhieuKhamBacSi(PhieuKhamInBacSi duLieu)
        {
            this.duLieu = duLieu ?? throw new ArgumentNullException(nameof(duLieu));
            fmtTrai = TaoDinhDang(StringAlignment.Near);
            fmtGiua = TaoDinhDang(StringAlignment.Center);
            fmtPhai = TaoDinhDang(StringAlignment.Far);
        }

        internal int SoTrang => cacTrang.Count;

        internal void BatDau()
        {
            cacTrang.Clear();
            trangHienTai = null;
            chiSoTrang = 0;
            daLap = false;
            yHienTai = 0F;
            yBatDauTrang = 0F;
        }

        internal void VeTrang(PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            GraphicsState state = g.Save();
            try
            {
                g.PageUnit = GraphicsUnit.Display;
                g.PageScale = 1F;
                float rong = e.MarginBounds.Width;
                float cao = e.MarginBounds.Height;
                if (!daLap)
                {
                    LapTrang(g, rong, cao);
                }

                if (chiSoTrang > 0)
                {
                    VeDauTrangTiep(g);
                }

                foreach (PhanTuVe phanTu in cacTrang[chiSoTrang].PhanTu)
                {
                    phanTu.Ve(g);
                }

                VeChanTrang(g);
                e.HasMorePages = chiSoTrang + 1 < cacTrang.Count;
                chiSoTrang++;
            }
            finally
            {
                g.Restore(state);
            }
        }

        private static StringFormat TaoDinhDang(StringAlignment canh)
        {
            var dinhDang = new StringFormat(StringFormat.GenericTypographic)
            {
                Alignment = canh,
                LineAlignment = StringAlignment.Near,
                Trimming = StringTrimming.None,
                FormatFlags = StringFormatFlags.NoWrap | StringFormatFlags.MeasureTrailingSpaces |
                    StringFormatFlags.NoClip
            };
            return dinhDang;
        }

        private void LapTrang(Graphics g, float rong, float cao)
        {
            if (rong < 480F || cao < 650F)
            {
                throw new InvalidOperationException("Vùng in A4 quá nhỏ để dựng phiếu khám. Hãy kiểm tra khổ giấy và lề máy in.");
            }

            rongNoiDung = rong;
            caoNoiDung = cao;
            cacTrang.Clear();
            daLap = true;
            BatDauTrangMoi();

            LapTieuDe(g);
            LapMuc(g, "THÔNG TIN BỆNH NHÂN", 8F);
            LapDongThongTin(g, "Mã bệnh nhân:", duLieu.MaBenhNhan.ToString(CultureInfo.InvariantCulture));
            LapDongThongTin(g, "Họ và tên:", duLieu.TenBenhNhan);
            LapDongThongTin(g, "Ngày sinh:", duLieu.NgaySinhBenhNhan.HasValue
                ? duLieu.NgaySinhBenhNhan.Value.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)
                : null);
            LapDongThongTin(g, "Giới tính:", duLieu.GioiTinhBenhNhan);
            LapDongThongTin(g, "Điện thoại:", duLieu.SoDienThoaiBenhNhan);
            LapDongThongTin(g, "Địa chỉ:", duLieu.DiaChiBenhNhan);

            LapMuc(g, "THÔNG TIN KHÁM BỆNH", 10F);
            LapDongThongTin(g, "Bác sĩ:", duLieu.TenBacSi);
            LapDongThongTin(g, "Chuyên khoa:", duLieu.TenChuyenKhoa);
            LapDongThongTin(g, "Ngày khám:", duLieu.NgayKham.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture));
            LapDoanVan(g, "Lý do khám:", duLieu.LyDoKham);
            LapDoanVan(g, "Triệu chứng:", duLieu.TrieuChung);
            LapDoanVan(g, "Chẩn đoán:", duLieu.ChanDoan);
            LapDoanVan(g, "Ghi chú:", duLieu.GhiChu);

            if (duLieu.DonThuoc != null)
            {
                LapDonThuoc(g);
            }

            LapChuKy(g);
        }

        private float DayNoiDung => caoNoiDung - ChieuCaoChanTrang;

        private void BatDauTrangMoi()
        {
            trangHienTai = new TrangIn();
            cacTrang.Add(trangHienTai);
            yBatDauTrang = cacTrang.Count == 1 ? 0F : ChieuCaoDauTrangTiep;
            yHienTai = yBatDauTrang;
        }

        private void ThemPhanTu(Action<Graphics, float> veTaiY, float cao, float giuSau = 0F)
        {
            if (trangHienTai.PhanTu.Count > 0 && yHienTai + cao + giuSau > DayNoiDung + 0.01F)
            {
                BatDauTrangMoi();
            }

            float y = yHienTai;
            trangHienTai.PhanTu.Add(new PhanTuVe { Ve = g => veTaiY(g, y) });
            yHienTai += cao;
        }

        private void ThemPhanTuTrucTiep(Action<Graphics, float> veTaiY, float cao)
        {
            float y = yHienTai;
            trangHienTai.PhanTu.Add(new PhanTuVe { Ve = g => veTaiY(g, y) });
            yHienTai += cao;
        }

        private void ThemKhoang(float khoang)
        {
            if (yHienTai > yBatDauTrang)
            {
                yHienTai = Math.Min(DayNoiDung, yHienTai + khoang);
            }
        }

        private static float LayCaoDong(Graphics g, Font font)
        {
            return (float)Math.Ceiling(font.GetHeight(g)) + 2F;
        }

        private void VeChu(Graphics g, string chu, Font font, Brush brush, float x, float y, float rong,
            StringFormat dinhDang)
        {
            if (string.IsNullOrEmpty(chu) || rong <= 0F)
            {
                return;
            }

            g.DrawString(chu, font, brush, new RectangleF(x, y, rong, LayCaoDong(g, font)), dinhDang);
        }

        private float DoRongChu(Graphics g, string chu, Font font)
        {
            return g.MeasureString(chu, font, new SizeF(1000000F, 1000000F), fmtTrai).Width;
        }

        private List<string> TachDong(Graphics g, string vanBan, Font font, float rong)
        {
            var ketQua = new List<string>();
            string noiDung = vanBan ?? string.Empty;
            noiDung = noiDung.Replace("\t", "    ");
            string[] doan = noiDung.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
            float rongAnToan = Math.Max(8F, rong - 0.5F);
            foreach (string dongGoc in doan)
            {
                if (dongGoc.Length == 0)
                {
                    ketQua.Add(string.Empty);
                    continue;
                }

                string[] cacTu = dongGoc.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (cacTu.Length == 0)
                {
                    ketQua.Add(string.Empty);
                    continue;
                }

                string dong = string.Empty;
                foreach (string tu in cacTu)
                {
                    string ungVien = dong.Length == 0 ? tu : dong + " " + tu;
                    if (DoRongChu(g, ungVien, font) <= rongAnToan)
                    {
                        dong = ungVien;
                        continue;
                    }

                    if (dong.Length > 0)
                    {
                        ketQua.Add(dong);
                        dong = string.Empty;
                    }

                    if (DoRongChu(g, tu, font) <= rongAnToan)
                    {
                        dong = tu;
                        continue;
                    }

                    string manh = string.Empty;
                    foreach (char kyTu in tu)
                    {
                        string thu = manh + kyTu;
                        if (manh.Length > 0 && DoRongChu(g, thu, font) > rongAnToan)
                        {
                            ketQua.Add(manh);
                            manh = kyTu.ToString();
                        }
                        else
                        {
                            manh = thu;
                        }
                    }

                    dong = manh;
                }

                if (dong.Length > 0)
                {
                    ketQua.Add(dong);
                }
            }

            if (ketQua.Count == 0)
            {
                ketQua.Add(string.Empty);
            }

            return ketQua;
        }

        private static string HienThi(string giaTri)
        {
            return string.IsNullOrWhiteSpace(giaTri) ? KhongCoThongTin : giaTri.Trim();
        }

        private void LapTieuDe(Graphics g)
        {
            float caoTieuDe = LayCaoDong(g, fontTieuDe);
            List<string> dongTieuDe = TachDong(g, "LEOCare – PHIẾU KHÁM BỆNH", fontTieuDe, rongNoiDung);
            foreach (string dong in dongTieuDe)
            {
                string chu = dong;
                ThemPhanTu((gr, y) => VeChu(gr, chu, fontTieuDe, brushNavy, 0F, y, rongNoiDung, fmtGiua), caoTieuDe);
            }

            float caoPhu = LayCaoDong(g, fontChuNho);
            string phu = "Mã phiếu khám: " + duLieu.MaPhieuKham.ToString(CultureInfo.InvariantCulture) +
                "   |   Mã lịch hẹn: " + duLieu.MaLichHen.ToString(CultureInfo.InvariantCulture);
            ThemPhanTu((gr, y) => VeChu(gr, phu, fontChuNho, brushMuted, 0F, y, rongNoiDung, fmtGiua), caoPhu);
            ThemPhanTu((gr, y) => gr.DrawLine(butNavy, 0F, y + 1F, rongNoiDung, y + 1F), 3F, 4F);
            yHienTai += 2F;
        }

        private void LapMuc(Graphics g, string tieuDe, float khoangTruoc)
        {
            ThemKhoang(khoangTruoc);
            float cao = LayCaoDong(g, fontMuc);
            List<string> cacDong = TachDong(g, tieuDe, fontMuc, rongNoiDung);
            for (int i = 0; i < cacDong.Count; i++)
            {
                string dong = cacDong[i];
                bool dongCuoi = i == cacDong.Count - 1;
                float giuSau = dongCuoi ? cao : 0F;
                ThemPhanTu((gr, y) =>
                {
                    VeChu(gr, dong, fontMuc, brushNavy, 0F, y, rongNoiDung, fmtTrai);
                    if (dongCuoi)
                    {
                        gr.DrawLine(butMong, 0F, y + cao - 2F, rongNoiDung, y + cao - 2F);
                    }
                }, cao, giuSau);
            }

            yHienTai += 2F;
        }

        private void LapDongThongTin(Graphics g, string nhan, string giaTri)
        {
            bool coGiaTri = !string.IsNullOrWhiteSpace(giaTri);
            string gt = HienThi(giaTri);
            Brush brushGiaTri = coGiaTri ? brushText : brushMuted;
            List<string> dongNhan = TachDong(g, nhan, fontNhan, RongCotNhan - 8F);
            List<string> dongGiaTri = TachDong(g, gt, fontChu, rongNoiDung - RongCotNhan);
            float caoNhan = LayCaoDong(g, fontNhan);
            float caoGiaTri = LayCaoDong(g, fontChu);
            float caoDong = Math.Max(caoNhan, caoGiaTri);
            int soDong = Math.Max(dongNhan.Count, dongGiaTri.Count);
            for (int i = 0; i < soDong; i++)
            {
                string chuNhan = i < dongNhan.Count ? dongNhan[i] : null;
                string chuGiaTri = i < dongGiaTri.Count ? dongGiaTri[i] : null;
                float giuSau = i == 0 && soDong > 1 ? caoDong : 0F;
                ThemPhanTu((gr, y) =>
                {
                    if (chuNhan != null)
                    {
                        VeChu(gr, chuNhan, fontNhan, brushText, 0F, y, RongCotNhan - 8F, fmtTrai);
                    }

                    if (chuGiaTri != null)
                    {
                        VeChu(gr, chuGiaTri, fontChu, brushGiaTri, RongCotNhan, y,
                            rongNoiDung - RongCotNhan, fmtTrai);
                    }
                }, caoDong, giuSau);
            }
        }

        private void LapDoanVan(Graphics g, string nhan, string noiDung)
        {
            bool coNoiDung = !string.IsNullOrWhiteSpace(noiDung);
            string gt = HienThi(noiDung);
            Brush brushNoiDung = coNoiDung ? brushText : brushMuted;
            float caoNhan = LayCaoDong(g, fontNhan);
            float caoChu = LayCaoDong(g, fontChu);
            List<string> dongNhan = TachDong(g, nhan, fontNhan, rongNoiDung);
            for (int i = 0; i < dongNhan.Count; i++)
            {
                string dong = dongNhan[i];
                float giuSau = i == dongNhan.Count - 1 ? caoChu : 0F;
                ThemPhanTu((gr, y) => VeChu(gr, dong, fontNhan, brushText, 0F, y, rongNoiDung, fmtTrai),
                    caoNhan, giuSau);
            }

            List<string> cacDong = TachDong(g, gt, fontChu, rongNoiDung);
            foreach (string dong in cacDong)
            {
                string chu = dong;
                ThemPhanTu((gr, y) => VeChu(gr, chu, fontChu, brushNoiDung, 0F, y, rongNoiDung, fmtTrai), caoChu);
            }

            yHienTai = Math.Min(DayNoiDung, yHienTai + 3F);
        }

        private void LapDonThuoc(Graphics g)
        {
            LapMuc(g, "ĐƠN THUỐC", 10F);
            LapDongThongTin(g, "Mã đơn thuốc:", duLieu.DonThuoc.MaDonThuoc.ToString(CultureInfo.InvariantCulture));
            LapDongThongTin(g, "Ngày kê đơn:",
                duLieu.DonThuoc.NgayKeDon.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture));
            LapDongThongTin(g, "Ghi chú đơn:", duLieu.DonThuoc.GhiChu);
            yHienTai = Math.Min(DayNoiDung, yHienTai + 2F);

            if (duLieu.DonThuoc.Thuoc.Count == 0)
            {
                float cao = LayCaoDong(g, fontChu);
                ThemPhanTu((gr, y) => VeChu(gr, KhongCoThongTin, fontChu, brushMuted, 0F, y, rongNoiDung, fmtTrai),
                    cao);
                return;
            }

            LapBangThuoc(g);
        }

        private void LapBangThuoc(Graphics g)
        {
            float[] tiLe = { 0.07F, 0.35F, 0.11F, 0.13F, 0.34F };
            string[] tieuDeCot = { "STT", "Tên thuốc", "Số lượng", "Đơn vị", "Cách dùng" };
            float[] rongCot = new float[tiLe.Length];
            float daChia = 0F;
            for (int i = 0; i < tiLe.Length - 1; i++)
            {
                rongCot[i] = (float)Math.Floor(rongNoiDung * tiLe[i]);
                daChia += rongCot[i];
            }

            rongCot[tiLe.Length - 1] = rongNoiDung - daChia;

            float caoDongHeader = LayCaoDong(g, fontBangDam);
            var dongHeader = new List<string>[tieuDeCot.Length];
            int soDongHeader = 1;
            for (int i = 0; i < tieuDeCot.Length; i++)
            {
                dongHeader[i] = TachDong(g, tieuDeCot[i], fontBangDam, rongCot[i] - 2F * LeOMoiBen);
                soDongHeader = Math.Max(soDongHeader, dongHeader[i].Count);
            }

            float caoHeader = soDongHeader * caoDongHeader + 8F;
            float caoDongBang = LayCaoDong(g, fontBang) + 2F;
            Action<Graphics, float> veDauBang = (gr, y) =>
            {
                gr.FillRectangle(brushNenBang, 0F, y, rongNoiDung, caoHeader);
                float x = 0F;
                for (int cot = 0; cot < tieuDeCot.Length; cot++)
                {
                    float yDong = y + 4F;
                    StringFormat canh = cot == 0 || cot == 2 ? fmtGiua : fmtTrai;
                    foreach (string dong in dongHeader[cot])
                    {
                        VeChu(gr, dong, fontBangDam, brushText, x + LeOMoiBen, yDong,
                            rongCot[cot] - 2F * LeOMoiBen, canh);
                        yDong += caoDongHeader;
                    }

                    x += rongCot[cot];
                }

                gr.DrawLine(butMong, 0F, y + caoHeader, rongNoiDung, y + caoHeader);
            };

            ThemPhanTu(veDauBang, caoHeader, caoDongBang);

            for (int hang = 0; hang < duLieu.DonThuoc.Thuoc.Count; hang++)
            {
                ThuocInBacSi thuoc = duLieu.DonThuoc.Thuoc[hang];
                string[] giaTri =
                {
                    (hang + 1).ToString(CultureInfo.InvariantCulture),
                    HienThi(thuoc.TenThuoc),
                    thuoc.SoLuong.ToString("N0", CultureInfo.InvariantCulture),
                    HienThi(thuoc.DonViTinh),
                    HienThi(thuoc.CachDung)
                };
                var dongCot = new List<string>[giaTri.Length];
                int soDong = 1;
                for (int cot = 0; cot < giaTri.Length; cot++)
                {
                    dongCot[cot] = TachDong(g, giaTri[cot], fontBang, rongCot[cot] - 2F * LeOMoiBen);
                    soDong = Math.Max(soDong, dongCot[cot].Count);
                }

                float caoCaHang = soDong * caoDongBang;
                if (caoCaHang + caoHeader <= DayNoiDung - ChieuCaoDauTrangTiep &&
                    yHienTai + caoCaHang > DayNoiDung + 0.01F &&
                    yHienTai - yBatDauTrang > caoHeader + 0.01F)
                {
                    BatDauTrangMoi();
                    ThemPhanTuTrucTiep(veDauBang, caoHeader);
                }

                for (int iDong = 0; iDong < soDong; iDong++)
                {
                    if (yHienTai + caoDongBang > DayNoiDung + 0.01F)
                    {
                        BatDauTrangMoi();
                        ThemPhanTuTrucTiep(veDauBang, caoHeader);
                    }

                    string[] chuTheoDong = new string[giaTri.Length];
                    for (int cot = 0; cot < giaTri.Length; cot++)
                    {
                        chuTheoDong[cot] = iDong < dongCot[cot].Count ? dongCot[cot][iDong] : null;
                    }

                    bool dongCuoiCuaHang = iDong == soDong - 1;
                    ThemPhanTuTrucTiep((gr, y) =>
                    {
                        float x = 0F;
                        for (int cot = 0; cot < chuTheoDong.Length; cot++)
                        {
                            if (chuTheoDong[cot] != null)
                            {
                                StringFormat canh = cot == 0 || cot == 2 ? fmtGiua : fmtTrai;
                                VeChu(gr, chuTheoDong[cot], fontBang, brushText, x + LeOMoiBen, y + 1F,
                                    rongCot[cot] - 2F * LeOMoiBen, canh);
                            }

                            x += rongCot[cot];
                        }

                        if (dongCuoiCuaHang)
                        {
                            gr.DrawLine(butMong, 0F, y + caoDongBang - 1F, rongNoiDung, y + caoDongBang - 1F);
                        }
                    }, caoDongBang);
                }
            }
        }

        private void LapChuKy(Graphics g)
        {
            ThemKhoang(14F);
            float caoKyTen = LayCaoDong(g, fontKyTen);
            float caoNghieng = LayCaoDong(g, fontChuNghieng);
            float caoChu = LayCaoDong(g, fontChu);
            const float khoangKy = 62F;
            float caoKhoi = caoKyTen + caoNghieng + khoangKy + caoChu + 8F;
            string tenBacSi = HienThi(duLieu.TenBacSi);
            string tenBenhNhan = HienThi(duLieu.TenBenhNhan);
            ThemPhanTu((gr, y) =>
            {
                float nua = rongNoiDung / 2F;
                VeChu(gr, "Bác sĩ", fontKyTen, brushText, 0F, y, nua, fmtGiua);
                VeChu(gr, "(Ký, ghi rõ họ tên)", fontChuNghieng, brushMuted, 0F, y + caoKyTen, nua, fmtGiua);
                VeChu(gr, tenBacSi, fontChu, brushText, 0F, y + caoKyTen + caoNghieng + khoangKy, nua, fmtGiua);

                VeChu(gr, "Bệnh nhân", fontKyTen, brushText, nua, y, nua, fmtGiua);
                VeChu(gr, "(Ký, ghi rõ họ tên)", fontChuNghieng, brushMuted, nua, y + caoKyTen, nua, fmtGiua);
                VeChu(gr, tenBenhNhan, fontChu, brushText, nua,
                    y + caoKyTen + caoNghieng + khoangKy, nua, fmtGiua);
            }, caoKhoi);
        }

        private void VeDauTrangTiep(Graphics g)
        {
            VeChu(g, "LEOCare – PHIẾU KHÁM BỆNH", fontChuNho, brushNavy, 0F, 2F, rongNoiDung * 0.65F, fmtTrai);
            VeChu(g, "Mã phiếu khám: " + duLieu.MaPhieuKham.ToString(CultureInfo.InvariantCulture),
                fontChanTrang, brushMuted, rongNoiDung * 0.35F, 3F, rongNoiDung * 0.65F, fmtPhai);
            g.DrawLine(butMong, 0F, ChieuCaoDauTrangTiep - 5F, rongNoiDung, ChieuCaoDauTrangTiep - 5F);
        }

        private void VeChanTrang(Graphics g)
        {
            float yDay = caoNoiDung - 23F;
            g.DrawLine(butMong, 0F, yDay, rongNoiDung, yDay);
            string soTrang = "Trang " + (chiSoTrang + 1).ToString(CultureInfo.InvariantCulture) + " / " +
                cacTrang.Count.ToString(CultureInfo.InvariantCulture);
            VeChu(g, soTrang, fontChanTrang, brushMuted, 0F, yDay + 3F, rongNoiDung, fmtGiua);
        }

        public void Dispose()
        {
            fontTieuDe.Dispose();
            fontMuc.Dispose();
            fontNhan.Dispose();
            fontChu.Dispose();
            fontChuNho.Dispose();
            fontChuNghieng.Dispose();
            fontBang.Dispose();
            fontBangDam.Dispose();
            fontKyTen.Dispose();
            fontChanTrang.Dispose();
            brushNavy.Dispose();
            brushText.Dispose();
            brushMuted.Dispose();
            brushNenBang.Dispose();
            butMong.Dispose();
            butNavy.Dispose();
            fmtTrai.Dispose();
            fmtGiua.Dispose();
            fmtPhai.Dispose();
        }
    }
}
