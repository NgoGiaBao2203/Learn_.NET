using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagerV8PropertyHybrid.Entities
{
    public class Student
    {
        private string _id;
        private string _name;
        private int _yob;
        private double _gpa;

        //public string Id; //nói về Id chính là nói về _id
        //.Id là Get() return _id
        //.Id = "SE1" là Set(_id = value "SE1")

        public string Id //public ra ngoài, mà là đặc trưng đặc điểm của 1 object -     ĐẶC ĐIỂM DỊCH LÀ PROPERY
            //SV CÓ ĐẶT ĐIỂM MÔ TẢ LÀ: Id, Name, Yob, Gpa
            //TỰ NHIÊN VÔ CÙNG KHI TRUY CẬP, TRUY XUẤT ĐẶC TÍNH CẢU 1 ĐỐI TƯỢNG, KO NHƯ JAVA
        { 
            get { return _id; } 
            set { _id = value; } 
        }
        public string Name 
        {
            get { return _name; }
            set { _name = value; }
        }
        public int Yob 
        {
            get { return _yob; }
            set {
                if (value < 1950) //già quá, hay năm sinh sai
                    _yob = 2000;
                else
                    _yob = value;
                }
        }
        public double Gpa 
        {
            get { return _gpa; }
            set { _gpa = value; }
        }

        public override string? ToString() => $"{_id} | {_name} | {Yob} | {Gpa}";
        //                                                      gọi GetYob() |......
    }
}
