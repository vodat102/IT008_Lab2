using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace batDongSan
{
    public abstract class BatDongSan
    {
        public BatDongSan() { }
        public string DiaDiem { get; set; }
        public double GiaBan { get; set; } 
        public double DienTich { get; set; }
        public BatDongSan(string diaDiem, double giaBan, double dienTich)
        {
            DiaDiem = diaDiem;
            GiaBan = giaBan;
            DienTich = dienTich;
        }
        public virtual void Nhap()
        {
            Console.Write("Nhap Dia Diem: ");
            DiaDiem = Console.ReadLine();

            Console.Write("Nhap Gia Ban (VND): ");
            double giaBan;
            string giaBanString = Console.ReadLine();
            while (!double.TryParse(giaBanString, out giaBan) || giaBan < 0)
            {
                Console.Write("Gia tri khong hop le. Vui long nhap lai Gia Ban (VND): ");
                giaBanString = Console.ReadLine();
            }
            this.GiaBan = giaBan;
            Console.Write("Nhap Dien Tich (m2): ");
            double S;
            string dienTichString = Console.ReadLine();
            while (!double.TryParse(dienTichString, out  S) || S <= 0)
            {
                Console.Write("Gia tri khong hop le. Vui long nhap lai Dien Tich (m2): ");
                dienTichString = Console.ReadLine();
            }
            this.DienTich = S;
        }

        public abstract void Xuat();

    }
}
