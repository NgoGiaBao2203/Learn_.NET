using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagerV12PropertyAutoBackingField.Entities
{
    public class Student
    {
        public int Id { get; set; }   //lúc runtime sẽ sinh ra giùm _id
        public string Name { get; set; }  //tự sinh ra giùm backing field
        public int yob { get; set; }
        public double Gpa { get; set; }

        //.Id .ID = "SE1"
}
