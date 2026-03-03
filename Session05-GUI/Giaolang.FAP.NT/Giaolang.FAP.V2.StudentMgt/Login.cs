using Giaolang.FAP.V2.Business;
using Giaolang.FAP.V2.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Giaolang.FAP.V2.StudentMgt
{
    public partial class Login : Form
    {

        //private IUserAccountRepository _acc;
        private UserAccountServises servise = new UserAccountServises();
        public Login()
        {
            InitializeComponent();
            //khởi động để đọc bản User từ MySQL
            //_acc = new UserAccountRepositoryMySQL(); //TA CÓ DATA TỪ MYSQL CỦA TABLE USERACCOUNT
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        //private void Authenticate(object sender, EventArgs e)
        //{
        //    UserAccount account = _acc.Search(txtUsername.Text);
        //    if (account != null)
        //    {
        //        if (account.Password != txtPassword.Text)
        //            MessageBox.Show("Invalid password!!", "Wrong", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        else
        //        {
        //            ListStudents mainForm = new ListStudents();
        //            mainForm.Show();
        //            this.Hide();  //ẩn form login
        //        }
        //    }
        //    else
        //        MessageBox.Show("Invalid username!", "Wrong", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //}
        private void Authenticate(object sender, EventArgs e)
        {
            bool loginStatus = servise.CheckLogin(txtUsername.Text, txtPassword.Text);
            if (loginStatus == false)
                MessageBox.Show("Invalid user/password!!", "wrong!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
            {
                ListStudents mainForm = new ListStudents();
                mainForm.Show();
                this.Hide();
            }

        }
    }
}
