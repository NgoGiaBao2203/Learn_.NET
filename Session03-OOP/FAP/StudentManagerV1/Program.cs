using StudentManagerV1.Entities;

namespace StudentManagerV1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //đúc object gọi clone cái khuôn, class, template, fill info vào - nhiều việc cùng lúc: gọi là new gọi phễu constructor kèm value vật liệu mức bút đổ vào
            //giống như đưa hệ số a,b,c cho PT bậc 2
            Student s1 = new Student("SE1", "Bao", 2005, 8.6);
            //data type biến obj            object tốn ram
            //                         public và private gì đó ở object
            Console.WriteLine("Show profile s1:");
            s1.ShowProfile();

            Student s2 = new Student("SE2", "Binh", 2004, 8.7);
            Console.WriteLine("s2 showprofile");
            Console.WriteLine(s2.ToString());
            Console.WriteLine(s2); //gọi thầ tên em ToString()

            //và nếu ko có ToString()thì Java sẽ băm (hash/hasing) vùng new thành dãy hexa
            //C# nó sẽ làm biến nó báo, vùng new này là vùng Student
            //muốn ko bị khó hiểu kết quả, hay mún in toàn bộ info bên trong object đã đổ vào, in toàn bộ info của vùng new bạn nên chủ động tạo hàm ToString() và khi gọi hàm này ko cần .ToStrng(), C# và Java tự gọi giùm
            //khi dùng biến object ở các lệnh kiểu cw(biến-object)

            Student s3 = new("SE3", "Cuong", 2003, 8.7);
            //KO CẦN new Stdent - cú pháp mới do đã có Student ở vế trái rồi.
            Console.WriteLine("s3 show profile");
            s3.ShowProfile();

            var s4 = new Student("SE4", "Dung", 2004, 8.9);
            //TYPE INFERENT - SUY LUẬN KIỂU - CÓ MANH MỐI CHO MÌNH SUY RA VÙNG NEW
            Console.WriteLine("s4 show profile...");
            s4.ShowProfile();

            //var s5 = new Student("Em", 2004, 9.0, "SE5"); //ERROR SAI KIỂU DATA TRUYỀN VÀO HÀM, HÀM YÊU CẦU TUÂN THỦ THỨ TỰ KHAI BÁO VÀ TRUYỀN

            //NHƯNG.....
            var s5 = new Student(name: "Em", yob: 2004, gpa: 9.0, id: "SE5");
            //name argument: dùng tên tham số để đảo thứ tự đầu vào theo ý thích 
            Console.WriteLine("s5 show profil...");
            s5.ShowProfile();

            Student s6 = s5;

            //hai chàng trỏ 1 nàng
            //void F(Student x)
            //{
            //  x thay đổi x.cái gì đó thì nơi gọi ngoài kia bị thay đổi theo
            //}

            //F(s5) x thay đổi vùng ram vì đang trỏ cùng s5,
            //thì s5 bị thay đổi
            //BIẾN OBJECT LÀ TRUYỀN THAM CHIẾU, TRONG HÀM THAY ĐỔI VÙNG NEW NGOÀI HÀM THAY ĐỔI THEO MÀ KO CẦN REF VÀ OUT

            //gọi hàm nhận 1 object, biến object
            Console.WriteLine("check s5 before calling method"); //9.0
            Console.WriteLine(s5);
            PassAStudent(s5);
            Console.WriteLine("check s5 after calling method"); //9.99
            Console.WriteLine(s5);

        }

        //THỬ NGHIỆM VỀ CHUYỀN OBJECT - BẢN CHẤT CHUYỀN ĐỊA CHỈ - THAM CHIẾU - MÀ KO DÙNG REF VÀ OUT
        static void PassAStudent(Student x) //x là biến object
        {                                   //nó sẽ lưu 1 tọa độ new
            x.SetGpa(9.99); //2 chàng trỏ 1 nàng, x và biến đưa vào
                            //cùng trỏ 1 vùng new
                            //x sửa gì vùng new qua X.Set(...)
                            //thì vùng new bên ngoài của biến đưa vào bị sửa luôn
                            //nên: TRUYỀN BIẾN OBJECT QUA HÀM BẢN CHẤT LÀ TRUYỀN THAM CHIẾU MÀ KO CẦN REF VÀ OUT
                            //TRONG HÀM MÀ SỬA, NGOÀI HÀM HỐT ĐỦ
                            //TRONG HÀM ẢNH HƯỞNG BÊN NGOÀI XA XA - CHIẾU RỌI - REFERENCE
        }
    }
}


//CHỐT HẠN: CHIẾN LƯỢC, CÁCH THỨC THIẾT KẾ CLASS
//          bẠN CÓ THỂ LỰA CHỌN NHỮNG CÁCH THỨC SAU ĐỂ THIẾT KẾ CLASS (MEMBER BÊN TRONG CLASS: _FIELD + METHOD/HÀM) TÙY BÀI TOÁN, TÙY MỤC ĐÍCH CỦA CLASS BẠN MUONS DÙNG NÓ Ở ĐÂU
//1. CÁCH 1:
//TẠO CLASS BINHG THƯỜNG: VỚI CÁC BACKING FIELD
//                VỚI CÁC HÀM XỬ LÝ TRÊN BACKINH FIELD TỰ DO
//                THẬM CHÍ KO ÉP, CẦN CÓ HÀM GET() SET
//VÍ DỤ: CLASS SERVICES: TẬP TRUNG VÀO XỬ LÝ DATA TRONG RAM, XỬ LÝ CÁCH NGHIEENMJ VỤ CỦA BÀI TOÁN
//                          (TÍNH KHUYẾN MIỄN, CẬP NHẬT ĐƠN HÀNG, BẮT CÁC BUSINESS RULE: SLOT KHÁM BỆNH KO QUÁ 3 BỆNH NHÂN)
//2. CÁCH 2: tẠO CLASS VỚI CÁC:
//                              _BACKING FIELD
//                              HÀM XỬ LÍ INFO, CÓ THÊM GET() SET()
//3. CÁCH 3: TẠO CLASS VỚI CÁC:
//                              _BACKING FIELD


//NEW VÀ ĐỒNG THỜI FILL DATA VÀO BACKING FIELD QUA HÀM GET() SET()
// BÌNH PHONG/TIẾP TÂN/LỄ TÂN

//var x = new Student() { ...};
//var s = new Student() { Id = "SE1", Name = "AN" };
// KĨ THUẬT: OBJECT INITIALIZER

//KĨ THUẬT PROPERTY (KO CÓ TRONG JAVA JAVA DÙNG HÀNG ĐỘ BÊN NGOÀI LOMBOK) KHIẾN CHO TA THAO TÁC OBJECT TỰ NHIÊN HƠN,