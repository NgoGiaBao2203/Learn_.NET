using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagerV2MultipleConstructors.Entities
{
    public class Student
    {
        private string _id;   //____________ (*)
        private string _name; //____________ (*)
        private int _yob;     //____________
        private double _gpa;  //____________

        public Student(string id, string name, int yob, double gpa)
        {
            _id = id;
            _name = name;
            _yob = yob;
            _gpa = gpa;
        }

        public Student(string id, string name)
        {
            _id = id;
            _name = name;
        }

        //NẾU 1 OBJECT LÚC KHƠI TẠO, LÚC ĐC NEW MÀ KO GÁN ĐỔ HẾT VALUE VÀO TRONG, THÌ CÁC DDAWCJ ĐIỂM, FIELD KO ĐC ĐỔ SẼ MANG GIÁ TRỊ DEFAULT, KHÁC BIẾN CỤC BỘ MANG GIÁ TRỊ RÁC

        //KO BỊ SỢ CẢNH BÁO SAI CODE VÌ DÙNG RÁC, DO NEW ĐÃ DỌN DẸP RÁC RAM SẴN RỒI!!!  

        //SỐ -> DEFAULT LÀ 0
        //CHUỖI -> RỖNG NULL
        //BOOL -> FALSE
        public override string ToString() => $"ID: {_id} | Name: {_name} | Yob: {_yob} | Gpa: {_gpa}";

        //hàm showprofile
        public void ShowProfile() => Console.WriteLine(ToString());

        public string GetName() => _name;
        public void SetNam(string value) => _name = value;
        public int GetYob() => _yob;
        public void SetYob(int value) => _yob = value;
        public void SetGpa(double value) => _gpa = value;

        //1 form có nhiều cách điền, 1 account có những info phải điền trước, info khác điền sau, linh hoạt trong cách điền info. Vậy ta cx có nhiều constructor ứng với nhiều cách điền info khác nhau, đúc tượng với chất liệu khác nhau liều lượng khác nhau
        //1 class có nhiều constructor ứng với có nhiều cách tạo object từ 1 cái class/khuôn

        //COMNSTRUCTOR LÀ HÀM LUÔN GỌI KÈM TOÁN TỬ NEW
        //NEW NGHĨA LÀ XIN VÙNG RAM, NGHĨA LÀ ĐI CLONE PHOTO TIWF GIẤY FORM, ĐỂ CHUẨN BỊ ĐIỀN INFO. TÊN NÓ VÌ VẬY PHẢI 100% HIOONGS TÊN CLASS MANG Ý NGHÃI CLONE 1 STUDENT, NEW 1 STUDENT, NEW 1 CÁI FORM ĐỂ ĐIỀN VÀO. THAM SỐ CHÍNH LÀ CÁCH ĐỔ MỨC ĐIỀN MỨC VÀO CÁC INFO CHỪA CHỔ, LÀ CÁCH ĐỔ VẬT LIỆU VÔ TRONG KHUÔN 

        //ctr . chọn generate constructor

    }
}
