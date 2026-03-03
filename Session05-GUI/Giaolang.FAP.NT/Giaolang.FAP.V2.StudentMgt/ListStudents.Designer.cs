namespace Giaolang.FAP.V2.StudentMgt
{
    partial class ListStudents
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblName = new Label();
            lblAddres = new Label();
            txtName = new TextBox();
            txtAddress = new TextBox();
            txtId = new TextBox();
            lblId = new Label();
            btnUpdate = new Button();
            btnAdd = new Button();
            txtGpa = new TextBox();
            lblGpa = new Label();
            btnDelete = new Button();
            btnSearch = new Button();
            txtKeyword = new TextBox();
            dgvearchResult = new DataGridView();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            dgvStudentList = new DataGridView();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            ((System.ComponentModel.ISupportInitialize)dgvearchResult).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStudentList).BeginInit();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(75, 121);
            lblName.Name = "lblName";
            lblName.Size = new Size(52, 20);
            lblName.TabIndex = 2;
            lblName.Text = "Name:";
            // 
            // lblAddres
            // 
            lblAddres.AutoSize = true;
            lblAddres.Location = new Point(62, 164);
            lblAddres.Name = "lblAddres";
            lblAddres.Size = new Size(65, 20);
            lblAddres.TabIndex = 3;
            lblAddres.Text = "Address:";
            // 
            // txtName
            // 
            txtName.Location = new Point(143, 118);
            txtName.Name = "txtName";
            txtName.Size = new Size(176, 27);
            txtName.TabIndex = 1;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(143, 161);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(176, 27);
            txtAddress.TabIndex = 2;
            // 
            // txtId
            // 
            txtId.Location = new Point(143, 73);
            txtId.Name = "txtId";
            txtId.Size = new Size(176, 27);
            txtId.TabIndex = 0;
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Location = new Point(96, 76);
            lblId.Name = "lblId";
            lblId.Size = new Size(31, 20);
            lblId.TabIndex = 1;
            lblId.Text = "ID: ";
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(169, 268);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(101, 41);
            btnUpdate.TabIndex = 5;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += UpdataStudent;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(53, 268);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(110, 41);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += AddStudent;
            // 
            // txtGpa
            // 
            txtGpa.Location = new Point(143, 215);
            txtGpa.Name = "txtGpa";
            txtGpa.Size = new Size(176, 27);
            txtGpa.TabIndex = 3;
            // 
            // lblGpa
            // 
            lblGpa.AutoSize = true;
            lblGpa.Location = new Point(88, 218);
            lblGpa.Name = "lblGpa";
            lblGpa.Size = new Size(39, 20);
            lblGpa.TabIndex = 4;
            lblGpa.Text = "Gpa:";
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.LightCoral;
            btnDelete.Location = new Point(286, 268);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(102, 41);
            btnDelete.TabIndex = 6;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += DeleteAStudent;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(0, 192, 0);
            btnSearch.Location = new Point(20, 26);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(116, 51);
            btnSearch.TabIndex = 1;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += SearchStudents;
            // 
            // txtKeyword
            // 
            txtKeyword.Location = new Point(145, 37);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.Size = new Size(201, 27);
            txtKeyword.TabIndex = 0;
            // 
            // dgvearchResult
            // 
            dgvearchResult.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvearchResult.Location = new Point(417, 299);
            dgvearchResult.Name = "dgvearchResult";
            dgvearchResult.RowHeadersWidth = 51;
            dgvearchResult.Size = new Size(617, 128);
            dgvearchResult.TabIndex = 9;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnSearch);
            groupBox1.Controls.Add(txtKeyword);
            groupBox1.Location = new Point(42, 354);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(379, 91);
            groupBox1.TabIndex = 7;
            groupBox1.TabStop = false;
            groupBox1.Text = "Search";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dgvStudentList);
            groupBox2.Controls.Add(dgvearchResult);
            groupBox2.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(25, 18);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1060, 519);
            groupBox2.TabIndex = 10;
            groupBox2.TabStop = false;
            groupBox2.Text = "Student Management System";
            // 
            // dgvStudentList
            // 
            dgvStudentList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudentList.Location = new Point(417, 55);
            dgvStudentList.Name = "dgvStudentList";
            dgvStudentList.RowHeadersWidth = 51;
            dgvStudentList.Size = new Size(617, 236);
            dgvStudentList.TabIndex = 10;
            dgvStudentList.SelectionChanged += ViewStudent;
            // 
            // ListStudents
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1099, 549);
            Controls.Add(btnDelete);
            Controls.Add(txtGpa);
            Controls.Add(lblGpa);
            Controls.Add(btnAdd);
            Controls.Add(btnUpdate);
            Controls.Add(txtId);
            Controls.Add(lblId);
            Controls.Add(txtAddress);
            Controls.Add(txtName);
            Controls.Add(lblAddres);
            Controls.Add(lblName);
            Controls.Add(groupBox1);
            Controls.Add(groupBox2);
            Name = "ListStudents";
            Text = "Student management system";
            FormClosed += KillApp;
            ((System.ComponentModel.ISupportInitialize)dgvearchResult).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvStudentList).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblName;
        private Label lblAddres;
        private TextBox txtName;
        private TextBox txtAddress;
        private TextBox txtId;
        private Label lblId;
        private Button btnUpdate;
        private Button btnAdd;
        private TextBox txtGpa;
        private Label lblGpa;
        private Button btnDelete;
        private Button btnSearch;
        private TextBox txtKeyword;
        private DataGridView dgvearchResult;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private DataGridView dgvStudentList;
    }
}
