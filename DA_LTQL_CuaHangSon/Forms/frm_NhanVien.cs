using DA_LTQL_CuaHangSon.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace DA_LTQL_CuaHangSon.Forms
{
    public partial class frm_NhanVien : Form
    {
        QLCH_SonDbContext context = new QLCH_SonDbContext();
        bool xuLyThem = false;
        int id;
        public frm_NhanVien()
        {
            InitializeComponent();
        }

        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuy.Enabled = giaTri;
            txtHoVaTen.Enabled = giaTri;
            txtDienThoai.Enabled = giaTri;
            txtDiaChi.Enabled = giaTri;
            txtTenDangNhap.Enabled = giaTri;
            txtMatKhau.Enabled = giaTri;
            cboVaiTro.Enabled = giaTri;

            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
            btnNhap.Enabled = !giaTri;
            btnXuat.Enabled = !giaTri;
        }
        public void LayTenVaiTro()
        {
            cboVaiTro.DataSource = context.VaiTro.ToList();
            cboVaiTro.ValueMember = "ID";
            cboVaiTro.DisplayMember = "TenVaiTro";
        }
        private void frm_NhanVien_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            LayTenVaiTro();
            dataGridView.AutoGenerateColumns = false;
            List<DanhSachNhanVien> nv = new List<DanhSachNhanVien>();
            nv = context.NhanVien.Select(r => new DanhSachNhanVien
            {
                ID = r.ID,
                HoVaTen = r.HoVaTen,
                GioiTinh = r.GioiTinh,
                DiaChi = r.DiaChi,
                DienThoai = r.DienThoai,
                TaiKhoanID = r.TaiKhoan.ID,
                TenDangNhap = r.TaiKhoan.TenDangNhap,
                VaiTroID = r.TaiKhoan.VaiTroID,
                TenVaiTro = r.TaiKhoan.VaiTro.TenVaiTro
            }).ToList();

            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = nv;

            txtHoVaTen.DataBindings.Clear();
            txtHoVaTen.DataBindings.Add("Text", bindingSource, "HoVaTen", false, DataSourceUpdateMode.Never);


            bindingSource.PositionChanged += (s, ev) =>
            {
                if (bindingSource.Current is DanhSachNhanVien selected)
                {
                    radNam.Checked = selected.GioiTinh == radNam.Checked.ToString();
                    radNu.Checked = selected.GioiTinh == radNu.Checked.ToString();

                }
            };

            txtDienThoai.DataBindings.Clear();
            txtDienThoai.DataBindings.Add("Text", bindingSource, "DienThoai", false, DataSourceUpdateMode.Never);

            txtDiaChi.DataBindings.Clear();
            txtDiaChi.DataBindings.Add("Text", bindingSource, "DiaChi", false, DataSourceUpdateMode.Never);

            txtTenDangNhap.DataBindings.Clear();
            txtTenDangNhap.DataBindings.Add("Text", bindingSource, "TenDangNhap", false, DataSourceUpdateMode.Never);


            cboVaiTro.DataBindings.Clear();
            cboVaiTro.DataBindings.Add("SelectedValue", bindingSource, "VaiTroID", false, DataSourceUpdateMode.Never);

            dataGridView.DataSource = bindingSource;
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            frm_NhanVien_Load(sender, e);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            txtHoVaTen.Clear();
            txtDienThoai.Clear();
            txtDiaChi.Clear();
            radNam.Checked = false;
            radNu.Checked = false;
            txtTenDangNhap.Clear();
            txtMatKhau.Clear();
            cboVaiTro.Text = "";
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            xuLyThem = false;
            BatTatChucNang(true);
            id = Convert.ToInt32(dataGridView.CurrentRow.Cells["colID"].Value.ToString());
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            DialogResult hoi = MessageBox.Show("Xác nhận xóa nhân viên" + txtHoVaTen.Text + "?", "Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (hoi == DialogResult.Yes)
            {
                id = Convert.ToInt32(dataGridView.CurrentRow.Cells["colID"].Value.ToString());
                NhanVien nv = context.NhanVien.Find(id);
                // Vì tài khoản có nhân viên ID làm khoá ngoại nên khi muốn xoá nhân viên phải xoá Tài khoản trước nếu không sẽ bị lỗi ràng buộc khoá ngoại 
                if (nv != null)
                {
                    TaiKhoan tk = context.TaiKhoan.FirstOrDefault(t => t.NhanVienID == id);
                    if (tk != null)
                    {
                        context.TaiKhoan.Remove(tk);
                    }
                    context.NhanVien.Remove(nv);
                }
                context.SaveChanges();
                frm_NhanVien_Load(sender, e);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cboVaiTro.Text))
                MessageBox.Show("Vui lòng chọn vai trò cho nhân viên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (string.IsNullOrWhiteSpace(txtHoVaTen.Text))
                MessageBox.Show("Vui lòng nhập họ và tên nhân viên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (string.IsNullOrWhiteSpace(txtTenDangNhap.Text))
                MessageBox.Show("Vui lòng nhập tên đăng nhập cho nhân viên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (!radNam.Checked && !radNu.Checked)
                MessageBox.Show("Vui lòng chọn giới tính nhân viên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
            {
                if (xuLyThem)
                {
                    if (string.IsNullOrEmpty(txtMatKhau.Text))
                    {
                        MessageBox.Show("Vui lòng nhập mật khẩu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    
                        // Đầu tiên tạo NhanVien trước
                        NhanVien nv = new NhanVien();
                        nv.HoVaTen = txtHoVaTen.Text;
                        nv.DienThoai = txtDienThoai.Text;
                        nv.DiaChi = txtDiaChi.Text;
                        nv.GioiTinh = radNam.Checked ? "Nam" : "Nữ";
                        context.NhanVien.Add(nv);
                        context.SaveChanges(); // Lưu để có nv.ID
                        

                        // Đầu tiên sẽ tạo tài khoản trước
                        TaiKhoan tk = new TaiKhoan();
                        tk.TenDangNhap = txtTenDangNhap.Text.Trim();
                        tk.MatKhau = BCrypt.Net.BCrypt.HashPassword(txtMatKhau.Text.Trim());
                        tk.VaiTroID = Convert.ToInt32(cboVaiTro.SelectedValue);
                        tk.NgayTao = DateTime.Now;
                        tk.NhanVienID = nv.ID;
                        context.TaiKhoan.Add(tk);
                        context.SaveChanges();

                        MessageBox.Show("Thêm nhân viên thành công!");
                        

                }
                else
                {
                    NhanVien nv = context.NhanVien.Find(id);
                    if (nv != null)
                    {
                        nv.HoVaTen = txtHoVaTen.Text;
                        nv.DienThoai = txtDienThoai.Text;
                        nv.DiaChi = txtDiaChi.Text;
                        nv.GioiTinh = radNam.Checked ? "Nam" : "Nữ";
                        context.NhanVien.Update(nv);


                        TaiKhoan tk = context.TaiKhoan.FirstOrDefault(t => t.NhanVienID == id);
                        if (tk != null)
                        {
                            tk.TenDangNhap = txtTenDangNhap.Text.Trim();
                            tk.VaiTroID = Convert.ToInt32(cboVaiTro.SelectedValue);

                            if (string.IsNullOrEmpty(txtMatKhau.Text))
                                context.Entry(tk).Property(x => x.MatKhau).IsModified = false; //Giữ nguyên mật khẩu cũ
                            else
                                tk.MatKhau = BCrypt.Net.BCrypt.HashPassword(txtMatKhau.Text.Trim());

                            context.TaiKhoan.Update(tk);
                            

                        }
                        context.SaveChanges();
                        MessageBox.Show("Cập nhật thành công!");
                        
                    }

                }
                xuLyThem = false;
                BatTatChucNang(false);
                frm_NhanVien_Load(sender, e);
            }
        }
    }
}
            
        

    

