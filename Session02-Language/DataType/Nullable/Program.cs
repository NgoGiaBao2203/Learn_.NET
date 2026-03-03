using System.Net.Http.Headers;
using System.Security.Cryptography;

namespace Nullable
{

    //Trong Khuôn Viên Namespace Bạn Có Thể Tạo Nhiều
    //CLASS
    //INTERFACE
    //DELEGATE (bẢN CHẤT LÀ 1 CLASS, CLASS RẤT ĐẶC BIỆT, ĐẶT BIỆT HƠN INTERFACE)

    //CÁC CLASS/INTERFACE, CÓ THỂ TẠO RIÊNG LẺ, TẠO FILE RIÊNG LẺ NHƯNG KHAI BÁO CÙNG
    //NAMESPACE LÀ ĐẠI GIA ĐÌNH
    //MỖI ĐỨA CON LÀ 1 CLASS
    //SỐNG CHUNG NHƯ BÀI NÀY
    //HOẶC SỐNG RIÊNG MỖI ĐỨA 1 CĂN NHÀ, 1 CLASS RIÊNG LẺ

    internal class Student
    {
        //QUAY TẮCTÊN FIELD: danh từ + con Lạc Đà + từ đầu tiên chữ thường kèm shift Gạch shift - dấu cách - underscore
        private string _id;   //biến khai báo trong class
        private string _name; //thì đc gọi là: field, attribute
        private int _yob;     //instance variable (nếu ko có chữ static đi kèm)
        public double _gpa;  //class level variable (nếu có chữ static đi kèm)
                              //hàm (gọi là method) là đoạn code đc đặt tên, xử lí các biến
                              //HÀM + FIELD ĐC GỌI CHUNG LÀ MEMBERS OF A CLASS 
                              //THÀNH PHẦN, THÀNH VIÊN CỦA CLASS
                              //BIẾN KHAI BÁO Ở THAM SỐ HÀM (CÓ THỂ XÀI THÊM)
                              //IN OUT REF) VÀ KHAI BÁO TRONG HÀM => GỌI CHUNG LÀ 
                              //LOCAL VARIABLE - BIẾN CỤC BỘ
        //constructor + methd xử lí các biến/field ở trên
        public Student(string id, string name, int yob, double gap)
        {          //biến local theo cú pháp con Lạc Đà
           _id = id;
           _name = name;
           _yob = yob;
           this._gpa = gap; //dưa thừa, ko có nhầm lẫn info bên ngoài và cái tui cá nhân bên trong
        }

        //show profile
        public void ShowProfile()
        {
            Console.WriteLine($"{_id} | {_name} | {_yob} | {_gpa}");
        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            //CreateAStudentObject();
            //PlayWithNullV1();
            //PlayWithNullV2();
            //PlayWithNullV3();
            //PlayWithNullV4();
            //PlayWithNullV5();
            //PlayWithNullV6();
        }

        //NULLABLE - EM CÓ KHẢ NĂNG MANG GIÁ TRỊ NULL
        //VỚI BIẾN OBJECT, MỌI BIẾN OBJECT 1 CÁCH TỰ NHIÊN ĐÃ ĐC QUYỀN LƯU NULL
        //VỚI Ý NGHĨA, BIẾN CHƯA ĐỀ CẬP ĐẾN 1 OBJECT CỤ THỂ, TỪ TỪ SẼ CÓ OBJECT CỤ THỂ!!!
        //BIẾN OBJECT - NULL; CHUYỆN BÌNH THƯỜNG, SAU ĐÓ CÓ THỂ TRỎ VÙNG NEW ()...NÀO ĐÓ

        //CUỘC CHƠI PỨC TẠP HƠN 1 CHÚC KHI TA CHƠI VỚI CSDL
        //

