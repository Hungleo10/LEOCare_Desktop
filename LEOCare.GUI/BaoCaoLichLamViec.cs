using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Globalization;
using System.Linq;
using LEOCare.Models;

namespace LEOCare.GUI
{
    internal sealed class BaoCaoLichLamViec
    {
        internal bool LichTuan { get; }
        internal DateTime TuNgay { get; }
        internal DateTime DenNgay { get; }
        internal DateTime NgayLap { get; }
        internal string NguoiLap { get; }
        internal string MoTaBoLoc { get; }
        internal int SoCa { get; }
        internal int SoBacSi { get; }
        internal string[] TieuDeCot { get; }
        internal List<string[]> CacHang { get; } = new List<string[]>();

        internal BaoCaoLichLamViec(DanhSachLichLamViecDTO duLieu, bool lichTuan, DateTime tu, DateTime den,
            string tuKhoa, int? maKhoa, int? maBacSi, DateTime ngayLap, string nguoiLap)
        {
            LichTuan = lichTuan;
            TuNgay = tu;
            DenNgay = den;
            NgayLap = ngayLap;
            NguoiLap = nguoiLap;
            SoCa = duLieu.DanhSach.Count;
            var bacSiCoCa = new HashSet<int>(duLieu.DanhSach.Select(ca => ca.Ca.MaBacSi));
            SoBacSi = bacSiCoCa.Count;
            var tenKhoa = duLieu.ChuyenKhoa.ToDictionary(khoa => khoa.MaChuyenKhoa, khoa => khoa.TenChuyenKhoa);
            string khoaLoc = maKhoa.HasValue
                ? tenKhoa.TryGetValue(maKhoa.Value, out string ten) ? ten : $"#{maKhoa.Value}"
                : "Tất cả";
            string bacSiLoc = maBacSi.HasValue
                ? duLieu.BacSi.FirstOrDefault(bacSi => bacSi.MaBacSi == maBacSi.Value)?.HoTen ?? $"#{maBacSi.Value}"
                : "Tất cả";
            MoTaBoLoc = $"Chuyên khoa: {khoaLoc}  |  Bác sĩ: {bacSiLoc}" +
                (tuKhoa.Length == 0 ? "" : $"  |  Từ khóa: {tuKhoa}");

            if (!lichTuan)
            {
                TieuDeCot = new[] { "Ngày làm", "Bác sĩ", "Chuyên khoa", "Bắt đầu", "Kết thúc" };
                foreach (var ca in duLieu.DanhSach)
                {
                    CacHang.Add(new[] { GiaoDienLichLamViec.Ngay(ca.NgayLam), ca.TenBacSi,
                        ca.TenChuyenKhoa ?? "—", GiaoDienLichLamViec.Gio(ca.GioBatDau), GiaoDienLichLamViec.Gio(ca.GioKetThuc) });
                }

                return;
            }

            var thu = new[] { "Thứ Hai", "Thứ Ba", "Thứ Tư", "Thứ Năm", "Thứ Sáu", "Thứ Bảy", "Chủ nhật" };
            TieuDeCot = new[] { "Bác sĩ / Chuyên khoa" }.Concat(thu.Select((tenThu, i) =>
                tenThu + "\n" + tu.AddDays(i).ToString("dd/MM", CultureInfo.InvariantCulture))).ToArray();
            var theoNgay = duLieu.DanhSach.ToLookup(ca => (ca.Ca.MaBacSi, ca.NgayLam.Date));
            var bacSiDaIn = new HashSet<int>();
            foreach (var bacSi in duLieu.BacSi.Where(b => (b.KhopBoLoc && b.DangLamViec) || bacSiCoCa.Contains(b.MaBacSi)))
            {
                bacSiDaIn.Add(bacSi.MaBacSi);
                ThemHangTuan(bacSi.MaBacSi, bacSi.HoTen,
                    tenKhoa.TryGetValue(bacSi.MaChuyenKhoa, out string chuyenKhoa) ? chuyenKhoa : "Chưa có chuyên khoa");
            }

            // Nếu danh mục thay đổi giữa hai tập kết quả, dùng tên đi kèm ca để không bỏ ca đã đọc.
            foreach (var ca in duLieu.DanhSach)
            {
                if (bacSiDaIn.Add(ca.Ca.MaBacSi))
                {
                    ThemHangTuan(ca.Ca.MaBacSi, ca.TenBacSi, ca.TenChuyenKhoa ?? "Chưa có chuyên khoa");
                }
            }

            void ThemHangTuan(int ma, string hoTen, string khoa)
            {
                var hang = new string[8];
                hang[0] = hoTen + "\n" + khoa;
                for (int i = 0; i < 7; i++)
                {
                    hang[i + 1] = string.Join("\n", theoNgay[(ma, tu.AddDays(i))].Select(ca =>
                        $"{GiaoDienLichLamViec.Gio(ca.GioBatDau)} – {GiaoDienLichLamViec.Gio(ca.GioKetThuc)}"));
                }

                CacHang.Add(hang);
            }
        }
    }

