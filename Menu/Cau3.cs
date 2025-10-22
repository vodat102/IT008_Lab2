using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cau3
{
    public class Program
    {
        public static void NhapMaTran(ref List<List<int>> matrix, int r, int c)
        {
            for (int i = 0; i < r; i++)
            {
                matrix.Add(new List<int>());
                for (int j = 0; j < c; j++)
                {
                    Console.Write($"Nhap phan tu [{i}][{j}]: ");
                    string input = Console.ReadLine();
                    int value;
                    while (!int.TryParse(input, out value))
                    {
                        Console.WriteLine("Gia tri khong hop le. Vui long nhap lai: ");
                        input = Console.ReadLine();
                    }
                    matrix[i].Add(value);
                }
            }
        }
        public static void XuatMaTran(List<List<int>> Matrix)
        {
            for (int i = 0; i < Matrix.Count; i++)//Matrix.Count la so dong trong ma tran
            {
                for (int j = 0; j < Matrix[i].Count; j++)//Matrix[i].Count la so cot trong ma tran
                {
                    Console.Write(Matrix[i][j] + " ");
                }
                Console.WriteLine();
            }
        }
        public static void TimViTriPhanTu(List<List<int>> Matrix, int searchValue)
        {
            bool found = false;
            for (int i = 0; i < Matrix.Count; i++)
            {
                for (int j = 0; j < Matrix[i].Count; j++)
                {
                    if (Matrix[i][j] == searchValue)
                    {
                        Console.WriteLine($"Phan tu {searchValue} duoc tim thay tai vi tri [{i}][{j}]");
                        found = true;
                    }
                }
            }
            if (!found)
            {
                Console.WriteLine($"Phan tu {searchValue} khong duoc tim thay trong ma tran.");
            }
        }
        public static bool KiemTraNguyenTo(int n)
        {
            if (n < 2) return false;
            for (int i = 2; i <= Math.Sqrt(n); i++)
            {
                if (n % i == 0) return false;
            }
            return true;
        }
        public static int DemNguyenToTrongDong(List<int> row)
        {
            int count = 0;
            foreach (int num in row)
            {
                if (KiemTraNguyenTo(num))
                {
                    count++;
                }
            }
            return count;
        }
        public static List<int> FindRowsMaxNguyenTo(List<List<int>> Matrix)
        {
            List<int> DanhSach = new List<int>();
            int maxCount = 0;
            for (int i = 0; i < Matrix.Count; i++)
            {
                int currentCount = DemNguyenToTrongDong(Matrix[i]);
                if (currentCount > maxCount)
                {
                    maxCount = currentCount;
                    DanhSach.Clear();
                    DanhSach.Add(i);
                }
                else if (currentCount == maxCount && maxCount != 0)
                {
                    DanhSach.Add(i);
                }
            }
            return DanhSach;
        }

        public static void ThucHienCau3()
        {
            //a.Nhập / xuất ma trận hai chiều các số nguyên 
            int rows, cols;
            Console.Write("Nhap so dong cua ma tran: ");
            string hang, cot;
            hang = Console.ReadLine();
            while (!int.TryParse(hang, out rows) || rows <= 0)
            {
                Console.WriteLine("So dong khong hop le. Vui long nhap lai: ");
                hang = Console.ReadLine();
            }
            Console.Write("Nhap so cot cua ma tran: ");
            cot = Console.ReadLine();
            while (!int.TryParse(cot, out cols) || cols <= 0)
            {
                Console.WriteLine("So cot khong hop le. Vui long nhap lai: ");
                cot = Console.ReadLine();
            }
            List<List<int>> Matrix = new List<List<int>>();
            NhapMaTran(ref Matrix, rows, cols);
            XuatMaTran(Matrix);
            //b. Tìm kiếm một phần tử trong ma trận
            int searchValue;
            Console.Write("Nhap gia tri can tim kiem trong ma tran: ");
            string input = Console.ReadLine();
            while (!int.TryParse(input, out searchValue))
            {
                Console.WriteLine("Gia tri khong phai so nguyen. Vui long nhap lai: ");
                input = Console.ReadLine();
            }

            TimViTriPhanTu(Matrix, searchValue);
            //c. Xuất các phần tử là số nguyên tố
            Console.Write("Cac phan tu nguyen to trong ma tran la: ");
            for (int i = 0; i < Matrix.Count; i++)
            {
                for (int j = 0; j < Matrix[i].Count; j++)
                {
                    if (KiemTraNguyenTo(Matrix[i][j]))
                    {
                        Console.Write(Matrix[i][j] + " ");
                    }
                }
            }
            //d. Cho biết dòng nào có nhiều số nguyên tố nhất
            List<int> rowsWithMaxPrimes = FindRowsMaxNguyenTo(Matrix);
            if (rowsWithMaxPrimes.Count > 0)
            {
                Console.WriteLine("\nDong co nhieu so nguyen to nhat: ");
                foreach (int rowIndex in rowsWithMaxPrimes)
                {
                    Console.WriteLine($"Dong {rowIndex} voi {DemNguyenToTrongDong(Matrix[rowIndex])} so nguyen to.");
                }
            }
            else
            {
                Console.WriteLine("\nKhong co dong nao chua so nguyen to.");
            }
        }
    }
}
