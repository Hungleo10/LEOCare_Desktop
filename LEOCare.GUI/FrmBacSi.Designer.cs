using System.Drawing;
using System.Windows.Forms;

namespace LEOCare.GUI
{
    partial class FrmBacSi
    {
        private System.ComponentModel.IContainer components = null;
        private Timer tmrNgayHienTai;
        private TableLayoutPanel boCucChinh;
        private TableLayoutPanel sidebar;
        private TableLayoutPanel thuongHieu;
        private ModernIconBadge iconThuongHieu;
        private Label lblThuongHieu;
        private Label lblNhanBacSi;
        private Panel pnlCuonMenu;
        private TableLayoutPanel menuHost;
        private ModernButton btnTongQuan;
        private ModernButton btnLichKham;
        private ModernButton btnQuanLyBuoiKham;
        private ModernButton btnLichSuKham;
        private ModernButton btnKeDonThuoc;
        private ModernButton btnDangXuat;
        private TableLayoutPanel header;
        private Label lblTieuDe;
        private TableLayoutPanel boCucPhien;
        private Label lblNguoiDung;
        private Label lblChuyenKhoa;
        private Label lblNgayHienTai;
        private ModernIconBadge avatarBacSi;
        private Panel pnlBreadcrumb;
        private TableLayoutPanel boCucBreadcrumb;
        private ModernButton btnQuayLai;
        private FlowLayoutPanel thanhBreadcrumb;
        private Label lblLoaiDieuHuong;
        private Panel pnlNoiDung;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            tmrNgayHienTai = new Timer(components);
            boCucChinh = new TableLayoutPanel();
            sidebar = new TableLayoutPanel();
            thuongHieu = new TableLayoutPanel();
            iconThuongHieu = new ModernIconBadge();
            lblThuongHieu = new Label();
            lblNhanBacSi = new Label();
            pnlCuonMenu = new Panel();
            menuHost = new TableLayoutPanel();
            btnTongQuan = TaoNutMenu();
            btnLichKham = TaoNutMenu();
            btnQuanLyBuoiKham = TaoNutMenu();
            btnLichSuKham = TaoNutMenu();
            btnKeDonThuoc = TaoNutMenu();
            btnDangXuat = TaoNutMenu();
            header = new TableLayoutPanel();
            lblTieuDe = new Label();
            boCucPhien = new TableLayoutPanel();
            lblNguoiDung = new Label();
            lblChuyenKhoa = new Label();
            lblNgayHienTai = new Label();
            avatarBacSi = new ModernIconBadge();
            pnlBreadcrumb = new Panel();
            boCucBreadcrumb = new TableLayoutPanel();
            btnQuayLai = GiaoDienLichLamViec.Nut("← Quay lại");
            thanhBreadcrumb = new FlowLayoutPanel();
            lblLoaiDieuHuong = new Label();
            pnlNoiDung = new Panel();
            boCucChinh.SuspendLayout();
            sidebar.SuspendLayout();
            thuongHieu.SuspendLayout();
            pnlCuonMenu.SuspendLayout();
            menuHost.SuspendLayout();
            header.SuspendLayout();
            boCucPhien.SuspendLayout();
            pnlBreadcrumb.SuspendLayout();
            boCucBreadcrumb.SuspendLayout();
            SuspendLayout();

            tmrNgayHienTai.Interval = 60000;
            tmrNgayHienTai.Tick += tmrNgayHienTai_Tick;

