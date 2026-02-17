using System;
using System.Collections.Generic;
using System.Text;

namespace DA_LTQL_CuaHangSon.Data
{
    public static class QLCH_SonDbInitializer
    {
        public static void TaoDuLieuMau(QLCH_SonDbContext context)
        {
            // Chỉ tạo nếu chưa có dữ liệu
            if (!context.VaiTro.Any())
            {
                var quanLy = new VaiTro { TenVaiTro = "Quản lý" };
                var nhanVienBan = new VaiTro { TenVaiTro = "Nhân viên bán hàng" };
                var nhanVienNhap = new VaiTro { TenVaiTro = "Nhân viên nhập hàng" };

                context.VaiTro.AddRange(quanLy, nhanVienBan, nhanVienNhap);
                context.SaveChanges();

                context.PhanQuyen.AddRange(
                    // Quản lý - vào được tất cả
                    new PhanQuyen { VaiTroID = quanLy.ID, PhanHe = nameof(NhanVien), DuocTruyCap = true },
                    new PhanQuyen { VaiTroID = quanLy.ID, PhanHe = nameof(SanPham), DuocTruyCap = true },
                    new PhanQuyen { VaiTroID = quanLy.ID, PhanHe = nameof(HoaDon), DuocTruyCap = true },
                    new PhanQuyen { VaiTroID = quanLy.ID, PhanHe = nameof(LoaiSanPham), DuocTruyCap = true },
                    new PhanQuyen { VaiTroID = quanLy.ID, PhanHe = nameof(LoaiSanPham), DuocTruyCap = true },


                    // Nhân viên - chỉ vào được 1 số form
                    new PhanQuyen { VaiTroID = nhanVienBan.ID, PhanHe = nameof(SanPham), DuocTruyCap = true },
                    new PhanQuyen { VaiTroID = nhanVienBan.ID, PhanHe = nameof(HoaDon), DuocTruyCap = true },
                    new PhanQuyen { VaiTroID = nhanVienBan.ID, PhanHe = nameof(PhieuNhap), DuocTruyCap = true }
                );
                context.SaveChanges();
            }
        }
    }
}
