namespace BookStore_NGBao
{
    partial class BookManager
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            txtPrice = new TextBox();
            txtQuantity = new TextBox();
            txtDecription = new TextBox();
            label3 = new Label();
            dtpReleasedDate = new DateTimePicker();
            label11 = new Label();
            txtName = new TextBox();
            label2 = new Label();
            txtID = new TextBox();
            label1 = new Label();
            groupBox2 = new GroupBox();
            btnExit = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnAdd = new Button();
            groupBox3 = new GroupBox();
            btnSearch = new Button();
            txtKeyWord = new TextBox();
            label6 = new Label();
            dgvBookList = new DataGridView();
            label4 = new Label();
            label5 = new Label();
            cboCategory = new ComboBox();
            txtAuthor = new TextBox();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            sqlCommand1 = new Microsoft.Data.SqlClient.SqlCommand();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBookList).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtPrice);
            groupBox1.Controls.Add(txtQuantity);
            groupBox1.Controls.Add(txtDecription);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(dtpReleasedDate);
            groupBox1.Controls.Add(label11);
            groupBox1.Controls.Add(txtName);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtID);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(22, 98);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(520, 428);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Book Info";
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(346, 271);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(161, 27);
            txtPrice.TabIndex = 5;
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new Point(130, 273);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(150, 27);
            txtQuantity.TabIndex = 4;
            // 
            // txtDecription
            // 
            txtDecription.Location = new Point(130, 124);
            txtDecription.Multiline = true;
            txtDecription.Name = "txtDecription";
            txtDecription.ScrollBars = ScrollBars.Vertical;
            txtDecription.Size = new Size(223, 84);
            txtDecription.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(16, 154);
            label3.Name = "label3";
            label3.Size = new Size(88, 20);
            label3.TabIndex = 26;
            label3.Text = "Description:";
            // 
            // dtpReleasedDate
            // 
            dtpReleasedDate.Format = DateTimePickerFormat.Custom;
            dtpReleasedDate.Location = new Point(128, 226);
            dtpReleasedDate.MaxDate = new DateTime(2030, 5, 14, 0, 0, 0, 0);
            dtpReleasedDate.Name = "dtpReleasedDate";
            dtpReleasedDate.Size = new Size(223, 27);
            dtpReleasedDate.TabIndex = 3;
            dtpReleasedDate.Value = new DateTime(2025, 12, 10, 0, 0, 0, 0);
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(10, 230);
            label11.Name = "label11";
            label11.Size = new Size(108, 20);
            label11.TabIndex = 24;
            label11.Text = "Released Date:";
            // 
            // txtName
            // 
            txtName.Location = new Point(125, 83);
            txtName.Name = "txtName";
            txtName.Size = new Size(346, 27);
            txtName.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(52, 83);
            label2.Name = "label2";
            label2.Size = new Size(52, 20);
            label2.TabIndex = 2;
            label2.Text = "Name:";
            // 
            // txtID
            // 
            txtID.Location = new Point(125, 40);
            txtID.Name = "txtID";
            txtID.Size = new Size(125, 27);
            txtID.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(77, 43);
            label1.Name = "label1";
            label1.Size = new Size(27, 20);
            label1.TabIndex = 0;
            label1.Text = "ID:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnExit);
            groupBox2.Controls.Add(btnDelete);
            groupBox2.Controls.Add(btnUpdate);
            groupBox2.Controls.Add(btnAdd);
            groupBox2.Location = new Point(22, 546);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(529, 108);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Tasks";
            // 
            // btnExit
            // 
            btnExit.Location = new Point(406, 50);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(94, 29);
            btnExit.TabIndex = 4;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(273, 50);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 29);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(138, 50);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(94, 29);
            btnUpdate.TabIndex = 2;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(17, 50);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 29);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(btnSearch);
            groupBox3.Controls.Add(txtKeyWord);
            groupBox3.Controls.Add(label6);
            groupBox3.Location = new Point(604, 98);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(513, 108);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Search";
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.Salmon;
            btnSearch.Location = new Point(389, 48);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(94, 29);
            btnSearch.TabIndex = 8;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // txtKeyWord
            // 
            txtKeyWord.Location = new Point(86, 50);
            txtKeyWord.Name = "txtKeyWord";
            txtKeyWord.Size = new Size(273, 27);
            txtKeyWord.TabIndex = 1;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(19, 51);
            label6.Name = "label6";
            label6.Size = new Size(52, 20);
            label6.TabIndex = 6;
            label6.Text = "Name:";
            // 
            // dgvBookList
            // 
            dgvBookList.BackgroundColor = SystemColors.ControlLightLight;
            dgvBookList.BorderStyle = BorderStyle.Fixed3D;
            dgvBookList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBookList.GridColor = SystemColors.Info;
            dgvBookList.Location = new Point(561, 243);
            dgvBookList.Name = "dgvBookList";
            dgvBookList.RowHeadersWidth = 51;
            dgvBookList.Size = new Size(581, 411);
            dgvBookList.TabIndex = 3;
            dgvBookList.SelectionChanged += dgvBookList_SelectionChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(574, 217);
            label4.Name = "label4";
            label4.Size = new Size(69, 20);
            label4.TabIndex = 6;
            label4.Text = "Book List";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(32, 21);
            label5.Name = "label5";
            label5.Size = new Size(299, 54);
            label5.TabIndex = 7;
            label5.Text = "Book Manager";
            // 
            // cboCategory
            // 
            cboCategory.FormattingEnabled = true;
            cboCategory.Location = new Point(147, 467);
            cboCategory.Name = "cboCategory";
            cboCategory.Size = new Size(237, 28);
            cboCategory.TabIndex = 1;
            // 
            // txtAuthor
            // 
            txtAuthor.Location = new Point(147, 417);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(237, 27);
            txtAuthor.TabIndex = 0;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(64, 470);
            label7.Name = "label7";
            label7.Size = new Size(72, 20);
            label7.TabIndex = 19;
            label7.Text = "Category:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(79, 417);
            label8.Name = "label8";
            label8.Size = new Size(57, 20);
            label8.TabIndex = 18;
            label8.Text = "Author:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(318, 371);
            label9.Name = "label9";
            label9.Size = new Size(44, 20);
            label9.TabIndex = 17;
            label9.Text = "Price:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(74, 371);
            label10.Name = "label10";
            label10.Size = new Size(68, 20);
            label10.TabIndex = 16;
            label10.Text = "Quantity:";
            // 
            // sqlCommand1
            // 
            sqlCommand1.CommandTimeout = 30;
            sqlCommand1.EnableOptimizedParameterBinding = false;
            // 
            // BookManager
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(1154, 672);
            Controls.Add(cboCategory);
            Controls.Add(txtAuthor);
            Controls.Add(label7);
            Controls.Add(label8);
            Controls.Add(label9);
            Controls.Add(label10);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(dgvBookList);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "BookManager";
            StartPosition = FormStartPosition.CenterParent;
            Text = "BookManager";
            FormClosed += BookManager_FormClosed;
            Load += BookManager_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBookList).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private DataGridView dgvBookList;
        private TextBox txtName;
        private Label label2;
        private TextBox txtID;
        private Label label1;
        private Button btnExit;
        private Button btnDelete;
        private Button btnUpdate;
        private Button btnAdd;
        private Label label4;
        private TextBox txtKeyWord;
        private Label label6;
        private Label label5;
        private Button btnSearch;
        private ComboBox cboCategory;
        private TextBox txtAuthor;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private DateTimePicker dtpReleasedDate;
        private Label label11;
        private TextBox txtPrice;
        private TextBox txtQuantity;
        private TextBox txtDecription;
        private Label label3;
        private Microsoft.Data.SqlClient.SqlCommand sqlCommand1;
    }
}