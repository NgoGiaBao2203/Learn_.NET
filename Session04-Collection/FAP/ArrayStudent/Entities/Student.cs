using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArrayStudent.Entities
{
    public class Student
    {//_backing field; Get() Set() kiểu Java;
     //{ get {...} set {....}}  profull tab tab - FULL PROPERTY
     //bỏ _backing field, { get; set; }  prop tab tab - AUTO-IMPLEMENTED PROPERTY

        public string Id { get; set; }
        public string Name { get; set; }
        public int Yob { get; set; }
        public double Gpa { get; set; }

        //ta làm biến làm constructor, kể cả có tham số và ko tham số (default, empty) -> LÁT HỒI NEW = CÁCH DÙNG CTOR NGẦM, CTOR TỰ SINH, CTOR DEFAULT/EMPTY & VÀ ĐI KÈM VIỆC GÁN PROPERTY
        //NEW VÀ GÁN PROPERTY CÙNG LÚC => OBJECT INTIALIZER

        public override string ToString() => $"{Id} {Name} {Yob} {Gpa}";
        public void ShowProfile() => Console.WriteLine(ToString());


    }
    
}
