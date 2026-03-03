using BookStore.Repository.Entities;
using Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BookStore_NGBao
{
    public partial class BookForm : Form
    {

        //dùng 1 biến Public Book hoặc biến int để lưu trạng thái form
        //nếu biến == null thì form được tạo mới 
        //nếu biến nà != null tức là id =??? nòa đó, thì ta Get() nó từ DB
        public int? BookId { get; set; }
        private BookCategoryService _categoryService = new();
        private BookSevice _BookService = new();

        public BookForm()
        {
            InitializeComponent();
        }

        private void BookForm_Load(object sender, EventArgs e)
        {
            cboCategory.DataSource = _categoryService.GetAllCategories();
            //giấu cột ko cần thiết chỉ show cột name của Category - BookGenereType {get; set}
            //như khi chọn 1 dòng xổ ra, thì ngầm hiểu value là Id
            cboCategory.DisplayMember = "BookGenreType";
            cboCategory.ValueMember = "BookCategoryId"; //chọn 1 dòng xổ ra, nghĩa là lấy CategoryId

            if (this.BookId != null)
            {
                //edit mode, thì phải hiển thị data 
                //new mode, do nothing, form trống
                var book = _BookService.GetABook((int)BookId);


                txtID.Text = book.BookId.ToString();
                txtName.Text = book.BookName.ToString();
                txtDecription.Text = book.Description.ToString();
                txtAuthor.Text = book.Author.ToString();
                txtQuantity.Text = book.Quantity.ToString();
                txtPrice.Text = book.Price.ToString();
                lblFormTitle.Text = "Update a Book info...";
                dtpReleasedDate.Value = book.ReleaseDate;
                cboCategory.SelectedValue = book.BookCategoryId;
            }
            else
                lblFormTitle.Text = "Add a Book info...";
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //TODO: Bắt validation, if các ô nhập thỏa hay không, ko thì chửi
            Book book = new Book()
            {
                BookId = int.Parse(txtID.Text.Trim()),
                BookName = txtName.Text.Trim(),
                Description = txtDecription.Text.Trim(),
                ReleaseDate = dtpReleasedDate.Value.Date,
                Author = txtAuthor.Text.Trim(),
                Quantity = int.Parse(txtQuantity.Text.Trim()),
                Price = double.Parse(txtPrice.Text.Trim()),
                BookCategoryId = int.Parse(cboCategory.SelectedValue.ToString())
            };
            if (BookId != null) //mode update 
                _BookService.UpdateBook(book);
            else
                _BookService.AddBook(book);
            Close(); // đóng form lại sau khi save 
        }
    }
}
