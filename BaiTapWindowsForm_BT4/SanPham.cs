using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiTapWindowsForm_BT4
{
    internal class SanPham
    {
        public string MaSanPham { get; set; }
        public string TenSanPham { get; set; }
        public string LoaiSanPham { get; set; }
        public DateTime NgaySanXuat { get; set; }
        public SanPham()
        {
        }

        public int NamHetHan()
        {
            return NgaySanXuat.Year + 3;
        }

        // Hàm hiển thị thông tin
        public string HienThi()
        {
            return "Mã sản phẩm: " + MaSanPham +
                   "\nTên sản phẩm: " + TenSanPham +
                   "\nLoại sản phẩm: " + LoaiSanPham +
                   "\nNgày sản xuất: " + NgaySanXuat.ToString("dd/MM/yyyy") +
                   "\nNăm hết hạn: " + NamHetHan();
        }
    }
}
