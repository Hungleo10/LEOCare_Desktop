using System;
using System.Drawing;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using LEOCare.BLL;
using LEOCare.Models;
using LoiDonThuoc = LEOCare.BLL.DonThuocBLL.LoiDonThuocException;

namespace LEOCare.GUI
{
    public partial class FrmChiTietDonThuoc : Form
    {
        private readonly int maDonThuoc;
        private readonly CancellationTokenSource vongDoi = new CancellationTokenSource();
        private DonThuocDTO hoSo;
        internal string LoiQuyen { get; private set; }

        public FrmChiTietDonThuoc()
            : this(0)
        {
        }

        internal FrmChiTietDonThuoc(int maDonThuoc)
        {
            this.maDonThuoc = maDonThuoc;
            InitializeComponent();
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
            };
        }

        protected override async void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (maDonThuoc > 0 && !IsDisposed)
            {
                await TaiAsync(vongDoi.Token);
            }
            else if (!IsDisposed)
            {
                lblThongBao.ForeColor = UITheme.Danger;
                lblThongBao.Text = "Mã đơn thuốc không hợp lệ.";
            }
        }

        private bool ConHienThi(CancellationToken token)
        {
            return !IsDisposed && !Disposing && !token.IsCancellationRequested;
        }

        private async Task TaiAsync(CancellationToken token)
        {
            pnlCuon.Visible = false;
            lblThongBao.ForeColor = UITheme.Muted;
            lblThongBao.Text = "Đang tải chi tiết đơn thuốc…";
            try
            {
                DonThuocChiTietDTO chiTiet = await DonThuocBLL.TaiChiTietAsync(maDonThuoc, token);
                if (!ConHienThi(token))
                {
                    return;
                }

                DatThongTin(chiTiet);
                CapNhatRongNoiDung();
                pnlCuon.Visible = true;
                lblThongBao.Text = string.Empty;
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
                // Cửa sổ đã đóng.
            }
            catch (UnauthorizedAccessException ex)
            {
                if (ConHienThi(token))
                {
                    MatQuyen(ex.Message);
                }
            }
            catch (LoiDonThuoc ex)
            {
                if (ConHienThi(token))
                {
                    lblThongBao.ForeColor = UITheme.Danger;
                    lblThongBao.Text = ex.Message;
                }
            }
        }

        private void DatThongTin(DonThuocChiTietDTO chiTiet)
        {
            hoSo = chiTiet.DonThuoc;
            DatGiaTri(lblMaDon, hoSo.MaDonThuoc.ToString(CultureInfo.InvariantCulture));
            DatGiaTri(lblMaPhieuKham, hoSo.MaPhieuKham.ToString(CultureInfo.InvariantCulture));
            DatGiaTri(lblBenhNhan, NoiMotDong(hoSo.TenBenhNhan, hoSo.SoDienThoaiBenhNhan));
            DatGiaTri(lblBacSi, NoiMotDong(hoSo.TenBacSi, hoSo.TenChuyenKhoa));
            DatGiaTri(lblNgayKeDon, GiaoDienDonThuoc.NgayGio(hoSo.NgayKeDon));
            var nhan = GiaoDienDonThuoc.NhanTrangThai(hoSo.TrangThai);
            pnlTrangThai.Width = TextRenderer.MeasureText(nhan.Chu, pnlTrangThai.Font).Width +
                2 * UITheme.Scale(9, DeviceDpi);
            pnlTrangThai.AccessibleName = "Trạng thái: " + nhan.Chu;
            pnlTrangThai.Invalidate();
            DatGiaTri(lblGhiChu, hoSo.GhiChu);
            DungBangThuoc(chiTiet);
        }

        private static void DatGiaTri(Label nhan, string giaTri)
        {
            bool coGiaTri = !string.IsNullOrWhiteSpace(giaTri);
            nhan.Text = coGiaTri ? giaTri.Trim() : "Không có thông tin";
            nhan.ForeColor = coGiaTri ? UITheme.Text : UITheme.Muted;
        }

        private static string NoiMotDong(string chinh, string phu)
        {
            bool coChinh = !string.IsNullOrWhiteSpace(chinh);
            bool coPhu = !string.IsNullOrWhiteSpace(phu);
            if (coChinh && coPhu)
            {
                return chinh.Trim() + " - " + phu.Trim();
            }

            return coChinh ? chinh.Trim() : (coPhu ? phu.Trim() : null);
        }

        private void DungBangThuoc(DonThuocChiTietDTO chiTiet)
        {
            bangThuoc.SuspendLayout();
            bangThuoc.Controls.Clear();
            bangThuoc.ColumnStyles.Clear();
            bangThuoc.RowStyles.Clear();
            bangThuoc.ColumnCount = 5;
            bangThuoc.RowCount = 0;
            bangThuoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            bangThuoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            bangThuoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16F));
            bangThuoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
            bangThuoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
            try
            {
                ThemHangThuoc("Thuốc", "Số lượng", "Đơn giá lịch sử", "Cách dùng", "Thành tiền", true, false, false);

                int hangVach = bangThuoc.RowCount++;
                bangThuoc.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                var vach = new Panel
                {
                    Height = 1, BackColor = UITheme.Line, Dock = DockStyle.Top, Margin = new Padding(0, 0, 0, 6)
                };
                bangThuoc.Controls.Add(vach, 0, hangVach);
                bangThuoc.SetColumnSpan(vach, 5);

                if (chiTiet.ChiTiet.Count == 0)
                {
                    int hangTrong = bangThuoc.RowCount++;
                    bangThuoc.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                    var lblTrong = new Label
                    {
                        Text = "Không có thông tin", AutoSize = true, UseMnemonic = false,
                        Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                        ForeColor = UITheme.Muted, Margin = new Padding(0, 6, 0, 0), BackColor = Color.Transparent
                    };
                    bangThuoc.Controls.Add(lblTrong, 0, hangTrong);
                    bangThuoc.SetColumnSpan(lblTrong, 5);
                }
                else
                {
                    foreach (ChiTietDonThuocDTO dong in chiTiet.ChiTiet)
                    {
                        string tenThuoc = string.IsNullOrWhiteSpace(dong.TenThuoc) ? "—" : dong.TenThuoc.Trim();
                        string soLuong = dong.SoLuong.ToString("N0", GiaoDienLichLamViec.TiengViet) +
                            (string.IsNullOrWhiteSpace(dong.DonViTinh) ? string.Empty : " " + dong.DonViTinh.Trim());
                        bool thieuGia = !dong.DonGia.HasValue;
                        string donGia = thieuGia ? "Chưa có giá lịch sử" : GiaoDienDonThuoc.Tien(dong.DonGia.Value);
                        bool coCachDung = !string.IsNullOrWhiteSpace(dong.CachDung);
                        string cachDung = coCachDung ? dong.CachDung.Trim() : "Không có thông tin";
                        string thanhTien = dong.ThanhTien.HasValue ? GiaoDienDonThuoc.Tien(dong.ThanhTien.Value) : "—";
                        ThemHangThuoc(tenThuoc, soLuong, donGia, cachDung, thanhTien, false, thieuGia, !coCachDung);
                    }
                }

                if (!chiTiet.CoDuDonGia)
                {
                    lblTongTien.Text = "Tổng tiền: Không xác định (có dòng chưa có đơn giá lịch sử)";
                    lblTongTien.ForeColor = UITheme.Danger;
                }
                else
                {
                    lblTongTien.Text = "Tổng tiền đơn: " + GiaoDienDonThuoc.Tien(chiTiet.TongTien ?? 0);
                    lblTongTien.ForeColor = UITheme.Navy;
                }
            }
            finally
            {
                bangThuoc.ResumeLayout(true);
            }
        }

        private void ThemHangThuoc(string thuoc, string soLuong, string donGia, string cachDung, string thanhTien,
            bool laTieuDe, bool thieuGia, bool cachDungTrong)
        {
            int hang = bangThuoc.RowCount++;
            bangThuoc.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            int[] tyLe = { 25, 15, 16, 22, 22 };
            string[] chu = { thuoc, soLuong, donGia, cachDung, thanhTien };
            for (int cot = 0; cot < 5; cot++)
            {
                bool canPhai = cot == 1 || cot == 2 || cot == 4;
                Color mau = laTieuDe ? UITheme.Muted : UITheme.Text;
                if (!laTieuDe && cot == 2 && thieuGia)
                {
                    mau = UITheme.Danger;
                }
                else if (!laTieuDe && cot == 3 && cachDungTrong)
                {
                    mau = UITheme.Muted;
                }

                var nhan = new Label
                {
                    Text = chu[cot] ?? string.Empty,
                    AutoSize = true,
                    UseMnemonic = false,
                    BackColor = Color.Transparent,
                    ForeColor = mau,
                    Font = laTieuDe
                        ? new Font("Segoe UI", 9F, FontStyle.Bold)
                        : new Font("Segoe UI", 10F, FontStyle.Regular),
                    Margin = new Padding(0, laTieuDe ? 0 : 5, 8, laTieuDe ? 4 : 5),
                    Anchor = canPhai ? (AnchorStyles.Top | AnchorStyles.Right) : (AnchorStyles.Top | AnchorStyles.Left),
                    TextAlign = canPhai ? ContentAlignment.TopRight : ContentAlignment.TopLeft,
                    Tag = tyLe[cot],
                    MaximumSize = new Size(160, 0)
                };
                bangThuoc.Controls.Add(nhan, cot, hang);
            }
        }

        private void TrangThai_Paint(object sender, PaintEventArgs e)
        {
            if (hoSo != null)
            {
                GiaoDienDonThuoc.VeNhan(e.Graphics, pnlTrangThai.ClientRectangle, pnlTrangThai.ClientRectangle,
                    pnlTrangThai.Font, DeviceDpi, GiaoDienDonThuoc.NhanTrangThai(hoSo.TrangThai), canLe: false);
            }
        }

        private void CapNhatRongNoiDung()
        {
            if (pnlCuon == null || khungNoiDung == null || theThongTin == null || bangThuoc == null)
            {
                return;
            }

            int rong = pnlCuon.ClientSize.Width - khungNoiDung.Padding.Horizontal - theThongTin.Padding.Horizontal -
                SystemInformation.VerticalScrollBarWidth - 8;
            rong = Math.Max(160, rong);
            int rongThongTin = Math.Max(80, rong - 138 - 8);
            foreach (Label nhan in new[] { lblMaDon, lblMaPhieuKham, lblBenhNhan, lblBacSi, lblNgayKeDon, lblGhiChu })
            {
                nhan.MaximumSize = new Size(rongThongTin, 0);
            }

            foreach (Control c in bangThuoc.Controls)
            {
                if (c is Label nhan && nhan.Tag is int tyLe)
                {
                    int rongCot = Math.Max(36, (int)Math.Round(rong * tyLe / 100.0) - 10);
                    nhan.MaximumSize = new Size(rongCot, 0);
                }
            }
        }

        private void MatQuyen(string thongBao)
        {
            LoiQuyen = thongBao;
            pnlCuon.Visible = false;
            DialogResult = DialogResult.Abort;
        }
    }
}
