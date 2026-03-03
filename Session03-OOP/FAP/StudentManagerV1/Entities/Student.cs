using System;
using System.Collections.Generic;
using System.Linq;  //StreamAPI bên Java (Lamda Expresstion)
using System.Text;
using System.Threading.Tasks;

namespace StudentManagerV1.Entities
{
    public class Student
    {
        private string _id; //đặc điểm field, state, biến dd nằm ngoài hàm, nhưng tromng class, của 1 object theo quy tắc: con Lạc Đà, và _ ừ đầu tiên
        private string _name; //_________
        private int _yob;     //_________ //field, backing field
        private double _gpa;  //_________

        //lấy cây bút điền info vào form khi mình new, clone, xin 1 cái form để lưu info, khi mình cần lưu info của 1 sinh viên mới bất kì
        //nói theo cái khuôn đúc, thì nó chính là cái phễu hứng vật liệu đổ vào trong khuôn
        //HÀM CONSTRUCT[OR]
        public Student(string id, string name, int yob, double gpa)
        {
            _id = id;
            _name = name;
            _yob = yob;
            _gpa = gpa;

        }

        //LẬP TRÌNH CLASS/OOP CHÍNH LÀ LẬP TRÌNH CÁC XỬ LÝ TRÊN CÁC BIẾN 1 CÁCH CHUNG NHẤT, LÁT HỒI ĐỎ INFO VÀO SẼ CÓ GIÁ TRỊ CỤ THỂ
        //MAI MỐT MỚI ĐƯA INFO CỤ THỂ VÀO, THÌ CÓ INFO CỤ THỂ TRẢ VỀ SAU XỬ LÍ
        //ĐƯA ID, NAME, YOB, GPA, CÓ CÁI GÌ ĐÓ TRẢ VỀ CỤ THỂ: TUỔI  = 2004 - YPB
        //                                                          = CURRENT - YOB
        //CÁC HÀM XỬ LÍ INFO RA VÔ OBJECT, Y CHANG MÌNH GIAO TIẾP BÊN NGOÀI ĐỜI
        //HÀM HỎI - HỎI NHAU CÂU CHUYỆN - GET() GETER()
        public string GetName()
        {
            return _name;
        }
        public int GetYob()
        {
            return _yob;
        }
        public double GetGgpa() => _gpa; //expression body/bodied
        
        //HÀM THAY ĐỔI - THẤY THẰNG BẠN CÓ GÌ, MÌNH VỀ BẮT CHƯỚC CHỈNH SỬA MÌNH SET() SETTER() SETTING()
        public void SetName(string name)
        {
            _name = name;
        }
        public void SetYob(int yob) 
        { 
            _yob = yob; 
        }
        public void SetGpa(double gpa) => _gpa = gpa;

        //GHÀM FLEX NHIỀU INFO HƠN, THAY VÌ LẺ TỪNG MIẾNG INFO GET()
        //Y CHAN MỖI CÁ NHÂN CÓ 1 CÁI PROFILE TRÊN MXH: FB, TIKTOK,....

        public void ShowProfile()
        {
            Console.WriteLine("Profile: ");
            Console.WriteLine("ID:" + _id);
            Console.WriteLine("Name: {0}", _name);
            Console.WriteLine($"Yob: {_yob}");
            Console.WriteLine($"Gpa: {_gpa}");
        }

        //hành động chuẩn hóa của mọi object, như hành động đem theo CMND, CCCD khi đc hỏi show ra tất cả để kiểm tra
        //với lập trình object show hết info thân nhân gọi là ToSring() toString()

        //@Override

        public override string ToString() => $"ID: {_id} | Name: {_name} | Yob: {_yob} | Gpa: {_gpa}";
 
   
    }
}

//class là 1 tên gọi chung, 1 danh từ chung, là tên gọi cho sự phân nhóm, phân loại/claasify 1 đám object có điểm tương đồng: về đặc điểm và nhóm hành vi
//An Bình Cường....-> share chung nhiều đặc điểm hành vi
//  - Đặc điểm: id, name, yob, place of brith, address, major, gpa...
//  - Hành vi: DoQuiz() DoFinalExam() Dopresentation() ChatInClass() PlayGameInClass()
// Các bạn A B C D thuộc nhóm Student
//ID:.....
//Nam:....
//Yob:...
//Major:...
//Gpa:...
//PlayGame() -> rank:...
//class ~ Khuôn đúc - MNold, Template, Blue-print (bản thiết kê), Form biểu mẫu nhập
//chỉ chờ đổ info vào nữa là ra 1 cái gì đó cụ thể - OBJECT
//LÀM CÁI FORM/CLASS STUDENT - NHÓM SV ĐC LỢI ÍCH GÌ??
//KHI CÓ 1 SV MỚI ĐĂNG KÍ NHẬP HỌC, TA CHỈ CẦN CLONE (NEW) TẠO FORM TRỐNG CHO NGƯỜI ĐÓ, ĐỔ INFO VÀO VÀ ĐÃ LƯU TRỮ ĐC INFO CỦA 1 OBJECT
//NGƯỜI KHÁC ĐẾN -> NEW, CLONE FORM, FILL INFO -> OBJECT KHÁC ĐC LƯU
//RÕ RÀNG CLASS LÀ KHUÔN GIÚP/CLONE/NEW ĐC NHIỀU OBJECT 1 CÁCH HIỆU QUẢ
//LẬP TRÌNH OOP - OBJECT ORIENTED PROGRAMMING/PARADIGM
//LỐI TƯ DUY VỀ CÁCH LƯU TRỮ, QUẢN LÍ THÔNG TIN QUANH TA QUA NHẬN DIỆN OBJECT -> TÌM RA CLASS -> CLONE OBJECT MỚI TRỞ LẠI

