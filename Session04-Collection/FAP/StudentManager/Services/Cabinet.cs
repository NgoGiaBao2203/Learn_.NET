using StudentManager.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManager.Services
{
    public class Cabinet
    {//đặc tính của Đủ sẽ là: sức chứa, chứa loại hồ sơ, object nào đó, mà là nhiều object. Lập trình: chứa nhiều là Khai Báo Mảng. MẢNG NHỚ ĐI KÈM BIẾN COUNT DỂ KIỂM SOÁT SỐ PHẦN TỬ MẢNG

        //HÀNH ĐỘNG CẢU CÁI TỦ: CRUD - CREATE | RETRIEVE | UPDATA | DELETE 

        private Student[] _arr = new Student[30];
        private int _count = 0 ;

        public Cabinet(int size) //ĐỦ ĐÓNG THEO YÊU CẦU
        {
            _arr = new Student[size];
        }

        public Cabinet() //HÀNG SẢN XUẤT HÀNG LOẠT, 30 CHỖ
        {
           
        } 

        public void PrintStudentList()
        {
            //for hết hay count, for hết phải kiểm tra null. Arraylist khỏi lo
            Console.WriteLine($"There is/are {_count} student(s) in the cabinet");
            for (int i = 0; i < _count; i++)
            {
                _arr[i].ShowProfile();
            }
        }

        public void AddAstudent()
        {
            //phải có lệnh Id, Name, Yob, Gpa
            //arr[_count] = new Student() {.....}
            //     _count++

            //lệnh nhập data phục thuộc vào UI: console, web, form, mobile
        }

        public void AddAstudent(string id, string name, int yob, double gpa)
        {
            //phải có lệnh Id, Name, Yob, Gpa
            //arr[_count] = new Student() {.....}
            //     _count++

            //lệnh nhập data phục thuộc vào UI: console, web, form, mobile
        }
        public void AddAstudent(Student s)
        {
            //phải có lệnh Id, Name, Yob, Gpa
            //arr[_count] = s
            //     _count++

            //lệnh nhập data phục thuộc vào UI: console, web, form, mobile
            if (_count < _arr.Length) //kiểu tra full
                _arr[_count++] = s;
                //_count++
        }
        //CÁC HÀM TRÙNG TÊN TRONG 1 CLASS, NHƯNG KHÁC THÂM SỐ => OVERLOAD, OVERLOADING
        //OVERLOAD LÀ 1 THỂ HIỆN CỦA NGUYÊN LÍ ĐA HÌNH - POLYMORPHISM

        //OVERRIDE MỚI ĐÃ HƠN, CHA GỌI HÀM, CÁC CON HƯỞNG ỨNG!!!
    }
}

//NẾU GET SET _ARR, THÌ TRẢ VỀ NGUYÊN MẢNG, 30 BIẾN STUDENT TRỎ VÀO 30 VÙNG NEW STUDENT(), KO XỬ LÍ GÌ THÊ, DATA THÔ ĐƯA RA > THIẾU Ý NGHĨA VIỆC XỬ LÍ HƯỚNG USER -> GET KO CẦN(KO CẦN CHỨ KO PHẢI LÀ KO ĐC LÀM)
//NẾT LÀM SET() THÌ SAO; SET 1 MẢNG = MẢNG KHÁC, _ARR = MẢNG KHÁC
//PHÍ CÔNG NEW Ở TRÊN
//NGOÀI ĐỜI: CHỜ ĐỦ NHIỀU OBJECT MỚI ĐƯA VÀO MẢNG, CHỜ ĐỦ NHIỀU ĐỒ MỚI BỎ VÀO ĐỦ -> SAI SAI, KO HIỆU QUẢ.
//HÀM SET() KO HAY, KO PHẢI KO ĐC
//MÀ CÁI MẢNG _ARR NÊN CÓ ĐC HỒ SƠ NÀO, THÌ ADD VÀO MẢNG, ADD VÀO TỦ NGAY CÁI ĐÓ, HÀM ADD() CREATE() 1 MÓN XUẤT HIỆN

//GET COUNT() CÓ VẺ OK, THỐNG KÊ SỐ LƯỢNG HỢP LÍ.
//SET COUNT() KO HỢP LÝ, VÌ NÓ PHẢI PHẢN ÁNH SỐ VALUE ĐC GÁN VÀO MẢNG, ++ CÓ LÍ DO, GÁN LUNG TUNG, MẢNG LỦNG VALUE


//CÁC HÀM XỬ LÝ DATA: CRUD TRÊN MẢNG, THEO TỪNG MÓN 1 MỚI HỢP LÍ
//KO GET SET TRÊN MẢNG