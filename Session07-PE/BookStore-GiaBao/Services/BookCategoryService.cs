using BookStore.Repository;
using BookStore.Repository.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    /// <summary>
    /// class này cung cấp dữ liệu từ table Category cho UI, và ngược lại
    /// Class này sẽ xài CategoryRepo, Repo thì gọi đến DbContext
    /// </summary>
    public  class BookCategoryService
    {
        private BookCategoryRepository _repo;

        public List<BookCategory> GetAllCategories()
        {
            _repo = new BookCategoryRepository();
            return _repo.GetAll();    
        }
    }
}
