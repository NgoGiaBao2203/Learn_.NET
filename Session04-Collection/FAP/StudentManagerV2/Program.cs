using StudentManagerV2.Entities;
using StudentManagerV2.Services;

namespace StudentManagerV2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            StudentCabinet tuSEStudent = new StudentCabinet(30);
            //ram: có 30 biến SV nằm trong arr
            tuSEStudent.AddAStudent(new Student() {Id = "SE1", Name = "An"}); //object initializer
            Student s = new Student() { Id = "SE2", Name = "Binh"};

            tuSEStudent.AddAStudent(s); //2 chàng trỏ 1 nàng
            s.Gpa = 8.6;
            tuSEStudent.PrintStudents();

            //TỦ DỰNG HỒ SƠ GV
            LecturerCabinet tuSELacturer = new(30);

            tuSELacturer.AddAlecturer(new Lecturer() { Id = "00012345", Name = "Cuong" });
            tuSELacturer.AddAlecturer(new Lecturer() { Id = "00012645", Name = "Giang", Salary = 25_000_000 }); //_phân cách cho dễ đọc code

            tuSELacturer.PrintLecturers();

        }
    }
}


//LINH HOẠT TRONG VIẾT CODE - ĐA MỤC ĐÍCH TRONG VIÊT CODE!!!
//THAM SỐ CỦA HÀM - PARAMETER NGHĨA LÀ GÌ???
//PARAMETER LÀ ĐẠI DIỆN CHO 1 ĐÁM VALUE NÀO ĐÓ ĐC CHUYỀN VÀO TRONG HÀM. HÀM NHẬN THAM SỐ NGHÃI LÀ HÀM CÓ THỂ NHẬN ĐA DẠNG VALUE KHÁC NHAU
//                 (int x) //đa fangj value
//                 (double y)  //đa dạng value y: 3.14, 10%, 9.8....
//                 (string s)  //đa dạng chuỗi, câu chữ đưa vào!!!
//


//HÀM: LÀ 1 ĐOẠN XỬ LÍ THÔNG TIN, ĐOẠN CODE NÀY ĐC ĐẶT 1 CÁI TÊN GỌI....

//void F1() {...} //code bên trong hàm sẽ xử lí data sẵn có trong hàm
//chưa linh hoạt lắm; phải có data sẵn trong hàm

//void F2(int x) {....}
//hàm linh hoạt, vì data đc đưa vào qua x. x lúc này có thể là bất kì con số int nào đó, 5, 10,....
//x đc gọi là tham số đầu vào choi hàm!!
//nó đại diện cho 1 value nào đó đc đưa vào hàm, giúp jamf có thể linh hoạt xử lí đc NHIỀU VALUE KHÁC NHAU TÙY NHU CẦU GỌI HÀM

//LINH HOẠT NHỮNG VẪN CÒN HẠN CHẾ
//void F1(int x) //x = 5 10 15 20...
//void F2(double x) // x = 3.14 9.8 22.4....
//void F3(string x) // x = Ngọc Trinh, Phương Trinh, Midu.....

//NHƯNG CHƯA LINH HOẠT ĐẾN ĐỈNH CAO!!!
//VÌ F1(int x) chỉ nó chỉ chơi với int
//VÌvoid F2(double x) nhưng chỉ chơi với double

//LINH HOẠT ĐỈNH CAO - ƯỚC MƠ
//void FFantasy(TƯỞNG TƯỢNG)(??? x)   ...//LIMH HOẠT CẢ VỚI DATA TYPE LUÔN
                            //MUỐN CHƠI VỚI INT, THÌ ĐƯA INT VÀO...VÀ CÁC DATA TYPE KHÁC

//HÀM 2 MỨC LINH HOẠT, 2 TẦNG LINH HOẠT, 2 TẦNG THAM SỐ
//LEVEL 1 - THAM SỐ 1 (MỚI BIẾT): BẠN MUỐN CHƠI VỚI DATA TYPE NÀO, CHỌN ĐI, ĐƯA VÀO HÀM
//LEVEL 2 - TRUYỀN THỐNG: DATA, VALUE CỦA DATA TYPE ĐÓ LÀ GÌ???
//LINH HOẠT DATA TYPE VÀ LINH HOẠT VỚI VALUE CỦA DATA TYPE ĐÓ
//--------------------   ------------------------------------
//MỚI CÓ SAU NÀY CỦA OOP
//JAVA, C# GIỐNG 100% CHỖ NÀY

//HÀM MÀ CHƠI LINH HOẠT 2 LEVEL LÀ: XÁC ĐỊNH DATA TYPE MUỐN CHƠI, SAU ĐÓ MỚI XÁC ĐỊNH VALUE CỦA DATA TYPE ĐÓ

//KĨ THUẬT MÀ HÀM, CLASS CHƠI VỚI DATA TYPE (MỚI) THÌ ĐC GỌI LÀ KĨ THUẬT GENERIC - CHƠI TỔNG QUÁT, CHUNG VỚI CÁC DATA TYPE
//DÙNG KÍ HIỆU <DATA TYPE> <t> ĐỂ NÓI RẰNG HÀM, CLASS CHƠI VỚI ĐA DẠNG DATA TYPE, XỬ LÍ CHUNG
