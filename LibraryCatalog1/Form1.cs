using System.Diagnostics;
using System.Text;
using System.Windows.Forms;

namespace LibraryCatalog1
{
    public partial class LibraryCatalog : Form
    {
        private readonly List<Book> _catalog = new List<Book>();
        public LibraryCatalog()
        {
            InitializeComponent();
            _catalog.Add(new Book
            {
                ISBN = "1",
                Title = "Harry Potter",
                Author = "JK Rowling",
                Category = "Fiction",
                IsAvailable = true,
            });

            DisplayStatus("Ready");
            DisplayTotalBooks();
            dgBooks.DataSource = _catalog;


        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void btnAddBook_Click(object sender, EventArgs e)

        {
            if (string.IsNullOrEmpty(txtISBN.Text))
            {
                lblError.Text = "ISBN is empty";
            }
            if (string.IsNullOrEmpty(txtTitle.Text))
            {
                lblError.Text = "Title is empty";
            }
            if (string.IsNullOrEmpty(txtAuthor.Text))
            {
                lblError.Text = "Author is empty";
            }
            if (string.IsNullOrEmpty(cmbCategory.Text))
            {
                lblError.Text = "Category is empty";
            }

            if (_catalog.Any(m => m.ISBN.Equals(txtISBN.Text)))
            {
                lblError.Text = "ISBN Already Exist";
                return;
            }
            _catalog.Add(new Book
            {
                ISBN = txtISBN.Text,
                Title = txtTitle.Text,
                Author = txtAuthor.Text,
                Category = cmbCategory.Text,
                IsAvailable = true,
            });

            dgBooks.DataSource = null;
            dgBooks.DataSource = _catalog;
            lblTotalBooks.Text = string.Format("Total Books: {0}", _catalog.Count.ToString());

            RefreshDataGrid();
            DisplayStatus("Book Added");
            ClearContents();
        }

        private void lblUpdate_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }



        private void dgBooks_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            var worIndex = e.RowIndex;
            string isbn = dgBooks.Rows[e.RowIndex].Cells[0].Value.ToString();

            Book book = _catalog.First(m => m.ISBN == isbn);

            txtISBN.Text = book.ISBN;
            txtTitle.Text = book.Title;
            txtAuthor.Text = book.Author;
            cmbCategory.Text = book.Category;
            chkAvailable.Checked = book.IsAvailable;

            txtISBN.Enabled = false;
        }

        private void btnUpdateBook_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtISBN.Text))
            {
                lblError.Text = "Please Select book First";
                return;
            }

            Book book = _catalog.First(m => m.ISBN == txtISBN.Text);
            book.Title = txtTitle.Text;
            book.Author = txtAuthor.Text;
            book.Category = cmbCategory.Text;
            book.IsAvailable = chkAvailable.Checked;

            Refresh();
            DisplayStatus("Book Update");
            ClearContents();
            //ClearContents();

        }
        private void ClearContents()
        {
            txtISBN.Clear();
            txtTitle.Clear();
            txtAuthor.Clear();
            chkAvailable.Checked = false;
            chkConfirmDelete.Checked = false;
            lblError.Text = String.Empty;
        }

        private void DisplayStatus(string message)
        {
            lblStatus.Text = message;

        }

        private void RefreshDataGrid()
        {
            dgBooks.DataSource = null;
            dgBooks.DataSource = _catalog;
        }

        private void DisplayTotalBooks()
        {
            lblTotalBooks.Text = string.Format("Total Books: {0}", _catalog.Count.ToString());
        }

        private void btnRemoveSelected_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtISBN.Text))
            {
                lblError.Text = "Please Select book First";
                return;
            }
            Book book = _catalog.First(m => m.ISBN == txtISBN.Text);

            if (chkConfirmDelete.Checked)
            {

                DialogResult result = MessageBox.Show("Are you sure you want to delete this book?",
                    "Confirm Delete", MessageBoxButtons.YesNo);

                if (result == DialogResult.Yes)
                {
                    _catalog.Remove(book);
                    DisplayStatus("Book Deleted!");
                }

            }
            RefreshDataGrid();
            DisplayTotalBooks();
            ClearContents();
            txtISBN.Enabled = true;
        }

        private void btnApplyFilter_Click(object sender, EventArgs e)
        {
            List<Book> fillteredBooks = _catalog
                .Where(m =>
                m.Category == cmbFilterCategory.Text ||
                m.Title.Contains(txtSearch.Text)
                ).ToList();

            dgBooks.DataSource = null;
            dgBooks.DataSource = fillteredBooks;

        }

        private void btnResetFilter_Click(object sender, EventArgs e)
        {
            RefreshDataGrid();
        }

        private void CSVBUTTON_Click(object sender, EventArgs e)
        {
            if (_catalog.Count == 0)
            {
                MessageBox.Show("No books to export.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "CSV Files (*.csv)|*.csv";
            saveFileDialog.FileName = "LibraryCatalog.csv";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                StringBuilder csv = new StringBuilder();

                // CSV Header
                csv.AppendLine("ISBN,Title,Author,Category,IsAvailable");

                // CSV Rows
                foreach (Book book in _catalog)
                {
                    csv.AppendLine(
                        $"{book.ISBN}," +
                        $"{book.Title}," +
                        $"{book.Author}," +
                        $"{book.Category}," +
                        $"{book.IsAvailable}"
                    );
                }

                // Save file
                File.WriteAllText(saveFileDialog.FileName, csv.ToString(), Encoding.UTF8);

                // Open file
                Process.Start(new ProcessStartInfo
                {
                    FileName = saveFileDialog.FileName,
                    UseShellExecute = true
                });

                MessageBox.Show("CSV file saved and opened successfully!",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }


    }
}
