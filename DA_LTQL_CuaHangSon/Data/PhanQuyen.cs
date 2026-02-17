using System;
using System.Collections.Generic;
using System.Text;

namespace DA_LTQL_CuaHangSon.Data
{
    public class PhanQuyen
    {
        public int ID { get; set; }

        public int VaiTroID {get; set;}
        public string PhanHe { get; set; }

        public bool DuocTruyCap { get; set; } = false;

        public virtual VaiTro VaiTro { get; set; } = null!;
    }
}
