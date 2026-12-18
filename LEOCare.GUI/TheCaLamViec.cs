using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using LEOCare.BLL;
using LEOCare.Models;

namespace LEOCare.GUI
{
    internal sealed class MaTranLichTuan : ModernDataGridView
    {
        private const int SoTheToiDa = 3;
        private static readonly string[] Thu = { "T2", "T3", "T4", "T5", "T6", "T7", "CN" };
        private static readonly Color NenCa = Color.FromArgb(197, 235, 227);
        private static readonly Color NenCaHover = Color.FromArgb(174, 222, 211);
        private static readonly Color ChuCa = Color.FromArgb(19, 72, 63);
        private static readonly Color NenHomNay = Color.FromArgb(240, 251, 248);
        private static readonly Color VienMaTran = Color.FromArgb(237, 242, 246);
        private readonly List<HangBacSi> cacHang = new List<HangBacSi>();
        private DateTime dauTuan;
        private DateTime homNay;
        private Point oHover = new Point(-1, -1);
        private int theHover = -1;
        private Font fontTieuDe;
        private int Le => UITheme.Scale(6, DeviceDpi);
        private int CaoThe => UITheme.Scale(27, DeviceDpi);
        private int CachThe => UITheme.Scale(4, DeviceDpi);

        internal event Action<int> XemCa;
        internal event Action<int, DateTime> ThemCa;
        internal event Action<LichLamViecHienThiDTO[]> XemCacCa;

