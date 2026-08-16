using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BaiTapWindowsForm
{
    public partial class frmBai3 : Form
    {
        public frmBai3()
        {
            InitializeComponent();
        }

        private void frmBai3_Load(object sender, EventArgs e)
        {

        }

        private void btnXemKQ_Click(object sender, EventArgs e)
        {
            int a = int.Parse(txtSoA.Text);
            int b = int.Parse(txtSoB.Text);
            int n = int.Parse(txtSoN.Text);
            int ketQua = 0;

            if (rdTongAB.Checked)
                TinhToanCau3.CongHaiSo(a, b,ref ketQua);
            else
                ketQua = TinhToanCau3.TongDaySo(n);
            lblKetQua.Text = ketQua.ToString();
        }
    }
}
