using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Giaolang.FAP.V2.Repositories
{
    public class UserAccountRepositoryMySQL :IUserAccountRepository
    {
        private List<UserAccount> _users = new List<UserAccount>() { 
            new UserAccount() {UserName = "Bao", Password = "123"},
            new UserAccount() {UserName = "Thu", Password = "ctu"}
        };

        public UserAccount Search(string username)
        {
            return _users.SingleOrDefault(x => x.UserName == username);
        }
    }
}
