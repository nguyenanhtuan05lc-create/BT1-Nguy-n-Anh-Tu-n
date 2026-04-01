using BT1_Nguyễn_Anh_Tuấn;

namespace BT1_Nguyễn_Anh_Tuấn
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Person pr = new Person(1, "Nguyễn Văn A", 2004, "Nam");
            pr.HienThiTTin();

            Console.ReadLine();
        }
    }
}