        static void PlayWithNullV6()
        {
            //HỌC THÊM VỀ TOÁN TỬ 3 NGÔI ? MÀ BÊN C, JAVA CX CÓ 
            //PHÍA SAU CHÍNH LÀ FILE ELSE LUÔN

            //dựa vào năm sinh thì in ra message: GEN Z, TOO OLD
            int yob = 2004;
            string msg;
            if (yob > 200)
                msg = "GEN Z";
            else
                msg = "TOO OLD";

            msg = yob > 200 ? "GEN z" : "TOO OLD";
            Console.WriteLine(msg);

            Student s1 = new Student("SE11", "Thu", 2004, 8.6);
            Student s2 = s1 != null ? s1 : new Student("SE1", "Bao", 2005, 8.6);
            s2.ShowProfile();

            //CONDITIONAL TERNANRY OPERATOR - CHUYỆN TÌNH 3 NGÔI
            //? ÁP DỤNG CHO CẢ BIẾN OBJECT VÀ BIẾN PRIMITIVE - VALUE - TYPE

        }
        static void PlayWithNullV5()
        {
            Student s1 = null;

            Student s2 = s1 ?? new Student("SE1", "Bao", 2005, 8.6);
            s2.ShowProfile();

            s1 = new Student("SE9", "Chin", 2009, 9.9);
            Student s3 = s1 ?? new Student("SE3", "Ba", 2003, 9.3);
            s3.ShowProfile();

            if (s1 != null)
                s3 = s1;
            else
                s3 = new Student("SE3", "Ba", 2003, 9.3);

            //??: ĐC GỌI LÀ TOÁN TỬ KÉT HỢP, KẾT NỐI - COALESING OPERATOR
            //KIỂM TRA BIẾN OBJECT CÓ NULL KO BÁN MÌNH, ĐEM MÌNH ĐI GÁN 
            //THAY VÌ ĐI GỌI HÀM NHƯ ? NULL CONDITIONAL OPERATOR 

        }
        static void PlayWithNullV4()
        {
            //GÁN GIÁ TRỊ DEFAULT NÀO ĐÓ CHO BIẾT OBJECT
            Student s1 = null;
            Student s2 = s1; //s2 cx là null ngay từ đàu, cùng trỏ đáy ram như s1
            s2?.ShowProfile();

            s2 = s1 ?? new Student("Se2", "Thu", 2004, 9.2);
            Console.WriteLine("s2 first: ");
            s2.ShowProfile();

            if (s1 != null)
                s2 = s1;  //check 1 biến object có null ko, ko null, gán biến
            else
                s2 = new Student("Se3", "Ngoc", 2012, 9.0);
            //đảm bảo biến s2 luôn trỏ object tử tế, ko trỏ null
            Console.WriteLine("s2 later: ");
            s2.ShowProfile();

        }

        static void PlayWithNullV3()
        {
            //GÁN CÁC BIẾN OBJECT CHO NHAU
            int a = 10;
            int b = a; //vùng ram b giá trị y chang vùng a, nhưng là 2 vùng ram riêng biệt, đổi thì không ảnh hưởng bên kia 
            Console.WriteLine("b = " + b);
            b = 2004;
            Console.WriteLine("a = " + a);
            Console.WriteLine("b = " + b);

            Student s3 = new Student("SE1", "Bao", 2005, 8.6);
            Student s4 = s3;    //hai biến trỏ 1 nàng, 2 biến object trỏ chung 1 vùng ram đã new với full into
            Console.WriteLine("Check if s4 points to the same s3 points to...");
            s4.ShowProfile();

            //chứng minh trỏ chung tọa độ
            s4._gpa = 999;
            s4.ShowProfile(); //999

            //NẾU CHUYỀN BIẾN OBJECT QUA THAM SỐ HÀM F(Student s)
            //KHI GỌI F(s3) F(s4) THÌ s, s3, s4 TRỎ CÙNG 1 CHỔ NEW
            //void F(Student s)
            //{
            //  s. cái gì đó thì sẽ thay đổi s3, s4 ở ngoài. Mặc nhiên biến
            //} //object là truyền tham chiếu mà ko cần REF, OUT đã học!!!

            Console.WriteLine("Check profile after assigning to s3, s4");
            //S3 VÀ S4 ĐANG TRỎ VÙNG NEW 999 ĐÓA HỒNG, AN, 2004
            s3 = null; // hỏi s3 và s4 có info gì
            s3?.ShowProfile(); //null conditional operator
            s4.ShowProfile();
        }
        static void PlayWithNullV2()
        {
            Student s2 = null; //runtime nay
            //s2.ShowProfile();
            if (s2 == null) //!= null / is not null
                Console.WriteLine("s2 points to null. Please creating an object before using it");
           else
                s2.ShowProfile();

            //kĩ thuật mới của C#
            Console.WriteLine("The new way to check null a variable before using it");
            s2?.ShowProfile();
            //câu lệnh ? đi kèm tên biến object giúp kiểm tra xem biến có null ko, nếu ko null, tức là biến đã trỏ vùng new, thì cứ tự nhiên 
            //gọi hàm ko sợ bị báo lỗi runtime referene. Thực ra là lệnh gộp của if else ở trên!!!
            //? ĐI KÈM LỜI GỌI HÀM CẢU OBJECT, GỘP KIỂM TRA NULL TRƯỚC KHI GỌI HÀM
            //? ĐC GỌI LÀ: NULL CONDITIONAL OPERATOR - TOÁN TỬ KIỂM TRA NULL CỦA OBJECT
            //THAY VÌ DÙNG IS NULL == NULL TA CÓ THỂ DÙNG? KHI GỌI HÀM CỦA OBJECT
        }

