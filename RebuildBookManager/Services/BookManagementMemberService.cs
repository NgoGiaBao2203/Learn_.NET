using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Repository;
using Repository.Entities;
{

}
namespace Services
{
    public class BookManagerMemberService
    {
        public BookManagementMember CheckLogin(string email, string password)
        {
            BookManagementMemberRepository repository = new BookManagementMemberRepository();
            BookManagementMember account = repository.Get(email);
            if (account == null)
            {
                return null;
            }
            if (account.Password == password)
            {
                return account;
            }
            return null;
        }
    }
}
