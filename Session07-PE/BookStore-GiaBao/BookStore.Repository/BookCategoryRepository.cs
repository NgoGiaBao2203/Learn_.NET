using BookStore.Repository.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookStore.Repository
{
    /// <summary>
    /// Class này dùng để đọc CRUD table Category - Thể loại sách 
    /// Thường thể loại sách hiếm khi thay đổi, chủ yếu là lấy ra sanh sách để đưa vào dropdoen/combobox
    /// </summary>
    public class BookCategoryRepository
    {
        private BookManagement2023DbContext _context;

        public List<BookCategory> GetAll()
        {
            _context = new BookManagement2023DbContext();   
            return _context.BookCategories.ToList();
        }
    }
}
