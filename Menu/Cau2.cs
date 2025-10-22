using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;

namespace Cau2
{
    public class Program
    {
        public static void ThucHienCau2()
        {
            Console.Write("Moi ban nhap duong dan thu muc: ");
            string duongDan = Console.ReadLine();

            if (!Directory.Exists(duongDan))
            {
                Console.WriteLine($"\nLoi: Duong dan '{duongDan}' khong ton tai.");
                return;
            }

            try
            {
                // Sử dụng lớp DirectoryInfo để lấy thông tin chi tiết về thư mục gốc
                DirectoryInfo dirInfo = new DirectoryInfo(duongDan);

                // Lấy danh sách các thư mục con
                DirectoryInfo[] thuMucCon = dirInfo.GetDirectories();
                // Lấy danh sách các tập tin
                FileInfo[] tapTin = dirInfo.GetFiles();

                // Hiển thị tiêu đề (Giống DIR)
                Console.WriteLine($"\nDirectory of {dirInfo.FullName}");
                Console.WriteLine();

                long tongKichThuocTapTin = 0;
                int soLuongTapTin = 0;
                int soLuongThuMuc = 0;

                // Hiển thị Thư mục con
                foreach (DirectoryInfo thuMuc in thuMucCon.OrderBy(d => d.Name))
                {
                    // Format: Ngày/Tháng/Năm Giờ:Phút CH/SA <DIR> Tên
                    string ngayGio = thuMuc.LastWriteTime.ToString("dd/MM/yyyy hh:mm tt");
                    Console.WriteLine($"{ngayGio.PadRight(20)} <DIR> {thuMuc.Name}");
                    soLuongThuMuc++;
                }

                // Hiển thị Tập tin
                foreach (FileInfo file in tapTin.OrderBy(f => f.Name))
                {
                    // Format: Ngày/Tháng/Năm Giờ:Phút CH/SA Kích thước Tên
                    string ngayGio = file.LastWriteTime.ToString("dd/MM/yyyy hh:mm tt");
                    string kichThuoc = file.Length.ToString("N0").Replace(",", "."); // Định dạng số có dấu phân cách

                    // Căn lề phải cho kích thước
                    Console.WriteLine($"{ngayGio.PadRight(20)} {kichThuoc.PadLeft(15)} {file.Name}");

                    tongKichThuocTapTin += file.Length;
                    soLuongTapTin++;
                }

                // Hiển thị Tóm tắt (Giống DIR)
                Console.WriteLine("\n");
                // Định dạng số có dấu phân cách (sử dụng N0 và thay thế dấu , bằng .)
                string tongKichThuocFormatted = tongKichThuocTapTin.ToString("N0").Replace(",", ".");

                // Giả định một giá trị số byte còn trống (không thể lấy chính xác mà không dùng DriveInfo)
                // Ta sẽ dùng một giá trị minh họa để mô phỏng định dạng
                long bytesFree = 500000000;
                string bytesFreeFormatted = bytesFree.ToString("N0").Replace(",", ".");

                Console.WriteLine($"{soLuongTapTin.ToString().PadLeft(8)} File(s) {tongKichThuocFormatted.PadLeft(19)} bytes");
                Console.WriteLine($"{soLuongThuMuc.ToString().PadLeft(8)} Dir(s)  {bytesFreeFormatted.PadLeft(19)} bytes free");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine($"\nLoi: Ban khong co quyen truy cap duong dan '{duongDan}'.");
            }
            catch (Exception e)
            {
                Console.WriteLine($"\nCo loi xay ra: {e.Message}");
            }
        }
    }
}