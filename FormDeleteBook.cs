using DZ1.Classes;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DZ1
{
    public partial class FormDeleteBook : Form
    {
        

        //возврата удаленной книги
        public Book BookToDelete { get; private set; }
        private List<Book> books;
        private TextBox txtTitle;
        private TextBox txtAuthor;
        private Button btnDelete;
        private Button btnCancel;
        private Label lblStatus;

        public FormDeleteBook()
        {
            InitializeComponent();
        }

        private void FormDeleteBook_Load(object sender, EventArgs e)
        {

        }

        public FormDeleteBook(List<Book> books)
        {
            this.books = books;
            this.Text = "Удаление книги";
            this.Size = new Size(400, 200);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            CreateControls();
        }

        private void CreateControls()
        {
            Label lblTitle = new Label();
            lblTitle.Text = "Название книги:";
            lblTitle.Location = new Point(20, 20);
            lblTitle.Size = new Size(100, 25);
            this.Controls.Add(lblTitle);

            txtTitle = new TextBox();
            txtTitle.Location = new Point(130, 20);
            txtTitle.Size = new Size(220, 25);
            this.Controls.Add(txtTitle);

            Label lblAuthor = new Label();
            lblAuthor.Text = "Автор:";
            lblAuthor.Location = new Point(20, 55);
            lblAuthor.Size = new Size(100, 25);
            this.Controls.Add(lblAuthor);

            txtAuthor = new TextBox();
            txtAuthor.Location = new Point(130, 55);
            txtAuthor.Size = new Size(220, 25);
            this.Controls.Add(txtAuthor);

            lblStatus = new Label();
            lblStatus.Location = new Point(20, 90);
            lblStatus.Size = new Size(330, 25);
            lblStatus.ForeColor = Color.Blue;
            this.Controls.Add(lblStatus);

            btnCancel = new Button();
            btnCancel.Text = "Отмена";
            btnCancel.Location = new Point(250, 125);
            btnCancel.Size = new Size(100, 30);
            btnCancel.Click += (s, e) => this.Close();
            this.Controls.Add(btnCancel);

            btnDelete = new Button();
            btnDelete.Text = "Удалить";
            btnDelete.Location = new Point(140, 125);
            btnDelete.Size = new Size(100, 30);
            btnDelete.Click += BtnDelete_Click;
            this.Controls.Add(btnDelete);

           
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (txtTitle.Text.Trim() == "" || txtAuthor.Text.Trim() == "")
            {
                MessageBox.Show("Введите название книги и автора!");
                return;
            }

            string searchTitle = txtTitle.Text.Trim();
            string searchAuthor = txtAuthor.Text.Trim();
            Book foundBook = null;
            foreach (Book book in books)
            {
                if (book.Title.ToLower() == searchTitle.ToLower() &&
                    book.AuthorName.ToLower() == searchAuthor.ToLower())
                {
                    foundBook = book;
                    break;
                }
            }

            if (foundBook == null)
            {
                lblStatus.Text = "Книга не найдена!";
                lblStatus.ForeColor = Color.Red;
                return;
            }

           
            lblStatus.Text = $"Найдена: {foundBook.Title} - {foundBook.AuthorName}";
            lblStatus.ForeColor = Color.Green;

     
            DialogResult result = MessageBox.Show(
                $"Найдена книга:\n\n" +
                $"Название: {foundBook.Title}\n" +
                $"Автор: {foundBook.AuthorName}\n" +
                $"Жанр: {foundBook.GenreName}\n\n" +
                $"Удалить эту книгу?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                BookToDelete = foundBook;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}
