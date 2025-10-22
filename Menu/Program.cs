using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cau1;
using Cau2;
using Cau3; 
using Cau4;
using Cau5;
namespace menu
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int choice;
            string luaChon;
            Console.Write("Moi ban chon chuong trinh muon thuc hien:");
            luaChon = Console.ReadLine();
            while (!int.TryParse(luaChon, out choice) || choice < 1 || choice > 5)
            {
                Console.WriteLine("Lua chon khong hop le. Vui long nhap lai:");
                luaChon = Console.ReadLine();
            }
            switch (choice)
            {
                case 1:
                    Console.WriteLine("Ban da chon chuong trinh 1");
                    Cau1.Program.ThucHienCau1();
                    break;
                case 2:
                    Console.WriteLine("Ban da chon chuong trinh 2");
                    Cau2.Program.ThucHienCau2();
                    break;
                case 3:
                    Console.WriteLine("Ban da chon chuong trinh 3");
                    Cau3.Program.ThucHienCau3();
                    break;
                case 4:
                    Console.WriteLine("Ban da chon chuong trinh 4");
                    Cau4.Program.ThucHienCau4();
                    break;
                case 5:
                    Console.WriteLine("Ban da chon chuong trinh 5");
                    Cau5.Program.ThucHienCau5();
                    break;
                default:
                    Console.WriteLine("Khong co chuong trinh ban chon");
                    break;
            }

        }
    }
}
