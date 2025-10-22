using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using batDongSan;
namespace khuDat
{
    public class KhuDat : BatDongSan
    {
        // Khu Dat không có thêm thuộc tính riêng
        public KhuDat(string diaDiem, long giaBan, double dienTich)
            : base(diaDiem, giaBan, dienTich) { }

        public KhuDat() : base() { }

        public override void Nhap()
        {
            Console.WriteLine("\n--- Nhap Thong Tin Khu Dat ---");
            base.Nhap();
        }

        public override void Xuat()
        {
            Console.WriteLine($"[Khu Dat] Dia Diem: {DiaDiem}, Gia Ban: {GiaBan:N0} VND, Dien Tich: {DienTich} m2");
        }
    }
}
