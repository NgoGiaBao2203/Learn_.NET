
using Giaolang.FAP.V2.Repositories;

namespace Giaolang.FAP.V2.StudentMgt
{
    public partial class ListStudents : Form
    {
        private StudentRepositorySqlserver _repositorySqlserver;
        //xài kho dữ liệu lấy từ SQLserver
        public ListStudents()
        {
            InitializeComponent();
            IntializeStudentRepositiry();
        }

        private void IntializeStudentRepositiry()
        {
            _repositorySqlserver = new StudentRepositorySqlserver();
            dgvStudentList.DataSource = _repositorySqlserver.GetAll();

        }

        private void AddStudent(object sender, EventArgs e)
        {
            Student x = new();
            x.Id = txtId.Text;
            x.Name = txtName.Text;
            x.Address = txtAddress.Text;
            x.Gpa = Double.Parse(txtGpa.Text);
            _repositorySqlserver.Add(x);

            //refesh grid
            dgvStudentList.DataSource = null; //xóa lưới
            dgvStudentList.DataSource = _repositorySqlserver.GetAll();
        }

        private void UpdataStudent(object sender, EventArgs e)
        {
            Student x = new();
            x.Id = txtId.Text;
            x.Name = txtName.Text;
            x.Address = txtAddress.Text;
            x.Gpa = Double.Parse(txtGpa.Text);
            _repositorySqlserver.Update(x);

            //refesh grid
            dgvStudentList.DataSource = null; //xóa lưới
            dgvStudentList.DataSource = _repositorySqlserver.GetAll();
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
            _repositorySqlserver.Delete(txtId.Text); //validation, chửi nếu chưa nhập
            //refresh lại grid
            dgvStudentList.DataSource = null;
            dgvStudentList.DataSource = _repositorySqlserver.GetAll();
        }

        private void SearchStudents(object sender, EventArgs e)
        {
            dgvearchResult.DataSource = null;
            dgvearchResult.DataSource = _repositorySqlserver.Search(txtKeyword.Text);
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

//=============================================
//TƯ DUY THIẾT KẾ CODE - CẤU TRÚC CODE 

//          UI                  chứa data phục vụ Form       định dạng dữ liệu phục vụ
//          |                                 |                     |
//Form LisStudent,cs - UI     StudentRepositorySqlServer    classStudent(get set Id,....)
//StudentRepositirySqlServer  List<Student>_ds;
//                         
//    dgvStudentList  ---->  GetAll() -> List<Student>
//    btnAdd()        ----->    Add(Student x)    
//    btnUpdate()     ----->    Update(Student x)
//    btnDelete       ----->    Delete(id)
//    .........                 Search(id)
//                           cần có lệnh xuống SqlServer