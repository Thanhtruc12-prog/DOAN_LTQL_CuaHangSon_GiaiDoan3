using System;
using System.Collections.Generic;
using System.Text;

namespace DA_LTQL_CuaHangSon.Forms
{
    public static class XyLyNut
    {
        private static Button btnDangChon = null;

        public static void DoiMauNut(Button btn)
        {
            if (btnDangChon != null)
            {
                btnDangChon.BackColor = Color.Lavender;
                btnDangChon.ForeColor = Color.Black;
            }
            btn.BackColor = Color.MistyRose; // nền hồng đậm
            btn.ForeColor = Color.Black;                  // chữ trắng
            btnDangChon = btn;
        }
    }
    //    public static void DangKyHover(Button btn)
    //    {
    //        btn.MouseEnter += NutMouseEnter;
    //        btn.MouseLeave += NutMouseLeave;
    //    }

    //    // ✅ Đăng ký hover cho nhiều nút cùng lúc
    //    public static void DangKyHover(Button[] danhSachNut)
    //    {
    //        foreach (Button btn in danhSachNut)
    //        {
                
    //            btn.MouseEnter += NutMouseEnter;
    //            btn.MouseLeave += NutMouseLeave;
    //        }
    //    }

    //    // Sự kiện khi chuột di vào
    //    private static void NutMouseEnter(object sender, EventArgs e)
    //    {
    //        Button btn = (Button)sender;
    //        if (btn != btnDangChon) // không đổi nút đang được chọn
    //        {
    //            btn.BackColor = Color.MistyRose;
    //            btn.ForeColor = Color.Black;
    //        }
    //    }

    //    // Sự kiện khi chuột rời ra
    //    private static void NutMouseLeave(object sender, EventArgs e)
    //    {
    //        Button btn = (Button)sender;
    //        if (btn != btnDangChon) // không đổi nút đang được chọn
    //        {
    //            btn.BackColor = Color.White;
    //            btn.ForeColor = Color.Black;
    //        }
    //    }
    //}
}

