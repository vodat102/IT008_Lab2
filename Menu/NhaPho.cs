using batDongSan;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nhaPho
{
    public class NhaPho : BatDongSan
    {
        public int NamXayDung { get; set; }
        public int SoTang { get; set; }
        public NhaPho(string diaDiem, long giaBan, double dienTich, int namXayDung, int soTang)
            : base(diaDiem, giaBan, dienTich)
        {
            NamXayDung = namXayDung;
            SoTang = soTang;
        }

        public NhaPho() : base() { }

        public override void Nhap()
        {
            Console.WriteLine("\n--- Nhap Thong Tin Nha Pho ---");
            base.Nhap();

            Console.Write("Nhap Nam Xay Dung: ");
            NamXayDung = int.Parse(Console.ReadLine());

            Console.Write("Nhap So Tang: ");
            SoTang = int.Parse(Console.ReadLine());
        }

        public override void Xuat()
        {
            Console.WriteLine($"[Nha Pho] Dia Diem: {DiaDiem}, Gia Ban: {GiaBan:N0} VND, Dien Tich: {DienTich} m2, Nam XD: {NamXayDung}, So Tang: {SoTang}");
        }
    }
}
