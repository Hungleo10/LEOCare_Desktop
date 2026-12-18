using System.Drawing;
using System.Windows.Forms;

namespace LEOCare.GUI
{
    partial class FrmChuyenKhoa
    {
        private TableLayoutPanel boCuc;
        private TableLayoutPanel dauHopThoai;
        private ModernIconBadge iconTieuDe;
        private Label lblTieuDe;
        private Label lblMoTaHopThoai;
        private Label lblTen;
        private Label lblDemTen;
        private ModernTextField txtTen;
        private Label lblMoTa;
        private ModernTextField txtMoTa;
        private Label lblTrangThai;
        private FlowLayoutPanel thanhNut;
        private ModernButton btnLuu;
        private ModernButton btnHuy;

        private void InitializeComponent()
        {
            this.boCuc = new TableLayoutPanel();
            this.dauHopThoai = new TableLayoutPanel();
            this.iconTieuDe = new ModernIconBadge();
            this.lblTieuDe = new Label();
            this.lblMoTaHopThoai = new Label();
            this.lblTen = new Label();
            this.lblDemTen = new Label();
            this.txtTen = new ModernTextField();
            this.lblMoTa = new Label();
            this.txtMoTa = new ModernTextField();
            this.lblTrangThai = new Label();
            this.thanhNut = new FlowLayoutPanel();
            this.btnLuu = new ModernButton();
            this.btnHuy = new ModernButton();
            this.boCuc.SuspendLayout();
            this.dauHopThoai.SuspendLayout();
            this.thanhNut.SuspendLayout();
            this.SuspendLayout();
            //
            // boCuc
            //
            this.boCuc.ColumnCount = 2;
            this.boCuc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.boCuc.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 94F));
            this.boCuc.RowCount = 7;
            this.boCuc.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            this.boCuc.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
            this.boCuc.RowStyles.Add(new RowStyle(SizeType.Absolute, 43F));
            this.boCuc.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            this.boCuc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.boCuc.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            this.boCuc.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            this.boCuc.Controls.Add(this.dauHopThoai, 0, 0);
            this.boCuc.Controls.Add(this.lblTen, 0, 1);
            this.boCuc.Controls.Add(this.lblDemTen, 1, 1);
            this.boCuc.Controls.Add(this.txtTen, 0, 2);
            this.boCuc.Controls.Add(this.lblMoTa, 0, 3);
            this.boCuc.Controls.Add(this.txtMoTa, 0, 4);
            this.boCuc.Controls.Add(this.lblTrangThai, 0, 5);
            this.boCuc.Controls.Add(this.thanhNut, 0, 6);
            this.boCuc.SetColumnSpan(this.dauHopThoai, 2);
            this.boCuc.SetColumnSpan(this.txtTen, 2);
            this.boCuc.SetColumnSpan(this.lblMoTa, 2);
            this.boCuc.SetColumnSpan(this.txtMoTa, 2);
            this.boCuc.SetColumnSpan(this.lblTrangThai, 2);
            this.boCuc.SetColumnSpan(this.thanhNut, 2);
            this.boCuc.Dock = DockStyle.Fill;
            this.boCuc.Name = "boCuc";
            this.boCuc.Padding = new Padding(22, 16, 22, 18);
            //
            // dauHopThoai
            //
            this.dauHopThoai.ColumnCount = 2;
            this.dauHopThoai.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 62F));
            this.dauHopThoai.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.dauHopThoai.RowCount = 2;
            this.dauHopThoai.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            this.dauHopThoai.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.dauHopThoai.Controls.Add(this.iconTieuDe, 0, 0);
            this.dauHopThoai.SetRowSpan(this.iconTieuDe, 2);
            this.dauHopThoai.Controls.Add(this.lblTieuDe, 1, 0);
            this.dauHopThoai.Controls.Add(this.lblMoTaHopThoai, 1, 1);
            this.dauHopThoai.Dock = DockStyle.Fill;
            this.dauHopThoai.Margin = new Padding(0, 0, 0, 8);
            this.dauHopThoai.Name = "dauHopThoai";
            //
            // iconTieuDe
            //
            this.iconTieuDe.Anchor = AnchorStyles.Left;
            this.iconTieuDe.Icon = UIIcon.Specialty;
            this.iconTieuDe.Margin = new Padding(0);
            this.iconTieuDe.Name = "iconTieuDe";
            this.iconTieuDe.Size = new Size(48, 48);
            //
            // lblTieuDe
            //
            this.lblTieuDe.Dock = DockStyle.Fill;
            this.lblTieuDe.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblTieuDe.Margin = new Padding(0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Text = "Thêm chuyên khoa";
            this.lblTieuDe.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblMoTaHopThoai
            //
            this.lblMoTaHopThoai.Dock = DockStyle.Fill;
            this.lblMoTaHopThoai.Margin = new Padding(0);
            this.lblMoTaHopThoai.Name = "lblMoTaHopThoai";
            this.lblMoTaHopThoai.Text = "Nhập tên và mô tả để thêm vào danh sách chuyên khoa.";
            //
            // lblTen
            //
            this.lblTen.Dock = DockStyle.Fill;
            this.lblTen.Margin = new Padding(0);
            this.lblTen.Name = "lblTen";
            this.lblTen.TabIndex = 0;
            this.lblTen.Text = "&Tên chuyên khoa *";
            this.lblTen.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblDemTen
            //
            this.lblDemTen.AccessibleName = "Số ký tự tên chuyên khoa";
            this.lblDemTen.Dock = DockStyle.Fill;
            this.lblDemTen.Margin = new Padding(0);
            this.lblDemTen.Name = "lblDemTen";
            this.lblDemTen.TextAlign = ContentAlignment.MiddleRight;
            //
            // txtTen
            //
            this.txtTen.AccessibleName = "Tên chuyên khoa (bắt buộc)";
            this.txtTen.Dock = DockStyle.Fill;
            this.txtTen.Margin = new Padding(0);
            this.txtTen.Name = "txtTen";
            this.txtTen.PlaceholderText = "Ví dụ: Nội tổng quát";
            this.txtTen.TabIndex = 1;
            this.txtTen.TextChanged += new System.EventHandler(this.txtTen_TextChanged);
            //
            // lblMoTa
            //
            this.lblMoTa.Dock = DockStyle.Fill;
            this.lblMoTa.Margin = new Padding(0);
            this.lblMoTa.Name = "lblMoTa";
            this.lblMoTa.TabIndex = 2;
            this.lblMoTa.Text = "&Mô tả (không bắt buộc)";
            this.lblMoTa.TextAlign = ContentAlignment.MiddleLeft;
            //
            // txtMoTa
            //
            this.txtMoTa.AccessibleName = "Mô tả chuyên khoa";
            this.txtMoTa.Dock = DockStyle.Fill;
            this.txtMoTa.Margin = new Padding(0);
            this.txtMoTa.Multiline = true;
            this.txtMoTa.Name = "txtMoTa";
            this.txtMoTa.PlaceholderText = "Nhập mô tả ngắn về chuyên khoa…";
            this.txtMoTa.TabIndex = 3;
            //
            // lblTrangThai
            //
            this.lblTrangThai.Dock = DockStyle.Fill;
            this.lblTrangThai.Margin = new Padding(0);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.TextAlign = ContentAlignment.MiddleLeft;
            //
            // thanhNut
            //
            this.thanhNut.Controls.Add(this.btnLuu);
            this.thanhNut.Controls.Add(this.btnHuy);
            this.thanhNut.Dock = DockStyle.Fill;
            this.thanhNut.FlowDirection = FlowDirection.RightToLeft;
            this.thanhNut.Margin = new Padding(0);
            this.thanhNut.Name = "thanhNut";
            this.thanhNut.TabIndex = 4;
            this.thanhNut.WrapContents = false;
            //
            // btnLuu
            //
            this.btnLuu.Icon = UIIcon.Save;
            this.btnLuu.Margin = new Padding(8, 0, 0, 0);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.PaintParentBackColor = true;
            this.btnLuu.Size = new Size(108, 40);
            this.btnLuu.TabIndex = 0;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            //
            // btnHuy
            //
            this.btnHuy.DialogResult = DialogResult.Cancel;
            this.btnHuy.Margin = new Padding(0);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.PaintParentBackColor = true;
            this.btnHuy.Size = new Size(92, 40);
            this.btnHuy.TabIndex = 1;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.Tone = ModernButtonTone.Neutral;
            //
            // FrmChuyenKhoa
            //
            this.AcceptButton = this.btnLuu;
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.CancelButton = this.btnHuy;
            this.ClientSize = new Size(548, 400);
            this.Controls.Add(this.boCuc);
            this.Font = new Font("Segoe UI", 9F);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.MinimumSize = new Size(488, 378);
            this.Name = "FrmChuyenKhoa";
            this.ShowInTaskbar = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Thêm chuyên khoa";
            this.thanhNut.ResumeLayout(false);
            this.dauHopThoai.ResumeLayout(false);
            this.boCuc.ResumeLayout(false);
            this.boCuc.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
