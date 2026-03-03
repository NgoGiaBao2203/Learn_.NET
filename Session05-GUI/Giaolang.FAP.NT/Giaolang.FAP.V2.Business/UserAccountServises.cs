using Giaolang.FAP.V2.Repositories;

namespace Giaolang.FAP.V2.Business
{
    public class UserAccountServises
    {
        //xài CSDL ở tần DAL
        private IUserAccountRepository _repo = new UserAccountRepositoryMySQL();
        //UI nhìn: e đưa a user và pas, anh cho em bt đúng hay sai
        public bool CheckLogin(string username, string password)
        {
            UserAccount userAccount = _repo.Search(username);

            if (userAccount != null)
            {
                if (userAccount.Password == password)
                    return true;

                return false;
            }
            return false;

        }
    }
}
