using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Giaolang.FAP.V2.Repositories
{
    /// <summary>
    /// class này là nguồn data cho cá UI forms
    /// nó chịu trách nghiệm lấy data từ CSDL SQLServer đem lên
    /// chứa lệnh móc vào CSDL, lấy, đẩy, đẩy data về cho form
    /// </summary>
    public class StudentRepositorySqlserver : IStudentRepository
    {
        private List<Student> _ds = new List<Student>()
        {
            new Student() {Id = "SE1", Name = "An", Address = "Tân Bình", Gpa = 8.6},
            new Student() {Id = "SE2", Name = "Binh", Address = "Tân Thành", Gpa = 8.7},
            new Student() {Id = "SE3", Name = "Dương", Address = "Dương Đông", Gpa = 8.8}
        };

        //các hàm móc vào CSDL lấy data

        //các hàm CRUD cung cấp cho UI
        /// <summary>
        /// Hàm trả về danh sách sinh viên
        /// </summary>
        /// <returns></returns>
        public List<Student> GetAll()
        {
            //dọc DB select * from Student
            return _ds;
        }
        /// <summary>
        /// Hàm nhập vào 1 sinh viên và lưu vào CSDL
        /// </summary>
        /// <param name="x">x là 1 sinh viên đủ info và sẽ đc add vào CSDL</param>
        public void Add(Student x)
        {
            _ds.Add(x);
            //insert into Student values(..)trên Sqpserver
        }

        public void Update(Student udtStudent) 
        {
            //LINQ quay trở lại, tìm sv, 1sv, updata info
            var exstingStudent = _ds.FirstOrDefault(s => s.Id == udtStudent.Id);
                                            //where trả về 1
                                            //ko trả new Student()
                                            //tham chiếu/trỏ Student đã new từ trước 
            if (exstingStudent != null)
            {
                exstingStudent.Id = udtStudent.Id;
                exstingStudent.Name = udtStudent.Name;
                exstingStudent.Address = udtStudent.Address;
                exstingStudent.Gpa = udtStudent.Gpa;
            }

        }
        public void Delete(string id) 
        {
            var existingStuent = _ds.FirstOrDefault(s => s.Id == id);
            if (existingStuent != null) 
            {
                //existingStuent nó đang trỏ vào vùng new Student() của bạn tìm thấy
                _ds.Remove(existingStuent);
            }
        }

        public List<Student> Search(String Keyword)
        {
            //where keyword || cột mình thích
            //search trên 2 cột Name và address
            var result = _ds.Where(s => s.Name.ToLower().Contains(Keyword) || s.Address.ToLower().Contains(Keyword)).ToList();

            return result;
        }
    }
}
