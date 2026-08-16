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
    public partial class frmBai3 : Form
    {
        public frmBai3()
        {
            InitializeComponent();
        }

        private void btnTachHoTen_Click(object sender, EventArgs e)
        {
            string hoTen = txtHoTen.Text;
            string ho = "", ten = "";
            ChucNang.TachChuoi(hoTen, ref ho, ref ten);
            txtHo.Text = ho;
            txtTen.Text = ten;
        }

        private void btnKiemTra_Click(object sender, EventArgs e)
        {
            int so1 = int.Parse(txtSo1.Text);
            int so2 = int.Parse(txtSo2.Text);
            bool kq = ChucNang.ThuTu(so1, so2);
            if (kq)
                lblKetQua.Text = "Có";
            else
                lblKetQua.Text = "Không";
        }
    }
}
