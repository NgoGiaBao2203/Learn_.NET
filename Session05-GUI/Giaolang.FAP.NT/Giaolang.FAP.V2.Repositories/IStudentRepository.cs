using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Giaolang.FAP.V2.Repositories
{
    public interface IStudentRepository
    {
        //định nghĩa, đặt ra cuộc chơi yêu cầu ae nếu muốn chơi phải tuân thủ - tức là phải có những hàm đã khai báo ở đây
        //phải viết code cho những hàm ở đây, ko care code như thế nào 
        //chỉ cần tuân thủ tên hàm
        //CHỨA HÀM KO CÓ CODE - ABSTRACT METHOD
        //INTEFACE VẪN CHO PHÉP CODE! NHƯNG......

        public List<Student> GetAll();
        public void Add(Student student);
        public void Update(Student student);
        public void Delete(String id);
        public List<Student> Search(string Keyword);
    }
}
