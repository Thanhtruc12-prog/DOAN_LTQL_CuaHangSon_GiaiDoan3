using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace DA_LTQL_CuaHangSon.Forms
{
    public partial class frm_TrangChinh : Form
    {
        public frm_TrangChinh()
        {
            InitializeComponent();
        }
        public Form activeForm = null;
        public void moFormCon(Form formCon)
        {
            if (activeForm != null)
                activeForm.Close();
            grpGioiThieu.Visible = false;
            activeForm = formCon;
            formCon.TopLevel = false;
            formCon.FormBorderStyle = FormBorderStyle.None;
            formCon.Dock = DockStyle.Fill;
            pnlFormCon.Controls.Add(formCon);
            pnlFormCon.Tag = formCon;
            formCon.BringToFront();
            formCon.Show();
        }
        private void btnNhanVien_Click(object sender, EventArgs e)
        {
            moFormCon(new frm_NhanVien());
            XyLyNut.DoiMauNut(btnNhanVien);
            lblHienThiFormCon.Text = "Quản lý nhân viên";
        }

        private void btnKhachHang_Click(object sender, EventArgs e)
        {
            XyLyNut.DoiMauNut(btnKhachHang);
            lblHienThiFormCon.Text = "Quản lý khách hàng";

        }

        private void btnHoaDon_Click(object sender, EventArgs e)
        {
            XyLyNut.DoiMauNut(btnHoaDon);
            lblHienThiFormCon.Text = "Quản lý hoá đơn bán";

        }

        private void btnNhapHang_Click(object sender, EventArgs e)
        {
            XyLyNut.DoiMauNut(btnNhapHang);
            lblHienThiFormCon.Text = "Nhập hàng";

        }

        private void btnSanPham_Click(object sender, EventArgs e)
        {
            XyLyNut.DoiMauNut(btnSanPham);
            lblHienThiFormCon.Text = "Sản phẩm";

        }

        private void btnLoaiSanPham_Click(object sender, EventArgs e)
        {
            XyLyNut.DoiMauNut(btnLoaiSanPham);
            lblHienThiFormCon.Text = "Loại sản phẩm";

        }

        private void btnNhaCungCap_Click(object sender, EventArgs e)
        {
            XyLyNut.DoiMauNut(btnNhaCungCap);
            lblHienThiFormCon.Text = "Nhà cung cấp";

        }

        private void btnBanHang_Click(object sender, EventArgs e)
        {
            XyLyNut.DoiMauNut(btnBanHang);
            lblHienThiFormCon.Text = "Bán hàng";

        }

        private void btnLichSuXuatNhap_Click(object sender, EventArgs e)
        {
            XyLyNut.DoiMauNut(btnLichSuXuatNhap);
            lblHienThiFormCon.Text = "Lịch sử nhập và xuất";

        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            XyLyNut.DoiMauNut(btnThongKe);
            lblHienThiFormCon.Text = "Thống kê";

        }

        private void btnPhanQuyen_Click(object sender, EventArgs e)
        {
            XyLyNut.DoiMauNut(btnPhanQuyen);
            lblHienThiFormCon.Text = "Phân quyền";

        }

        private void btnThongTinCaNhan_Click(object sender, EventArgs e)
        {
            XyLyNut.DoiMauNut(btnThongTinCaNhan);
            lblHienThiFormCon.Text = "Thông tin cá nhân";

        }

        private void btnCaiDat_Click(object sender, EventArgs e)
        {
            XyLyNut.DoiMauNut(btnCaiDat);
            lblHienThiFormCon.Text = "Cài đặt";

        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            if (pnlMenu.Width == 60)
            {
                pnlMenu.Width = 229;
                btnNhanVien.Text = "Quản lý nhân viên";
                btnKhachHang.Text = "Quản lý khách hàng";
                btnHoaDon.Text = "Quản lý hóa đơn bán";
                btnNhapHang.Text = "Nhập hàng";
                btnSanPham.Text = "Sản phẩm";
                btnLoaiSanPham.Text = "Loại sản phẩm";
                btnNhaCungCap.Text = "Nhà cung cấp";
                btnBanHang.Text = "Bán hàng";
                btnLichSuXuatNhap.Text = "Lịch xử nhập và xuất";
                btnThongKe.Text = "Thống kê";
                btnThongTinCaNhan.Text = "Thông tin cá nhân";
                btnCaiDat.Text = "Cài đặt";
                btnPhanQuyen.Text = "Phân quyền";
            }
            else
            {
                pnlMenu.Width = 60;
                btnNhanVien.Text = "";
                btnKhachHang.Text = "";
                btnHoaDon.Text = "";
                btnNhapHang.Text = "";
                btnSanPham.Text = "";
                btnLoaiSanPham.Text = "";
                btnNhaCungCap.Text = "";
                btnBanHang.Text = "";
                btnLichSuXuatNhap.Text = "";
                btnThongKe.Text = "";
                btnThongTinCaNhan.Text = "";
                btnCaiDat.Text = "";
                btnPhanQuyen.Text = "";
            }
        }
    }
}
