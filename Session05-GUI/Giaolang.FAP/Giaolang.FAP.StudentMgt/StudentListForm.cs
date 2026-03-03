namespace Giaolang.FAP.StudentMgt
{
    public partial class StudentListForm : Form
    {
        List<Student> _ds = new List<Student>();
        public StudentListForm()
        {
            InitializeComponent();
        }

        private void SayHello(object sender, EventArgs e)
        {
            MessageBox.Show("Xin chào. This is list message the comes from VS2022 .NET8.0", "Notification!", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Information);
        }

        private void StudentListForm_Load(object sender, EventArgs e)
        {

        }

        private void SayGoodBye(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("GoodBye. Do you really want to exit", "Confirm!", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

            if (result == DialogResult.Yes)
            {
                this.Close();
            }

        }

        private void openFileDialog1_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }

        private void OpenImage(object sender, EventArgs e)
        {
            DialogResult result = dlgOpenFile.ShowDialog();
            if (result == DialogResult.OK)
            {
                //MessageBox.Show(dlgOpenFile.FileName);
                lblFileName.Text = "Image: " + dlgOpenFile.FileName;
                picAvatar.Image = new Bitmap(dlgOpenFile.FileName);
            }

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void LoadData(object sender, EventArgs e)
        {
            _ds.Add(new Student() { Id = "SE1", Name = "An", Address = "Bình Dương" });
            _ds.Add(new Student() { Id = "SE2", Name = "Anh", Address = "Cần Thơ" });
            _ds.Add(new Student() { Id = "SE3", Name = "Bảo", Address = "Cà Mau" });
            _ds.Add(new Student() { Id = "SE4", Name = "Cường", Address = "Anh Quốc" });

            dgvStudentList.DataSource = _ds;
        }

        private void txtAddress_TextChanged(object sender, EventArgs e)
        {

        }

        private void rgbStudent_Enter(object sender, EventArgs e)
        {


        }

        private void ShowAStudent(object sender, EventArgs e)
        {
            //ta sẽ xài các hàm, thuộc tính của dgv qua dấm .
            //toàn bộ những gì trên from đều là các biến object trỏ vùng new
            //DatagridView dgv = new DataGriView();
            //             dgv.DataSource = danh sách sv;
            //             dgv.Click += chừa chổ cái hàm của ai đó
            //             dgv.Click thì làm gì, gọi hàm này
            //             xài các chấm khác để biết dòng nào đc chọn, lấy từng cell
            if (dgvStudentList.SelectedRows.Count > 0)
            {
                //lấy ra dòng vừa chọn, trích ra từng cell có 3 cell hiện tại
                DataGridViewRow selectedRow = dgvStudentList.SelectedRows[0];
                txtId.Text = selectedRow.Cells[0].Value.ToString();
                txtName.Text = selectedRow.Cells[1].Value.ToString();
                txtAddress.Text = selectedRow.Cells[2].Value.ToString();
            }
        }

        private void AddNewStudent(object sender, EventArgs e)
        {
            Student x = new Student();
            x.Id = txtId.Text;
            x.Name = txtName.Text;
            x.Address = txtAddress.Text;
            _ds.Add(x);
            //refresh cái grid
            dgvStudentList.DataSource = null; //clear grid
            dgvStudentList.DataSource = _ds;
        }

        private void SearchStudent(object sender, EventArgs e)
        {
            var r = _ds
    .Where(xxx => xxx.Name.ToLower().Contains(txtKeyword.Text.ToLower()) ||
        xxx.Address.ToLower().Contains(txtKeyword.Text.ToLower())).ToList();

            //trả về 1 list
            dgvResult.DataSource = null;
            dgvResult.DataSource = r;
        }

        private bool CheckStudentWithAn(Student xxx) => xxx.Name == "An";
        
    }
}

//2. DÙNG ĐỂ XỬ LÝ XỰ KIỆN - EVENT - ĐIỀU GÌ ĐÓ XẢY RA TRÊN OBJECT - ĐẶC OBJECT LIÊN QUAN WINDOWS - FORMS APP DESKTOP
//CÁC OBJECT TRÊN FORMS, THÌ NÓ LÀ 1 OBJECT GẦN HOÀN CHỈNH
// NÓ CÓ ĐẶC TÍNH NHƯ CLASS
//BUOTTON btnExit
//btnExit = new BUTTON();
//btnExit.Text = "EXIT"
//.......
//CÒN VÔ DỤNG - CLICK VÀO NÓ KHÔNG BT LÀM GÌ 
//- VÌ PHẦN NÀY PHỤ THUỘC VÀO AI ĐÓ - AI ĐÓ LÀ DEVELOPER XÀI NÚT NÀY KHI VIẾT CODE
//  - Id
//  - Name
//  - Coler
// .....


//CÁC VIẾT CODE HIỆN NAY GỌI LÀ STYLE ALL - IN - ONE, 1 PROJECT CỦA 1 SOLUTION, TOÀN BỘ FORM - UI TRONG FORM CHỨA CODE XỬ LÍ SỰ KIỆN
//TRONG FORM CHỨA LUÔN CẢ CODE KIÊN QUAN DATA ĐỨNG SAU FORM
//1 PROJECT 1 FORM CHỨA VỪA SESIGN & CODE EVENT & CODE DATA LUÔN

//>>>>>>>NẾU TA CẦU DATA KO PHẢI TỪ RAM (NEW LIST())
//                        MÀ LÀ DATABASE SQL
//------------------------------------------------------------------
//1. TÊN CHO CÁC THÀNH PHẦN - COMPONENT (NÚT NHẤN, CHECK BOX, DIALOG,...) TRÊN WINDOWS FORMS - 
// - BUTTON -> btn???, VÍ DỤ btnExit
// - TEXTBOX -> txt???, VÍ DỤ txtPASSWORD
// - DATAGRIDVIEW(LƯỚI/TABLE) -> grd???
// - RADIOBUTTON (NÚT VẶN) -> rad???
// - COMBOBOX (HỘP XỔ) -> CMB???