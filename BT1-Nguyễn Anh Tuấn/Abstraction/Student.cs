using System;
using System.Collections.Generic;
using System.Text;

namespace BT1_Nguyễn_Anh_Tuấn
{
    public abstract class Student
    {
        protected int MaSV { get; set; }
        protected string? HoTenSV { get; set; }
        protected string? GioiTinh { get; set; }
        protected int Khoa { get; set; }
        protected string? Lop { get; set; }

        public abstract void DangKyHP();
    }
}
