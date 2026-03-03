using BookStore.Repository;
using BookStore.Repository.Entities;
using System.ComponentModel;

namespace Services
{
    /// <summary>
    /// Class này chứa các hàm để cung cấp và tương tác với GUI FORMS
    /// NÓ SẼ GIAO TIẾP VỚI Repo TƯƠNG ỨNG ĐỂ TƯƠNG TÁC GIÁN TIẾP VỚI CSDL
    /// CÁC HÀM Ở ĐÂY NGHE NÓ "NGƯỜI"(DỄ HIỂU) HƠN SO VỚI repo CRUD
    /// </summary>
    public class BookSevice
    {
        //cần repo CRUD xuống DB
        //CẦN ĐƯA RA HÀM ĐỂ CUNG CẤP CHO FORM
        //THẰNG ĐỨNG 2 HÀNG

        /// <summary>
        /// Hàm lấy tất cả sách từ DB và cung cấp cho form
        /// </summary>
        /// <returns></returns>
        /// 
        private BookRepository _repo = new BookRepository();

      /// <summary>
      /// Hàm này lấy tất cả danh sách và cung cấp cho form
      /// </summary>
      /// <returns></returns>
        public List<Book> GetAllBooks()
        {
            return _repo.GetAll();
        }

        /// <summary>
        /// Hàm này dùng để search các cuốn sách theo tiêu chí name, description
        /// Search theo kiểu content, tức là name có chứa các keyword
        /// ko phải so sách 2 chuỗi = nhau, mà tìm gần giống nhau
        /// nếu kko thấy cột name sang cột description tìm tiếp
        /// </summary>
        /// <param name="keyword"></param>
        /// <returns></returns>
        public List<Book> SearchBooks(string keyword)
        {
            return _repo.GetAll().Where(b => b.BookName.ToLower().Contains(keyword.ToLower()) || b.Description.ToLower().Contains(keyword.ToLower())).ToList();
        }

        /// <summary>
        /// Hàm này xóa 1 cuốn sách
        /// </summary>
        /// <param name="id"></param>
        public void DeleteABook(int id)
        {
            _repo.Delete(id);
        }

        public Book? GetABook(int id) 
        { 
            return _repo.Get(id);
        }

        //hãy đưa e 1 cuốn sách new, nhờ repo add giùm
        public void AddBook(Book book)
        {
            _repo.Create(book); //try - catch, trùng mã số, bỏ trống ô nhập
        }

        public void UpdateBook(Book book)
        {
            _repo.Update(book); //try - catch, validation
        }
    }


}
