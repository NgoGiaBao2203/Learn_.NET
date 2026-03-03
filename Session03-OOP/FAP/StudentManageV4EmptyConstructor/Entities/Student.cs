using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManageV4EmptyConstructor.Entities
{
    public class Student
    {
        private string _id;
        private string _name;
        private int _yob;
        private double _gpa;

        //MẶC ĐỊNH NẾU CLASS KO CÓ CONSTRUCTOR!!! THÌ KHI RUNTIME, RUNTIME SDK, HOẶC MÁY ẢO THÌ SẼ TỰ TẠO GIÙM TA 1 CONSTRUCTOR RỖNG/DEFAUL - KO ĐẦU VÀO, KO LỆNH ĐỔ DATA - IMPLICIT CONSTRUCTOR (NGẦM, KO TƯỜNG MINH)

        //BẠN CÓ QUYỀN CHỦ ĐỘNG TẠO CONSTRUCTOR DEFAULT NẾU BẠN THÍCH - EXPLICIT CONSTRUCTOR

        //public Student() {   }

        //MẸO NHỎ - BẠN CÓ THỂ GÕ TỪ KHÓA CTOR TAB TỰ GENERATE RA CONSTRUCTOR DEFAULT

        public Student()
        {
            
        }
    }
}
