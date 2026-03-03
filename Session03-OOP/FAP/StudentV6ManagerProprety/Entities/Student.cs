using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentV6ManagerProprety.Entities
{
    internal class Student
    {
        private string _id;
        private string _name;
        private int _yob;
        private double _gpa;

        //BỎ QUA CONSTRUCTOR, GỌI DEFAULT() SAU ĐÓ GỌI GET() SET()

        public string GetId()
        {
            return _id;
        }
        public void SetId(string value)
        {
            _id = value;
        }
        public string GetName()
        {
            return _name;
        }
        public void SetName(string value)
        {
            _id = value;
        }

        //ta làm tương tự cho _gpa, _yob

        //COPY and PASTE SỬA LẠI CHO PHÙ HỢP
        //code chán, như bắt buộc phải làm, để public và ĐIỀU CHỈNH THOIOIONG TIN 1 OBJECT - BẮT BUỘC LÀM NHƯ NHÀM CHÁN - BOILERPLATE
        //CÓ CÁCH NÀO THÚ VỊ ĐỠ CHÁN HƠN KO???



    }
}

//TA MUỐN CÓ 1 GIẢI PHÁP THIẾT KẾ CLASS TỐT Ở:
//1. ĐẢM BAO TÍNH ĐÓNG GÓI CỦA INFO CỦA OBJECT, TỨC LÀ PARIVATE _FIELD
//   CHE GIẤU INFO GỌN GÀNG TRONG OBJECT - ENCAPSULATION

//2. KO CÓ BOILER-PLATE (CODE NHÀM CHÁN) 

//3. KO ĐC PUBLIC CÁC PRIVATE _FIELD

//4. GET() SET() TỰ NHIÊN, DỄ DÀNG NHƯ XÀI BIÊN PUBLIC Ở BÊN SNCAPSULATION PROJECT, GET(), SET() GỌN GÀNG NHƯ XÀI BIẾN BÌNH THƯỜNG
//  TÊN BIẾN LÀ GET(); BIẾN = VALUE LÀ SET

//"DỄ NHƯ PUBLIC - CÓ SẴN GET SET MÀ LẠI KO ĐC XÀI PUBLIC" PRIVATE ENCAPSULATION"

//C# QUYẾT ĐỊNH CÀI ĐẶT TƯỞNG NHƯ MÂU THUẪN Ở TRÊN BẰNG CÁCH
//GIỚI THIỆU 1 KHÁI NIỆM MỚI: PROPERTY
//PROPERTY LÀ GÌ????
//            -  LÀ KĨ THUẬT VIẾT CODE GET() SET() NHƯ SÀI BIẾN PUBLIC 
//            - CODE VIẾT GỌN GÀNG KO NHÀM CHÁN
//            - VẪN ĐẢM BẢO GET() SET() ĐỎ VÀO CÁI _FIELD NHƯ TRUYỀN THÔNG
//           - LÚC REUNTIME THÌ CONVERT PROPERTY VỀ GET() SET() TRUYỀN THỐNG. HAY Ở CHỔ: CODE ĐƠN GIẢNG  CHO DÂN DEV.\, PHỨC TẠP TỰ RUNTIME LO

// NHƯ VẬY PROPERTY ĐƯA RA: 1 KHAI BÁO - LAI GIỮA BIẾN PUBLIC VÀ HÀM GET() SET()
//                           - BẠN SẼ THẤY CÓ BIẾN PUBLIC - GIỐNG ĐẾN 99% KHAI BÁO BIẾN
//                           - PHẦN CÒN LẠI LÀ HÀM - GHÉP VỚI GET() SET()
//                           - SỜ BIẾN LÀ GET
//                           - GÁN BIẾN LÀ SET

//                           pucblic string Name { get....set...}
//                           pucblic string Name { get dính đến return _name....
//                           set dính đến _name = value đưa vào...}

//                           CODE VẪN GET SET TRÊN _FIELD
//                        NHƯNG GỌI GET() SET(), XÀI GET() SET() NHUE BIẾN PUBLIC
//                       public string Name
//                       .Name
//                       .Name = "Ngọc Trinh";

//KHIẾN CHO SỬ DỤNG APP TỰ NHIÊN HƠN RẤT NHIỀU!!!