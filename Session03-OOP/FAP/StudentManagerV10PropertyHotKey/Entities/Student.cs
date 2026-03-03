using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagerV10PropertyHotKey.Entities
{
    public class Student
    {
        private string _id; //BACKING FIELD - THẰNG CHỐNG LƯNG
        private string _name; //FIELD CHỐNG LƯNG CHO PROPERTY TƯƠNG ỨNG
        private int _yob;  //PROPERTY CỨ LÀM GÌ GET, SET, TAO LƯU VALUE CHO MÀY
        private double _gpa; //RETURN VALUE CHO MÀY

        //1. Tạo các _field như bình thường
        //2. Gõ profull tab tab


        //KĨ THUẬT VIẾT CODE GỒM CẢ _BACKING FIELD VÀ GET SET STYLE MỚI PROPERTY GỌI LÀ
        //KĨ THUẬT FULL PROPERTY - BẢN FULL KO CHE VỀ PROPERTY
        public string Id
        {
            get { return _id; }
            set { _id = value; }
        }
        public string Name { get { return _name; } set { _name = value; } }
        public int Yob { get { return _yob; } set { _yob = value; } }
        public double Ggpa { get { return _gpa; } set { _gpa = value; } }
        

    }
}
