using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BaiTapWindowsForm_BT3
{
    public partial class frmBai2 : Form
    {
        public frmBai2()
        {
            InitializeComponent();
        }

        public int Tong(int n)
        {
            int tong = 0;

            for (int i = 1; i <= n; i++)
            {
                tong += i;
            }

            return tong;
        }
        public long GiaiThua(int n)
        {
            long gt = 1;

            for (int i = 1; i <= n; i++)
            {
                gt *= i;
            }

            return gt;
        }
        private void btnXemKetQua_Click(object sender, EventArgs e)
        {
            long kq = 0;
            if (rdTinhTong.Checked)
                kq = Tong(int.Parse(txtSoN.Text));
            else
                kq = GiaiThua(int.Parse(txtSoN.Text));
            lblKetQua.Text = kq.ToString();
        }
    }
}