    internal sealed class TrinhBayLichLamViec : IDisposable
    {
        private const float LeO = 5;
        private const float CaoChanTrang = 18;
        private const float CaoPhanKy = 58;
        private readonly BaoCaoLichLamViec baoCao;
        private readonly Font fontNhanHieu = new Font("Segoe UI", 11, FontStyle.Bold);
        private readonly Font fontTieuDe = new Font("Segoe UI", 16, FontStyle.Bold);
        private readonly Font fontChu = new Font("Segoe UI", 9);
        private readonly Font fontCot = new Font("Segoe UI", 9, FontStyle.Bold);
        private readonly Font fontNho = new Font("Segoe UI", 8);
        private readonly SolidBrush navy = new SolidBrush(UITheme.Navy);
        private readonly SolidBrush teal = new SolidBrush(UITheme.Teal);
        private readonly SolidBrush chu = new SolidBrush(UITheme.Text);
        private readonly SolidBrush nenGio = new SolidBrush(Color.FromArgb(197, 235, 227));
        private readonly SolidBrush nenXenKe = new SolidBrush(Color.FromArgb(247, 249, 250));
        private readonly Pen vien = new Pen(Color.FromArgb(206, 218, 225), 0.45F);
        private readonly StringFormat dinhDang = new StringFormat(StringFormat.GenericTypographic)
        {
            FormatFlags = StringFormatFlags.NoWrap | StringFormatFlags.MeasureTrailingSpaces
        };
        private readonly List<List<PhanHang>> cacTrang = new List<List<PhanHang>>();
        private string[][] tieuDeCot;
        private string[] dongBoLoc;
        private string[] nguoiLap;
        private float[] rongCot;
        private float caoDong;
        private float caoMoiTieuDe;
        private float caoCot;
        private float caoNhanHieu;
        private float caoTieuDe;
        private float caoDongNho;
        private float caoDauTrang;
        private float caoKy;
        private int trang;

        internal TrinhBayLichLamViec(BaoCaoLichLamViec baoCao)
        {
            this.baoCao = baoCao;
        }

        internal void BatDau()
        {
            trang = 0;
            cacTrang.Clear();
        }

        internal void VeTrang(PrintPageEventArgs e)
        {
            Graphics g = e.Graphics; // Graphics do PrintDocument sở hữu.
            var state = g.Save();
            try
            {
                g.PageUnit = GraphicsUnit.Display; // 1/100 inch trên thiết bị in, như MarginBounds.
                g.PageScale = 1F;
                float rong = e.MarginBounds.Width;
                float cao = e.MarginBounds.Height;
                if (cacTrang.Count == 0)
                {
                    LapTrang(g, rong, cao);
                }

                VeDauTrang(g, rong);
                VeTieuDeBang(g);
                float y = caoDauTrang + caoCot;
                foreach (var hang in cacTrang[trang])
                {
                    VeHang(g, hang, y);
                    y += hang.ChieuCao;
                }

                VeChanTrang(g, rong, cao);
                e.HasMorePages = ++trang < cacTrang.Count;
            }
            finally
            {
                g.Restore(state);
            }
        }

