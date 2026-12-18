using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using LEOCare.BLL;

namespace LEOCare.GUI
{
    public partial class FrmAdmin : Form
    {
        private ModernButton menuHienTai;
        private UserControl noiDungHienTai;

        internal event EventHandler DangXuat;

        public FrmAdmin()
        {
            InitializeComponent();
            DoubleBuffered = true;
        }

        internal void NapPhien()
        {
            UserSession phien = TaiKhoanBLL.YeuCauVaiTro(TaiKhoanBLL.VaiTroAdmin);
            lblNguoiDung.Text = "Xin chào, " + phien.TenDangNhap;
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            CapNhatNgayHienTai();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (!DesignMode)
            {
                CapNhatNgayHienTai();
                tmrNgayHienTai.Start();
                btnTongQuan.PerformClick();
            }
        }

        private void tmrNgayHienTai_Tick(object sender, EventArgs e)
        {
            CapNhatNgayHienTai();
        }

        private void CapNhatNgayHienTai()
        {
            // Việt Nam dùng UTC+7; ngày ở header không phụ thuộc múi giờ máy trạm.
            DateTime homNay = DateTime.UtcNow.AddHours(7);
            lblNgayHienTai.Text = homNay.ToString("dddd, dd/MM/yyyy", CultureInfo.GetCultureInfo("vi-VN"));
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (!e.Cancel && noiDungHienTai is UcDashboardAdmin dashboard)
            {
                dashboard.HuyTaiDuLieu();
            }
        }

        private async void btnMenu_Click(object sender, EventArgs e)
        {
            var menu = (ModernButton)sender;
            if (menu == menuHienTai)
            {
                return;
            }

            if (menuHienTai != null)
            {
                menuHienTai.Active = false;
            }

            menuHienTai = menu;
            menu.Active = true;
            lblTieuDe.Text = menu.Text;

            if (noiDungHienTai != null)
            {
                pnlNoiDung.Controls.Remove(noiDungHienTai);
                noiDungHienTai.Dispose();
            }

            if (menu == btnTongQuan)
            {
                noiDungHienTai = new UcDashboardAdmin();
            }
            else if (menu == btnChuyenKhoa)
            {
                noiDungHienTai = new UcQuanLyChuyenKhoa();
            }
            else if (menu == btnBacSi)
            {
                noiDungHienTai = new UcQuanLyBacSi();
            }
            else if (menu == btnBenhNhan)
            {
                noiDungHienTai = new UcQuanLyBenhNhan();
            }
            else if (menu == btnTaiKhoan)
            {
                noiDungHienTai = new UcQuanLyTaiKhoan();
            }
            else if (menu == btnThuoc)
            {
                noiDungHienTai = new UcQuanLyThuoc();
            }
            else if (menu == btnLichLamViec)
            {
                noiDungHienTai = new UcQuanLyLichLamViec();
            }
            else if (menu == btnLichHen)
            {
                noiDungHienTai = new UcQuanLyLichHen();
            }
            else if (menu == btnPhieuKham)
            {
                noiDungHienTai = new UcQuanLyPhieuKham();
            }
            else if (menu == btnDonThuoc)
            {
                noiDungHienTai = new UcQuanLyDonThuoc();
            }
            else if (menu == btnBaoCao)
            {
                noiDungHienTai = new UcThongKeBaoCaoAdmin();
            }
            else
            {
                noiDungHienTai = TaoTrangDangPhatTrien();
            }

            noiDungHienTai.Dock = DockStyle.Fill;
            pnlNoiDung.Controls.Add(noiDungHienTai);

            if (noiDungHienTai is UcDashboardAdmin dashboard)
            {
                await dashboard.TaiDuLieuAsync();
            }
            else if (noiDungHienTai is UcQuanLyChuyenKhoa chuyenKhoa)
            {
                await chuyenKhoa.TaiLanDauAsync();
            }
            else if (noiDungHienTai is UcQuanLyBacSi bacSi)
            {
                await bacSi.TaiLanDauAsync();
            }
            else if (noiDungHienTai is UcQuanLyBenhNhan benhNhan)
            {
                await benhNhan.TaiLanDauAsync();
            }
            else if (noiDungHienTai is UcQuanLyTaiKhoan taiKhoan)
            {
                await taiKhoan.TaiLanDauAsync();
            }
            else if (noiDungHienTai is UcQuanLyThuoc thuoc)
            {
                await thuoc.TaiLanDauAsync();
            }
            else if (noiDungHienTai is UcQuanLyLichLamViec lichLamViec)
            {
                await lichLamViec.TaiLanDauAsync();
            }
            else if (noiDungHienTai is UcQuanLyLichHen lichHen)
            {
                await lichHen.TaiLanDauAsync();
            }
            else if (noiDungHienTai is UcQuanLyPhieuKham phieuKham)
            {
                await phieuKham.TaiLanDauAsync();
            }
            else if (noiDungHienTai is UcQuanLyDonThuoc donThuoc)
            {
                await donThuoc.TaiLanDauAsync();
            }
            else if (noiDungHienTai is UcThongKeBaoCaoAdmin baoCao)
            {
                await baoCao.TaiLanDauAsync();
            }
        }

        private static UserControl TaoTrangDangPhatTrien()
        {
            var trang = new UserControl();
            trang.Controls.Add(new Label
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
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
