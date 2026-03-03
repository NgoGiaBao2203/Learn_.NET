using BookStore.Repository;
using BookStore.Repository.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Services
{
    public class BookManagementMemberService
    {
        //class này lấy sẽ chơi với cả 2 bên 
        //UI thì có đưa data cho UI render hiển thị
        //hoặc nó lấy data từ UI (user input vào)

        //nó xử lý gì đó, có thể cần gọi Repository làm việc với DB
        //hàm của thằng này đặt tên gần với con người hơn: CheckLogin()
        //Repo đặt tên gần database hơn: Get() create()

        /// <summary>
        /// hãy đưa email và password để check
        /// </summary>
        /// <param name="email"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public BookManagementMember CheckLogin(string email, string password)
        {
            BookManagementMemberRepository repo = new BookManagementMemberRepository();

            BookManagementMember account = repo.Get(email); //tìm account theo email

            if (account == null)
                return null; //email ko tồn tại
            if (account.Password == password)
                    return account;
            return null;

        }
    }
}