        private void LapTrang(Graphics g, float rong, float cao)
        {
            if (rong < 720 || cao < 300)
            {
                throw new InvalidOperationException("Vùng in A4 quá nhỏ. Hãy chọn thiết bị in khác.");
            }

            float[] tiLe = baoCao.LichTuan ? new[] { 0.21F, 0.79F / 7, 0.79F / 7, 0.79F / 7, 0.79F / 7,
                0.79F / 7, 0.79F / 7, 0.79F / 7 } : new[] { 0.14F, 0.25F, 0.25F, 0.18F, 0.18F };
            rongCot = tiLe.Select(tiLeCot => tiLeCot * rong).ToArray();
            caoDong = ChieuCaoDong(g, fontChu);
            caoMoiTieuDe = ChieuCaoDong(g, fontCot);
            caoNhanHieu = ChieuCaoDong(g, fontNhanHieu);
            caoTieuDe = ChieuCaoDong(g, fontTieuDe);
            caoDongNho = ChieuCaoDong(g, fontNho);
            dongBoLoc = TachDong(g, baoCao.MoTaBoLoc, fontNho, rong);
            nguoiLap = TachDong(g, $"Người lập: {baoCao.NguoiLap}", fontNho, rong * 0.66F);
            caoKy = Math.Max(CaoPhanKy, 10 + (nguoiLap.Length + 1) * caoDongNho);
            caoDauTrang = caoNhanHieu + caoTieuDe + (dongBoLoc.Length + 2) * caoDongNho + 10;
            tieuDeCot = baoCao.TieuDeCot.Select((cot, i) => TachDong(g, cot, fontCot, rongCot[i] - 2 * LeO)).ToArray();
            caoCot = tieuDeCot.Max(cot => cot.Length) * caoMoiTieuDe + 2 * LeO;
            float sucChua = cao - caoDauTrang - caoCot - caoKy - CaoChanTrang;
            if (sucChua < 2 * LeO + caoDong)
            {
                throw new InvalidOperationException("Không đủ chỗ cho nội dung báo cáo trên khổ giấy đã chọn.");
            }

            var trangHienTai = new List<PhanHang>();
            cacTrang.Add(trangHienTai);
            float conLai = sucChua;
            int soHang = 0;
            foreach (string[] hang in baoCao.CacHang)
            {
                var cacO = hang.Select((o, i) => TachDong(g, o, fontChu, rongCot[i] - 2 * LeO)).ToArray();
                int soDong = cacO.Max(cot => cot.Length);
                // Giữ hàng nguyên vẹn nếu nó vừa một trang mới; chỉ tách hàng rất dài.
                if (trangHienTai.Count > 0 && TinhCao(soDong) <= sucChua && TinhCao(soDong) > conLai)
                {
                    trangHienTai = new List<PhanHang>();
                    cacTrang.Add(trangHienTai);
                    conLai = sucChua;
                }

                int viTri = 0;
                while (viTri < soDong)
                {
                    string[] nhanTiep = baoCao.LichTuan && viTri >= cacO[0].Length ? cacO[0].Concat(new[] { "(tiếp)" }).ToArray() : null;
                    int soDongToiThieu = nhanTiep != null && TinhCao(nhanTiep.Length) <= sucChua ? nhanTiep.Length : 1;
                    if (conLai < TinhCao(soDongToiThieu))
                    {
                        trangHienTai = new List<PhanHang>();
                        cacTrang.Add(trangHienTai);
                        conLai = sucChua;
                    }

                    int soDongPhan = Math.Min(soDong - viTri, (int)Math.Floor((conLai - 2 * LeO) / caoDong));
                    var cacOPhan = cacO.Select(o => o.Skip(viTri).Take(soDongPhan).ToArray()).ToArray();
                    if (nhanTiep != null)
                    {
                        cacOPhan[0] = soDongToiThieu == nhanTiep.Length ? nhanTiep : new[] { "(tiếp)" };
                    }

                    float caoPhan = TinhCao(Math.Max(soDongPhan, soDongToiThieu));
                    trangHienTai.Add(new PhanHang(cacOPhan, caoPhan, soHang % 2 != 0));
                    viTri += soDongPhan;
                    conLai -= caoPhan;
                }

                soHang++;
            }
        }

        private float TinhCao(int dong) => 2 * LeO + dong * caoDong;

        private void VeDauTrang(Graphics g, float rong)
        {
            float y = 0;
            g.DrawString("LEOCare", fontNhanHieu, teal, 0, y, dinhDang);
            y += caoNhanHieu;
            g.DrawString("LỊCH LÀM VIỆC BÁC SĨ", fontTieuDe, navy, 0, y, dinhDang);
            y += caoTieuDe;
            g.DrawString($"Khoảng ngày: {GiaoDienLichLamViec.Ngay(baoCao.TuNgay)} – {GiaoDienLichLamViec.Ngay(baoCao.DenNgay)}" +
                (baoCao.LichTuan ? "  |  Lịch tuần" : "  |  Danh sách"), fontNho, chu, 0, y, dinhDang);
            y += caoDongNho;
            g.DrawString($"Bác sĩ có ca: {baoCao.SoBacSi:N0}  |  Tổng số ca: {baoCao.SoCa:N0}", fontNho, chu, 0, y, dinhDang);
            y += caoDongNho;
            VeDong(g, dongBoLoc, fontNho, chu, 0, y, caoDongNho);
            g.DrawLine(vien, 0, caoDauTrang - 4, rong, caoDauTrang - 4);
        }

        private void VeTieuDeBang(Graphics g)
        {
            float x = 0;
            for (int i = 0; i < tieuDeCot.Length; i++)
            {
                g.FillRectangle(navy, x, caoDauTrang, rongCot[i], caoCot);
                VeDong(g, tieuDeCot[i], fontCot, Brushes.White, x + LeO, caoDauTrang + LeO, caoMoiTieuDe);
                x += rongCot[i];
            }
        }

