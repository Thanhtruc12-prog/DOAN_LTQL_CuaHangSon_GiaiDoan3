namespace DA_LTQL_CuaHangSon.Forms
{
    partial class frm_DangNhap
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_DangNhap));
            imageList1 = new ImageList(components);
            pnlTieuDe = new Panel();
            label1 = new Label();
            pnlNoiDung = new Panel();
            lblMessageBox = new Label();
            linkLabel1 = new LinkLabel();
            btnMatKhau = new Button();
            btnDangNhap = new Button();
            txtTenDangNhap = new TextBox();
            txtMatKhau = new TextBox();
            lblMatKhau = new Label();
            picHinhDangNhap = new PictureBox();
            lblTenDangNhap = new Label();
            pnlTieuDe.SuspendLayout();
            pnlNoiDung.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picHinhDangNhap).BeginInit();
            SuspendLayout();
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageSize = new Size(16, 16);
            imageList1.TransparentColor = Color.Transparent;
            // 
            // pnlTieuDe
            // 
            pnlTieuDe.BackColor = Color.GhostWhite;
            pnlTieuDe.Controls.Add(label1);
            pnlTieuDe.Dock = DockStyle.Top;
            pnlTieuDe.Location = new Point(0, 0);
            pnlTieuDe.Name = "pnlTieuDe";
            pnlTieuDe.Size = new Size(685, 60);
            pnlTieuDe.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Palatino Linotype", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(200, 10);
            label1.Name = "label1";
            label1.Size = new Size(287, 37);
            label1.TabIndex = 0;
            label1.Text = "Đăng Nhập Hệ Thống";
            // 
            // pnlNoiDung
            // 
            pnlNoiDung.Controls.Add(lblMessageBox);
            pnlNoiDung.Controls.Add(linkLabel1);
            pnlNoiDung.Controls.Add(btnMatKhau);
            pnlNoiDung.Controls.Add(btnDangNhap);
            pnlNoiDung.Controls.Add(txtTenDangNhap);
            pnlNoiDung.Controls.Add(txtMatKhau);
            pnlNoiDung.Controls.Add(lblMatKhau);
            pnlNoiDung.Controls.Add(picHinhDangNhap);
            pnlNoiDung.Controls.Add(lblTenDangNhap);
            pnlNoiDung.Dock = DockStyle.Fill;
            pnlNoiDung.Location = new Point(0, 60);
            pnlNoiDung.Name = "pnlNoiDung";
            pnlNoiDung.Size = new Size(685, 397);
            pnlNoiDung.TabIndex = 1;
            // 
            // lblMessageBox
            // 
            lblMessageBox.Font = new Font("Palatino Linotype", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMessageBox.Location = new Point(58, 319);
            lblMessageBox.Name = "lblMessageBox";
            lblMessageBox.Size = new Size(563, 37);
            lblMessageBox.TabIndex = 2;
            // 
            // linkLabel1
            // 
            linkLabel1.AutoSize = true;
            linkLabel1.Location = new Point(326, 277);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(161, 27);
            linkLabel1.TabIndex = 7;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "Quên mật khẩu?";
            // 
            // btnMatKhau
            // 
            btnMatKhau.Location = new Point(495, 212);
            btnMatKhau.Name = "btnMatKhau";
            btnMatKhau.Size = new Size(126, 39);
            btnMatKhau.TabIndex = 6;
            btnMatKhau.Text = "Thoát";
            btnMatKhau.UseVisualStyleBackColor = true;
            // 
            // btnDangNhap
            // 
            btnDangNhap.Location = new Point(326, 212);
            btnDangNhap.Name = "btnDangNhap";
            btnDangNhap.Size = new Size(126, 39);
            btnDangNhap.TabIndex = 5;
            btnDangNhap.Text = "Đăng nhập";
            btnDangNhap.UseVisualStyleBackColor = true;
            // 
            // txtTenDangNhap
            // 
            txtTenDangNhap.Location = new Point(326, 79);
            txtTenDangNhap.Name = "txtTenDangNhap";
            txtTenDangNhap.Size = new Size(295, 34);
            txtTenDangNhap.TabIndex = 4;
            // 
            // txtMatKhau
            // 
            txtMatKhau.Location = new Point(326, 155);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.Size = new Size(295, 34);
            txtMatKhau.TabIndex = 3;
            // 
            // lblMatKhau
            // 
            lblMatKhau.AutoSize = true;
            lblMatKhau.Location = new Point(326, 122);
            lblMatKhau.Name = "lblMatKhau";
            lblMatKhau.Size = new Size(97, 27);
            lblMatKhau.TabIndex = 2;
            lblMatKhau.Text = "Mật khẩu";
            // 
            // picHinhDangNhap
            // 
            picHinhDangNhap.Image = (Image)resources.GetObject("picHinhDangNhap.Image");
            picHinhDangNhap.Location = new Point(58, 46);
            picHinhDangNhap.Name = "picHinhDangNhap";
            picHinhDangNhap.Size = new Size(216, 205);
            picHinhDangNhap.SizeMode = PictureBoxSizeMode.StretchImage;
            picHinhDangNhap.TabIndex = 1;
            picHinhDangNhap.TabStop = false;
            // 
            // lblTenDangNhap
            // 
            lblTenDangNhap.AutoSize = true;
            lblTenDangNhap.Location = new Point(326, 46);
            lblTenDangNhap.Name = "lblTenDangNhap";
            lblTenDangNhap.Size = new Size(146, 27);
            lblTenDangNhap.TabIndex = 0;
            lblTenDangNhap.Text = "Tên đăng nhập";
            // 
            // frm_DangNhap
            // 
            AutoScaleDimensions = new SizeF(12F, 27F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(685, 457);
            Controls.Add(pnlNoiDung);
            Controls.Add(pnlTieuDe);
            Font = new Font("Palatino Linotype", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "frm_DangNhap";
            Text = "Đăng nhập";
            pnlTieuDe.ResumeLayout(false);
            pnlTieuDe.PerformLayout();
            pnlNoiDung.ResumeLayout(false);
            pnlNoiDung.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picHinhDangNhap).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private ImageList imageList1;
        private Panel pnlTieuDe;
        private Label label1;
        private Panel pnlNoiDung;
        private Label lblTenDangNhap;
        private Button btnMatKhau;
        private Button btnDangNhap;
        private TextBox txtTenDangNhap;
        private TextBox txtMatKhau;
        private Label lblMatKhau;
        private PictureBox picHinhDangNhap;
        private LinkLabel linkLabel1;
        private Label lblMessageBox;
    }
}