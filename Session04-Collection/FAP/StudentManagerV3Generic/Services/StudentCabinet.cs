using StudentManagerV2.Entities;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagerV2.Services
{
    internal class StudentCabinet
    {
        private Student[] _arr;
        private int _count = 0; //tủ ban đầu chưa có đồ, chưa có value cho các biến, cho phần tử
        public StudentCabinet(int size) =>  _arr = new Student[size];
        
        //CÁC HÀM CRUD, CHO TỪNG MÓN ĐỒ TRONG TỦ, TỪNG BIẾN THỨ [I]
        //XỬ LÍ INFO, XỬ LÍ CÁC OBJECT TỪ ENTITY STUDENT

        public void PrintStudents()
        {
            if (_count <= 0)
            {
                Console.WriteLine("The cabinet is emtity. Notthing to print");
                return;
            }
            Console.WriteLine($"There is/are {_count} student(s) in the cabinet: ");
            for (int i = 0; i < _count; i++)
                _arr[i].ShowProfile();

        }

        public void AddAStudent(Student x) =>  _arr[_count++] = x;


    }
}