        private void VeHang(Graphics g, PhanHang hang, float y)
        {
            float x = 0;
            for (int i = 0; i < hang.CacO.Length; i++)
            {
                var o = hang.CacO[i];
                float rong = rongCot[i];
                if (hang.XenKe)
                {
                    g.FillRectangle(nenXenKe, x, y, rong, hang.ChieuCao);
                }

                bool laGio = baoCao.LichTuan ? i > 0 : i >= 3;
                if (laGio && o.Any(dong => dong.Length != 0))
                {
                    g.FillRectangle(nenGio, x + 2, y + 2, rong - 4, Math.Min(hang.ChieuCao - 4, o.Length * caoDong + 2 * LeO - 4));
                }

                VeDong(g, o, fontChu, chu, x + LeO, y + LeO, caoDong);
                g.DrawLine(vien, x + rong, y, x + rong, y + hang.ChieuCao);
                g.DrawLine(vien, x, y + hang.ChieuCao, x + rong, y + hang.ChieuCao);
                x += rong;
            }
        }

        private void VeChanTrang(Graphics g, float rong, float cao)
        {
            float y = cao - CaoChanTrang;
            if (trang == cacTrang.Count - 1)
            {
                float yKy = y - caoKy + 4;
                g.DrawString($"Ngày lập: {GiaoDienLichLamViec.Ngay(baoCao.NgayLap)}", fontNho, chu, 0, yKy, dinhDang);
                VeDong(g, nguoiLap, fontNho, chu, 0, yKy + caoDongNho, caoDongNho);
                float xKy = rong * 0.70F;
                g.DrawString("Ký xác nhận", fontCot, navy, xKy, yKy, dinhDang);
                g.DrawLine(vien, xKy, y - 9, rong, y - 9);
            }

            g.DrawLine(vien, 0, y, rong, y);
            string soTrang = $"Trang {trang + 1}/{cacTrang.Count}";
            g.DrawString(soTrang, fontNho, chu, rong - DoRong(g, soTrang, fontNho), y + 4, dinhDang);
        }

        private void VeDong(Graphics g, string[] cacDong, Font font, Brush mau, float x, float y, float cao)
        {
            foreach (string dong in cacDong)
            {
                g.DrawString(dong, font, mau, x, y, dinhDang);
                y += cao;
            }
        }

        private static float ChieuCaoDong(Graphics g, Font font)
            => (float)Math.Ceiling(font.GetHeight(g)) + 2;

        private float DoRong(Graphics g, string chuIn, Font font)
            => g.MeasureString(chuIn, font, new PointF(0, 0), dinhDang).Width;

        private string[] TachDong(Graphics g, string chuIn, Font font, float rong)
        {
            var ketQua = new List<string>();
            foreach (string doan in chuIn.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n'))
            {
                string dong = "";
                foreach (string tu in doan.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    string ghep = dong.Length == 0 ? tu : dong + " " + tu;
                    if (DoRong(g, ghep, font) <= rong)
                    {
                        dong = ghep;
                        continue;
                    }

                    if (dong.Length != 0)
                    {
                        ketQua.Add(dong);
                        dong = "";
                    }

                    if (DoRong(g, tu, font) <= rong)
                    {
                        dong = tu;
                        continue;
                    }

                    var kyTu = StringInfo.GetTextElementEnumerator(tu);
                    while (kyTu.MoveNext())
                    {
                        string phan = kyTu.GetTextElement();
                        if (dong.Length != 0 && DoRong(g, dong + phan, font) > rong)
                        {
                            ketQua.Add(dong);
                            dong = "";
                        }

                        dong += phan;
                    }
                }

                ketQua.Add(dong);
            }

            return ketQua.ToArray();
        }

        public void Dispose()
        {
            fontNhanHieu.Dispose();
            fontTieuDe.Dispose();
            fontChu.Dispose();
            fontCot.Dispose();
            fontNho.Dispose();
            navy.Dispose();
            teal.Dispose();
            chu.Dispose();
            nenGio.Dispose();
            nenXenKe.Dispose();
            vien.Dispose();
            dinhDang.Dispose();
        }

        private sealed class PhanHang
        {
            internal PhanHang(string[][] cacO, float chieuCao, bool xenKe)
            {
                CacO = cacO;
                ChieuCao = chieuCao;
                XenKe = xenKe;
            }

            internal string[][] CacO { get; }
            internal float ChieuCao { get; }
            internal bool XenKe { get; }
        }
    }
}
