using batDongSan;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace chungCu
{
    public class ChungCu : BatDongSan
    {
        public int Tang { get; set; }

        public ChungCu(string diaDiem, long giaBan, double dienTich, int tang)
            : base(diaDiem, giaBan, dienTich)
        {
            Tang = tang;
        }

        public ChungCu() : base() { }

        public override void Nhap()
        {
            Console.WriteLine("\n--- Nhap Thong Tin Chung Cu ---");
            base.Nhap();

            Console.Write("Nhap Tang Xay Dung: ");
            Tang = int.Parse(Console.ReadLine());
        }

        public override void Xuat()
        {
            Console.WriteLine($"[Chung Cu] Dia Diem: {DiaDiem}, Gia Ban: {GiaBan:N0} VND, Dien Tich: {DienTich} m2, Tang: {Tang}");
        }
    }
}
