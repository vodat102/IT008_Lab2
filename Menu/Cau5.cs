
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using batDongSan;
using khuDat;
using nhaPho;
using chungCu;
namespace Cau5
{

    public class Program
    {
        public static List<BatDongSan> DanhSachBDS = new List<BatDongSan>();
       
        public static void ThucHienCau5()
        {
            
            //Nhap danh sach
            int n;
            string nString;
            Console.Write("Nhap so luong bat dong san can quan ly: ");
            nString = Console.ReadLine();
            while (!int.TryParse(nString, out n) || n <= 0)
            {
                Console.Write("Gia tri khong hop le. Vui long nhap lai so luong bat dong san: ");
                nString = Console.ReadLine();
            }
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\n--- Nhap thong tin bat dong san thu {i + 1} ---");
                Console.Write("Chon loai bat dong san (1 = Nha Pho, 2 = Chung Cu, 3 = Khu Dat): ");
                string loaiString = Console.ReadLine();
                int loai;
                while (!int.TryParse(loaiString, out loai) || loai < 1 || loai > 3)
                {
                    Console.Write("Gia tri khong hop le. Vui long chon lai loai bat dong san (1 - Nha Pho, 2 - Chung Cu, 3 - Khu Dat): ");
                    loaiString = Console.ReadLine();
                }
                BatDongSan bds;
                switch (loai)
                {
                    case 1:
                        bds = new NhaPho();
                        break;
                    case 2:
                        bds = new ChungCu();
                        break;
                    case 3:
                        bds = new KhuDat();
                        break;
                    default:
                        throw new Exception("Loai bat dong san khong hop le.");
                }
                bds.Nhap();
                DanhSachBDS.Add(bds);
            }
            //Xuat danh sach
            Console.WriteLine("\n--- Danh Sach Bat Dong San ---");
            foreach (var bds in DanhSachBDS)
            {
                bds.Xuat();
            }
            //thuc hien xuat tong gia ban

            // Sử dụng LINQ để tính tổng
            double tongGiaBan = DanhSachBDS.Sum(bds => bds.GiaBan);
            Console.WriteLine($"\n--- TONG GIA BAN CHO 3 LOAI ---");
            Console.WriteLine($"Tong gia ban cua cong ty Dai Phu: {tongGiaBan:N0} VND");
            Console.WriteLine("------------------------------------------");
            //thuc hien xuat cac khu dat co S >100, Nha pho co S > 60 and namXayDung >= 2019
            var ketQuaLoc = DanhSachBDS.Where(bds =>
            {
                if (bds is KhuDat khuDat)
                {
                    return khuDat.DienTich > 100;
                }
                else if (bds is NhaPho nhaPho)
                {
                    return nhaPho.DienTich > 60 && nhaPho.NamXayDung >= 2019;
                }
                return false; // Loại bỏ Chung cư khỏi kết quả này
            }).ToList();

            Console.WriteLine($"\n--- YC4: DANH SACH KHU DAT/NHA PHO PHU HOP ---");
            if (ketQuaLoc.Any())
            {
                foreach (var item in ketQuaLoc)
                {
                    item.Xuat();
                }
            }
            else
            {
                Console.WriteLine("Khong co bat ki bat dong san nao phu hop dieu kien.");
            }
            Console.WriteLine("------------------------------------------");
            //thuc hien tim kiem thong tin theo tu khoa nhap vao
            Console.Write("Nhap Cac thong tin can tim kiem(dia diem, gia, dien tich):" );
            string diaDiemTim;
            double giaTim;
            double dienTichTim;
            Console.Write("Nhap dia diem can tim: "); diaDiemTim = Console.ReadLine();
            Console.Write("\nNhap gia can tim: ");
            string giaTimString = Console.ReadLine();
            while(!double.TryParse(giaTimString, out giaTim) || giaTim < 0)
            {
                Console.Write("Gia tri khong hop le. Vui long nhap lai gia can tim: ");
                giaTimString = Console.ReadLine();
            }
            Console.Write("\nNhap dien tich can tim: ");
            string dienTichTimString = Console.ReadLine();
            while(!double.TryParse(dienTichTimString, out dienTichTim) || dienTichTim <= 0)
            {
                Console.Write("Gia tri khong hop le. Vui long nhap lai dien tich can tim: ");
                dienTichTimString = Console.ReadLine();
            }
            var ketQuaTimKiem = DanhSachBDS.Where(bds =>
            {
                // Chỉ tìm kiếm Nhà Phố Or Chung Cư
                if (!(bds is NhaPho || bds is ChungCu))
                {
                    return false;
                }

                // 1. Địa điểm chứa chuỗi tìm kiếm (không phân biệt hoa thường)
                bool checkDiaDiem = bds.DiaDiem.ToLower().Contains(diaDiemTim.ToLower());

                // 2. Giá <= giá tìm kiếm
                bool checkGia = bds.GiaBan <= giaTim;

                // 3. Diện tích >= diện tích cần tìm kiếm
                bool checkDienTich = bds.DienTich >= dienTichTim;

                return checkDiaDiem && checkGia && checkDienTich;
            }).ToList();

            if (ketQuaTimKiem.Any())
            {
                foreach (var item in ketQuaTimKiem)
                {
                    item.Xuat();
                }
            }
            else
            {
                Console.WriteLine("Khong tim thay nha pho hoac chung cu nao phu hop.");
            }
       

        }
    
    }
}
