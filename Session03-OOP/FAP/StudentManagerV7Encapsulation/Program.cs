using StudentManagerV7Encapsulation.Entities;

namespace StudentManagerV7Encapsulation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // PlayWithGetSet();
            PlayWithGetSetWithOutEncapsulation();
            
        }

        static void PlayWithGetSetWithOutEncapsulation()
        {
            Student s1 = new Student();

            //Get()
            Console.WriteLine("GET Id = " + s1.Id);
            Console.WriteLine("GET Yob = " + s1.Yob);

            //Set()
            s1.Yob = 2004; //THAY ĐỔI VALUE
            Console.WriteLine("GET Id = " + s1.Id);
            Console.WriteLine("GET Yob = " + s1.Yob);
        }

        //KHẢO SÁT GET - LẤY THÔNG TIN CỦA 1 BIẾN | SET - THAY ĐỔI THÔNG TIN CỦA 1 BIẾN
        //THỰC RA KHI KHAI BÁO 1 BIẾN, LÀ ĐÃ CHƠI TRÒ GET(), SET() TRỰC TIẾP RỒI

        static void PlayWithGetSet()
        {
            int yob = 2000; //biế local, biến khai báo trong hàm

            //tui muốn lấy giá trị của yob, get đó
            Console.WriteLine("GET yob: " + yob);

            int age = 2024 - yob;
            Console.WriteLine("GET age: " + age);

            //SET - THAY ĐỔI ĐIỀU GÌ ĐÓ
            yob = 2004; //hỏi yob đang lấy again
            Console.WriteLine("GET ypb (again - after setting): " + yob);
        }
        //BIẾN = VALUE XXX NÀO ĐÓ; CHÍNH LÀ SET, TỨC LÀ THAY ĐỔI VALUE CỦA 1 BIẾN; BIẾN ĐCĐỔI VALUE QUA DẤU =
    }
}

//CHỐT HẠN: TÊN BIẾN LÀ ĐẠI DIỆN CHO VALUE NÀO ĐÓ
//          LẤY TÊN BIẾN THÌ LÀ TA CÓ ĐC VALUE; TÊN BIẾN THAM GIA BIỂU THỨC
//          CHÍNH LKAF GET VALUE CỦA BIẾN
//1. TÊN BIẾN CHÍNH LÀ VALUE - CHÍNH LÀ GET - TỨC LA LẤY GIÁ TRỊ
//2. TÊN BIẾN = VALUE; - CHÍNH LÀ SET - TỨC LÀ THAY ĐỔI GIÁ TRỊ CỦA BIẾN

//TÊN BIẾN ĐÃ MANG THEO 2 Ý NGHĨA GET SET TÙY CÁCH DÙNG
//  TÊN ĐỨNG MÌNH ÊN - GET()
//  TÊN = VALUE      - SET()
