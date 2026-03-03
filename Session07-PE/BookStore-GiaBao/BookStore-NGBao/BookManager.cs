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
    public partial class BookManager : Form
    {
        private BookSevice _bookService = new BookSevice();
        //để giúp IU linh hoạt dùng gói Service khác nhau - Dependency Ịnection

        private BookCategoryService _categoryService = new BookCategoryService();

        public BookManager()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure want to exit the application?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
                Application.Exit();
        }

        private void BookManager_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void BookManager_Load(object sender, EventArgs e)
        {
            //load cái danh sách vào gird
            var result = _bookService.GetAllBooks();
            dgvBookList.DataSource = null; //xóa lưới lấy danh sách mới
            dgvBookList.DataSource = result;
            //giấu cột CategoryId, nó đang chứa data 1 dòng của dable Category
            dgvBookList.Columns["BookCategory"].Visible = false;

            //đổ toàn bộ Categogy vào Combobox hoặc DropDown 
            cboCategory.DataSource = _categoryService.GetAllCategories();

            //giấu cột ko cần thiết chỉ show cột name của Category - BookGenereType {get; set}
            //như khi chọn 1 dòng xổ ra, thì ngầm hiểu value là Id
            cboCategory.DisplayMember = "BookGenreType";
            cboCategory.ValueMember = "BookCategoryId"; //chọn 1 dòng xổ ra, nghĩa là lấy CategoryId



        }

        private void dgvBookList_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvBookList.SelectedRows.Count > 0)
            {
                var selectedBook = (Book)dgvBookList.SelectedRows[0].DataBoundItem;
                //có trong tay 1 object/ 1 cuốn sách đang đc lựa chọn rồi
                //chấm từng field của nó đổ vào form
                txtID.Text = selectedBook.BookId.ToString();
                txtName.Text = selectedBook.BookName.ToString();
                txtDecription.Text = selectedBook.Description.ToString();
                txtAuthor.Text = selectedBook.Author.ToString();
                txtQuantity.Text = selectedBook.Quantity.ToString();
                txtPrice.Text = selectedBook.Price.ToString();
                dtpReleasedDate.Value = selectedBook.ReleaseDate;
                cboCategory.SelectedValue = selectedBook.BookCategoryId;

            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKeyWord.Text))
            {
                MessageBox.Show("The search keyword is required!!!", "Search keyword required", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            //TODO THÔNG BÁO NẾU KẾT QUẢ SEARCH KHÔNG CÓ
            var result = _bookService.SearchBooks(txtKeyWord.Text.Trim());
            dgvBookList.DataSource = null;
            dgvBookList.DataSource = result;

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id;
            //Mã sách phải là con số int
            //Convert.TryParse
            if (string.IsNullOrWhiteSpace(txtID.Text) || !int.TryParse(txtID.Text, out id))
            {
                MessageBox.Show("The search ID is required!!!", "Book ID required", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            _bookService.DeleteABook(id);
            var result = _bookService.GetAllBooks();
            dgvBookList.DataSource = null;
            dgvBookList.DataSource = result;

            //TODO: XÓA THÀNH CÔNG THÌ XÓA TẤT CẢ Ô NHẬN
            //CHỬI KHI ID KO TỒN TẠI
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int id;
            if (string.IsNullOrWhiteSpace(txtID.Text) || !int.TryParse(txtID.Text, out id))
            {
                MessageBox.Show("The book ID is invalid. Please slect a row in the grid to edit", "Invalid book ID", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            //đã có Id, chy=uyển sang form đơn
            BookForm bookForm = new BookForm();
            bookForm.BookId = Convert.ToInt32(txtID.Text);
            bookForm.ShowDialog();
            //refesh lại grid
            var result = _bookService.GetAllBooks();
            dgvBookList.DataSource = null;
            dgvBookList.DataSource = result;

            //xóa ô text
            //txtID.Text = "";
        }

        private void btnNew_Click(object sender, EventArgs e)
        {          
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            BookForm bookForm = new BookForm();
            bookForm.BookId = null;
            bookForm.ShowDialog();
            //NEW THÌ SHOW FORM TRỐNG THOI
            //xong đóng form thì show lại grid
            var result = _bookService.GetAllBooks();
            dgvBookList.DataSource = null;
            dgvBookList.DataSource = result;
        }
    }
}