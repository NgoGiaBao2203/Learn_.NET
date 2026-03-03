using ArrayStudent.Entities;
using System.Security.Cryptography;

namespace ArrayStudent
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //PlayWithStudentArrayV1();
            //PlayWithStudentArrayV2();
            //PlayWithStudentArrayV3();
            //PlayWithStudentArrayV4();
            PlayWithStudentArrayV5();
        }


        static void PlayWithStudentArrayV5()
        {
            Student s1 = new Student() { Id = "SE2", Name = "Binh", };
            //LƯU HỒ SƠ CỦA 30 SINH VIÊN LỚP MÌNH
            Student[] arr = new Student[30];
            //       má mì    30 biến SV khác a, b, c, d,......
            //                                [0] [1] [2]
            arr[0] = s1;
            arr[1] = new Student() { Id = "SE3", Name = "Cuong" };
            arr[2] = new Student() { Id = "SE4", Name = "Dung" };
            arr[3] = new Student() { Id = "SE5", Name = "Giang" };
            //BÀI NÀY CÓ 26 BIẾN STUDENT = NULL 
            Console.WriteLine("The student list printed by using for i");
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] is not null)  //if (arr[i] != null)
                    arr[i].ShowProfile(); //tầng chấm 2
            }

            foreach (Student x in arr)
            {
                if (!(x == null)) 
                    x.ShowProfile(); 
            }


        }


        static void PlayWithStudentArrayV4()
        {
            Student s1 = new Student() { Id = "SE2", Name = "Binh", };
            //LƯU HỒ SƠ CỦA 30 SINH VIÊN LỚP MÌNH
            Student[] arr = new Student[30];
            //       má mì    30 biến SV khác a, b, c, d,......
            //                                [0] [1] [2]
            arr[0] = s1;
            arr[1] = new Student() { Id = "SE3", Name = "Cuong" };
            arr[2] = new Student() { Id = "SE4", Name = "Dung" };
            arr[3] = new Student() { Id = "SE5", Name = "Giang" };

            Console.WriteLine("The student list print by using for i");
            //for (int i = 0; i < arr.Length; i++) //CHẾT DO VÙNG BIẾN CÒN LẠI TRỎ NULL, TRỎ NULL .SHOWPROFILE() EXCEPTION
            //{
            //    arr[i].ShowProfile();
            //}
            for (int i = 0; i < 4; i++) 
            {
                arr[i].ShowProfile();
            }

            Console.WriteLine("The student list printed by using for each");
            foreach (Student s in arr)
            {
                s.ShowProfile();
            }
            // FOR EACH LUÔN CHẠY TỪ ĐẦU MẢNG ĐẾN CUỐI MẢNG 
        }

        static void PlayWithStudentArrayV3()
        {
            Student s1 = new Student() { Id = "SE2", Name = "Binh", };
            //LƯU HỒ SƠ CỦA 30 SINH VIÊN LỚP MÌNH
            Student[] arr = new Student[30];
            //       má mì    30 biến SV khác a, b, c, d,......
            //                                [0] [1] [2]
            arr[0] = s1;
            arr[1] = new Student() { Id = "SE3", Name = "Cuong" };
            arr[2] = new Student() { Id = "SE4", Name = "Dung" };
            arr[3] = new Student() { Id = "SE5", Name = "Giang" };

            arr[4] = arr[1];
            arr[4].Id = "SE333";

            arr[0].ShowProfile();
            arr[1].ShowProfile();
            arr[2].ShowProfile();
            arr[3].ShowProfile();
            arr[4].ShowProfile();

            //ARRAY LIST, MẢNG, CHO PHÉP TRỎ TRÙNG, ĐẾM TRÙNG LẠI
            //SET: CẤM TRỎ TRÙNG!!!
        }

        static void PlayWithStudentArrayV2()
        {
            //tạo 1 hồ sơ sv
            Student s1 = new Student();
            s1.Id = "SE1";
            s1.Name = "An"; //ĐANG GỌI HÀM SET (value = "An")

            Student s2 = new Student() { Id = "SE2", Name = "Binh", }; //OBJECT INITIALIZER

            Student[] arr =
                           {
                              new Student() { Id = "SE3"}, //[0] s3
                              new Student() { Id = "SE4"}  //[1] s4
                           };
            Console.WriteLine("The student list");
            arr[0].ShowProfile();
            arr[1].ShowProfile();
        }


        static void PlayWithStudentArrayV1()
        {
            //tạo 1 hồ sơ sv
            Student s1 = new Student();
            s1.Id = "SE1";
            s1.Name = "An"; //ĐANG GỌI HÀM SET (value = "An")

            Student s2 = new Student() { Id = "SE2", Name = "Binh", }; //OBJECT INITIALIZER

            Student[] arr = { s1, s2 };
            //       má mì    [0] [1]  //arr[0] = s1 Student(.....) ở trên
            //                s3   s4
            //arr[0] trỏ cùng = s1 = trỏ cùng SE1 An Ở TRÊN
            Console.WriteLine("1. Check [0] pointing to SE1 | An....");
            arr[0].ShowProfile(); //2 chàng [0] và s1 cùng trỏ SE1 An
            arr[0].Gpa = 8.6;
            Console.WriteLine("2. Check [0] pointing to SE1 | An....");
            arr[0].ShowProfile();
            //arr.Length;
        }
    }
}


