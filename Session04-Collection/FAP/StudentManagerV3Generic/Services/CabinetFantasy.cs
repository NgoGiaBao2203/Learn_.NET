using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagerV3Generic.Services
{
    public class CabinetFantasy<T> //T: type, data type
                                   //SẼ LÀ BẤT KÌ STUDENT, LECTURER, TIGER, CÁC LOẠI DATA TYPE, CLASS KHÁC ĐƯA VÀO
    {
        private T[] _arr; 
        private int _count = 0;

        public CabinetFantasy(int size) => _arr = new T[size];
        //TODO: nếu size <= 0 hoặc size quá lớn, thì xử lí thế nào??

        //CRUD METHOD
        public void AddAnItem(T x) => _arr[_count++] = x; 
        //TODO: kiểm tra full mảng _count == size == _arr.Length

        public void PrintItems()
        {
            if (_count <= 0)
            {
                Console.WriteLine("The cabinet is empty. Nothing to print");
                return;
            }
            Console.WriteLine($"There is/are {_count} item(s) in the cabinet");
            for (int i = 0; i < _count; i++)
            {
                Console.WriteLine(_arr[i]); //gọi thầm tên em Tostring()
            }
        }

    }
}

//BÌNH LUẬN VỀ XÀI MẢNG ARRAY
//MẢNG LÀ 1 KĨ THUẬT KHAI BÁO NHIỀU BIENS CÙNG LÚC, CÙNG KIỂU, CÙNG TÊN, Ở SÁT NHAU
//int[] arr = new int[10] nghĩa là ta có 10 biến inty, 10 phần tử, 10 element
//                        value của mỗi biến từ từ gán hoặc gán luôn...
//Student[] arr = new Student[10] nghĩa là 10 biến đang chờ trỏ vào 10 vùng new Student() {} vì biến object thì phải trỏ vùng new

//*GIÁ TRỊ CỦA XÀI MẢNG
//-BỊ GIỚI HẠN KÍCH THƯỚC, KO NỚI THÊM ĐC SỐ PHẦN TỬ, MUỐN NỚI, THÌ XIN NEW HOÀN TOÀN MẢNG MỚI, NCOPY MẢNG CŨ SANG
//-PHẢI ĐI KÈM BIẾN COUNT, ĐỂ FOR ĐẾN ĐÚNG SỐ PHẦN TỬ ĐÃ ĐC GIÁ TRỊ CON CHỪNG NULL REFERENCCE EXCEPITION
