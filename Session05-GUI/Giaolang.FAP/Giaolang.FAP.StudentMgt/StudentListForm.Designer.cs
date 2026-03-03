namespace Giaolang.FAP.StudentMgt
{
    partial class StudentListForm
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
            btnSayHello = new Button();
            btnExit = new Button();
            dlgOpenFile = new OpenFileDialog();
            btnImage = new Button();
            picAvatar = new PictureBox();
            lblFileName = new Label();
            pnlImage = new Panel();
            dgvStudentList = new DataGridView();
            btnLoadData = new Button();
            lblId = new Label();
            txtId = new TextBox();
            txtName = new TextBox();
            txtAddress = new TextBox();
            lblName = new Label();
            lblAddress = new Label();
            rgbStudent = new GroupBox();
            btnAddnew = new Button();
            btnSearch = new Button();
            dgvResult = new DataGridView();
            txtKeyword = new TextBox();
            ((System.ComponentModel.ISupportInitialize)picAvatar).BeginInit();
            pnlImage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStudentList).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvResult).BeginInit();
            SuspendLayout();
            // 
            // btnSayHello
            // 
            btnSayHello.Location = new Point(73, 39);
            btnSayHello.Name = "btnSayHello";
            btnSayHello.Size = new Size(94, 29);
            btnSayHello.TabIndex = 0;
            btnSayHello.Text = "Say Hello";
            btnSayHello.UseVisualStyleBackColor = true;
            btnSayHello.Click += SayHello;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(197, 39);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(94, 29);
            btnExit.TabIndex = 1;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += SayGoodBye;
            // 
            // dlgOpenFile
            // 
            dlgOpenFile.Filter = "JPEG files |*.jpg;*.jpeg|PNG file|*.png";
            dlgOpenFile.FileOk += openFileDialog1_FileOk;
            // 
            // btnImage
            // 
            btnImage.Location = new Point(73, 98);
            btnImage.Name = "btnImage";
            btnImage.Size = new Size(145, 29);
            btnImage.TabIndex = 2;
            btnImage.Text = "Choose image";
            btnImage.UseVisualStyleBackColor = true;
            btnImage.Click += OpenImage;
            // 
            // picAvatar
            // 
            picAvatar.BorderStyle = BorderStyle.Fixed3D;
            picAvatar.Location = new Point(17, 18);
            picAvatar.Name = "picAvatar";
            picAvatar.Size = new Size(435, 286);
            picAvatar.SizeMode = PictureBoxSizeMode.AutoSize;
            picAvatar.TabIndex = 3;
            picAvatar.TabStop = false;
            // 
            // lblFileName
            // 
            lblFileName.AutoSize = true;
            lblFileName.Location = new Point(252, 101);
            lblFileName.Name = "lblFileName";
            lblFileName.Size = new Size(58, 20);
            lblFileName.TabIndex = 4;
            lblFileName.Text = "Image: ";
            // 
            // pnlImage
            // 
            pnlImage.AutoScroll = true;
            pnlImage.Controls.Add(picAvatar);
            pnlImage.Location = new Point(12, 133);
            pnlImage.Name = "pnlImage";
            pnlImage.Size = new Size(319, 201);
            pnlImage.TabIndex = 5;
            // 
            // dgvStudentList
            // 
            dgvStudentList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudentList.Location = new Point(354, 313);
            dgvStudentList.Name = "dgvStudentList";
            dgvStudentList.RowHeadersWidth = 51;
            dgvStudentList.Size = new Size(485, 243);
            dgvStudentList.TabIndex = 6;
            dgvStudentList.SelectionChanged += ShowAStudent;
            // 
            // btnLoadData
            // 
            btnLoadData.Location = new Point(345, 216);
            btnLoadData.Name = "btnLoadData";
            btnLoadData.Size = new Size(124, 48);
            btnLoadData.TabIndex = 7;
            btnLoadData.Text = "Load data";
            btnLoadData.UseVisualStyleBackColor = true;
            btnLoadData.Click += LoadData;
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Location = new Point(504, 110);
            lblId.Name = "lblId";
            lblId.Size = new Size(31, 20);
            lblId.TabIndex = 8;
            lblId.Text = "ID: ";
            // 
            // txtId
            // 
            txtId.Location = new Point(603, 103);
            txtId.Name = "txtId";
            txtId.Size = new Size(236, 27);
            txtId.TabIndex = 9;
            // 
            // txtName
            // 
            txtName.Location = new Point(603, 153);
            txtName.Name = "txtName";
            txtName.Size = new Size(236, 27);
            txtName.TabIndex = 10;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(603, 209);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(236, 27);
            txtAddress.TabIndex = 11;
            txtAddress.TextChanged += txtAddress_TextChanged;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(504, 160);
            lblName.Name = "lblName";
            lblName.Size = new Size(56, 20);
            lblName.TabIndex = 13;
            lblName.Text = "Name: ";
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Location = new Point(504, 216);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(65, 20);
            lblAddress.TabIndex = 14;
            lblAddress.Text = "Address:";
            // 
            // rgbStudent
            // 
            rgbStudent.BackColor = SystemColors.ActiveCaption;
            rgbStudent.FlatStyle = FlatStyle.System;
            rgbStudent.Location = new Point(475, 73);
            rgbStudent.Name = "rgbStudent";
            rgbStudent.Size = new Size(384, 200);
            rgbStudent.TabIndex = 15;
            rgbStudent.TabStop = false;
            rgbStudent.Text = " Student info ";
            rgbStudent.Enter += rgbStudent_Enter;
            // 
            // btnAddnew
            // 
            btnAddnew.Location = new Point(345, 110);
            btnAddnew.Name = "btnAddnew";
            btnAddnew.Size = new Size(124, 48);
            btnAddnew.TabIndex = 16;
            btnAddnew.Text = "Add new";
            btnAddnew.UseVisualStyleBackColor = true;
            btnAddnew.Click += AddNewStudent;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(891, 246);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(111, 38);
            btnSearch.TabIndex = 17;
            btnSearch.Text = "Search name";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += SearchStudent;
            // 
            // dgvResult
            // 
            dgvResult.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvResult.Location = new Point(875, 313);
            dgvResult.Name = "dgvResult";
            dgvResult.RowHeadersWidth = 51;
            dgvResult.Size = new Size(388, 243);
            dgvResult.TabIndex = 18;
            // 
            // txtKeyword
            // 
            txtKeyword.Location = new Point(1020, 251);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.Size = new Size(236, 27);
            txtKeyword.TabIndex = 20;
            // 
            // StudentListForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1345, 767);
            Controls.Add(txtKeyword);
            Controls.Add(dgvResult);
            Controls.Add(btnSearch);
            Controls.Add(btnAddnew);
            Controls.Add(lblAddress);
            Controls.Add(lblName);
            Controls.Add(txtAddress);
            Controls.Add(txtName);
            Controls.Add(txtId);
            Controls.Add(lblId);
            Controls.Add(btnLoadData);
            Controls.Add(dgvStudentList);
            Controls.Add(pnlImage);
            Controls.Add(lblFileName);
            Controls.Add(btnImage);
            Controls.Add(btnExit);
            Controls.Add(btnSayHello);
            Controls.Add(rgbStudent);
            Name = "StudentListForm";
            Text = "Student List";
            Load += StudentListForm_Load;
            ((System.ComponentModel.ISupportInitialize)picAvatar).EndInit();
            pnlImage.ResumeLayout(false);
            pnlImage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStudentList).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvResult).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSayHello;
        private Button btnExit;
        private OpenFileDialog dlgOpenFile;
        private Button btnImage;
        private PictureBox picAvatar;
        private Label lblFileName;
        private Panel pnlImage;
        private DataGridView dgvStudentList;
        private Button btnLoadData;
        private Label lblId;
        private TextBox txtId;
        private TextBox txtName;
        private TextBox txtAddress;
        private Label lblName;
        private Label lblAddress;
        private GroupBox rgbStudent;
        private Button btnAddnew;
        private Button btnSearch;
        private DataGridView dgvResult;
        private TextBox txtKeyword;
    }
}
