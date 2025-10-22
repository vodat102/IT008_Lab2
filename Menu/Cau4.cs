using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cau4
{
    public class PhanSo : IComparable<PhanSo> //trien khai giao dien de thuc hien sap xep
    {
        private int tuSo;
        private int mauSo;
        public PhanSo(int tuSo, int mauSo)
        {
            this.tuSo = tuSo;
            this.mauSo = mauSo;
            RutGonPhanSo();
        }

        public override string ToString()
        {
            if (tuSo == 0)
            {
                return "0";
            }
            else if (mauSo == 1)
            {
                return tuSo.ToString();
            }
            else
            {
                return $"{tuSo}/{mauSo}";
            }
        }

        public static PhanSo Nhap()
        {
            int tu;
            int mau;

            Console.Write("Nhap tu so: ");
            string tuString = Console.ReadLine();
            while (!int.TryParse(tuString, out tu))
            {
                Console.Write("Gia tri khong hop le. Vui long nhap lai tu so: ");
                tuString = Console.ReadLine();
            }

            Console.Write("Nhap mau so: ");
            string mauString = Console.ReadLine();
            while (!int.TryParse(mauString, out mau) || mau == 0)
            {
                Console.Write("Gia tri khong hop le. Vui long nhap lai mau so (khac 0): ");
                mauString = Console.ReadLine();
            }
            return new PhanSo(tu, mau);
        }

        public static int UCLN(int a, int b)
        {
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }

        public void RutGonPhanSo()
        {
            int ucln = UCLN(Math.Abs(this.tuSo), Math.Abs(this.mauSo));
            this.tuSo /= ucln;
            this.mauSo /= ucln;
            if (this.mauSo < 0)
            {
                this.tuSo = -this.tuSo;
                this.mauSo = -this.mauSo;
            }
        }
        public static PhanSo operator +(PhanSo p1, PhanSo p2)
        {
            int newTuSo = p1.tuSo * p2.mauSo + p2.tuSo * p1.mauSo;
            int newMauSo = p1.mauSo * p2.mauSo;
            return new PhanSo(newTuSo, newMauSo);
        }
        public static PhanSo operator -(PhanSo p1, PhanSo p2)
        {
            int newTuSo = p1.tuSo * p2.mauSo - p2.tuSo * p1.mauSo;
            int newMauSo = p1.mauSo * p2.mauSo;
            return new PhanSo(newTuSo, newMauSo);
        }
        public static PhanSo operator *(PhanSo p1, PhanSo p2)
        {
            int newTuSo = p1.tuSo * p2.tuSo;
            int newMauSo = p1.mauSo * p2.mauSo;
            return new PhanSo(newTuSo, newMauSo);
        }
        public static PhanSo operator /(PhanSo p1, PhanSo p2)
        {
            if (p2.tuSo == 0)
            {
                throw new DivideByZeroException("Khong the chia cho phan so co tu so bang 0.");
            }
            int newTuSo = p1.tuSo * p2.mauSo;
            int newMauSo = p1.mauSo * p2.tuSo;
            return new PhanSo(newTuSo, newMauSo);
        }
        public int CompareTo(PhanSo other)
        {
            if (other == null)
            {
                return 1;
            }
            long giaTri1 = (long)this.tuSo * other.mauSo;
            long giaTri2 = (long)other.tuSo * this.mauSo;

            // CompareTo của long sẽ trả về:
            //  Một số âm nếu giaTri1 < giaTri2
            //  0 nếu giaTri1 == giaTri2
            //  Một số dương nếu giaTri1 > giaTri2
            return giaTri1.CompareTo(giaTri2);
        }

    }
    public class Program
    {
        public static void ThucHienCau4()
        {
            //thuc hien cac phep tinh toan co ban giua hai phan so
            PhanSo a, b;
            Console.WriteLine("Nhap phan so thu nhat:");
            a = PhanSo.Nhap();
            Console.WriteLine("Nhap phan so thu hai:");
            b = PhanSo.Nhap();
            Console.WriteLine($"Phep cong: {a} + {b} = {a + b}");
            Console.WriteLine($"Phep tru: {a} - {b} = {a - b}");
            Console.WriteLine($"Phep nhan: {a} * {b} = {a * b}");
            try
            {
                Console.WriteLine($"Phep chia: {a} / {b} = {a / b}");
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine(ex.Message);
            }
            //thuc hien nhap danh sach phan so, sap xep tang dan va tim phan so lon nhat
            List<PhanSo> danhSachPhanSo = new List<PhanSo>();
            Console.Write("Nhap so luong phan so can nhap: ");
            int n; string nString = Console.ReadLine();
            while(!int.TryParse(nString, out n) || n <= 0)
            {
                Console.Write("Gia tri khong hop le. Vui long nhap lai so luong phan so: ");
                nString = Console.ReadLine();
            }
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"Nhap phan so thu {i + 1}:");
                PhanSo ps = PhanSo.Nhap();
                danhSachPhanSo.Add(ps);
            }
            Console.Write("Danh sach phan so vua nhap:");
            for (int i = 0; i < danhSachPhanSo.Count; i++)
            {
                Console.Write(danhSachPhanSo[i] + " ");
            }
            Console.Write("\nDanh sach phan so sau khi sap xep tang dan:");
            danhSachPhanSo.Sort();
            for (int i = 0; i < danhSachPhanSo.Count; i++)
            {
                Console.Write(danhSachPhanSo[i] + " ");
            }
            PhanSo maxPhanSo = danhSachPhanSo[danhSachPhanSo.Count - 1];
            Console.WriteLine($"\nPhan so lon nhat trong danh sach la: {maxPhanSo}");
        }
    }

}