//OBJECT, OBJECT, OBJECT... -> CLASS X

//CLASS -> NEW OBJECT

//TỪ X CLONE TRỞ LẠI CÁC OBJECT KHÁC TƯƠNG ĐƯƠNG NEW, LƯU TRỮ INFO CỦA CÁ OBJECT KHÁC PHÁT SINH TRONG TƯƠNG LAI
//VỚI 1 TRƯỜNG HỌC, NEW HOÀI STUDENT()
//VỚI 1 CTY BÁN HÀNG, NEW HOÀI ODER() PAYMANT() 

//1 OBJECT OQR TRÊN SẺ ĐC NHÌN THEO 2 KHÍA CẠNH
//1. ĐẶC ĐIỂM (TĨNH - STATE)
//           id, NAME, YOB, GP,....
//2. HÀNH VI (ĐỘNG - BEHAVIOUR) - METHOD - FUNCTION, HÀM
//          DoPresentation()
//          ComputeBill() {voucherr, * / + - sản phẩm số lượng đơn giá}
//2 THÔNG TIN TRÊN ĐC GỌI CHUNG LÀ MEMBERS OF AN OBJECT, MEMBERS OF A CLASS

//*************************
//THIẾT KẾ OOP:
//1. NHẬN DIỆN RA CÁCH OBJECT, VD 30 BẠN QUANH TÔI, VÀ 1 MÌNH TÔI
//2. CHIA NHÓM OBJECT, TÌM NHÓM OBJECT - TÌM CLASS, THEO ĐẶC ĐIỂM CHUNG, THEO HÀNH ĐỘNG CHUNG
//       NHÓM STUDENT, NHÓM LECTURER (giảng viên)
//3. TẠO DỰNG KHUNG CHO CLASS, CÁI FORM VỚI NHỮNG CHỔ TRỐNG ĐỂ ĐIỀN VÀO SAO NÀY
//STUDENT
//                  ID:.....
//                  Nam:....
//                  Yob:...
//                  Major:...
//                  Gpa:...
//                  PlayGame() -> rank:...
//4. CHUẨN BỊ VIỆC NHẬN INFO VÀO, ĐIỀN INFO VÀO FORM ĐỂ CÓ ĐC OBJECT
//  GIỐNG NGOÀI ĐỜI CHÍNH LÀ XIN FORM, LẤY BÚT ĐIỀN VÔ
//  TRONG CODE ĐIỀN FORM CHÍNH LÀ FILL VÀO CÁC FIELD TRONG CLASS
//  HÀNH ĐỘNG TRONG CODE CHÍNH LÀ HÀM - HÀM TẠO RA CÁI FORM ĐIỀN INFO ĐỂ RA OBJECT
//  HÀM NÀY TẠO RA OBJECT - GIÓNG NHƯ LẤY BÚT ĐIỀN
//                 CONSTRUCT (VERBV)
//  HÀM NÀY SẼ GỌI LÀ CONSTRUCTOR() GIỐNG NHƯ CÂY BÚT BẮT ĐẦU ĐIỀN FORM
//
//5. OBJECT XONG, ĐIỀN BÚT VÀO Ô TRỐNG XONG,
//  NGÓ LẠI XEM ỔN KO,                 -> NHÌN THẤY ĐÃ ĐIỀN GÌ, GET()
//  CÓ SAI 1 TÍ THÌ LẤY GÔM CHỈNH SỬA  -> SỬA, ĐƯA LẠI INFO VÀO SET() THAY ĐỔI
//
//6. FLEX CÁI FORM CHO AI ĐÓ CẦN, FLEX HẾT MÌNH CÓ, XEM HẾT (GẦN HẾT INFO)
//  SHOWPROFILE()
//  TOSTRING()

//>>>>>>>>6 BƯỚC TRÊN GIÚP BẠN TẠO DỰNG R đc CÁCH ĐỂ LƯU TRỮ INFO CỦA CÁC OBJECT QUANH TA
//THÔNG QUA MÁY TÍNH, GIỐNG NGOÀI ĐỜI, LƯU TRỮ 1 ĐỐNG FORM ĐÃ ĐẾN

//7. ĐÚC OBJECT TRỞ LẠI TỪ CÁI KHUÔN, CÁI FORM
//  - CLONE CÁI FORM TRƯỚC ĐÃ, ĐI PHOTO CÁI FORM, NEW CÁI FORM, MƯỢN CÁI KHUÔN
//  - DDOOOR VẬT LIỆU VÀO CÁI FORM ĐÃ NEW, ĐỔ VÀO CÁI PHỄU, ĐỖ MỰC VÀO FROM
//      GỌI HÀM CONSTRUCTOR, ĐƯA VALUE, ĐƯA VẬT LIỆU, MỰC VÀO KHỄU, KHUÔN, FORM
//   CÓ ĐC OBJECT
//   ĐẶT TÊN CHO OBJECT CHO DỄ GỌI
//TOÀN BỘ CÁC OBJECT TUÂN THEO THIẾT KẾ CỦA CLASS CÁI NHÓM MÀ OBJECT THUỘC VỀ 