//CHỐT HẠ:
//MẢNG OBJECT LÀ MẢNG CẢU CÁC BIẾN OBJECT, LÀ MẢNG CON TRỎ
//2 TẦNG CON TRỎ
//TẦNG 1: TÊN MẢNG - MÁ MÌ - CON TRỎ CAI QUẢN 1 ĐỐNG BIẾN KHÁC, ĐỐNG BIẾN NÀY LÀ BIẾN CON TRỎ STUDENT, LECTURER, DOG, CAT....
//TẦNG 2: TỪNG BIẾN STUDENT, TỪNG BIẾN OBJECT, NHIỀU BIẾN SÁT NHAU
//     [0] [1]
//     CHÚNG ĐANG CHỜ TRỎ VÙNG NEW STUDENT() NEW OBJECT THẬT SỰ
//TỐN 3 TẦNG RAM, 2 TẦNG TRỎ, 1 TẦNG NEW OBJECT CÓ INFO THẬT SỰ CẦN
//MẢNG OBJECT, TÊN MÁ MÌ CHẤM CX XỔ RA LENGTH

//MẢNG PRIMITIVE 2 TẦNG RAM, 1 TẦNG MÁ MÌ, 1 TẦN VALUE THẬT

//MẢNG PRIMITIVE TÊN MÁ MÌ CHẤM XỔ RA LENGTH

//CHỐT HẠ QUAN TRỌNG
//CHƠI VỚI MẢNG, NẾU BIẾT CHƯA ĐẦY VALUE THÌ KO NÊU FOR HẾT
//VÌ FORE HẾT PHÍ, TỐN CÔNG CHECK MÀ KO ĐC IN RA

//CHỈ NÊN FOR ĐẾN SỐ PHẦN TỬ ĐANG CÓ, NẾU CHƯA ĐẦY THÌ KO PHÍ CPU CHECK NULL
//                                    NẾU FOR ĐẦY, CHÍNH LÀ FOR HẾT
//CHƠI VỚI MẢNG TA CẦN THÊM 1 BIẾN COUNT = 0 LÚC KHỞI ĐẦU
//CỨ THÊM 1 VALUE, GÁN 1 VALUE, TA VIẾT [COUNT] = VALUE; //5, 10, 15, NEW STUDENT()
//                                       COUNT++
//                                       COUNT SẼ ĐẾN LÚC == FULL = KÍCH THƯỚC MẢNG

//VIẾT GỘP:                              [COUNT++] = VALUE; //5, 10, 15, NEW STUDENT()

//CHƠI MẢNG CẦN 1 BIẾN PHỤ COUNT ĐỂ FOR CHO ĐÚNG
//MẢNG CÓ 2 HẠ CHẾ:
//                  KÍCH THƯỚC CỐ ĐỊNH
//                  DÙNG COUNT ĐỂ ĐẾN

//>>>>>>>>>>>>>>> NÂNG CẤP MẢNG THÀNH MẢNG CO GIÃN - THÊM VÀO MẢNG THÌ NỞ RA THÊM 1 CHỔ -> MẢNG LUN FULL VÀ NỞ RA THÊM NẾU CẦN
//             >>>> LIST, SET -> COLLECTIOND

