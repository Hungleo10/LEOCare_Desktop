namespace LEOCare.GUI
{
    partial class FrmDangNhap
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
            this.boCucChinh = new System.Windows.Forms.TableLayoutPanel();
            this.boCucThuongHieu = new System.Windows.Forms.TableLayoutPanel();
            this.lblNhanThuongHieu = new System.Windows.Forms.Label();
            this.lblThuongHieu = new System.Windows.Forms.Label();
            this.lblMoTaThuongHieu = new System.Windows.Forms.Label();
            this.boCucDangNhap = new System.Windows.Forms.TableLayoutPanel();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblGioiThieu = new System.Windows.Forms.Label();
            this.lblTenDangNhap = new System.Windows.Forms.Label();
            this.txtTenDangNhap = new System.Windows.Forms.TextBox();
            this.lblMatKhau = new System.Windows.Forms.Label();
            this.boCucMatKhau = new System.Windows.Forms.TableLayoutPanel();
            this.txtMatKhau = new System.Windows.Forms.TextBox();
            this.chkHienMatKhau = new System.Windows.Forms.CheckBox();
            this.btnDangNhap = new System.Windows.Forms.Button();
            this.lblThongBao = new System.Windows.Forms.Label();
            this.boCucChinh.SuspendLayout();
            this.boCucThuongHieu.SuspendLayout();
            this.boCucDangNhap.SuspendLayout();
            this.boCucMatKhau.SuspendLayout();
            this.SuspendLayout();
            //
            // boCucChinh
            //
            this.boCucChinh.ColumnCount = 2;
            this.boCucChinh.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38F));
            this.boCucChinh.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 62F));
            this.boCucChinh.Controls.Add(this.boCucThuongHieu, 0, 0);
            this.boCucChinh.Controls.Add(this.boCucDangNhap, 1, 0);
            this.boCucChinh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.boCucChinh.Name = "boCucChinh";
            this.boCucChinh.RowCount = 1;
            this.boCucChinh.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.boCucChinh.TabIndex = 0;
            //
            // boCucThuongHieu
            //
            this.boCucThuongHieu.BackColor = System.Drawing.Color.FromArgb(18, 62, 112);
            this.boCucThuongHieu.ColumnCount = 1;
            this.boCucThuongHieu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.boCucThuongHieu.Controls.Add(this.lblNhanThuongHieu, 0, 1);
            this.boCucThuongHieu.Controls.Add(this.lblThuongHieu, 0, 2);
            this.boCucThuongHieu.Controls.Add(this.lblMoTaThuongHieu, 0, 3);
            this.boCucThuongHieu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.boCucThuongHieu.Margin = new System.Windows.Forms.Padding(0);
            this.boCucThuongHieu.Name = "boCucThuongHieu";
            this.boCucThuongHieu.Padding = new System.Windows.Forms.Padding(28, 28, 24, 28);
            this.boCucThuongHieu.RowCount = 5;
            this.boCucThuongHieu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.boCucThuongHieu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.boCucThuongHieu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.boCucThuongHieu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.boCucThuongHieu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.boCucThuongHieu.TabStop = false;
            //
            // lblNhanThuongHieu
            //
            this.lblNhanThuongHieu.AutoSize = true;
            this.lblNhanThuongHieu.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNhanThuongHieu.ForeColor = System.Drawing.Color.FromArgb(104, 231, 213);
            this.lblNhanThuongHieu.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.lblNhanThuongHieu.Name = "lblNhanThuongHieu";
            this.lblNhanThuongHieu.Text = "PHẦN MỀM PHÒNG KHÁM";
            //
            // lblThuongHieu
            //
            this.lblThuongHieu.AutoSize = true;
            this.lblThuongHieu.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblThuongHieu.ForeColor = System.Drawing.Color.White;
            this.lblThuongHieu.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.lblThuongHieu.Name = "lblThuongHieu";
            this.lblThuongHieu.Text = "LEOCare";
            //
            // lblMoTaThuongHieu
            //
            this.lblMoTaThuongHieu.AutoSize = true;
            this.lblMoTaThuongHieu.ForeColor = System.Drawing.Color.FromArgb(221, 235, 250);
            this.lblMoTaThuongHieu.Margin = new System.Windows.Forms.Padding(0);
            this.lblMoTaThuongHieu.Name = "lblMoTaThuongHieu";
            this.lblMoTaThuongHieu.Text = "Hệ thống quản lý phòng khám dành cho Admin và Bác sĩ.";
            //
            // boCucDangNhap
            //
            this.boCucDangNhap.ColumnCount = 1;
            this.boCucDangNhap.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.boCucDangNhap.Controls.Add(this.lblTieuDe, 0, 1);
            this.boCucDangNhap.Controls.Add(this.lblGioiThieu, 0, 2);
            this.boCucDangNhap.Controls.Add(this.lblTenDangNhap, 0, 3);
            this.boCucDangNhap.Controls.Add(this.txtTenDangNhap, 0, 4);
            this.boCucDangNhap.Controls.Add(this.lblMatKhau, 0, 5);
            this.boCucDangNhap.Controls.Add(this.boCucMatKhau, 0, 6);
            this.boCucDangNhap.Controls.Add(this.btnDangNhap, 0, 7);
            this.boCucDangNhap.Controls.Add(this.lblThongBao, 0, 8);
            this.boCucDangNhap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.boCucDangNhap.Margin = new System.Windows.Forms.Padding(0);
            this.boCucDangNhap.Name = "boCucDangNhap";
            this.boCucDangNhap.Padding = new System.Windows.Forms.Padding(36, 22, 36, 22);
            this.boCucDangNhap.RowCount = 10;
            this.boCucDangNhap.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.boCucDangNhap.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.boCucDangNhap.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.boCucDangNhap.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.boCucDangNhap.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.boCucDangNhap.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.boCucDangNhap.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.boCucDangNhap.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.boCucDangNhap.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.boCucDangNhap.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.boCucDangNhap.TabIndex = 1;
            //
            // lblTieuDe
            //
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 23F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Đăng nhập";
            //
            // lblGioiThieu
            //
            this.lblGioiThieu.AutoSize = true;
            this.lblGioiThieu.ForeColor = System.Drawing.Color.FromArgb(65, 86, 106);
            this.lblGioiThieu.Margin = new System.Windows.Forms.Padding(0, 0, 0, 24);
            this.lblGioiThieu.Name = "lblGioiThieu";
            this.lblGioiThieu.TabIndex = 1;
            this.lblGioiThieu.Text = "Sử dụng tài khoản được phòng khám cấp.";
            //
            // lblTenDangNhap
            //
            this.lblTenDangNhap.AutoSize = true;
            this.lblTenDangNhap.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTenDangNhap.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.lblTenDangNhap.Name = "lblTenDangNhap";
            this.lblTenDangNhap.TabIndex = 2;
            this.lblTenDangNhap.Text = "&Tên đăng nhập";
            //
            // txtTenDangNhap
            //
            this.txtTenDangNhap.AccessibleName = "Tên đăng nhập";
            this.txtTenDangNhap.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtTenDangNhap.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtTenDangNhap.Margin = new System.Windows.Forms.Padding(0, 0, 0, 16);
            this.txtTenDangNhap.Name = "txtTenDangNhap";
            this.txtTenDangNhap.TabIndex = 3;
            //
            // lblMatKhau
            //
            this.lblMatKhau.AutoSize = true;
            this.lblMatKhau.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblMatKhau.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.lblMatKhau.Name = "lblMatKhau";
            this.lblMatKhau.TabIndex = 4;
            this.lblMatKhau.Text = "&Mật khẩu";
            //
            // boCucMatKhau
            //
            this.boCucMatKhau.AutoSize = true;
            this.boCucMatKhau.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.boCucMatKhau.ColumnCount = 2;
            this.boCucMatKhau.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.boCucMatKhau.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.boCucMatKhau.Controls.Add(this.txtMatKhau, 0, 0);
            this.boCucMatKhau.Controls.Add(this.chkHienMatKhau, 1, 0);
            this.boCucMatKhau.Dock = System.Windows.Forms.DockStyle.Top;
            this.boCucMatKhau.Margin = new System.Windows.Forms.Padding(0, 0, 0, 20);
            this.boCucMatKhau.Name = "boCucMatKhau";
            this.boCucMatKhau.RowCount = 1;
            this.boCucMatKhau.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.boCucMatKhau.TabIndex = 5;
            //
            // txtMatKhau
            //
            this.txtMatKhau.AccessibleName = "Mật khẩu";
            this.txtMatKhau.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.txtMatKhau.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtMatKhau.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.txtMatKhau.Name = "txtMatKhau";
            this.txtMatKhau.TabIndex = 0;
            this.txtMatKhau.UseSystemPasswordChar = true;
            //
            // chkHienMatKhau
            //
            this.chkHienMatKhau.AccessibleName = "Hiện hoặc ẩn mật khẩu";
            this.chkHienMatKhau.Appearance = System.Windows.Forms.Appearance.Button;
            this.chkHienMatKhau.AutoSize = true;
            this.chkHienMatKhau.BackColor = System.Drawing.Color.FromArgb(230, 247, 245);
            this.chkHienMatKhau.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(146, 203, 197);
            this.chkHienMatKhau.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chkHienMatKhau.ForeColor = System.Drawing.Color.FromArgb(8, 92, 84);
            this.chkHienMatKhau.Margin = new System.Windows.Forms.Padding(0);
            this.chkHienMatKhau.MinimumSize = new System.Drawing.Size(64, 29);
            this.chkHienMatKhau.Name = "chkHienMatKhau";
            this.chkHienMatKhau.TabIndex = 1;
            this.chkHienMatKhau.Text = "Hiện";
            this.chkHienMatKhau.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chkHienMatKhau.UseVisualStyleBackColor = false;
            this.chkHienMatKhau.CheckedChanged += new System.EventHandler(this.chkHienMatKhau_CheckedChanged);
            //
            // btnDangNhap
            //
            this.btnDangNhap.AutoSize = true;
            this.btnDangNhap.BackColor = System.Drawing.Color.FromArgb(10, 113, 103);
            this.btnDangNhap.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnDangNhap.FlatAppearance.BorderSize = 0;
            this.btnDangNhap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDangNhap.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDangNhap.ForeColor = System.Drawing.Color.White;
            this.btnDangNhap.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.btnDangNhap.MinimumSize = new System.Drawing.Size(0, 42);
            this.btnDangNhap.Name = "btnDangNhap";
            this.btnDangNhap.TabIndex = 6;
            this.btnDangNhap.Text = "ĐĂNG NHẬP";
            this.btnDangNhap.UseVisualStyleBackColor = false;
            this.btnDangNhap.Click += new System.EventHandler(this.btnDangNhap_Click);
            //
            // lblThongBao
            //
            this.lblThongBao.AccessibleName = "Thông báo đăng nhập";
            this.lblThongBao.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblThongBao.ForeColor = System.Drawing.Color.FromArgb(161, 39, 53);
            this.lblThongBao.Margin = new System.Windows.Forms.Padding(0);
            this.lblThongBao.Name = "lblThongBao";
            this.lblThongBao.TabIndex = 7;
            //
            // FrmDangNhap
            //
            this.AcceptButton = this.btnDangNhap;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(784, 440);
            this.Controls.Add(this.boCucChinh);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ForeColor = System.Drawing.Color.FromArgb(21, 49, 77);
            this.MinimumSize = new System.Drawing.Size(740, 450);
            this.Name = "FrmDangNhap";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "LEOCare Desktop — Đăng nhập";
            this.boCucMatKhau.ResumeLayout(false);
            this.boCucMatKhau.PerformLayout();
            this.boCucDangNhap.ResumeLayout(false);
            this.boCucDangNhap.PerformLayout();
            this.boCucThuongHieu.ResumeLayout(false);
            this.boCucThuongHieu.PerformLayout();
            this.boCucChinh.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TableLayoutPanel boCucChinh;
        private System.Windows.Forms.TableLayoutPanel boCucThuongHieu;
        private System.Windows.Forms.Label lblNhanThuongHieu;
        private System.Windows.Forms.Label lblThuongHieu;
        private System.Windows.Forms.Label lblMoTaThuongHieu;
        private System.Windows.Forms.TableLayoutPanel boCucDangNhap;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblGioiThieu;
        private System.Windows.Forms.Label lblTenDangNhap;
        private System.Windows.Forms.TextBox txtTenDangNhap;
        private System.Windows.Forms.Label lblMatKhau;
        private System.Windows.Forms.TableLayoutPanel boCucMatKhau;
        private System.Windows.Forms.TextBox txtMatKhau;
        private System.Windows.Forms.CheckBox chkHienMatKhau;
        private System.Windows.Forms.Button btnDangNhap;
        private System.Windows.Forms.Label lblThongBao;
    }
}
