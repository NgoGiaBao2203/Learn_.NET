
using Giaolang.FAP.V2.Repositories;

namespace Giaolang.FAP.V2.StudentMgt
{
    public partial class ListStudents : Form
    {
        //private StudentRepositorySqlserver _repositorySqlserver;
        //xài kho dữ liệu lấy từ SQLserver
        private StudentReposotoryMySQL _repositoryMySQL;
        public ListStudents()
        {
            InitializeComponent();
            IntializeStudentRepositiry();
        }

        private void IntializeStudentRepositiry()
        {
            //_repositorySqlserver = new StudentRepositorySqlserver();
            _repositoryMySQL = new StudentReposotoryMySQL();
            dgvStudentList.DataSource = _repositoryMySQL.GetAllStudent();

        }

        private void AddStudent(object sender, EventArgs e)
        {
            Student x = new();
            x.Id = txtId.Text;
            x.Name = txtName.Text;
            x.Address = txtAddress.Text;
            x.Gpa = Double.Parse(txtGpa.Text);
            _repositoryMySQL.AddAStudent(x);

            //refesh grid
            dgvStudentList.DataSource = null; //xóa lưới
            dgvStudentList.DataSource = _repositoryMySQL.GetAllStudent();
        }

        private void UpdataStudent(object sender, EventArgs e)
        {
            Student x = new();
            x.Id = txtId.Text;
            x.Name = txtName.Text;
            x.Address = txtAddress.Text;
            x.Gpa = Double.Parse(txtGpa.Text);
            _repositoryMySQL.AddAStudent(x);

            //refesh grid
            dgvStudentList.DataSource = null; //xóa lưới
            dgvStudentList.DataSource = _repositoryMySQL.GetAllStudent();
        }

        private void ViewStudent(object sender, EventArgs e)
        {
            if (dgvStudentList.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvStudentList.SelectedRows[0];
                txtId.Text = row.Cells[0].Value.ToString();
                txtName.Text = row.Cells[1].Value.ToString();
                txtAddress.Text = row.Cells[2].Value.ToString();
                txtGpa.Text = row.Cells[3].Value.ToString();
            }
        }

        private void Delete(object sender, EventArgs e)
        {

        }

        private void dgvStudentList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void DeleteAStudent(object sender, EventArgs e)
        {
            _repositoryMySQL.Delete(txtId.Text); //validation, chửi nếu chưa nhập
            //refresh lại grid
            dgvStudentList.DataSource = null;
            dgvStudentList.DataSource = _repositoryMySQL.GetAllStudent();
        }

        private void SearchStudents(object sender, EventArgs e)
        {
            dgvearchResult.DataSource = null;
            dgvearchResult.DataSource = _repositoryMySQL.Search(txtKeyword.Text);
            //vì hàm search trả về ds sv tìm thấy, ta đưa lun vào grid
        }
    }
}

//KIẾN TRÚC 3 LỚP     3-LAYER TÁCH RIÊNG CÁC THÀNH PHẦN UI VÀ DATA
// UI -> HIỂN THỊ VÀ QUẢN LÝ SỰ KIỆN, TRIỆU GỌI DATA TỪ ĐÂU ĐÓ
// DATA: -> CUNG CẤP DATA CHO UI, NHẬN YÊU CẦU XỬ LÍ DATA, SEARCH AI ĐÓ, UPDATA 1 AI ĐÓ, XÓA AI ĐÓ,...
//       -> CUNG CẤP DATA CHO NHIỀU ui KHÁC: WEB, FORMS, MOBILE
//       >>>>>>RE-USE MỨC CAO
//           >>>>>>VIẾT THEO STYLE THƯ VIỆN - LIBARY - DEPENDENCY - .DLL TÁCH RỜI CHO NHIỀU NƠI REFERENCE VÀO
//               >>>>>>TÁCH PROJECT, THÊM MỚI PROJECT
//bAO NHIÊU PROJECT BẤT NHIÊU .DLL (.JAR CỦA BÊN JAVA)