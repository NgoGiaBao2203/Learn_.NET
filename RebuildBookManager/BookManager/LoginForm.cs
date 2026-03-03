using Repository.Entities;
using Services;

namespace BookManager
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnSignIn_Click(object sender, EventArgs e)
        {
            string user = txtEmail.Text;
            string pass = txtPassword.Text;
            BookManagerMemberService service = new BookManagerMemberService();
            BookManagementMember account = service.CheckLogin(user, pass);
            if (account == null)
            {
                MessageBox.Show("khong ton tai");
                return;
            }
            if(account.MemberRole != 1)
            {                                              
                MessageBox.Show("ban khong co quyen truy cap");
                return;
            }
            BookManagerForm bMF = new BookManagerForm();  
            LoginForm loginForm = this;
            bMF.ShowDialog();
            loginForm.Hide();

        }
    }
}