        static void PlayWithNullV1()
        {
            Student s1;    //XIN RAM
            //s1.ShowProfile(); //BIẾN MỚI KHAI BÁO, THÌ CHỈ LÀ XIN RAM, CHỨ CHƯA CÓ VALUE, NÓI THẲNG VALUE CỦA APP TRƯỚC ĐÓ ĐỂ LẠI LẠI
            //JAVA VÀ C#: KHIA BÁO BIÉNE XONG, PHẢI GÁN GIÁ TRỊ NÀO ĐÓ MỚI ĐC DUNGG BIẾN
            //C: THOẢI MÁI, XIN XONG DÙNG LUÔN KO GÁN GIÁ TRỊ, SAI RÁNG CHỊU 

            //Student s2 = null; //CÓ XIN RAM, GÁN LUN GIÁ TRỊ CHO VÙNG RAM, VÙNG RAM CÓ ĐC DỌN DẸP RỒI, LÚC NÀY BIẾN LƯU TOẠN ĐỘ CỦA TẦNG TRỆT - TRỎ TẦNG 0 CỦA CAO ỐC RAM, TOÀN SỐ 0
            //s2.ShowProfile();
            //LỖI LÚC RUNTIME: S2 = NULL NHĨA LÀ BIẾN S2 TRỎ ĐÁY RAM, BYTE NULL
           //Ở ĐÂY KHÔNG CÓ CODE CỦA HÀM SHOWPROFILE(), SẼ BỊ BÁO LỖI THAM CHIẾU LỘN CHỖ KO CÓ CODE
           //khái niệm null đưa ra để giải quyết nhiều chuyện, chiệu phổ biến nhất là: DÙNG CHO HÀM SEARCH 1 OBJECT(Đối tượng), 1 STUDENT
           //NẾU TÌM THẤY THÌ TRẢ VỀ OBJECT/SV NÀO ĐÓ
           //NẾU KO TÌM THẤY THÌ TRẢ VỀ NULL, ĐỂ NÓI RẰNG KO CÓ OBJECT THỎA
           //TROT NULL LÀ TRỎ VÙNG KO THẤY, KO CÓ, RÁNG IN THONG TIN BÁO LỖI!!!
        }
        static void CreateAStudentObject()
        {
            //tạo tử tế, vì sẽ còn tình huống bất thường
            Student        s3    =   new Student("SE1", "Bao", 2005, 8.6);
            //data type   biến       value/object/vùng ram to
            //int          yob   =   2005;
            //cho x là số nguyên mang giá trị 2005;
            //    x         int               2005;
            s3.ShowProfile();
        }
    }
}

