using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.Extensions.Logging.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace DA_LTQL_CuaHangSon.Data
{
    public class NhanVien
    {
        public int ID { get; set; }

        public string HoVaTen { get; set; }

        public string GioiTinh { get; set; } 

        public string? DienThoai { get; set; }// Có thể null

        public string? DiaChi { get; set; }// Có thể null

        public virtual TaiKhoan TaiKhoan { get; set; } = null!;
        public virtual ObservableCollectionListSource<PhieuNhap> PhieuNhapDaTao { get; } = new();
        public virtual ObservableCollectionListSource<PhieuNhap> PhieuNhapDaDuyet { get; } = new();
        public virtual ObservableCollectionListSource<HoaDon> HoaDon { get; } = new();

    }
    public class DanhSachNhanVien
    {
        public int ID { get; set; }

        public int VaiTroID { get; set; }

        public string TenVaiTro { get; set; }

        public int TaiKhoanID { get; set; }

        public string TenDangNhap { get; set; }

        public string MatKhau { get; set; }
        public string HoVaTen { get; set; }
        public string GioiTinh {  get; set; }

        public string? DienThoai { get; set; }// Có thể null

        public string? DiaChi { get; set; }// Có thể null
    }

}
