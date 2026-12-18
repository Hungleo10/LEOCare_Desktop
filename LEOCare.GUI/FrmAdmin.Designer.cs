namespace LEOCare.GUI
{
    partial class FrmAdmin
    {
        private System.ComponentModel.IContainer components = null;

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
            this.components = new System.ComponentModel.Container();
            this.tmrNgayHienTai = new System.Windows.Forms.Timer(this.components);
            this.boCucChinh = new System.Windows.Forms.TableLayoutPanel();
            this.sidebar = new System.Windows.Forms.TableLayoutPanel();
            this.thuongHieu = new System.Windows.Forms.TableLayoutPanel();
            this.iconThuongHieu = new LEOCare.GUI.ModernIconBadge();
            this.lblThuongHieu = new System.Windows.Forms.Label();
            this.lblNhanQuanTri = new System.Windows.Forms.Label();
            this.pnlCuonMenu = new System.Windows.Forms.Panel();
            this.menuHost = new System.Windows.Forms.TableLayoutPanel();
            this.btnTongQuan = new LEOCare.GUI.ModernButton();
            this.btnChuyenKhoa = new LEOCare.GUI.ModernButton();
            this.btnBacSi = new LEOCare.GUI.ModernButton();
            this.btnBenhNhan = new LEOCare.GUI.ModernButton();
            this.btnTaiKhoan = new LEOCare.GUI.ModernButton();
            this.btnThuoc = new LEOCare.GUI.ModernButton();
            this.btnLichLamViec = new LEOCare.GUI.ModernButton();
            this.btnLichHen = new LEOCare.GUI.ModernButton();
            this.btnPhieuKham = new LEOCare.GUI.ModernButton();
            this.btnDonThuoc = new LEOCare.GUI.ModernButton();
            this.btnBaoCao = new LEOCare.GUI.ModernButton();
            this.btnDangXuat = new LEOCare.GUI.ModernButton();
            this.header = new System.Windows.Forms.TableLayoutPanel();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.boCucPhien = new System.Windows.Forms.TableLayoutPanel();
            this.lblNguoiDung = new System.Windows.Forms.Label();
            this.lblNgayHienTai = new System.Windows.Forms.Label();
            this.avatarAdmin = new LEOCare.GUI.ModernIconBadge();
            this.pnlNoiDung = new System.Windows.Forms.Panel();
            this.boCucChinh.SuspendLayout();
            this.sidebar.SuspendLayout();
            this.thuongHieu.SuspendLayout();
            this.pnlCuonMenu.SuspendLayout();
            this.menuHost.SuspendLayout();
            this.header.SuspendLayout();
            this.boCucPhien.SuspendLayout();
            this.SuspendLayout();
            //
            // tmrNgayHienTai
            //
            this.tmrNgayHienTai.Interval = 60000;
            this.tmrNgayHienTai.Tick += new System.EventHandler(this.tmrNgayHienTai_Tick);
            //
            // boCucChinh
            //
            this.boCucChinh.ColumnCount = 2;
            this.boCucChinh.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 248F));
            this.boCucChinh.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.boCucChinh.Controls.Add(this.sidebar, 0, 0);
            this.boCucChinh.Controls.Add(this.header, 1, 0);
            this.boCucChinh.Controls.Add(this.pnlNoiDung, 1, 1);
            this.boCucChinh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.boCucChinh.Name = "boCucChinh";
            this.boCucChinh.RowCount = 2;
            this.boCucChinh.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 78F));
            this.boCucChinh.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.boCucChinh.SetRowSpan(this.sidebar, 2);
            //
            // sidebar
            //
            this.sidebar.BackColor = System.Drawing.Color.FromArgb(16, 39, 70);
            this.sidebar.ColumnCount = 1;
            this.sidebar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.sidebar.Controls.Add(this.thuongHieu, 0, 0);
            this.sidebar.Controls.Add(this.lblNhanQuanTri, 0, 1);
            this.sidebar.Controls.Add(this.pnlCuonMenu, 0, 2);
            this.sidebar.Controls.Add(this.btnDangXuat, 0, 3);
            this.sidebar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sidebar.ForeColor = System.Drawing.Color.White;
            this.sidebar.Margin = new System.Windows.Forms.Padding(0);
            this.sidebar.Name = "sidebar";
            this.sidebar.Padding = new System.Windows.Forms.Padding(14);
            this.sidebar.RowCount = 4;
            this.sidebar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 66F));
            this.sidebar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.sidebar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.sidebar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.sidebar.TabIndex = 0;
            //
            // thuongHieu
            //
            this.thuongHieu.ColumnCount = 2;
            this.thuongHieu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.thuongHieu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.thuongHieu.Controls.Add(this.iconThuongHieu, 0, 0);
            this.thuongHieu.Controls.Add(this.lblThuongHieu, 1, 0);
            this.thuongHieu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.thuongHieu.Margin = new System.Windows.Forms.Padding(3, 0, 0, 8);
            this.thuongHieu.Name = "thuongHieu";
            this.thuongHieu.RowCount = 1;
            this.thuongHieu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            //
            // iconThuongHieu
            //
            this.iconThuongHieu.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.iconThuongHieu.Icon = LEOCare.GUI.UIIcon.Specialty;
            this.iconThuongHieu.Margin = new System.Windows.Forms.Padding(0);
            this.iconThuongHieu.Name = "iconThuongHieu";
            this.iconThuongHieu.Size = new System.Drawing.Size(40, 40);
            //
            // lblThuongHieu
            //
            this.lblThuongHieu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblThuongHieu.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this.lblThuongHieu.Name = "lblThuongHieu";
            this.lblThuongHieu.Text = "LEOCare";
            this.lblThuongHieu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblNhanQuanTri
            //
            this.lblNhanQuanTri.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNhanQuanTri.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblNhanQuanTri.ForeColor = System.Drawing.Color.FromArgb(155, 183, 212);
            this.lblNhanQuanTri.Margin = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.lblNhanQuanTri.Name = "lblNhanQuanTri";
            this.lblNhanQuanTri.Text = "QUẢN TRỊ PHÒNG KHÁM";
            this.lblNhanQuanTri.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // pnlCuonMenu
            //
            this.pnlCuonMenu.AutoScroll = true;
            this.pnlCuonMenu.Controls.Add(this.menuHost);
            this.pnlCuonMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCuonMenu.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.pnlCuonMenu.Name = "pnlCuonMenu";
            this.pnlCuonMenu.TabIndex = 1;
            //
            // menuHost
            //
            this.menuHost.AutoSize = true;
            this.menuHost.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.menuHost.ColumnCount = 1;
            this.menuHost.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.menuHost.Controls.Add(this.btnTongQuan, 0, 0);
            this.menuHost.Controls.Add(this.btnChuyenKhoa, 0, 1);
            this.menuHost.Controls.Add(this.btnBacSi, 0, 2);
            this.menuHost.Controls.Add(this.btnBenhNhan, 0, 3);
            this.menuHost.Controls.Add(this.btnTaiKhoan, 0, 4);
            this.menuHost.Controls.Add(this.btnThuoc, 0, 5);
            this.menuHost.Controls.Add(this.btnLichLamViec, 0, 6);
            this.menuHost.Controls.Add(this.btnLichHen, 0, 7);
            this.menuHost.Controls.Add(this.btnPhieuKham, 0, 8);
            this.menuHost.Controls.Add(this.btnDonThuoc, 0, 9);
            this.menuHost.Controls.Add(this.btnBaoCao, 0, 10);
            this.menuHost.Dock = System.Windows.Forms.DockStyle.Top;
            this.menuHost.Name = "menuHost";
            this.menuHost.RowCount = 11;
            this.menuHost.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.menuHost.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.menuHost.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.menuHost.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.menuHost.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.menuHost.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.menuHost.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.menuHost.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.menuHost.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.menuHost.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.menuHost.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            //
            // btnTongQuan
            //
            this.btnTongQuan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnTongQuan.Icon = LEOCare.GUI.UIIcon.Dashboard;
            this.btnTongQuan.Margin = new System.Windows.Forms.Padding(0, 0, 4, 3);
            this.btnTongQuan.Name = "btnTongQuan";
            this.btnTongQuan.SidebarItem = true;
            this.btnTongQuan.TabIndex = 0;
            this.btnTongQuan.Text = "Tổng quan";
            this.btnTongQuan.Click += new System.EventHandler(this.btnMenu_Click);
            //
            // btnChuyenKhoa
            //
            this.btnChuyenKhoa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnChuyenKhoa.Icon = LEOCare.GUI.UIIcon.Specialty;
            this.btnChuyenKhoa.Margin = new System.Windows.Forms.Padding(0, 0, 4, 3);
            this.btnChuyenKhoa.Name = "btnChuyenKhoa";
            this.btnChuyenKhoa.SidebarItem = true;
            this.btnChuyenKhoa.TabIndex = 1;
            this.btnChuyenKhoa.Text = "Quản lý chuyên khoa";
            this.btnChuyenKhoa.Click += new System.EventHandler(this.btnMenu_Click);
            //
            // btnBacSi
            //
            this.btnBacSi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnBacSi.Icon = LEOCare.GUI.UIIcon.Doctor;
            this.btnBacSi.Margin = new System.Windows.Forms.Padding(0, 0, 4, 3);
            this.btnBacSi.Name = "btnBacSi";
            this.btnBacSi.SidebarItem = true;
            this.btnBacSi.TabIndex = 2;
            this.btnBacSi.Text = "Quản lý bác sĩ";
            this.btnBacSi.Click += new System.EventHandler(this.btnMenu_Click);
            //
            // btnBenhNhan
            //
            this.btnBenhNhan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnBenhNhan.Icon = LEOCare.GUI.UIIcon.Patients;
            this.btnBenhNhan.Margin = new System.Windows.Forms.Padding(0, 0, 4, 3);
            this.btnBenhNhan.Name = "btnBenhNhan";
            this.btnBenhNhan.SidebarItem = true;
            this.btnBenhNhan.TabIndex = 3;
            this.btnBenhNhan.Text = "Quản lý bệnh nhân";
            this.btnBenhNhan.Click += new System.EventHandler(this.btnMenu_Click);
            //
            // btnTaiKhoan
            //
            this.btnTaiKhoan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnTaiKhoan.Icon = LEOCare.GUI.UIIcon.Account;
            this.btnTaiKhoan.Margin = new System.Windows.Forms.Padding(0, 0, 4, 3);
            this.btnTaiKhoan.Name = "btnTaiKhoan";
            this.btnTaiKhoan.SidebarItem = true;
            this.btnTaiKhoan.TabIndex = 4;
            this.btnTaiKhoan.Text = "Quản lý tài khoản";
            this.btnTaiKhoan.Click += new System.EventHandler(this.btnMenu_Click);
            //
            // btnThuoc
            //
            this.btnThuoc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnThuoc.Icon = LEOCare.GUI.UIIcon.Medicine;
            this.btnThuoc.Margin = new System.Windows.Forms.Padding(0, 0, 4, 3);
            this.btnThuoc.Name = "btnThuoc";
            this.btnThuoc.SidebarItem = true;
            this.btnThuoc.TabIndex = 5;
            this.btnThuoc.Text = "Quản lý thuốc";
            this.btnThuoc.Click += new System.EventHandler(this.btnMenu_Click);
            //
            // btnLichLamViec
            //
            this.btnLichLamViec.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnLichLamViec.Icon = LEOCare.GUI.UIIcon.Schedule;
            this.btnLichLamViec.Margin = new System.Windows.Forms.Padding(0, 0, 4, 3);
            this.btnLichLamViec.Name = "btnLichLamViec";
            this.btnLichLamViec.SidebarItem = true;
            this.btnLichLamViec.TabIndex = 6;
            this.btnLichLamViec.Text = "Quản lý lịch làm việc";
            this.btnLichLamViec.Click += new System.EventHandler(this.btnMenu_Click);
            //
            // btnLichHen
            //
            this.btnLichHen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnLichHen.Icon = LEOCare.GUI.UIIcon.Appointment;
            this.btnLichHen.Margin = new System.Windows.Forms.Padding(0, 0, 4, 3);
            this.btnLichHen.Name = "btnLichHen";
            this.btnLichHen.SidebarItem = true;
            this.btnLichHen.TabIndex = 7;
            this.btnLichHen.Text = "Quản lý lịch hẹn";
            this.btnLichHen.Click += new System.EventHandler(this.btnMenu_Click);
            //
            // btnPhieuKham
            //
            this.btnPhieuKham.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnPhieuKham.Icon = LEOCare.GUI.UIIcon.MedicalRecord;
            this.btnPhieuKham.Margin = new System.Windows.Forms.Padding(0, 0, 4, 3);
            this.btnPhieuKham.Name = "btnPhieuKham";
            this.btnPhieuKham.SidebarItem = true;
            this.btnPhieuKham.TabIndex = 8;
            this.btnPhieuKham.Text = "Quản lý phiếu khám";
            this.btnPhieuKham.Click += new System.EventHandler(this.btnMenu_Click);
            //
            // btnDonThuoc
            //
            this.btnDonThuoc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDonThuoc.Icon = LEOCare.GUI.UIIcon.Prescription;
            this.btnDonThuoc.Margin = new System.Windows.Forms.Padding(0, 0, 4, 3);
            this.btnDonThuoc.Name = "btnDonThuoc";
            this.btnDonThuoc.SidebarItem = true;
            this.btnDonThuoc.TabIndex = 9;
            this.btnDonThuoc.Text = "Quản lý đơn thuốc";
            this.btnDonThuoc.Click += new System.EventHandler(this.btnMenu_Click);
            //
            // btnBaoCao
            //
            this.btnBaoCao.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnBaoCao.Icon = LEOCare.GUI.UIIcon.Report;
            this.btnBaoCao.Margin = new System.Windows.Forms.Padding(0, 0, 4, 3);
            this.btnBaoCao.Name = "btnBaoCao";
            this.btnBaoCao.SidebarItem = true;
            this.btnBaoCao.TabIndex = 10;
            this.btnBaoCao.Text = "Thống kê và báo cáo";
            this.btnBaoCao.Click += new System.EventHandler(this.btnMenu_Click);
            //
            // btnDangXuat
            //
            this.btnDangXuat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDangXuat.Icon = LEOCare.GUI.UIIcon.Logout;
            this.btnDangXuat.Margin = new System.Windows.Forms.Padding(0, 6, 4, 4);
            this.btnDangXuat.Name = "btnDangXuat";
            this.btnDangXuat.SidebarItem = true;
            this.btnDangXuat.TabIndex = 2;
            this.btnDangXuat.Text = "Đăng xuất";
            this.btnDangXuat.Click += new System.EventHandler(this.btnDangXuat_Click);
            //
            // header
            //
            this.header.BackColor = System.Drawing.Color.White;
            this.header.ColumnCount = 3;
            this.header.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this.header.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.header.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.header.Controls.Add(this.lblTieuDe, 0, 0);
            this.header.Controls.Add(this.boCucPhien, 1, 0);
            this.header.Controls.Add(this.avatarAdmin, 2, 0);
            this.header.Dock = System.Windows.Forms.DockStyle.Fill;
            this.header.Margin = new System.Windows.Forms.Padding(0);
            this.header.Name = "header";
            this.header.Padding = new System.Windows.Forms.Padding(24, 0, 24, 0);
            this.header.RowCount = 1;
            this.header.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.header.TabIndex = 1;
            //
            // lblTieuDe
            //
            this.lblTieuDe.AutoEllipsis = true;
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Text = "Tổng quan";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // boCucPhien
            //
            this.boCucPhien.ColumnCount = 1;
            this.boCucPhien.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.boCucPhien.Controls.Add(this.lblNguoiDung, 0, 0);
            this.boCucPhien.Controls.Add(this.lblNgayHienTai, 0, 1);
            this.boCucPhien.Dock = System.Windows.Forms.DockStyle.Fill;
            this.boCucPhien.Margin = new System.Windows.Forms.Padding(0, 11, 10, 11);
            this.boCucPhien.Name = "boCucPhien";
            this.boCucPhien.RowCount = 2;
            this.boCucPhien.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.boCucPhien.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            //
            // lblNguoiDung
            //
            this.lblNguoiDung.AutoEllipsis = true;
            this.lblNguoiDung.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNguoiDung.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblNguoiDung.Margin = new System.Windows.Forms.Padding(0);
            this.lblNguoiDung.Name = "lblNguoiDung";
            this.lblNguoiDung.Text = "Xin chào, Admin";
            this.lblNguoiDung.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            this.lblNguoiDung.UseMnemonic = false;
            //
            // lblNgayHienTai
            //
            this.lblNgayHienTai.AutoEllipsis = true;
            this.lblNgayHienTai.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNgayHienTai.ForeColor = System.Drawing.Color.FromArgb(77, 99, 122);
            this.lblNgayHienTai.Margin = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.lblNgayHienTai.Name = "lblNgayHienTai";
            this.lblNgayHienTai.TextAlign = System.Drawing.ContentAlignment.TopRight;
            //
            // avatarAdmin
            //
            this.avatarAdmin.AccessibleName = "Avatar quản trị viên";
            this.avatarAdmin.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.avatarAdmin.Icon = LEOCare.GUI.UIIcon.Account;
            this.avatarAdmin.Margin = new System.Windows.Forms.Padding(0);
            this.avatarAdmin.Name = "avatarAdmin";
            this.avatarAdmin.Size = new System.Drawing.Size(44, 44);
            //
            // pnlNoiDung
            //
            this.pnlNoiDung.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.pnlNoiDung.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlNoiDung.Margin = new System.Windows.Forms.Padding(0);
            this.pnlNoiDung.Name = "pnlNoiDung";
            this.pnlNoiDung.TabIndex = 2;
            //
            // FrmAdmin
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1200, 760);
            this.Controls.Add(this.boCucChinh);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ForeColor = System.Drawing.Color.FromArgb(21, 49, 77);
            this.MinimumSize = new System.Drawing.Size(850, 500);
            this.Name = "FrmAdmin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "LEOCare Desktop — Quản trị";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.boCucPhien.ResumeLayout(false);
            this.header.ResumeLayout(false);
            this.menuHost.ResumeLayout(false);
            this.pnlCuonMenu.ResumeLayout(false);
            this.pnlCuonMenu.PerformLayout();
            this.thuongHieu.ResumeLayout(false);
            this.sidebar.ResumeLayout(false);
            this.boCucChinh.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Timer tmrNgayHienTai;
        private System.Windows.Forms.TableLayoutPanel boCucChinh;
        private System.Windows.Forms.TableLayoutPanel sidebar;
        private System.Windows.Forms.TableLayoutPanel thuongHieu;
        private ModernIconBadge iconThuongHieu;
        private System.Windows.Forms.Label lblThuongHieu;
        private System.Windows.Forms.Label lblNhanQuanTri;
        private System.Windows.Forms.Panel pnlCuonMenu;
        private System.Windows.Forms.TableLayoutPanel menuHost;
        private ModernButton btnTongQuan;
        private ModernButton btnChuyenKhoa;
        private ModernButton btnBacSi;
        private ModernButton btnBenhNhan;
        private ModernButton btnTaiKhoan;
        private ModernButton btnThuoc;
        private ModernButton btnLichLamViec;
        private ModernButton btnLichHen;
        private ModernButton btnPhieuKham;
        private ModernButton btnDonThuoc;
        private ModernButton btnBaoCao;
        private System.Windows.Forms.TableLayoutPanel header;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.TableLayoutPanel boCucPhien;
        private System.Windows.Forms.Label lblNguoiDung;
        private System.Windows.Forms.Label lblNgayHienTai;
        private ModernIconBadge avatarAdmin;
        private ModernButton btnDangXuat;
        private System.Windows.Forms.Panel pnlNoiDung;
    }
}
