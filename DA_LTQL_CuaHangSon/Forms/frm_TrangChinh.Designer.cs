namespace DA_LTQL_CuaHangSon.Forms
{
    partial class frm_TrangChinh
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_TrangChinh));
            pnlMenu = new Panel();
            btnNguon = new Button();
            imageList1 = new ImageList(components);
            btnCaiDat = new Button();
            btnThongTinCaNhan = new Button();
            btnPhanQuyen = new Button();
            btnThongKe = new Button();
            btnLichSuXuatNhap = new Button();
            btnBanHang = new Button();
            btnNhaCungCap = new Button();
            btnLoaiSanPham = new Button();
            btnSanPham = new Button();
            btnNhapHang = new Button();
            btnHoaDon = new Button();
            btnKhachHang = new Button();
            btnNhanVien = new Button();
            picLogo = new PictureBox();
            pnlTieuDe = new Panel();
            lblHienThiFormCon = new Label();
            btnThoat = new Button();
            lblTenDangNhap = new Label();
            btnMenu = new Button();
            pnlChanTrang = new Panel();
            pnlFormCon = new Panel();
            grpGioiThieu = new GroupBox();
            lblGioiThieu = new Label();
            pnlMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            pnlTieuDe.SuspendLayout();
            pnlFormCon.SuspendLayout();
            grpGioiThieu.SuspendLayout();
            SuspendLayout();
            // 
            // pnlMenu
            // 
            pnlMenu.AutoScroll = true;
            pnlMenu.BackColor = Color.Lavender;
            pnlMenu.BackgroundImageLayout = ImageLayout.Stretch;
            pnlMenu.BorderStyle = BorderStyle.FixedSingle;
            pnlMenu.Controls.Add(btnNguon);
            pnlMenu.Controls.Add(btnCaiDat);
            pnlMenu.Controls.Add(btnThongTinCaNhan);
            pnlMenu.Controls.Add(btnPhanQuyen);
            pnlMenu.Controls.Add(btnThongKe);
            pnlMenu.Controls.Add(btnLichSuXuatNhap);
            pnlMenu.Controls.Add(btnBanHang);
            pnlMenu.Controls.Add(btnNhaCungCap);
            pnlMenu.Controls.Add(btnLoaiSanPham);
            pnlMenu.Controls.Add(btnSanPham);
            pnlMenu.Controls.Add(btnNhapHang);
            pnlMenu.Controls.Add(btnHoaDon);
            pnlMenu.Controls.Add(btnKhachHang);
            pnlMenu.Controls.Add(btnNhanVien);
            pnlMenu.Controls.Add(picLogo);
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Location = new Point(0, 0);
            pnlMenu.Margin = new Padding(4);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(280, 958);
            pnlMenu.TabIndex = 0;
            // 
            // btnNguon
            // 
            btnNguon.Dock = DockStyle.Bottom;
            btnNguon.FlatAppearance.BorderSize = 0;
            btnNguon.FlatStyle = FlatStyle.Flat;
            btnNguon.ForeColor = Color.DarkRed;
            btnNguon.ImageIndex = 15;
            btnNguon.ImageList = imageList1;
            btnNguon.Location = new Point(0, 896);
            btnNguon.Margin = new Padding(3, 4, 3, 4);
            btnNguon.Name = "btnNguon";
            btnNguon.Size = new Size(278, 60);
            btnNguon.TabIndex = 14;
            btnNguon.TabStop = false;
            btnNguon.Text = " ";
            btnNguon.UseVisualStyleBackColor = true;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            imageList1.TransparentColor = Color.Transparent;
            imageList1.Images.SetKeyName(0, "menu.png");
            imageList1.Images.SetKeyName(1, "banhang.png");
            imageList1.Images.SetKeyName(2, "caidat.png");
            imageList1.Images.SetKeyName(3, "canhan.png");
            imageList1.Images.SetKeyName(4, "hoadon.png");
            imageList1.Images.SetKeyName(5, "khachhang.png");
            imageList1.Images.SetKeyName(6, "lichsunhapxuat.png");
            imageList1.Images.SetKeyName(7, "loaisanpham.png");
            imageList1.Images.SetKeyName(8, "nhacungcap.png");
            imageList1.Images.SetKeyName(9, "nhanvien.png");
            imageList1.Images.SetKeyName(10, "nhaphang.png");
            imageList1.Images.SetKeyName(11, "sanpham.png");
            imageList1.Images.SetKeyName(12, "thongke.png");
            imageList1.Images.SetKeyName(13, "phanquyen.png");
            imageList1.Images.SetKeyName(14, "thoat.png");
            imageList1.Images.SetKeyName(15, "nguon.png");
            imageList1.Images.SetKeyName(16, "menu'.png");
            // 
            // btnCaiDat
            // 
            btnCaiDat.Dock = DockStyle.Top;
            btnCaiDat.FlatAppearance.BorderSize = 0;
            btnCaiDat.FlatStyle = FlatStyle.Flat;
            btnCaiDat.ForeColor = Color.Black;
            btnCaiDat.ImageAlign = ContentAlignment.MiddleLeft;
            btnCaiDat.ImageIndex = 2;
            btnCaiDat.ImageList = imageList1;
            btnCaiDat.Location = new Point(0, 829);
            btnCaiDat.Margin = new Padding(3, 4, 3, 4);
            btnCaiDat.Name = "btnCaiDat";
            btnCaiDat.Size = new Size(278, 50);
            btnCaiDat.TabIndex = 13;
            btnCaiDat.TabStop = false;
            btnCaiDat.Text = "Cài đặt";
            btnCaiDat.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnCaiDat.UseVisualStyleBackColor = true;
            btnCaiDat.Click += btnCaiDat_Click;
            // 
            // btnThongTinCaNhan
            // 
            btnThongTinCaNhan.Dock = DockStyle.Top;
            btnThongTinCaNhan.FlatAppearance.BorderSize = 0;
            btnThongTinCaNhan.FlatStyle = FlatStyle.Flat;
            btnThongTinCaNhan.ForeColor = Color.Black;
            btnThongTinCaNhan.ImageAlign = ContentAlignment.MiddleLeft;
            btnThongTinCaNhan.ImageIndex = 3;
            btnThongTinCaNhan.ImageList = imageList1;
            btnThongTinCaNhan.Location = new Point(0, 776);
            btnThongTinCaNhan.Margin = new Padding(3, 4, 3, 4);
            btnThongTinCaNhan.Name = "btnThongTinCaNhan";
            btnThongTinCaNhan.Size = new Size(278, 53);
            btnThongTinCaNhan.TabIndex = 12;
            btnThongTinCaNhan.TabStop = false;
            btnThongTinCaNhan.Text = "Thông tin cá nhân";
            btnThongTinCaNhan.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnThongTinCaNhan.UseVisualStyleBackColor = true;
            btnThongTinCaNhan.Click += btnThongTinCaNhan_Click;
            // 
            // btnPhanQuyen
            // 
            btnPhanQuyen.Dock = DockStyle.Top;
            btnPhanQuyen.FlatAppearance.BorderSize = 0;
            btnPhanQuyen.FlatStyle = FlatStyle.Flat;
            btnPhanQuyen.ForeColor = Color.Black;
            btnPhanQuyen.ImageAlign = ContentAlignment.MiddleLeft;
            btnPhanQuyen.ImageIndex = 13;
            btnPhanQuyen.ImageList = imageList1;
            btnPhanQuyen.Location = new Point(0, 723);
            btnPhanQuyen.Margin = new Padding(3, 4, 3, 4);
            btnPhanQuyen.Name = "btnPhanQuyen";
            btnPhanQuyen.Size = new Size(278, 53);
            btnPhanQuyen.TabIndex = 11;
            btnPhanQuyen.TabStop = false;
            btnPhanQuyen.Text = "Phân quyền";
            btnPhanQuyen.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnPhanQuyen.UseVisualStyleBackColor = true;
            btnPhanQuyen.Click += btnPhanQuyen_Click;
            // 
            // btnThongKe
            // 
            btnThongKe.Dock = DockStyle.Top;
            btnThongKe.FlatAppearance.BorderSize = 0;
            btnThongKe.FlatStyle = FlatStyle.Flat;
            btnThongKe.ForeColor = Color.Black;
            btnThongKe.ImageAlign = ContentAlignment.MiddleLeft;
            btnThongKe.ImageIndex = 12;
            btnThongKe.ImageList = imageList1;
            btnThongKe.Location = new Point(0, 670);
            btnThongKe.Margin = new Padding(3, 4, 3, 4);
            btnThongKe.Name = "btnThongKe";
            btnThongKe.Size = new Size(278, 53);
            btnThongKe.TabIndex = 10;
            btnThongKe.TabStop = false;
            btnThongKe.Text = "Thống kê";
            btnThongKe.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnThongKe.UseVisualStyleBackColor = true;
            btnThongKe.Click += btnThongKe_Click;
            // 
            // btnLichSuXuatNhap
            // 
            btnLichSuXuatNhap.Dock = DockStyle.Top;
            btnLichSuXuatNhap.FlatAppearance.BorderSize = 0;
            btnLichSuXuatNhap.FlatStyle = FlatStyle.Flat;
            btnLichSuXuatNhap.ForeColor = Color.Black;
            btnLichSuXuatNhap.ImageAlign = ContentAlignment.MiddleLeft;
            btnLichSuXuatNhap.ImageIndex = 6;
            btnLichSuXuatNhap.ImageList = imageList1;
            btnLichSuXuatNhap.Location = new Point(0, 617);
            btnLichSuXuatNhap.Margin = new Padding(3, 4, 3, 4);
            btnLichSuXuatNhap.Name = "btnLichSuXuatNhap";
            btnLichSuXuatNhap.Size = new Size(278, 53);
            btnLichSuXuatNhap.TabIndex = 9;
            btnLichSuXuatNhap.TabStop = false;
            btnLichSuXuatNhap.Text = "Lịch sử xuất nhập";
            btnLichSuXuatNhap.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnLichSuXuatNhap.UseVisualStyleBackColor = true;
            btnLichSuXuatNhap.Click += btnLichSuXuatNhap_Click;
            // 
            // btnBanHang
            // 
            btnBanHang.Dock = DockStyle.Top;
            btnBanHang.FlatAppearance.BorderSize = 0;
            btnBanHang.FlatStyle = FlatStyle.Flat;
            btnBanHang.ForeColor = Color.Black;
            btnBanHang.ImageAlign = ContentAlignment.MiddleLeft;
            btnBanHang.ImageIndex = 1;
            btnBanHang.ImageList = imageList1;
            btnBanHang.Location = new Point(0, 564);
            btnBanHang.Margin = new Padding(3, 4, 3, 4);
            btnBanHang.Name = "btnBanHang";
            btnBanHang.Size = new Size(278, 53);
            btnBanHang.TabIndex = 8;
            btnBanHang.TabStop = false;
            btnBanHang.Text = "Bán hàng";
            btnBanHang.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnBanHang.UseVisualStyleBackColor = true;
            btnBanHang.Click += btnBanHang_Click;
            // 
            // btnNhaCungCap
            // 
            btnNhaCungCap.Dock = DockStyle.Top;
            btnNhaCungCap.FlatAppearance.BorderSize = 0;
            btnNhaCungCap.FlatStyle = FlatStyle.Flat;
            btnNhaCungCap.ForeColor = Color.Black;
            btnNhaCungCap.ImageAlign = ContentAlignment.MiddleLeft;
            btnNhaCungCap.ImageIndex = 8;
            btnNhaCungCap.ImageList = imageList1;
            btnNhaCungCap.Location = new Point(0, 511);
            btnNhaCungCap.Margin = new Padding(3, 4, 3, 4);
            btnNhaCungCap.Name = "btnNhaCungCap";
            btnNhaCungCap.Size = new Size(278, 53);
            btnNhaCungCap.TabIndex = 7;
            btnNhaCungCap.TabStop = false;
            btnNhaCungCap.Text = "Nhà cung cấp";
            btnNhaCungCap.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNhaCungCap.UseVisualStyleBackColor = true;
            btnNhaCungCap.Click += btnNhaCungCap_Click;
            // 
            // btnLoaiSanPham
            // 
            btnLoaiSanPham.Dock = DockStyle.Top;
            btnLoaiSanPham.FlatAppearance.BorderSize = 0;
            btnLoaiSanPham.FlatStyle = FlatStyle.Flat;
            btnLoaiSanPham.ForeColor = Color.Black;
            btnLoaiSanPham.ImageAlign = ContentAlignment.MiddleLeft;
            btnLoaiSanPham.ImageIndex = 7;
            btnLoaiSanPham.ImageList = imageList1;
            btnLoaiSanPham.Location = new Point(0, 458);
            btnLoaiSanPham.Margin = new Padding(3, 4, 3, 4);
            btnLoaiSanPham.Name = "btnLoaiSanPham";
            btnLoaiSanPham.Size = new Size(278, 53);
            btnLoaiSanPham.TabIndex = 6;
            btnLoaiSanPham.TabStop = false;
            btnLoaiSanPham.Text = "Loại sản phẩm";
            btnLoaiSanPham.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnLoaiSanPham.UseVisualStyleBackColor = true;
            btnLoaiSanPham.Click += btnLoaiSanPham_Click;
            // 
            // btnSanPham
            // 
            btnSanPham.Dock = DockStyle.Top;
            btnSanPham.FlatAppearance.BorderSize = 0;
            btnSanPham.FlatStyle = FlatStyle.Flat;
            btnSanPham.ForeColor = Color.Black;
            btnSanPham.ImageAlign = ContentAlignment.MiddleLeft;
            btnSanPham.ImageIndex = 11;
            btnSanPham.ImageList = imageList1;
            btnSanPham.Location = new Point(0, 405);
            btnSanPham.Margin = new Padding(3, 4, 3, 4);
            btnSanPham.Name = "btnSanPham";
            btnSanPham.Size = new Size(278, 53);
            btnSanPham.TabIndex = 5;
            btnSanPham.TabStop = false;
            btnSanPham.Text = "Sản phẩm";
            btnSanPham.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSanPham.UseVisualStyleBackColor = true;
            btnSanPham.Click += btnSanPham_Click;
            // 
            // btnNhapHang
            // 
            btnNhapHang.Dock = DockStyle.Top;
            btnNhapHang.FlatAppearance.BorderSize = 0;
            btnNhapHang.FlatStyle = FlatStyle.Flat;
            btnNhapHang.ForeColor = Color.Black;
            btnNhapHang.ImageAlign = ContentAlignment.MiddleLeft;
            btnNhapHang.ImageIndex = 10;
            btnNhapHang.ImageList = imageList1;
            btnNhapHang.Location = new Point(0, 352);
            btnNhapHang.Margin = new Padding(3, 4, 3, 4);
            btnNhapHang.Name = "btnNhapHang";
            btnNhapHang.Size = new Size(278, 53);
            btnNhapHang.TabIndex = 4;
            btnNhapHang.TabStop = false;
            btnNhapHang.Text = "Nhập hàng";
            btnNhapHang.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNhapHang.UseVisualStyleBackColor = true;
            btnNhapHang.Click += btnNhapHang_Click;
            // 
            // btnHoaDon
            // 
            btnHoaDon.Dock = DockStyle.Top;
            btnHoaDon.FlatAppearance.BorderSize = 0;
            btnHoaDon.FlatStyle = FlatStyle.Flat;
            btnHoaDon.ForeColor = Color.Black;
            btnHoaDon.ImageAlign = ContentAlignment.MiddleLeft;
            btnHoaDon.ImageIndex = 4;
            btnHoaDon.ImageList = imageList1;
            btnHoaDon.Location = new Point(0, 299);
            btnHoaDon.Margin = new Padding(3, 4, 3, 4);
            btnHoaDon.Name = "btnHoaDon";
            btnHoaDon.Size = new Size(278, 53);
            btnHoaDon.TabIndex = 3;
            btnHoaDon.TabStop = false;
            btnHoaDon.Text = "Quản lý hoá đơn bán";
            btnHoaDon.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnHoaDon.UseVisualStyleBackColor = true;
            btnHoaDon.Click += btnHoaDon_Click;
            // 
            // btnKhachHang
            // 
            btnKhachHang.Dock = DockStyle.Top;
            btnKhachHang.FlatAppearance.BorderSize = 0;
            btnKhachHang.FlatStyle = FlatStyle.Flat;
            btnKhachHang.ForeColor = Color.Black;
            btnKhachHang.ImageAlign = ContentAlignment.MiddleLeft;
            btnKhachHang.ImageIndex = 5;
            btnKhachHang.ImageList = imageList1;
            btnKhachHang.Location = new Point(0, 246);
            btnKhachHang.Margin = new Padding(3, 4, 3, 4);
            btnKhachHang.Name = "btnKhachHang";
            btnKhachHang.Size = new Size(278, 53);
            btnKhachHang.TabIndex = 2;
            btnKhachHang.TabStop = false;
            btnKhachHang.Text = "Quản lý khách hàng";
            btnKhachHang.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnKhachHang.UseVisualStyleBackColor = true;
            btnKhachHang.Click += btnKhachHang_Click;
            // 
            // btnNhanVien
            // 
            btnNhanVien.Dock = DockStyle.Top;
            btnNhanVien.FlatAppearance.BorderSize = 0;
            btnNhanVien.FlatStyle = FlatStyle.Flat;
            btnNhanVien.ForeColor = Color.Black;
            btnNhanVien.ImageAlign = ContentAlignment.MiddleLeft;
            btnNhanVien.ImageIndex = 9;
            btnNhanVien.ImageList = imageList1;
            btnNhanVien.Location = new Point(0, 193);
            btnNhanVien.Margin = new Padding(3, 4, 3, 4);
            btnNhanVien.Name = "btnNhanVien";
            btnNhanVien.Size = new Size(278, 53);
            btnNhanVien.TabIndex = 1;
            btnNhanVien.TabStop = false;
            btnNhanVien.Text = "Quản lý nhân viên";
            btnNhanVien.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNhanVien.UseVisualStyleBackColor = true;
            btnNhanVien.Click += btnNhanVien_Click;
            // 
            // picLogo
            // 
            picLogo.BackColor = Color.White;
            picLogo.BackgroundImageLayout = ImageLayout.Stretch;
            picLogo.Dock = DockStyle.Top;
            picLogo.Image = (Image)resources.GetObject("picLogo.Image");
            picLogo.Location = new Point(0, 0);
            picLogo.Margin = new Padding(3, 4, 3, 4);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(278, 193);
            picLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;
            // 
            // pnlTieuDe
            // 
            pnlTieuDe.BackColor = Color.Lavender;
            pnlTieuDe.Controls.Add(lblHienThiFormCon);
            pnlTieuDe.Controls.Add(btnThoat);
            pnlTieuDe.Controls.Add(lblTenDangNhap);
            pnlTieuDe.Controls.Add(btnMenu);
            pnlTieuDe.Dock = DockStyle.Top;
            pnlTieuDe.Location = new Point(280, 0);
            pnlTieuDe.Margin = new Padding(3, 4, 3, 4);
            pnlTieuDe.Name = "pnlTieuDe";
            pnlTieuDe.Size = new Size(1334, 60);
            pnlTieuDe.TabIndex = 0;
            // 
            // lblHienThiFormCon
            // 
            lblHienThiFormCon.BackColor = Color.GhostWhite;
            lblHienThiFormCon.Font = new Font("Palatino Linotype", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHienThiFormCon.Location = new Point(121, 12);
            lblHienThiFormCon.Name = "lblHienThiFormCon";
            lblHienThiFormCon.Size = new Size(275, 37);
            lblHienThiFormCon.TabIndex = 3;
            lblHienThiFormCon.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnThoat
            // 
            btnThoat.Dock = DockStyle.Right;
            btnThoat.FlatStyle = FlatStyle.Flat;
            btnThoat.ForeColor = Color.GhostWhite;
            btnThoat.ImageIndex = 14;
            btnThoat.ImageList = imageList1;
            btnThoat.Location = new Point(1231, 0);
            btnThoat.Margin = new Padding(3, 4, 3, 4);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(103, 60);
            btnThoat.TabIndex = 2;
            btnThoat.UseVisualStyleBackColor = true;
            // 
            // lblTenDangNhap
            // 
            lblTenDangNhap.BackColor = Color.MistyRose;
            lblTenDangNhap.Location = new Point(945, 12);
            lblTenDangNhap.Name = "lblTenDangNhap";
            lblTenDangNhap.Size = new Size(275, 37);
            lblTenDangNhap.TabIndex = 1;
            // 
            // btnMenu
            // 
            btnMenu.Dock = DockStyle.Left;
            btnMenu.FlatStyle = FlatStyle.Flat;
            btnMenu.ForeColor = Color.GhostWhite;
            btnMenu.ImageIndex = 16;
            btnMenu.ImageList = imageList1;
            btnMenu.Location = new Point(0, 0);
            btnMenu.Margin = new Padding(3, 4, 3, 4);
            btnMenu.Name = "btnMenu";
            btnMenu.Size = new Size(103, 60);
            btnMenu.TabIndex = 0;
            btnMenu.UseVisualStyleBackColor = true;
            btnMenu.Click += btnMenu_Click;
            // 
            // pnlChanTrang
            // 
            pnlChanTrang.BackColor = Color.Lavender;
            pnlChanTrang.Dock = DockStyle.Bottom;
            pnlChanTrang.Location = new Point(280, 898);
            pnlChanTrang.Margin = new Padding(3, 4, 3, 4);
            pnlChanTrang.Name = "pnlChanTrang";
            pnlChanTrang.Size = new Size(1334, 60);
            pnlChanTrang.TabIndex = 1;
            // 
            // pnlFormCon
            // 
            pnlFormCon.BackColor = Color.White;
            pnlFormCon.Controls.Add(grpGioiThieu);
            pnlFormCon.Dock = DockStyle.Fill;
            pnlFormCon.Location = new Point(280, 60);
            pnlFormCon.Margin = new Padding(3, 4, 3, 4);
            pnlFormCon.Name = "pnlFormCon";
            pnlFormCon.Size = new Size(1334, 838);
            pnlFormCon.TabIndex = 2;
            // 
            // grpGioiThieu
            // 
            grpGioiThieu.Controls.Add(lblGioiThieu);
            grpGioiThieu.Location = new Point(384, 104);
            grpGioiThieu.Margin = new Padding(3, 4, 3, 4);
            grpGioiThieu.Name = "grpGioiThieu";
            grpGioiThieu.Padding = new Padding(3, 4, 3, 4);
            grpGioiThieu.Size = new Size(587, 303);
            grpGioiThieu.TabIndex = 0;
            grpGioiThieu.TabStop = false;
            grpGioiThieu.Text = "Giới thiệu";
            // 
            // lblGioiThieu
            // 
            lblGioiThieu.Font = new Font("Palatino Linotype", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGioiThieu.ForeColor = Color.Black;
            lblGioiThieu.Location = new Point(97, 37);
            lblGioiThieu.Name = "lblGioiThieu";
            lblGioiThieu.Size = new Size(429, 37);
            lblGioiThieu.TabIndex = 3;
            lblGioiThieu.Text = "PHẦN MỀM QUẢN LÝ CỬA HÀNG SON";
            // 
            // frm_TrangChinh
            // 
            AutoScaleDimensions = new SizeF(12F, 27F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1614, 958);
            Controls.Add(pnlFormCon);
            Controls.Add(pnlChanTrang);
            Controls.Add(pnlTieuDe);
            Controls.Add(pnlMenu);
            Font = new Font("Palatino Linotype", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            MinimumSize = new Size(1632, 1000);
            Name = "frm_TrangChinh";
            Text = "Trang chính";
            WindowState = FormWindowState.Maximized;
            pnlMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            pnlTieuDe.ResumeLayout(false);
            pnlFormCon.ResumeLayout(false);
            grpGioiThieu.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMenu;
        private Panel pnlTieuDe;
        private Panel pnlChanTrang;
        private Panel pnlFormCon;
        private Button btnBanHang;
        private Button btnNhaCungCap;
        private Button btnLoaiSanPham;
        private Button btnSanPham;
        private Button btnNhapHang;
        private Button btnHoaDon;
        private Button btnKhachHang;
        private Button btnNhanVien;
        private PictureBox picLogo;
        private Button btnCaiDat;
        private Button btnThongTinCaNhan;
        private Button btnPhanQuyen;
        private Button btnThongKe;
        private Button btnLichSuXuatNhap;
        private Button btnNguon;
        private Button btnThoat;
        private Label lblTenDangNhap;
        private Button btnMenu;
        private GroupBox grpGioiThieu;
        private ImageList imageList1;
        private Label lblGioiThieu;
        private Label lblHienThiFormCon;
    }
}