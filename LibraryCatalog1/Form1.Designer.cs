namespace LibraryCatalog1
{
    partial class LibraryCatalog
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
            txtISBN = new TextBox();
            txtTitle = new TextBox();
            txtAuthor = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            cmbCategory = new ComboBox();
            chkAvailable = new CheckBox();
            btnAddBook = new Button();
            btnUpdateBook = new Button();
            btnClearInputs = new Button();
            dgBooks = new DataGridView();
            groupBox1 = new GroupBox();
            chkConfirmDelete = new CheckBox();
            btnClearAll = new Button();
            btnRemoveSelected = new Button();
            groupBox2 = new GroupBox();
            btnResetFilter = new Button();
            btnApplyFilter = new Button();
            label7 = new Label();
            cmbFilterCategory = new ComboBox();
            txtSearch = new TextBox();
            label6 = new Label();
            lblUpdate = new ToolStrip();
            lblTotalBooks = new ToolStripLabel();
            lblStatus = new ToolStripLabel();
            lblError = new ToolStripLabel();
            CSVBUTTON = new Button();
            ((System.ComponentModel.ISupportInitialize)dgBooks).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            lblUpdate.SuspendLayout();
            SuspendLayout();
            // 
            // txtISBN
            // 
            txtISBN.Location = new Point(100, 45);
            txtISBN.Name = "txtISBN";
            txtISBN.Size = new Size(232, 23);
            txtISBN.TabIndex = 0;
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(100, 74);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(232, 23);
            txtTitle.TabIndex = 1;
            // 
            // txtAuthor
            // 
            txtAuthor.Location = new Point(100, 103);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(232, 23);
            txtAuthor.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(46, 53);
            label1.Name = "label1";
            label1.Size = new Size(32, 15);
            label1.TabIndex = 3;
            label1.Text = "ISBN";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(46, 82);
            label2.Name = "label2";
            label2.Size = new Size(29, 15);
            label2.TabIndex = 4;
            label2.Text = "Title";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(46, 111);
            label3.Name = "label3";
            label3.Size = new Size(44, 15);
            label3.TabIndex = 5;
            label3.Text = "Author";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Stencil Std", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(66, 9);
            label4.Name = "label4";
            label4.Size = new Size(281, 25);
            label4.TabIndex = 6;
            label4.Text = "Library Catalog System";
            label4.Click += label4_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(35, 140);
            label5.Name = "label5";
            label5.Size = new Size(55, 15);
            label5.TabIndex = 7;
            label5.Text = "Category";
            // 
            // cmbCategory
            // 
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Items.AddRange(new object[] { "Fiction", "Non-Fiction", "Science", "History", "Music", "Drama", "Comedy" });
            cmbCategory.Location = new Point(100, 132);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(232, 23);
            cmbCategory.TabIndex = 8;
            // 
            // chkAvailable
            // 
            chkAvailable.AutoSize = true;
            chkAvailable.Location = new Point(100, 161);
            chkAvailable.Name = "chkAvailable";
            chkAvailable.Size = new Size(85, 19);
            chkAvailable.TabIndex = 9;
            chkAvailable.Text = "Is Available";
            chkAvailable.UseVisualStyleBackColor = true;
            // 
            // btnAddBook
            // 
            btnAddBook.Location = new Point(35, 196);
            btnAddBook.Name = "btnAddBook";
            btnAddBook.Size = new Size(105, 23);
            btnAddBook.TabIndex = 10;
            btnAddBook.Text = "Add Book";
            btnAddBook.UseVisualStyleBackColor = true;
            btnAddBook.Click += btnAddBook_Click;
            // 
            // btnUpdateBook
            // 
            btnUpdateBook.Location = new Point(146, 196);
            btnUpdateBook.Name = "btnUpdateBook";
            btnUpdateBook.Size = new Size(105, 23);
            btnUpdateBook.TabIndex = 11;
            btnUpdateBook.Text = "Update Book";
            btnUpdateBook.UseVisualStyleBackColor = true;
            btnUpdateBook.Click += btnUpdateBook_Click;
            // 
            // btnClearInputs
            // 
            btnClearInputs.Location = new Point(257, 196);
            btnClearInputs.Name = "btnClearInputs";
            btnClearInputs.Size = new Size(105, 23);
            btnClearInputs.TabIndex = 12;
            btnClearInputs.Text = "Clear Inputs";
            btnClearInputs.UseVisualStyleBackColor = true;
            // 
            // dgBooks
            // 
            dgBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgBooks.Location = new Point(446, 103);
            dgBooks.Name = "dgBooks";
            dgBooks.Size = new Size(504, 381);
            dgBooks.TabIndex = 13;
            dgBooks.CellClick += dgBooks_CellClick;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(chkConfirmDelete);
            groupBox1.Controls.Add(btnClearAll);
            groupBox1.Controls.Add(btnRemoveSelected);
            groupBox1.Location = new Point(35, 251);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(185, 104);
            groupBox1.TabIndex = 14;
            groupBox1.TabStop = false;
            groupBox1.Text = "Action Management";
            // 
            // chkConfirmDelete
            // 
            chkConfirmDelete.AutoSize = true;
            chkConfirmDelete.Location = new Point(31, 70);
            chkConfirmDelete.Name = "chkConfirmDelete";
            chkConfirmDelete.Size = new Size(111, 19);
            chkConfirmDelete.TabIndex = 2;
            chkConfirmDelete.Text = "Confirm Delete?";
            chkConfirmDelete.UseVisualStyleBackColor = true;
            // 
            // btnClearAll
            // 
            btnClearAll.Location = new Point(92, 22);
            btnClearAll.Name = "btnClearAll";
            btnClearAll.Size = new Size(75, 42);
            btnClearAll.TabIndex = 1;
            btnClearAll.Text = "Clear All";
            btnClearAll.UseVisualStyleBackColor = true;
            // 
            // btnRemoveSelected
            // 
            btnRemoveSelected.Location = new Point(11, 22);
            btnRemoveSelected.Name = "btnRemoveSelected";
            btnRemoveSelected.Size = new Size(75, 42);
            btnRemoveSelected.TabIndex = 0;
            btnRemoveSelected.Text = "Remove Selected";
            btnRemoveSelected.UseVisualStyleBackColor = true;
            btnRemoveSelected.Click += btnRemoveSelected_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnResetFilter);
            groupBox2.Controls.Add(btnApplyFilter);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(cmbFilterCategory);
            groupBox2.Controls.Add(txtSearch);
            groupBox2.Controls.Add(label6);
            groupBox2.Location = new Point(446, 9);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(504, 88);
            groupBox2.TabIndex = 15;
            groupBox2.TabStop = false;
            groupBox2.Text = "Filtering  and Searching";
            // 
            // btnResetFilter
            // 
            btnResetFilter.Location = new Point(396, 44);
            btnResetFilter.Name = "btnResetFilter";
            btnResetFilter.Size = new Size(95, 23);
            btnResetFilter.TabIndex = 5;
            btnResetFilter.Text = "Reset Filter";
            btnResetFilter.UseVisualStyleBackColor = true;
            btnResetFilter.Click += btnResetFilter_Click;
            // 
            // btnApplyFilter
            // 
            btnApplyFilter.Location = new Point(286, 44);
            btnApplyFilter.Name = "btnApplyFilter";
            btnApplyFilter.Size = new Size(95, 23);
            btnApplyFilter.TabIndex = 4;
            btnApplyFilter.Text = "Apply Filter";
            btnApplyFilter.UseVisualStyleBackColor = true;
            btnApplyFilter.Click += btnApplyFilter_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(175, 19);
            label7.Name = "label7";
            label7.Size = new Size(42, 15);
            label7.TabIndex = 3;
            label7.Text = "Search";
            // 
            // cmbFilterCategory
            // 
            cmbFilterCategory.FormattingEnabled = true;
            cmbFilterCategory.Items.AddRange(new object[] { "Fiction", "Non-Fiction", "Science", "History", "Music", "Drama", "Comedy" });
            cmbFilterCategory.Location = new Point(6, 44);
            cmbFilterCategory.Name = "cmbFilterCategory";
            cmbFilterCategory.Size = new Size(121, 23);
            cmbFilterCategory.TabIndex = 2;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(147, 44);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(121, 23);
            txtSearch.TabIndex = 1;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(34, 19);
            label6.Name = "label6";
            label6.Size = new Size(55, 15);
            label6.TabIndex = 0;
            label6.Text = "Category";
            label6.Click += label6_Click;
            // 
            // lblUpdate
            // 
            lblUpdate.Dock = DockStyle.Bottom;
            lblUpdate.Items.AddRange(new ToolStripItem[] { lblTotalBooks, lblStatus, lblError });
            lblUpdate.Location = new Point(0, 471);
            lblUpdate.Name = "lblUpdate";
            lblUpdate.Size = new Size(962, 25);
            lblUpdate.TabIndex = 16;
            lblUpdate.Text = "toolStrip1";
            lblUpdate.ItemClicked += lblUpdate_ItemClicked;
            // 
            // lblTotalBooks
            // 
            lblTotalBooks.Name = "lblTotalBooks";
            lblTotalBooks.Size = new Size(0, 22);
            // 
            // lblStatus
            // 
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(0, 22);
            // 
            // lblError
            // 
            lblError.ForeColor = Color.Red;
            lblError.Name = "lblError";
            lblError.Size = new Size(0, 22);
            // 
            // CSVBUTTON
            // 
            CSVBUTTON.Location = new Point(104, 383);
            CSVBUTTON.Name = "CSVBUTTON";
            CSVBUTTON.Size = new Size(98, 23);
            CSVBUTTON.TabIndex = 17;
            CSVBUTTON.Text = "CSV BUTTON";
            CSVBUTTON.UseVisualStyleBackColor = true;
            CSVBUTTON.Click += CSVBUTTON_Click;
            // 
            // LibraryCatalog
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(962, 496);
            Controls.Add(CSVBUTTON);
            Controls.Add(lblUpdate);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(dgBooks);
            Controls.Add(btnClearInputs);
            Controls.Add(btnUpdateBook);
            Controls.Add(btnAddBook);
            Controls.Add(chkAvailable);
            Controls.Add(cmbCategory);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtAuthor);
            Controls.Add(txtTitle);
            Controls.Add(txtISBN);
            Name = "LibraryCatalog";
            Text = " Library Catalog";
            ((System.ComponentModel.ISupportInitialize)dgBooks).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            lblUpdate.ResumeLayout(false);
            lblUpdate.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtISBN;
        private TextBox txtTitle;
        private TextBox txtAuthor;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private ComboBox cmbCategory;
        private CheckBox chkAvailable;
        private Button btnAddBook;
        private Button btnUpdateBook;
        private Button btnClearInputs;
        private DataGridView dgBooks;
        private GroupBox groupBox1;
        private CheckBox chkConfirmDelete;
        private Button btnClearAll;
        private Button btnRemoveSelected;
        private GroupBox groupBox2;
        private TextBox txtSearch;
        private Label label6;
        private ComboBox cmbFilterCategory;
        private Button btnResetFilter;
        private Button btnApplyFilter;
        private Label label7;
        private ToolStrip lblUpdate;
        private ToolStripLabel lblTotalBooks;
        private ToolStripLabel lblStatus;
        private ToolStripLabel lblError;
        private Button CSVBUTTON;
    }
}
