namespace BookManager
{
    partial class CreateUpdateBookForm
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
            btnSave = new Button();
            txtPrice = new TextBox();
            txtQuantity = new TextBox();
            dtpReleasedDate = new DateTimePicker();
            cboCategory = new ComboBox();
            txtAuthor = new TextBox();
            label7 = new Label();
            label8 = new Label();
            label6 = new Label();
            label5 = new Label();
            lblFormTitle = new Label();
            printDocument1 = new System.Drawing.Printing.PrintDocument();
            label4 = new Label();
            txtDecription = new TextBox();
            txtName = new TextBox();
            label2 = new Label();
            txtID = new TextBox();
            label1 = new Label();
            btnCancel = new Button();
            label3 = new Label();
            groupBox1 = new GroupBox();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // btnSave
            // 
            btnSave.BackColor = SystemColors.MenuHighlight;
            btnSave.Location = new Point(434, 609);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 29);
            btnSave.TabIndex = 11;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(357, 320);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(161, 27);
            txtPrice.TabIndex = 10;
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new Point(128, 318);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(150, 27);
            txtQuantity.TabIndex = 9;
            // 
            // dtpReleasedDate
            // 
            dtpReleasedDate.Format = DateTimePickerFormat.Custom;
            dtpReleasedDate.Location = new Point(125, 265);
            dtpReleasedDate.Name = "dtpReleasedDate";
            dtpReleasedDate.Size = new Size(223, 27);
            dtpReleasedDate.TabIndex = 16;
            // 
            // cboCategory
            // 
            cboCategory.FormattingEnabled = true;
            cboCategory.Location = new Point(125, 436);
            cboCategory.Name = "cboCategory";
            cboCategory.Size = new Size(237, 28);
            cboCategory.TabIndex = 13;
            // 
            // txtAuthor
            // 
            txtAuthor.Location = new Point(125, 377);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(237, 27);
            txtAuthor.TabIndex = 12;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(42, 439);
            label7.Name = "label7";
            label7.Size = new Size(72, 20);
            label7.TabIndex = 11;
            label7.Text = "Category:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(57, 377);
            label8.Name = "label8";
            label8.Size = new Size(57, 20);
            label8.TabIndex = 10;
            label8.Text = "Author:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(307, 323);
            label6.Name = "label6";
            label6.Size = new Size(44, 20);
            label6.TabIndex = 9;
            label6.Text = "Price:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(52, 323);
            label5.Name = "label5";
            label5.Size = new Size(68, 20);
            label5.TabIndex = 8;
            label5.Text = "Quantity:";
            // 
            // lblFormTitle
            // 
            lblFormTitle.AutoSize = true;
            lblFormTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFormTitle.Location = new Point(27, 17);
            lblFormTitle.Name = "lblFormTitle";
            lblFormTitle.Size = new Size(382, 54);
            lblFormTitle.TabIndex = 10;
            lblFormTitle.Text = "Add | Update Book";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(9, 270);
            label4.Name = "label4";
            label4.Size = new Size(108, 20);
            label4.TabIndex = 7;
            label4.Text = "Released Date:";
            // 
            // txtDecription
            // 
            txtDecription.Location = new Point(125, 146);
            txtDecription.Multiline = true;
            txtDecription.Name = "txtDecription";
            txtDecription.ScrollBars = ScrollBars.Vertical;
            txtDecription.Size = new Size(237, 100);
            txtDecription.TabIndex = 6;
            // 
            // txtName
            // 
            txtName.Location = new Point(125, 107);
            txtName.Name = "txtName";
            txtName.Size = new Size(414, 27);
            txtName.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(52, 107);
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
            txtID.TabIndex = 1;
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
            // btnCancel
            // 
            btnCancel.BackColor = Color.IndianRed;
            btnCancel.Location = new Point(539, 609);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(94, 29);
            btnCancel.TabIndex = 12;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(34, 161);
            label3.Name = "label3";
            label3.Size = new Size(88, 20);
            label3.TabIndex = 4;
            label3.Text = "Description:";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.Chartreuse;
            groupBox1.Controls.Add(txtPrice);
            groupBox1.Controls.Add(txtQuantity);
            groupBox1.Controls.Add(dtpReleasedDate);
            groupBox1.Controls.Add(cboCategory);
            groupBox1.Controls.Add(txtAuthor);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txtDecription);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtName);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtID);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(33, 82);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(619, 498);
            groupBox1.TabIndex = 9;
            groupBox1.TabStop = false;
            groupBox1.Text = "Book Info";
            // 
            // CreateUpdateBookForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(686, 652);
            Controls.Add(btnSave);
            Controls.Add(lblFormTitle);
            Controls.Add(btnCancel);
            Controls.Add(groupBox1);
            Name = "CreateUpdateBookForm";
            Text = "CreateUpdateBookForm";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSave;
        private TextBox txtPrice;
        private TextBox txtQuantity;
        private DateTimePicker dtpReleasedDate;
        private ComboBox cboCategory;
        private TextBox txtAuthor;
        private Label label7;
        private Label label8;
        private Label label6;
        private Label label5;
        private Label lblFormTitle;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private Label label4;
        private TextBox txtDecription;
        private TextBox txtName;
        private Label label2;
        private TextBox txtID;
        private Label label1;
        private Button btnCancel;
        private Label label3;
        private GroupBox groupBox1;
    }
}