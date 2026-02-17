namespace DA_LTQL_CuaHangSon.Forms
{
    partial class frm_NhanVien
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_NhanVien));
            pnlTieuDe = new Panel();
            txtTimKiem = new TextBox();
            lblTimKiem = new Label();
            pnlNoiDung = new Panel();
            pnlNutBam = new Panel();
            btnNhap = new Button();
            iLButton = new ImageList(components);
            btnHuy = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnXuat = new Button();
            btnLuu = new Button();
            btnThem = new Button();
            grpDSNhanVien = new GroupBox();
            dataGridView = new DataGridView();
            colID = new DataGridViewTextBoxColumn();
            colHoVaTen = new DataGridViewTextBoxColumn();
            colGioiTinh = new DataGridViewTextBoxColumn();
            colDienThoai = new DataGridViewTextBoxColumn();
            colDiaChi = new DataGridViewTextBoxColumn();
            colTenDangnhap = new DataGridViewTextBoxColumn();
            colTenVaiTro = new DataGridViewTextBoxColumn();
            gpbThongTinCoBan = new GroupBox();
            txtTenDangNhap = new TextBox();
            txtDiaChi = new TextBox();
            txtDienThoai = new TextBox();
            label7 = new Label();
            label6 = new Label();
            grbGioiTinh = new GroupBox();
            radNu = new RadioButton();
            radNam = new RadioButton();
            label5 = new Label();
            cboVaiTro = new ComboBox();
            txtMatKhau = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            txtHoVaTen = new TextBox();
            pnlTieuDe.SuspendLayout();
            pnlNoiDung.SuspendLayout();
            pnlNutBam.SuspendLayout();
            grpDSNhanVien.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            gpbThongTinCoBan.SuspendLayout();
            grbGioiTinh.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTieuDe
            // 
            pnlTieuDe.Controls.Add(txtTimKiem);
            pnlTieuDe.Controls.Add(lblTimKiem);
            pnlTieuDe.Dock = DockStyle.Top;
            pnlTieuDe.Location = new Point(0, 0);
            pnlTieuDe.Margin = new Padding(4);
            pnlTieuDe.Name = "pnlTieuDe";
            pnlTieuDe.Size = new Size(1317, 60);
            pnlTieuDe.TabIndex = 0;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(577, 14);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(329, 34);
            txtTimKiem.TabIndex = 1;
            // 
            // lblTimKiem
            // 
            lblTimKiem.AutoSize = true;
            lblTimKiem.Location = new Point(397, 17);
            lblTimKiem.Name = "lblTimKiem";
            lblTimKiem.Size = new Size(161, 27);
            lblTimKiem.TabIndex = 0;
            lblTimKiem.Text = "Tìm kiếm nhanh";
            // 
            // pnlNoiDung
            // 
            pnlNoiDung.Controls.Add(pnlNutBam);
            pnlNoiDung.Controls.Add(grpDSNhanVien);
            pnlNoiDung.Controls.Add(gpbThongTinCoBan);
            pnlNoiDung.Dock = DockStyle.Fill;
            pnlNoiDung.Location = new Point(0, 60);
            pnlNoiDung.Name = "pnlNoiDung";
            pnlNoiDung.Size = new Size(1317, 756);
            pnlNoiDung.TabIndex = 1;
            // 
            // pnlNutBam
            // 
            pnlNutBam.BorderStyle = BorderStyle.FixedSingle;
            pnlNutBam.Controls.Add(btnNhap);
            pnlNutBam.Controls.Add(btnHuy);
            pnlNutBam.Controls.Add(btnXoa);
            pnlNutBam.Controls.Add(btnSua);
            pnlNutBam.Controls.Add(btnXuat);
            pnlNutBam.Controls.Add(btnLuu);
            pnlNutBam.Controls.Add(btnThem);
            pnlNutBam.Location = new Point(15, 335);
            pnlNutBam.Name = "pnlNutBam";
            pnlNutBam.Size = new Size(1293, 63);
            pnlNutBam.TabIndex = 4;
            // 
            // btnNhap
            // 
            btnNhap.FlatStyle = FlatStyle.Flat;
            btnNhap.ForeColor = Color.Black;
            btnNhap.ImageIndex = 5;
            btnNhap.ImageList = iLButton;
            btnNhap.Location = new Point(980, 6);
            btnNhap.Name = "btnNhap";
            btnNhap.Size = new Size(115, 51);
            btnNhap.TabIndex = 5;
            btnNhap.Text = "Nhập";
            btnNhap.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNhap.UseVisualStyleBackColor = false;
            // 
            // iLButton
            // 
            iLButton.ColorDepth = ColorDepth.Depth32Bit;
            iLButton.ImageStream = (ImageListStreamer)resources.GetObject("iLButton.ImageStream");
            iLButton.TransparentColor = Color.Transparent;
            iLButton.Images.SetKeyName(0, "huy.png");
            iLButton.Images.SetKeyName(1, "luu.png");
            iLButton.Images.SetKeyName(2, "them.png");
            iLButton.Images.SetKeyName(3, "xoa.png");
            iLButton.Images.SetKeyName(4, "xuatcsv.png");
            iLButton.Images.SetKeyName(5, "nhapcsv.png");
            iLButton.Images.SetKeyName(6, "sua.png");
            // 
            // btnHuy
            // 
            btnHuy.FlatStyle = FlatStyle.Flat;
            btnHuy.ForeColor = Color.Black;
            btnHuy.ImageIndex = 0;
            btnHuy.ImageList = iLButton;
            btnHuy.Location = new Point(775, 7);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(115, 49);
            btnHuy.TabIndex = 4;
            btnHuy.Text = "Huỷ";
            btnHuy.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnHuy.UseVisualStyleBackColor = false;
            btnHuy.Click += btnHuy_Click;
            // 
            // btnXoa
            // 
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.ForeColor = Color.Black;
            btnXoa.ImageIndex = 3;
            btnXoa.ImageList = iLButton;
            btnXoa.Location = new Point(372, 8);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(115, 48);
            btnXoa.TabIndex = 3;
            btnXoa.Text = "Xoá";
            btnXoa.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.ForeColor = Color.Black;
            btnSua.ImageIndex = 6;
            btnSua.ImageList = iLButton;
            btnSua.Location = new Point(192, 8);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(115, 48);
            btnSua.TabIndex = 1;
            btnSua.Text = "Sửa";
            btnSua.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnXuat
            // 
            btnXuat.FlatStyle = FlatStyle.Flat;
            btnXuat.ForeColor = Color.Black;
            btnXuat.ImageIndex = 4;
            btnXuat.ImageList = iLButton;
            btnXuat.Location = new Point(1156, 7);
            btnXuat.Name = "btnXuat";
            btnXuat.Size = new Size(115, 49);
            btnXuat.TabIndex = 2;
            btnXuat.Text = "Xuất";
            btnXuat.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnXuat.UseVisualStyleBackColor = false;
            // 
            // btnLuu
            // 
            btnLuu.FlatStyle = FlatStyle.Flat;
            btnLuu.ForeColor = Color.Black;
            btnLuu.ImageIndex = 1;
            btnLuu.ImageList = iLButton;
            btnLuu.Location = new Point(589, 8);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(115, 49);
            btnLuu.TabIndex = 1;
            btnLuu.Text = "Lưu";
            btnLuu.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnThem
            // 
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.ForeColor = Color.Black;
            btnThem.ImageAlign = ContentAlignment.MiddleLeft;
            btnThem.ImageIndex = 2;
            btnThem.ImageList = iLButton;
            btnThem.Location = new Point(18, 7);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(115, 50);
            btnThem.TabIndex = 0;
            btnThem.Text = "Thêm";
            btnThem.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // grpDSNhanVien
            // 
            grpDSNhanVien.Controls.Add(dataGridView);
            grpDSNhanVien.Location = new Point(12, 404);
            grpDSNhanVien.Name = "grpDSNhanVien";
            grpDSNhanVien.Size = new Size(1296, 340);
            grpDSNhanVien.TabIndex = 3;
            grpDSNhanVien.TabStop = false;
            grpDSNhanVien.Text = "Danh sách nhân viên";
            // 
            // dataGridView
            // 
            dataGridView.BackgroundColor = Color.White;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Columns.AddRange(new DataGridViewColumn[] { colID, colHoVaTen, colGioiTinh, colDienThoai, colDiaChi, colTenDangnhap, colTenVaiTro });
            dataGridView.Dock = DockStyle.Fill;
            dataGridView.Location = new Point(3, 30);
            dataGridView.Name = "dataGridView";
            dataGridView.RowHeadersWidth = 51;
            dataGridView.Size = new Size(1290, 307);
            dataGridView.TabIndex = 0;
            // 
            // colID
            // 
            colID.DataPropertyName = "ID";
            colID.HeaderText = "ID";
            colID.MinimumWidth = 6;
            colID.Name = "colID";
            colID.Width = 125;
            // 
            // colHoVaTen
            // 
            colHoVaTen.DataPropertyName = "HoVaTen";
            colHoVaTen.FillWeight = 170F;
            colHoVaTen.HeaderText = "Họ và tên";
            colHoVaTen.MinimumWidth = 6;
            colHoVaTen.Name = "colHoVaTen";
            colHoVaTen.Width = 203;
            // 
            // colGioiTinh
            // 
            colGioiTinh.DataPropertyName = "GioiTinh";
            colGioiTinh.HeaderText = "Giới tính";
            colGioiTinh.MinimumWidth = 6;
            colGioiTinh.Name = "colGioiTinh";
            colGioiTinh.Resizable = DataGridViewTriState.True;
            colGioiTinh.SortMode = DataGridViewColumnSortMode.NotSortable;
            colGioiTinh.Width = 150;
            // 
            // colDienThoai
            // 
            colDienThoai.DataPropertyName = "DienThoai";
            colDienThoai.FillWeight = 170F;
            colDienThoai.HeaderText = "Điện thoại";
            colDienThoai.MinimumWidth = 6;
            colDienThoai.Name = "colDienThoai";
            colDienThoai.Width = 203;
            // 
            // colDiaChi
            // 
            colDiaChi.DataPropertyName = "DiaChi";
            colDiaChi.FillWeight = 170F;
            colDiaChi.HeaderText = "Địa chỉ";
            colDiaChi.MinimumWidth = 6;
            colDiaChi.Name = "colDiaChi";
            colDiaChi.Width = 203;
            // 
            // colTenDangnhap
            // 
            colTenDangnhap.DataPropertyName = "TenDangNhap";
            colTenDangnhap.FillWeight = 170F;
            colTenDangnhap.HeaderText = "Tên đăng nhập";
            colTenDangnhap.MinimumWidth = 6;
            colTenDangnhap.Name = "colTenDangnhap";
            colTenDangnhap.Width = 203;
            // 
            // colTenVaiTro
            // 
            colTenVaiTro.DataPropertyName = "TenVaiTro";
            colTenVaiTro.HeaderText = "Vai trò";
            colTenVaiTro.MinimumWidth = 6;
            colTenVaiTro.Name = "colTenVaiTro";
            colTenVaiTro.Width = 203;
            // 
            // gpbThongTinCoBan
            // 
            gpbThongTinCoBan.Controls.Add(txtTenDangNhap);
            gpbThongTinCoBan.Controls.Add(txtDiaChi);
            gpbThongTinCoBan.Controls.Add(txtDienThoai);
            gpbThongTinCoBan.Controls.Add(label7);
            gpbThongTinCoBan.Controls.Add(label6);
            gpbThongTinCoBan.Controls.Add(grbGioiTinh);
            gpbThongTinCoBan.Controls.Add(label5);
            gpbThongTinCoBan.Controls.Add(cboVaiTro);
            gpbThongTinCoBan.Controls.Add(txtMatKhau);
            gpbThongTinCoBan.Controls.Add(label4);
            gpbThongTinCoBan.Controls.Add(label3);
            gpbThongTinCoBan.Controls.Add(label2);
            gpbThongTinCoBan.Controls.Add(label1);
            gpbThongTinCoBan.Controls.Add(txtHoVaTen);
            gpbThongTinCoBan.Location = new Point(15, 7);
            gpbThongTinCoBan.Name = "gpbThongTinCoBan";
            gpbThongTinCoBan.Size = new Size(1293, 306);
            gpbThongTinCoBan.TabIndex = 1;
            gpbThongTinCoBan.TabStop = false;
            gpbThongTinCoBan.Text = "Thông tin cơ bản";
            // 
            // txtTenDangNhap
            // 
            txtTenDangNhap.Location = new Point(892, 243);
            txtTenDangNhap.Name = "txtTenDangNhap";
            txtTenDangNhap.Size = new Size(268, 34);
            txtTenDangNhap.TabIndex = 6;
            // 
            // txtDiaChi
            // 
            txtDiaChi.Location = new Point(484, 72);
            txtDiaChi.Multiline = true;
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(268, 216);
            txtDiaChi.TabIndex = 14;
            // 
            // txtDienThoai
            // 
            txtDienThoai.Location = new Point(71, 254);
            txtDienThoai.Name = "txtDienThoai";
            txtDienThoai.Size = new Size(290, 34);
            txtDienThoai.TabIndex = 13;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(71, 214);
            label7.Name = "label7";
            label7.Size = new Size(140, 27);
            label7.TabIndex = 12;
            label7.Text = "Số điện thoại :";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(484, 38);
            label6.Name = "label6";
            label6.Size = new Size(86, 27);
            label6.TabIndex = 11;
            label6.Text = "Địa chỉ :";
            // 
            // grbGioiTinh
            // 
            grbGioiTinh.Controls.Add(radNu);
            grbGioiTinh.Controls.Add(radNam);
            grbGioiTinh.Location = new Point(71, 147);
            grbGioiTinh.Name = "grbGioiTinh";
            grbGioiTinh.Size = new Size(290, 50);
            grbGioiTinh.TabIndex = 10;
            grbGioiTinh.TabStop = false;
            // 
            // radNu
            // 
            radNu.AutoSize = true;
            radNu.Location = new Point(173, 15);
            radNu.Name = "radNu";
            radNu.Size = new Size(63, 31);
            radNu.TabIndex = 1;
            radNu.TabStop = true;
            radNu.Text = "Nữ";
            radNu.UseVisualStyleBackColor = true;
            // 
            // radNam
            // 
            radNam.AutoSize = true;
            radNam.Location = new Point(47, 15);
            radNam.Name = "radNam";
            radNam.Size = new Size(78, 31);
            radNam.TabIndex = 0;
            radNam.TabStop = true;
            radNam.Text = "Nam";
            radNam.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(71, 122);
            label5.Name = "label5";
            label5.Size = new Size(125, 27);
            label5.TabIndex = 9;
            label5.Text = "Giới tính (*):";
            // 
            // cboVaiTro
            // 
            cboVaiTro.FormattingEnabled = true;
            cboVaiTro.Location = new Point(892, 72);
            cboVaiTro.Name = "cboVaiTro";
            cboVaiTro.Size = new Size(268, 35);
            cboVaiTro.TabIndex = 8;
            // 
            // txtMatKhau
            // 
            txtMatKhau.Location = new Point(892, 159);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.Size = new Size(268, 34);
            txtMatKhau.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(892, 210);
            label4.Name = "label4";
            label4.Size = new Size(129, 27);
            label4.TabIndex = 5;
            label4.Text = "Mật khẩu (*):";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(892, 38);
            label3.Name = "label3";
            label3.Size = new Size(103, 27);
            label3.TabIndex = 4;
            label3.Text = "Vai trò (*):";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(892, 122);
            label2.Name = "label2";
            label2.Size = new Size(178, 27);
            label2.TabIndex = 3;
            label2.Text = "Tên đăng nhập (*):";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(71, 38);
            label1.Name = "label1";
            label1.Size = new Size(130, 27);
            label1.TabIndex = 1;
            label1.Text = "Họ và tên (*):";
            // 
            // txtHoVaTen
            // 
            txtHoVaTen.Location = new Point(71, 72);
            txtHoVaTen.Name = "txtHoVaTen";
            txtHoVaTen.Size = new Size(290, 34);
            txtHoVaTen.TabIndex = 0;
            // 
            // frm_NhanVien
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            ClientSize = new Size(1317, 816);
            Controls.Add(pnlNoiDung);
            Controls.Add(pnlTieuDe);
            Font = new Font("Palatino Linotype", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "frm_NhanVien";
            Text = "Nhân viên";
            Load += frm_NhanVien_Load;
            pnlTieuDe.ResumeLayout(false);
            pnlTieuDe.PerformLayout();
            pnlNoiDung.ResumeLayout(false);
            pnlNutBam.ResumeLayout(false);
            grpDSNhanVien.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            gpbThongTinCoBan.ResumeLayout(false);
            gpbThongTinCoBan.PerformLayout();
            grbGioiTinh.ResumeLayout(false);
            grbGioiTinh.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTieuDe;
        private Panel pnlNoiDung;
        private GroupBox gpbThongTinCoBan;
        private GroupBox grpDSNhanVien;
        private DataGridView dataGridView;
        private Label label1;
        private TextBox txtHoVaTen;
        private Label label2;
        private Label label3;
        private GroupBox grbGioiTinh;
        private RadioButton radNam;
        private Label label5;
        private ComboBox cboVaiTro;
        private TextBox txtDiaChi;
        private TextBox txtDienThoai;
        private Label label7;
        private Label label6;
        private RadioButton radNu;
        private Panel pnlNutBam;
        private Button btnHuy;
        private Button btnXoa;
        private Button btnSua;
        private Button btnXuat;
        private Button btnLuu;
        private Button btnThem;
        private Button btnNhap;
        private ImageList iLButton;
        private TextBox txtTimKiem;
        private Label lblTimKiem;
        private TextBox txtMatKhau;
        private Label label4;
        private TextBox txtTenDangNhap;
        private DataGridViewTextBoxColumn colID;
        private DataGridViewTextBoxColumn colHoVaTen;
        private DataGridViewTextBoxColumn colGioiTinh;
        private DataGridViewTextBoxColumn colDienThoai;
        private DataGridViewTextBoxColumn colDiaChi;
        private DataGridViewTextBoxColumn colTenDangnhap;
        private DataGridViewTextBoxColumn colTenVaiTro;
    }
}