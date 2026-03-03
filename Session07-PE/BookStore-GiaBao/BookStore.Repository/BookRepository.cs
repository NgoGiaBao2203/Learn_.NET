using BookStore.Repository.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookStore.Repository
{
    /// <summary>
    /// Đây là class chịu trách nghiệm tương tác với CSDL, với table book, tức là nó sẽ xài class Book đc generate bởi lên scafffold đã gõ
    /// Các hàm sẽ CRUD 1 cuốn sách 1 instance of book class 
    /// Để tương tác đc với CSDL thì ta phải gọi class BookManagement2023DbContext
    /// Class DbContext này nó đại diện cho CSDL mình đang sử dụng, đang kết nối tới
    /// </summary>
    public class BookRepository
    {
        //CRUD Mức CSDL, xào nấu data từ CSDL là việc của Sevice
        //chổ này phải kế thừa từ Interface Irepository<Entity>

        /// <summary>
        /// Hàm nhận vào mã cuốn sách là số nguyên và where và trả về duy nhất 1 cuốn - new Book()
        /// Phải nhờ đến class DbContext đang có chứa chuỗi kết nối đọc từ JSON
        /// vì mã sách có thể sai, có thể ko thấy để return, ta return null
        /// </summary>
        /// <returns></returns>
        private BookManagement2023DbContext _context;
        public Book? Get(int BookId) 
        {
            _context = new BookManagement2023DbContext();
            //muốn lấy 1 cuốn theo 2 cách 1: theo LINQ
            //cách 2: dùng hàm sẵn của list, hàm Find(theo key)
            return _context.Books.Find(BookId);
        }

        /// <summary>
        /// Hàm này dùng để trả về tất cả các cuốn sách trong table Book
        /// tức là return<Book>. Cần gọi dbContext, đang nắm giữ 3 table
        /// có 1 chuyện thú vị ở mối quan hệ 1n trong table ở đây
        /// </summary>
        /// <returns></returns>
        public List<Book> GetAll()
        {
            _context = new BookManagement2023DbContext();
            //return _context.Books.ToList(); - chỉ load thông tin TABALE BOOK, KO LOAD TABLE CATEGORY
            //GIỐNG NHƯ CÂU SELECT * FROM BOOK B, CATEGORY B.CATID = C.CATION - JOIN

            //CÂU JOIN BẮT ĐẦU
            return _context.Books.Include(cat => cat.BookCategory).ToList();
            //                           inner join sang table BookCategory
            //                           qua thuộc tính Category ở Book
            //                           
        }

        /// <summary>
        /// Hàm này tạo mới 1 cuốn sách, insert xuống DB qua gọi hành động của DbContext đang đc chống lưng qua Entity framework
        /// Đầu vào có new Book() mới tinh nào đó
        /// </summary>
        /// <param name="book"></param>
        public void Create (Book book)
        {
            _context = new BookManagement2023DbContext();
            _context.Books.Add(book); //Insert into Book values(......)
            _context.SaveChanges();
        }

        /// <summary>
        /// Hàm này sẽ cập nhật 1 cuốn sách đang có với info bên trong là mới 
        /// VD: giá, năm xuất bản, tên sách
        /// </summary>
        /// <param name="book"></param>
        public void Update (Book book)
        {
            _context = new BookManagement2023DbContext();
            _context.Books.Update(book); // Update Book set Name = 'Tên mới cho sách'
            _context.SaveChanges();

        }

        /// <summary>
        /// Hàm này xóa 1 cuốn sách theo ID. Ta cần where theo ID
        /// </summary>
        /// <param name="id"></param>
        public void Delete (int id)
        {
            //ta phải đi tìm 1 sách rồi mới xóa
            //Xài LINQ hoặc GET() 
            _context = new BookManagement2023DbContext();
            var book = _context.Books.FirstOrDefault(b => b.BookId == id);
            //                                            Nhận vào 1 delegate
            //                                            EX: delegate(Student) -> sv theo tiêu chí nào đó
            if ( book != null)
            {
                _context.Books.Remove(book);
                _context.SaveChanges();
            }

        }

        //============================================================================================//

        //public List <Book> Search(string Keyword) { }
        //nên để ở tần Service do nhu cầu search khác nhau

        //TẦNG REPO CHỈ NÊN LÀM NHỮNG HÀM CƠ BẢN CRUD DATA TRONG TABLE
        //TẦNG NÀY CUNG CẤP DATA CHO SEVICE XÀO NẤU
    }
}
