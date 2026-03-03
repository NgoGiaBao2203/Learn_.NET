using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagerV9Property.Entities
{
    public class Student
    {
        private string _id;
        private string _name;
        private int _yob;
        private double _gpa;


        //GGET() SET() THEO STYLE HYBRID - PROPERTY

        public string Id
        {
            get { return _id; }
            set { _id = value; }
        }
        public string Name
        {
            get => _name; 
            set { _name = value; }
        }
        public int Yob
        {
            get { return _yob; }
            set => _yob = value; 
        }
        public double Ggpa
        {
            get { return _gpa; }
            set { _gpa = value; }
        }
    }
}
