using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiTapWindowsForm_BT3
{
    internal class ChucNang
    {
        public static void TachChuoi(string hoTen, ref string s1, ref string s2)
        {
            int viTri = hoTen.IndexOf(' ');

            s1 = hoTen.Substring(0, viTri);
            s2 = hoTen.Substring(viTri + 1);
        }
        public static bool ThuTu(int n1, int n2)
        {
            if (n2 == n1 + 1)
                return true;
            else
                return false;
        }
    }
}
