using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Giaolang.FAP.V2.Repositories
{
    public class StudentReposotoryMySQL
    {
        List<Student> _ds = new List<Student>()
        {
            new Student() {Id = "SE1", Name = "MySQL", Address = "Tân Bình", Gpa = 8.6},
            
        };
        //hàm thêm xóa sửa tìm kiếm từ DB MySQL và đưa form cho xài
        public List<Student> GetAllStudent()
        {
            return _ds;
        }

        public void AddAStudent(Student x)
        {
            _ds.Add(x);
        }

        public List<Student> SearchStudentsByNameNAddress(string Keyword)
        {
            var result = _ds.Where(s => s.Name.ToLower().Contains(Keyword) || s.Address.ToLower().Contains(Keyword)).ToList();

            return result;
        }

        public Student? SearchById(string id)
        {
            return _ds.FirstOrDefault(s => s.Id == id);
        }
    }
}
