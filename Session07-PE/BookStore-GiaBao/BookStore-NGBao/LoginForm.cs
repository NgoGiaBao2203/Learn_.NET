using BookStore.Repository.Entities;
using Services;

namespace BookStore_NGBao
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnSignIn_Click(object sender, EventArgs e)
        {  
            string email = txtEmail.Text;  //TODO: kiểm tra rỗng!!!
            string password = txtPassword.Text;

            BookManagementMemberService se = new BookManagementMemberService();
            BookManagementMember account = se.CheckLogin(email, password);

            if (account == null)
            {
                MessageBox.Show("Login failed. Please check your credentials", "Wrong credentials", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            //not null rồi, ngon rồi, cho vào form quản lí sách
            //như còn chỉ vào nếu role là ADMIN
            if (account.MemberRole != 1)
            {
                MessageBox.Show("You are not allowed to accsess this function. Please check your credentials", "Wrong credentials", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            //ngon, role ADMIN thì mở from book management form lên
            BookManager bookMgt = new BookManager();
            bookMgt.Show();
            this.Hide(); //ẩn form login show form bookMgt
        }
    }
}
