using Repository.Entities;

namespace Repository
{
    public class BookManagementMemberRepository
    {
        public BookManagementMember? Get(string email)
        {
            BookManagement2023DbContext db = new BookManagement2023DbContext();
            return db.BookManagementMembers.FirstOrDefault(x => x.Email == email);
        }
    }
}
