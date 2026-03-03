using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagerV7Encapsulation.Entities
{
    public class Student
    {
        public string Id;
        public string Name;
        public int Yob;
        public double Gpa;

        //KO LÀM CONSTRUCTOR, DÙNG DEFAULT CONSTRUCTOR; MỌI HÀM FIELD (lÚC NÀY LÀ PUBLIC - KO PRIVATE) SẼ DEFAULT: SÓ LÀ 0, BOOL LÀ FALSE

        //VÌ ĐỂ PUBLIC CHO NÊN TA SẼ CHẠM ĐC 4 BIẾN TRÊN LIỀN NGAY LÀ LUÔN SAU KHI NEW; CHẠM TRỰC TIẾP LUÔN, MÀ KO CẦN HÀM GET() SET()

        //XÀI GET() SET() KHỎI BOILER-PLATE
        //NHƯ!!!
    }
}
