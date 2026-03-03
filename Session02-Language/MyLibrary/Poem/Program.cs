using Poem.XuanQuynh; // import bên Java
using System;

namespace Poem
{
    internal class Program
    {

        static void Main(string[] args)
        {
            //PrintTuAp();
            //UsVerbatim();
            Song.PrintSongCode();
        }
        //Có câu: static chơi với static
        static void UsVerbatim()
        {
            //ứng dụng của verbatim
            //1. Dùng trong các đường dẫn tên tập tinh khi có các kí tự đặc biệt liên quan đến /
            //giúp cho tự nhiên như bản gốc
            //2. Đôi khi varbatim còn dùng trong chuỗi URL, connection string - chuỗi kết nối CSDL có thông tin server \ hay /
            //3. Verbatim có thể dùng kết hợp luôn với $ interpolation
            string path = @"D:\Csharp\news";
            string path2 = @"E:\";
            Console.WriteLine($@"Path: {path} \n ");
        }
        static void PrintTuAp()
        {
            int year = 2024; //Khai báo biến cú pháp camel Cause Notation - cú pháp con lạc đà
            int month = 5;
            // VD: salary, basicSalary
            Console.WriteLine("Year:" + year + "/ 5"); // ghép chuỗi stylen truyền thống - string concatenated dùng dấu +
            Console.WriteLine("Year: {0} / {1}", year, month); //place-holder - điền vào chổ trống
                                                               //%d bên nnlt C
                                                               //nếu in nhiều biến {0} {1} {2}, các biến cách nhau bằng dấu phẩy
            Console.WriteLine($"Year: {year} / {month}"); //interpolation - nội suy giá trị biến trong chuỗi
            //Console.WriteLine("Từ ấy trong tôi bừng nắng hạ");
            //Console.WriteLine("Mặt trời chân lý chói qua tim");
            //Console.WriteLine("Hồn tôi là một vừa hoa lá");
            //Console.WriteLine("Rất rộn hương và rộn tiếng chim");

            Console.WriteLine(@"TỪ ẤY
Từ ấy trong tôi bừng nắng hạ
Mặt trời chân lý chói qua tim
Hồn tôi là một vừa hoa lá
Rất rộn hương và rộn tiếng chim"); //@sẽ biến chuỗi thành chuỗi nguyên bản raw string -0 có kí tự gì bên trong sẽ in y chan lúc edit
                                   // Có \n thì \n luon => phế võ công
                                   //có sao in vậy
                                   //kĩ thuaath chuỗi kiểu này gọi là Verbatim - bên JAVA có y chan


        }
    }
}