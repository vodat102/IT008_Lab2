using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cau1
{
    public class Program
    {
        static bool KiemTraNamNhuan(int year)
        {
            if (year % 400 == 0 || (year % 4 == 0 && year % 100 != 0))
                return true;
            return false;
        }
        static int SoNgayTrongThang(int month, int year)
        {
            switch (month)
            {
                case 1:
                case 3:
                case 5:
                case 7:
                case 8:
                case 10:
                case 12:
                    return 31;
                case 4:
                case 6:
                case 9:
                case 11:
                    return 30;
                case 2:
                    if (KiemTraNamNhuan(year))
                        return 29;
                    else
                        return 28;
                default:
                    return 0;
            }
        }
        public static void ThucHienCau1()
        {
            string thang, nam;
            Console.Write("Nhap thang: ");
            thang = Console.ReadLine();
            int month;
            while (!int.TryParse(thang, out month) || month < 1 || month > 12)
            {
                Console.WriteLine("Nhap thang khong hop le. Vui long nhap lai: ");
                thang = Console.ReadLine();
            }
            Console.Write("Nhap nam: ");
            nam = Console.ReadLine();
            int year;
            while (!int.TryParse(nam, out year) || year < 0)
            {
                Console.WriteLine("Nhap nam khong hop le. Vui long nhap lai: ");
                nam = Console.ReadLine();
            }
            int days = SoNgayTrongThang(month, year);
            Console.WriteLine("Thang {0} nam {1} co {2} ngay", month, year, days);
            string[,] Lich = new string[6, 7];
            int firstDay = (int)(new DateTime(year, month, 1).DayOfWeek);
            int cnt = 1;// dem so ngay
            for (int i = 0; i < 6; i++)
            {
                for (int j = 0; j < 7; j++)
                {
                    if (i == 0 && j < firstDay)
                    {
                        Lich[i, j] = "   ";
                    }
                    else
                    {
                        if (cnt <= days)
                        {
                            Lich[i, j] = cnt < 10 ? " " + cnt + " " : cnt + " ";
                            cnt++;
                        }
                        else
                        {
                            Lich[i, j] = "   ";
                        }
                    }
                }
            }
            Console.WriteLine("Sun Mon Tue Wed Thu Fri Sat");
            for (int i = 0; i < 6; i++)
            {
                for (int j = 0; j < 7; j++)
                {
                    Console.Write(Lich[i, j] + " ");
                }
                Console.WriteLine();
            }
        }
    }
}
