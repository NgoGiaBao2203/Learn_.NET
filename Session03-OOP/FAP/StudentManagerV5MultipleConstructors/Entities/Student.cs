using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagerV5MultipleConstructors.Entities
{
    public class Student
    {
        private string _id;
        private string _name;
        private int _yob;
        private double _gpa;

        //1 CLASS CÓ BAO NHIÊU CONSTRUCTOR LÀ ĐỦ???
        //KO CÓ CÂU TRẢ LỜI
        //1. NẾU BẠN KO TẠO CONSTRUCTOR RỖNG, VÀ CLASS KO CÓ CONSTRUCTOR NÀO KHÁC THÌ RUNTIME TỰ SINH GIÙM(IMPLICIT)
        //ĐỂ TA NEW ĐC 1 OBJECT CHỨA DEFAULT _FIELD, SAU ĐÓ DÙNG SET() ĐỂ CHỈNH LẠI GIÁ TRỊ (KON CÓ CONSTRUCTOR THÌ RUNTIME TỰ TẠO GIÙM DEFAULT CONSTRUCTOR)
        //2. CÓ THỂ CHỦ ĐỘNG TẠO CONSTRUCTOR RỖNG/DÈAULT
        //3. NHƯ NẾU 1 CONSTRUCTOR CÓ THAM SỐ BẤT KÌ
        // THÌ RUNTIME TUYẾT ĐỐI KO TẠO GIÙM CONSTRUCTOR DEFAULT NỮA!!!

        public Student(string id)
        {
            _id = id;
        }
        public Student(string id, string name)
        {
            _id = id;
            _name = name;
        }
        public Student()
        {
            
        }

    }
}
