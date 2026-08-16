using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BaiTapWindowsForm_BT4
{
    internal class ChucNang
    {
        public static void ChaoHoi(string hoten, bool gioitinh)
        {
            if (gioitinh)
                MessageBox.Show("Chào Ông " + hoten);
            else
                MessageBox.Show("Chào Bà " + hoten);
        }

        public static int USCLN(int m, int n)
        {
            while (n != 0)
            {
                int r = m % n;
                m = n;
                n = r;
            }

            return m;
        }

    }
}
