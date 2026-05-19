using System;

class Program{
    // Mảng lưu trữ dữ liệu tạm: Tối đa 10 file
    static string[] fileNames = new string[10];
    static string[] fileExtensions = new string[10];
    static int fileCount = 0;

    // Danh sách định dạng hệ thống hỗ trợ
    static readonly string[] validExtensions = { ".mp4", ".avi", ".mp3", ".wav" };

    // Hàm kiểm tra xem định dạng có thuộc danh sách hỗ trợ hay không
    public static bool CheckValidExtension(string ext)
    {
        foreach (string validExt in validExtensions)
        {
            if (validExt.Equals(ext, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }
        return false;
    }

    // Hàm tính toán dung lượng dự kiến sau khi nén (giảm ngẫu nhiên 10% - 40%)
    public static double EstimateSize(double currentSize)
    {
        Random rand = new Random();
        double reductionPercentage = rand.Next(10, 41) / 100.0;
        return currentSize * (1.0 - reductionPercentage);
    }

    // Hàm in ra danh sách các file đang có trong mảng
    public static void ShowFiles(string[] names, string[] exts, int count)
    {
        Console.WriteLine("=== DANH SÁCH FILE TRONG HỆ THỐNG ===");
        if (count == 0)
        {
            Console.WriteLine("Hệ thống hiện chưa có file nào.");
            return;
        }

        for (int i = 0; i < count; i++)
        {
            Console.WriteLine($"{i + 1}. Tên file: {names[i]} | Định dạng: {exts[i]}");
        }
    }

    public static void Main(String[] args)
    {
        while(true)
        {
            Console.Clear();

            Console.WriteLine("=== HỆ THỐNG QUẢN LÝ FILE MEDIA ===");
            Console.WriteLine("1. Thêm file vào hàng đợi");
            Console.WriteLine("2. Xem danh sách hàng đợi");
            Console.WriteLine("3. Bắt đầu xử lý (Nén & chuyển đổi)");
            Console.WriteLine("4. Thoát chương trình chọn chức năng (1-4): ");

            string chon = Console.ReadLine();

            switch(chon)
            {
                case "1": 
                    Console.WriteLine("bạn chọn 1");
                    break;
                case "2":
                    Console.WriteLine("bạn chọn 2");
                    break;
                case "3":
                    Console.WriteLine("bạn chọn 3");
                    break;
                case "4":
                    Console.WriteLine("bạn chọn 4");
                    break;
                default:
                    Console.WriteLine("bạn chọn sai");
                    break;
            }

            Console.WriteLine("Nhấn phím bất kỳ để tiếp tục");
            Console.ReadKey();
        }
    }
}
