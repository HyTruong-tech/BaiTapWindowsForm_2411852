using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BaiTapWindowsForm_BT4
{
    public partial class frmBai2 : Form
    {
        public frmBai2()
        {
            InitializeComponent();
        }

        private void btnXepLoai_Click(object sender, EventArgs e)
        {
            float diemLyThuyet = float.Parse(txtDiemLyThuyet.Text);
            float diemThucHanh = float.Parse(txtDiemThucHanh.Text);

            if (diemLyThuyet < 0 || diemLyThuyet > 10)
            {
                MessageBox.Show("Điểm lý thuyết phải từ 0 đến 10!");
                return;
            }

            if (diemThucHanh < 0 || diemThucHanh > 10)
            {
                MessageBox.Show("Điểm thực hành phải từ 0 đến 10!");
                return;
            }

            float diemTrungBinh = (diemLyThuyet + diemThucHanh) / 2;

            if (diemLyThuyet < 5 || diemThucHanh < 5)
                lblKetQua.Text = "Yếu";
            else if (diemTrungBinh < 7)
            {
                lblKetQua.Text = "Trung bình";
            }
            else if (diemTrungBinh < 8)
            {
                lblKetQua.Text = "Khá";
            }
            else if (diemTrungBinh < 9)
            {
                lblKetQua.Text = "Giỏi";
            }
            else
            {
                lblKetQua.Text = "Xuất sắc";
            }
        }
    }
}
