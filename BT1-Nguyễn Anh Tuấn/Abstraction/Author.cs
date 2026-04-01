using System;
using System.Collections.Generic;
using System.Text;

namespace BT1_Nguyễn_Anh_Tuấn
{
    public abstract class Author
    {
        protected int MaTacGia { get; set; }
        protected string? HoTenTG { get; set; }
        protected int NamSinhTG { get; set; }
        protected string? QueQuan { get; set; }
        protected int SLTacPham { get; set; }

        public abstract void UpdateTTin();
    }
}