        internal MaTranLichTuan()
        {
            AccessibleName = "Lịch tuần theo bác sĩ. Dùng phím mũi tên chọn ô, Enter hoặc Space để thao tác.";
            VirtualMode = true;
            ReadOnly = true;
            MultiSelect = false;
            AllowUserToAddRows = AllowUserToDeleteRows = AllowUserToResizeRows = false;
            AllowUserToResizeColumns = false;
            AutoGenerateColumns = false;
            RowHeadersVisible = false;
            BorderStyle = BorderStyle.None;
            CellBorderStyle = DataGridViewCellBorderStyle.None;
            ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            SelectionMode = DataGridViewSelectionMode.CellSelect;
            EnableHeadersVisualStyles = false;
            BackgroundColor = UITheme.Surface;
            ColumnHeadersDefaultCellStyle.BackColor = UITheme.Background;
            ColumnHeadersDefaultCellStyle.ForeColor = UITheme.Navy;
            ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            DatFontTieuDe();
            Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Bác sĩ / Chuyên khoa", Width = 178, Frozen = true,
                SortMode = DataGridViewColumnSortMode.NotSortable
            });
            for (int i = 0; i < Thu.Length; i++)
            {
                Columns.Add(new DataGridViewTextBoxColumn
                {
                    HeaderText = Thu[i], Width = 122, SortMode = DataGridViewColumnSortMode.NotSortable
                });
            }
        }

        internal void DatDuLieu(DanhSachLichLamViecDTO duLieu, DateTime tuan)
        {
            int hangDauCu = FirstDisplayedScrollingRowIndex;
            int? maBacSiDau = dauTuan == tuan && hangDauCu >= 0 && hangDauCu < cacHang.Count
                ? (int?)cacHang[hangDauCu].BacSi.MaBacSi : null;
            int cuonNgangCu = dauTuan == tuan ? HorizontalScrollingOffset : 0;
            XoaDuLieu();
            dauTuan = tuan;
            homNay = LichLamViecBLL.HomNay;
            var tenKhoa = duLieu.ChuyenKhoa.ToDictionary(khoa => khoa.MaChuyenKhoa, khoa => khoa.TenChuyenKhoa);
            var bacSiCoCa = new HashSet<int>(duLieu.DanhSach.Select(ca => ca.Ca.MaBacSi));
            var theoNgay = duLieu.DanhSach.ToLookup(ca => (ca.Ca.MaBacSi, ca.NgayLam.Date));
            foreach (var bacSi in duLieu.BacSi.Where(b => b.KhopBoLoc && (b.DangLamViec || bacSiCoCa.Contains(b.MaBacSi))))
            {
                tenKhoa.TryGetValue(bacSi.MaChuyenKhoa, out string khoa);
                cacHang.Add(new HangBacSi
                {
                    BacSi = bacSi, ChuyenKhoa = khoa ?? "Chưa có chuyên khoa",
                    CacNgay = Enumerable.Range(0, 7).Select(i => theoNgay[(bacSi.MaBacSi, tuan.AddDays(i))].ToArray()).ToArray()
                });
            }

            for (int i = 0; i < Thu.Length; i++)
            {
                DateTime ngay = tuan.AddDays(i);
                var cot = Columns[i + 1];
                cot.HeaderText = $"{Thu[i]} {ngay.ToString("dd/MM", CultureInfo.InvariantCulture)}";
                cot.ToolTipText = GiaoDienLichLamViec.Ngay(ngay) + (ngay == homNay ? " · Hôm nay" : "");
                cot.HeaderCell.Style.BackColor = ngay == homNay ? NenHomNay : UITheme.Background;
                cot.HeaderCell.Style.ForeColor = ngay == homNay ? UITheme.Teal : UITheme.Navy;
                cot.HeaderCell.Style.SelectionBackColor = cot.HeaderCell.Style.BackColor;
                cot.HeaderCell.Style.SelectionForeColor = cot.HeaderCell.Style.ForeColor;
            }

            RowCount = cacHang.Count;
            DatKichThuoc();
            ClearSelection();
            if (Visible && RowCount != 0)
            {
                int hangDau = maBacSiDau.HasValue ? cacHang.FindIndex(hang => hang.BacSi.MaBacSi == maBacSiDau.Value) : -1;
                if (hangDau >= 0)
                {
                    FirstDisplayedScrollingRowIndex = hangDau;
                }

                HorizontalScrollingOffset = cuonNgangCu;
            }
        }

        internal void XoaDuLieu()
        {
            oHover = new Point(-1, -1);
            theHover = -1;
            Cursor = Cursors.Default;
            RowCount = 0;
            cacHang.Clear();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            DatKichThuoc();
        }

        protected override void OnDpiChangedAfterParent(EventArgs e)
        {
            base.OnDpiChangedAfterParent(e);
            DatKichThuoc();
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            DatRongCot();
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            if (fontTieuDe != null)
            {
                DatFontTieuDe();
            }
        }

        private void DatFontTieuDe()
        {
            Font cu = fontTieuDe;
            fontTieuDe = new Font(Font, FontStyle.Bold);
            ColumnHeadersDefaultCellStyle.Font = fontTieuDe;
            cu?.Dispose();
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            if (disposing)
            {
                fontTieuDe?.Dispose();
                fontTieuDe = null;
            }
        }

        private void DatRongCot()
        {
            if (Columns.Count != 8)
            {
                return;
            }

            Columns[0].Width = UITheme.Scale(166, DeviceDpi);
            int rong = Math.Max(UITheme.Scale(103, DeviceDpi),
                (ClientSize.Width - Columns[0].Width - SystemInformation.VerticalScrollBarWidth - 2) / 7);
            for (int cot = 1; cot < Columns.Count; cot++)
            {
                Columns[cot].Width = rong;
            }
        }

        private void DatKichThuoc()
        {
            DatRongCot();
            ColumnHeadersHeight = UITheme.Scale(41, DeviceDpi);
            for (int i = 0; i < cacHang.Count; i++)
            {
                int nhieuNhat = cacHang[i].CacNgay.Max(ca => Math.Min(SoTheToiDa + 1, ca.Length));
                Rows[i].Height = Math.Max(UITheme.Scale(55, DeviceDpi),
                    2 * Le + nhieuNhat * CaoThe + Math.Max(0, nhieuNhat - 1) * CachThe);
            }

            Invalidate();
        }

        protected override void OnCellValueNeeded(DataGridViewCellValueEventArgs e)
        {
            base.OnCellValueNeeded(e);
            if (e.RowIndex < 0 || e.RowIndex >= cacHang.Count || e.ColumnIndex < 0)
            {
                return;
            }

            var hang = cacHang[e.RowIndex];
            e.Value = e.ColumnIndex == 0 ? $"{hang.BacSi.HoTen}, {hang.ChuyenKhoa}" : MoTaO(e.RowIndex, e.ColumnIndex);
        }

        protected override void OnCellToolTipTextNeeded(DataGridViewCellToolTipTextNeededEventArgs e)
        {
            base.OnCellToolTipTextNeeded(e);
            if (e.RowIndex >= 0 && e.RowIndex < cacHang.Count && e.ColumnIndex >= 0)
            {
                var hang = cacHang[e.RowIndex];
                e.ToolTipText = e.ColumnIndex == 0 ? $"{hang.BacSi.HoTen}\r\n{hang.ChuyenKhoa}" : MoTaO(e.RowIndex, e.ColumnIndex);
            }
        }

        private string MoTaO(int hang, int cot)
        {
            var cacCa = cacHang[hang].CacNgay[cot - 1];
            if (cacCa.Length == 0)
            {
                return CoTheThem(hang, cot) ? "Ô trống · Bấm hoặc nhấn Enter để thêm ca" : "Không có ca";
            }

            return string.Join("\r\n", cacCa.Take(SoTheToiDa).Select(KhungGio)) +
                (cacCa.Length > SoTheToiDa ? $"\r\n+{cacCa.Length - SoTheToiDa} ca" : "");
        }

        private bool CoTheThem(int hang, int cot)
            => cacHang[hang].BacSi.DangLamViec && dauTuan.AddDays(cot - 1) >= LichLamViecBLL.HomNay;

        private static string KhungGio(LichLamViecHienThiDTO ca)
            => $"{GiaoDienLichLamViec.Gio(ca.GioBatDau)} – {GiaoDienLichLamViec.Gio(ca.GioKetThuc)}";

        private Rectangle KhungThe(Rectangle o, int i)
            => new Rectangle(o.Left + Le, o.Top + Le + i * (CaoThe + CachThe), Math.Max(1, o.Width - 2 * Le), CaoThe);

        protected override void OnCellPainting(DataGridViewCellPaintingEventArgs e)
        {
            base.OnCellPainting(e);
            if (e.RowIndex < 0 || e.RowIndex >= cacHang.Count || e.ColumnIndex < 0)
            {
                return;
            }

            var diem = new Point(e.ColumnIndex, e.RowIndex);
            bool focus = Focused && CurrentCellAddress == diem;
            Rectangle o = e.CellBounds;
            var trangThai = e.Graphics.Save();
            try
            {
                e.Graphics.SetClip(Rectangle.Intersect(e.ClipBounds, GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, true)),
                    CombineMode.Intersect);
                Color nen = e.ColumnIndex > 0 && dauTuan.AddDays(e.ColumnIndex - 1) == homNay
                    ? NenHomNay : e.RowIndex % 2 == 0 ? UITheme.Surface : UITheme.Background;
                using (var but = new SolidBrush(nen))
                using (var vien = new Pen(VienMaTran))
                {
                    e.Graphics.FillRectangle(but, o);
                    e.Graphics.DrawLine(vien, o.Left, o.Bottom - 1, o.Right, o.Bottom - 1);
                    e.Graphics.DrawLine(vien, o.Right - 1, o.Top, o.Right - 1, o.Bottom);
                }

                var hang = cacHang[e.RowIndex];
                if (e.ColumnIndex == 0)
                {
                    var ten = new Rectangle(o.Left + 2 * Le, o.Top + Le, Math.Max(1, o.Width - 4 * Le), CaoThe);
                    using (var dam = new Font(Font, FontStyle.Bold))
                    {
                        VeChu(e.Graphics, hang.BacSi.HoTen, dam, ten, UITheme.Navy);
                    }
                    ten.Y += CaoThe;
                    ten.Height = Math.Max(1, o.Bottom - ten.Y - Le);
                    VeChu(e.Graphics, hang.ChuyenKhoa, Font, ten, UITheme.Muted);
                }
                else
                {
                    var cacCa = hang.CacNgay[e.ColumnIndex - 1];
                    for (int i = 0; i < Math.Min(SoTheToiDa, cacCa.Length); i++)
                    {
                        Rectangle khung = KhungThe(o, i);
                        string gio = KhungGio(cacCa[i]);
                        if (TextRenderer.MeasureText(gio, Font).Width > khung.Width - 2 * Le)
                        {
                            gio = GioNgan(cacCa[i].GioBatDau) + " – " + GioNgan(cacCa[i].GioKetThuc);
                        }

                        Color nenCa = diem == oHover && i == theHover ? NenCaHover : NenCa;
                        GiaoDienLichLamViec.VeNut(e.Graphics, khung, Font, gio, nenCa, ChuCa);
                    }

                    if (cacCa.Length > SoTheToiDa)
                    {
                        GiaoDienLichLamViec.VeNut(e.Graphics, KhungThe(o, SoTheToiDa), Font,
                            $"+{cacCa.Length - SoTheToiDa} ca", UITheme.Background, UITheme.Teal);
                    }
                    else if (cacCa.Length == 0 && CoTheThem(e.RowIndex, e.ColumnIndex) && (focus || diem == oHover))
                    {
                        GiaoDienLichLamViec.VeNut(e.Graphics, KhungThe(o, 0), Font, "+", UITheme.Surface, UITheme.Teal);
                    }
                }

                if (focus)
                {
                    ControlPaint.DrawFocusRectangle(e.Graphics, Rectangle.Inflate(o, -2, -2));
                }
            }
            finally
            {
                e.Graphics.Restore(trangThai);
            }

            e.Handled = true;
        }

        private static void VeChu(Graphics g, string chu, Font font, Rectangle vung, Color mau)
            => TextRenderer.DrawText(g, chu, font, vung, mau, TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine |
                TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.PreserveGraphicsClipping);

        private static string GioNgan(TimeSpan gio) => gio.ToString(@"hh\:mm", CultureInfo.InvariantCulture);

        protected override void OnCellMouseEnter(DataGridViewCellEventArgs e)
        {
            base.OnCellMouseEnter(e);
            if (e.RowIndex >= 0 && e.RowIndex < cacHang.Count && e.ColumnIndex > 0)
            {
                oHover = new Point(e.ColumnIndex, e.RowIndex);
                theHover = -1;
                Cursor = CoTheThem(e.RowIndex, e.ColumnIndex) || cacHang[e.RowIndex].CacNgay[e.ColumnIndex - 1].Length != 0
                    ? Cursors.Hand : Cursors.Default;
                InvalidateCell(e.ColumnIndex, e.RowIndex);
            }
        }

        protected override void OnCellMouseLeave(DataGridViewCellEventArgs e)
        {
            base.OnCellMouseLeave(e);
            oHover = new Point(-1, -1);
            theHover = -1;
            Cursor = Cursors.Default;
            if (e.RowIndex >= 0 && e.RowIndex < RowCount && e.ColumnIndex > 0)
            {
                InvalidateCell(e.ColumnIndex, e.RowIndex);
            }
        }

        protected override void OnCellMouseMove(DataGridViewCellMouseEventArgs e)
        {
            base.OnCellMouseMove(e);
            if (e.ColumnIndex <= 0 || e.RowIndex < 0 || e.RowIndex >= cacHang.Count ||
                oHover != new Point(e.ColumnIndex, e.RowIndex))
            {
                return;
            }

            var o = new Rectangle(0, 0, Columns[e.ColumnIndex].Width, Rows[e.RowIndex].Height);
            int soCa = Math.Min(SoTheToiDa, cacHang[e.RowIndex].CacNgay[e.ColumnIndex - 1].Length);
            int the = -1;
            for (int i = 0; i < soCa; i++)
            {
                if (KhungThe(o, i).Contains(e.X, e.Y))
                {
                    the = i;
                    break;
                }
            }

            if (the != theHover)
            {
                theHover = the;
                InvalidateCell(e.ColumnIndex, e.RowIndex);
            }
        }

        protected override void OnCellMouseClick(DataGridViewCellMouseEventArgs e)
        {
            base.OnCellMouseClick(e);
            if (e.Button != MouseButtons.Left || e.RowIndex < 0 || e.RowIndex >= cacHang.Count || e.ColumnIndex <= 0)
            {
                return;
            }

            var ca = cacHang[e.RowIndex].CacNgay[e.ColumnIndex - 1];
            if (ca.Length == 0)
            {
                ThaoTacO(e.RowIndex, e.ColumnIndex);
                return;
            }

            var o = new Rectangle(0, 0, Columns[e.ColumnIndex].Width, Rows[e.RowIndex].Height);
            for (int i = 0; i < Math.Min(ca.Length, SoTheToiDa); i++)
            {
                if (KhungThe(o, i).Contains(e.X, e.Y))
                {
                    XemCa?.Invoke(ca[i].MaLichLamViec);
                    return;
                }
            }

            if (ca.Length > SoTheToiDa && KhungThe(o, SoTheToiDa).Contains(e.X, e.Y))
            {
                XemCacCa?.Invoke(ca);
            }
        }

        protected override bool ProcessDialogKey(Keys keyData)
            => XuLyPhim(keyData) || base.ProcessDialogKey(keyData);

        protected override bool ProcessDataGridViewKey(KeyEventArgs e)
            => XuLyPhim(e.KeyData) || base.ProcessDataGridViewKey(e);

        private bool XuLyPhim(Keys phim)
        {
            if ((phim != Keys.Enter && phim != Keys.Space) || CurrentCellAddress.X <= 0 || CurrentCellAddress.Y < 0)
            {
                return false;
            }

            ThaoTacO(CurrentCellAddress.Y, CurrentCellAddress.X);
            return true;
        }

        private void ThaoTacO(int hang, int cot)
        {
            if (hang >= cacHang.Count)
            {
                return;
            }

            var ca = cacHang[hang].CacNgay[cot - 1];
            if (ca.Length > 1)
            {
                XemCacCa?.Invoke(ca);
            }
            else if (ca.Length == 1)
            {
                XemCa?.Invoke(ca[0].MaLichLamViec);
            }
            else if (CoTheThem(hang, cot))
            {
                ThemCa?.Invoke(cacHang[hang].BacSi.MaBacSi, dauTuan.AddDays(cot - 1));
            }
        }

        private sealed class HangBacSi
        {
            internal BacSiChonLichDTO BacSi { get; set; }
            internal string ChuyenKhoa { get; set; }
            internal LichLamViecHienThiDTO[][] CacNgay { get; set; }
        }
    }
}
