namespace LibraryCatalog1
{
    public partial class Form1 : Form
    {
        private readonly List<Book> _catalog = new List<Book>();
        public Form1()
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
            dgBooks.DataSource = _catalog;
            lblTotalBooks.Text = string.Format("Total Books: {0}", _catalog.Count.ToString());
            lblStatus.Text = "Ready";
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
            lblStatus.Text = "Book Added";

            txtISBN.Clear();
            txtTitle.Clear();
            txtAuthor.Clear();
            chkAvailable.Checked = false;
        }
    }
}
