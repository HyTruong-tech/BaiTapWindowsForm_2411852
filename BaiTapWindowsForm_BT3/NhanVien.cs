using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiTapWindowsForm_BT3
{
    internal class NhanVien
    {
        //Các thuộc tính: MaNV, HoTen, NgaySinh, HeSoLuong, HeSoPhuCap.
        public string MaNV { get; set; }
        public string HoTen { get; set; }
        public DateTime NgaySinh { get; set; }
        public float HeSoLuong { get; set; }
        public float HeSoPhuCap { get; set; }

        public NhanVien(string maNV, string hoTen, DateTime ngaySinh, float heSoLuong, float heSoPhuCap)
        {
            MaNV = maNV;
            HoTen = hoTen;
            NgaySinh = ngaySinh;
            HeSoLuong = heSoLuong;
            HeSoPhuCap = heSoPhuCap;
        }

        public float TongLuong(float heSoLuong, float heSoPhuCap)
        {
            float kq = (heSoLuong + heSoPhuCap) * 1150000;
            return kq;
        }
        public string HienThi()
        {
            return string.Format("{0}; {1}; {2}; {3}; {4}",MaNV,HoTen,NgaySinh,HeSoLuong,HeSoPhuCap);
        }
    }
}