            boCucChinh.ColumnCount = 2;
            boCucChinh.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 248F));
            boCucChinh.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            boCucChinh.Controls.Add(sidebar, 0, 0);
            boCucChinh.Controls.Add(header, 1, 0);
            boCucChinh.Controls.Add(pnlBreadcrumb, 1, 1);
            boCucChinh.Controls.Add(pnlNoiDung, 1, 2);
            boCucChinh.Dock = DockStyle.Fill;
            boCucChinh.Name = "boCucChinh";
            boCucChinh.RowCount = 3;
            boCucChinh.RowStyles.Add(new RowStyle(SizeType.Absolute, 78F));
            boCucChinh.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            boCucChinh.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            boCucChinh.SetRowSpan(sidebar, 3);

            sidebar.BackColor = UITheme.Navy;
            sidebar.ColumnCount = 1;
            sidebar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            sidebar.Controls.Add(thuongHieu, 0, 0);
            sidebar.Controls.Add(lblNhanBacSi, 0, 1);
            sidebar.Controls.Add(pnlCuonMenu, 0, 2);
            sidebar.Controls.Add(btnDangXuat, 0, 3);
            sidebar.Dock = DockStyle.Fill;
            sidebar.ForeColor = Color.White;
            sidebar.Margin = new Padding(0);
            sidebar.Name = "sidebar";
            sidebar.Padding = new Padding(14);
            sidebar.RowCount = 4;
            sidebar.RowStyles.Add(new RowStyle(SizeType.Absolute, 66F));
            sidebar.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            sidebar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            sidebar.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));

            thuongHieu.BackColor = UITheme.Navy;
            thuongHieu.ColumnCount = 2;
            thuongHieu.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 48F));
            thuongHieu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            thuongHieu.Controls.Add(iconThuongHieu, 0, 0);
            thuongHieu.Controls.Add(lblThuongHieu, 1, 0);
            thuongHieu.Dock = DockStyle.Fill;
            thuongHieu.Margin = new Padding(3, 0, 0, 8);
            thuongHieu.RowCount = 1;
            thuongHieu.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            iconThuongHieu.Anchor = AnchorStyles.Left;
            iconThuongHieu.Icon = UIIcon.Specialty;
            iconThuongHieu.Margin = new Padding(0);
            iconThuongHieu.Size = new Size(40, 40);

            lblThuongHieu.Dock = DockStyle.Fill;
            lblThuongHieu.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            lblThuongHieu.ForeColor = Color.White;
            lblThuongHieu.Name = "lblThuongHieu";
            lblThuongHieu.Text = "LEOCare";
            lblThuongHieu.TextAlign = ContentAlignment.MiddleLeft;

            lblNhanBacSi.Dock = DockStyle.Fill;
            lblNhanBacSi.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblNhanBacSi.ForeColor = Color.FromArgb(155, 183, 212);
            lblNhanBacSi.Margin = new Padding(12, 0, 0, 0);
            lblNhanBacSi.Name = "lblNhanBacSi";
            lblNhanBacSi.Text = "KHU VỰC BÁC SĨ";
            lblNhanBacSi.TextAlign = ContentAlignment.MiddleLeft;
            lblNhanBacSi.UseMnemonic = false;

            pnlCuonMenu.AutoScroll = true;
            pnlCuonMenu.BackColor = UITheme.Navy;
            pnlCuonMenu.Controls.Add(menuHost);
            pnlCuonMenu.Dock = DockStyle.Fill;
            pnlCuonMenu.Margin = new Padding(0, 0, 0, 6);
            pnlCuonMenu.Name = "pnlCuonMenu";

            menuHost.AutoSize = true;
            menuHost.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            menuHost.BackColor = UITheme.Navy;
            menuHost.ColumnCount = 1;
            menuHost.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            menuHost.Controls.Add(btnTongQuan, 0, 0);
            menuHost.Controls.Add(btnLichKham, 0, 1);
            menuHost.Controls.Add(btnQuanLyBuoiKham, 0, 2);
            menuHost.Controls.Add(btnLichSuKham, 0, 3);
            menuHost.Controls.Add(btnKeDonThuoc, 0, 4);
            menuHost.Dock = DockStyle.Top;
            menuHost.Name = "menuHost";
            menuHost.RowCount = 5;
            for (int i = 0; i < 5; i++)
            {
                menuHost.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            }

            btnTongQuan.Dock = DockStyle.Fill;
            btnTongQuan.Icon = UIIcon.Dashboard;
            btnTongQuan.Margin = new Padding(0, 0, 4, 3);
            btnTongQuan.Name = "btnTongQuan";
            btnTongQuan.SidebarItem = true;
            btnTongQuan.TabIndex = 0;
            btnTongQuan.Text = "Tổng quan";
            btnTongQuan.Click += btnMenu_Click;

            btnLichKham.Dock = DockStyle.Fill;
            btnLichKham.Icon = UIIcon.Appointment;
            btnLichKham.Margin = new Padding(0, 0, 4, 3);
            btnLichKham.Name = "btnLichKham";
            btnLichKham.SidebarItem = true;
            btnLichKham.TabIndex = 1;
            btnLichKham.Text = "Lịch khám của tôi";
            btnLichKham.Click += btnMenu_Click;

            btnQuanLyBuoiKham.Dock = DockStyle.Fill;
            btnQuanLyBuoiKham.Icon = UIIcon.MedicalRecord;
            btnQuanLyBuoiKham.Margin = new Padding(0, 0, 4, 3);
            btnQuanLyBuoiKham.Name = "btnQuanLyBuoiKham";
            btnQuanLyBuoiKham.SidebarItem = true;
            btnQuanLyBuoiKham.TabIndex = 2;
            btnQuanLyBuoiKham.Text = "Quản lý buổi khám";
            btnQuanLyBuoiKham.Click += btnMenu_Click;

            btnLichSuKham.Dock = DockStyle.Fill;
            btnLichSuKham.Icon = UIIcon.Schedule;
            btnLichSuKham.Margin = new Padding(0, 0, 4, 3);
            btnLichSuKham.Name = "btnLichSuKham";
            btnLichSuKham.SidebarItem = true;
            btnLichSuKham.TabIndex = 3;
            btnLichSuKham.Text = "Lịch sử khám";
            btnLichSuKham.Click += btnMenu_Click;

            btnKeDonThuoc.Dock = DockStyle.Fill;
            btnKeDonThuoc.Icon = UIIcon.Prescription;
            btnKeDonThuoc.Margin = new Padding(0, 0, 4, 3);
            btnKeDonThuoc.Name = "btnKeDonThuoc";
            btnKeDonThuoc.SidebarItem = true;
            btnKeDonThuoc.TabIndex = 4;
            btnKeDonThuoc.Text = "Kê đơn thuốc";
            btnKeDonThuoc.Click += btnMenu_Click;

            btnDangXuat.Dock = DockStyle.Fill;
            btnDangXuat.Icon = UIIcon.Logout;
            btnDangXuat.Margin = new Padding(0, 6, 4, 4);
            btnDangXuat.Name = "btnDangXuat";
            btnDangXuat.SidebarItem = true;
            btnDangXuat.TabIndex = 5;
            btnDangXuat.Text = "Đăng xuất";
            btnDangXuat.Click += btnDangXuat_Click;

            header.BackColor = Color.White;
            header.ColumnCount = 3;
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 52F));
            header.Controls.Add(lblTieuDe, 0, 0);
            header.Controls.Add(boCucPhien, 1, 0);
            header.Controls.Add(avatarBacSi, 2, 0);
            header.Dock = DockStyle.Fill;
            header.Margin = new Padding(0);
            header.Name = "header";
            header.Padding = new Padding(24, 0, 24, 0);
            header.RowCount = 1;
            header.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            lblTieuDe.AutoEllipsis = true;
            lblTieuDe.Dock = DockStyle.Fill;
            lblTieuDe.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTieuDe.ForeColor = UITheme.Navy;
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Text = "Tổng quan";
            lblTieuDe.TextAlign = ContentAlignment.MiddleLeft;
            lblTieuDe.UseMnemonic = false;

            boCucPhien.ColumnCount = 1;
            boCucPhien.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            boCucPhien.Controls.Add(lblNguoiDung, 0, 0);
            boCucPhien.Controls.Add(lblChuyenKhoa, 0, 1);
            boCucPhien.Controls.Add(lblNgayHienTai, 0, 2);
            boCucPhien.Dock = DockStyle.Fill;
            boCucPhien.Margin = new Padding(0, 6, 10, 6);
            boCucPhien.Name = "boCucPhien";
            boCucPhien.RowCount = 3;
            boCucPhien.RowStyles.Add(new RowStyle(SizeType.Percent, 36F));
            boCucPhien.RowStyles.Add(new RowStyle(SizeType.Percent, 30F));
            boCucPhien.RowStyles.Add(new RowStyle(SizeType.Percent, 34F));

            lblNguoiDung.AutoEllipsis = true;
            lblNguoiDung.Dock = DockStyle.Fill;
            lblNguoiDung.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblNguoiDung.ForeColor = UITheme.Text;
            lblNguoiDung.Margin = new Padding(0);
            lblNguoiDung.Name = "lblNguoiDung";
            lblNguoiDung.Text = "Xin chào, Bác sĩ";
            lblNguoiDung.TextAlign = ContentAlignment.MiddleRight;
            lblNguoiDung.UseMnemonic = false;

            lblChuyenKhoa.AutoEllipsis = true;
            lblChuyenKhoa.Dock = DockStyle.Fill;
            lblChuyenKhoa.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblChuyenKhoa.ForeColor = UITheme.Teal;
            lblChuyenKhoa.Margin = new Padding(0);
            lblChuyenKhoa.Name = "lblChuyenKhoa";
            lblChuyenKhoa.TextAlign = ContentAlignment.MiddleRight;
            lblChuyenKhoa.UseMnemonic = false;

            lblNgayHienTai.AutoEllipsis = true;
            lblNgayHienTai.Dock = DockStyle.Fill;
            lblNgayHienTai.ForeColor = UITheme.Muted;
            lblNgayHienTai.Margin = new Padding(0);
            lblNgayHienTai.Name = "lblNgayHienTai";
            lblNgayHienTai.TextAlign = ContentAlignment.MiddleRight;
            lblNgayHienTai.UseMnemonic = false;

            avatarBacSi.AccessibleName = "Avatar bác sĩ";
            avatarBacSi.Anchor = AnchorStyles.Right;
            avatarBacSi.Icon = UIIcon.Doctor;
            avatarBacSi.Margin = new Padding(0);
            avatarBacSi.Name = "avatarBacSi";
            avatarBacSi.Size = new Size(44, 44);

            pnlBreadcrumb.BackColor = UITheme.Surface;
            pnlBreadcrumb.Dock = DockStyle.Fill;
            pnlBreadcrumb.Margin = new Padding(0);
            pnlBreadcrumb.Name = "pnlBreadcrumb";
            pnlBreadcrumb.Paint += (sender, e) =>
            {
                using (var pen = new Pen(UITheme.Line))
                {
                    e.Graphics.DrawLine(pen, 0, pnlBreadcrumb.Height - 1, pnlBreadcrumb.Width, pnlBreadcrumb.Height - 1);
                }
            };

            boCucBreadcrumb.BackColor = UITheme.Surface;
            boCucBreadcrumb.ColumnCount = 3;
            boCucBreadcrumb.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            boCucBreadcrumb.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            boCucBreadcrumb.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            boCucBreadcrumb.Controls.Add(btnQuayLai, 0, 0);
            boCucBreadcrumb.Controls.Add(thanhBreadcrumb, 1, 0);
            boCucBreadcrumb.Controls.Add(lblLoaiDieuHuong, 2, 0);
            boCucBreadcrumb.Dock = DockStyle.Fill;
            boCucBreadcrumb.Margin = new Padding(0);
            boCucBreadcrumb.Name = "boCucBreadcrumb";
            boCucBreadcrumb.Padding = new Padding(18, 4, 18, 4);
            boCucBreadcrumb.RowCount = 1;
            boCucBreadcrumb.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            btnQuayLai.AccessibleName = "Quay lại màn hình trước";
            btnQuayLai.Anchor = AnchorStyles.Left;
            btnQuayLai.Enabled = false;
            btnQuayLai.Margin = new Padding(0, 0, 14, 0);
            btnQuayLai.Name = "btnQuayLai";
            btnQuayLai.PaintParentBackColor = true;
            btnQuayLai.Tone = ModernButtonTone.Neutral;
            btnQuayLai.Click += btnQuayLai_Click;

            thanhBreadcrumb.AutoScroll = false;
            thanhBreadcrumb.BackColor = UITheme.Surface;
            thanhBreadcrumb.Dock = DockStyle.Fill;
            thanhBreadcrumb.FlowDirection = FlowDirection.LeftToRight;
            thanhBreadcrumb.Margin = new Padding(0);
            thanhBreadcrumb.Name = "thanhBreadcrumb";
            thanhBreadcrumb.WrapContents = false;

            lblLoaiDieuHuong.Anchor = AnchorStyles.Right;
            lblLoaiDieuHuong.AutoSize = true;
            lblLoaiDieuHuong.BackColor = UITheme.NeutralButton;
            lblLoaiDieuHuong.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblLoaiDieuHuong.ForeColor = UITheme.Navy;
            lblLoaiDieuHuong.Margin = new Padding(10, 0, 0, 0);
            lblLoaiDieuHuong.Name = "lblLoaiDieuHuong";
            lblLoaiDieuHuong.Padding = new Padding(8, 3, 8, 3);
            lblLoaiDieuHuong.Text = "Menu";
            lblLoaiDieuHuong.TextAlign = ContentAlignment.MiddleCenter;
            lblLoaiDieuHuong.UseMnemonic = false;

            pnlBreadcrumb.Controls.Add(boCucBreadcrumb);

            pnlNoiDung.BackColor = UITheme.Background;
            pnlNoiDung.Dock = DockStyle.Fill;
            pnlNoiDung.Margin = new Padding(0);
            pnlNoiDung.Name = "pnlNoiDung";

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1200, 760);
            Controls.Add(boCucChinh);
            Font = new Font("Segoe UI", 9F);
            ForeColor = UITheme.Text;
            MinimumSize = new Size(850, 500);
            Name = "FrmBacSi";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "LEOCare Desktop — Bác sĩ";
            WindowState = FormWindowState.Maximized;
            boCucPhien.ResumeLayout(false);
            header.ResumeLayout(false);
            menuHost.ResumeLayout(false);
            pnlCuonMenu.ResumeLayout(false);
            pnlCuonMenu.PerformLayout();
            thuongHieu.ResumeLayout(false);
            sidebar.ResumeLayout(false);
            pnlBreadcrumb.ResumeLayout(false);
            boCucBreadcrumb.ResumeLayout(false);
            boCucBreadcrumb.PerformLayout();
            boCucChinh.ResumeLayout(false);
            ResumeLayout(false);
        }

        private static ModernButton TaoNutMenu()
        {
            return new ModernButton();
        }
    }
}
