using DZ1.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace DZ1
{
    public partial class Form1 : Form
    {
        private List<Book> books = new List<Book>();
        private List<Author> authors = new List<Author>();
        private List<Genre> genres = new List<Genre>();

        public Form1()
        {
            InitializeComponent();
            LoadDataFromFiles();
            SetupDataGridView();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void LoadDataFromFiles()
        {
            try
            {
                var authorLines = File.ReadAllLines("Authors.txt");
                foreach (var line in authorLines)
                {
                    var parts = line.Split('.');
                    authors.Add(new Author
                    {
                        Id = int.Parse(parts[0].Trim()),
                        Name = parts[1].Trim()
                    });
                }

                var genreLines = File.ReadAllLines("Genres.txt");
                foreach (var line in genreLines)
                {
                    var parts = line.Split('.');
                    genres.Add(new Genre
                    {
                        Id = int.Parse(parts[0].Trim()),
                        Name = parts[1].Trim()
                    });
                }

                var bookLines = File.ReadAllLines("Books.txt");
                foreach (var line in bookLines)
                {
                    var parts = line.Split(',');
                    var idAndTitle = parts[0].Trim().Split('.');

                    var book = new Book
                    {
                        Id = int.Parse(idAndTitle[0].Trim()),
                        Title = idAndTitle[1].Trim(),
                        AuthorId = int.Parse(parts[1].Trim()),
                        GenreId = int.Parse(parts[2].Trim()),
                        HasDiscount = bool.Parse(parts[3].Trim())
                    };
                    var author = authors.FirstOrDefault(a => a.Id == book.AuthorId);
                    var genre = genres.FirstOrDefault(g => g.Id == book.GenreId);

                    book.AuthorName = author?.Name ?? "Неизвестно";
                    book.GenreName = genre?.Name ?? "Неизвестно";

                    books.Add(book);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке файлов: {ex.Message}");
            }
        }

        private void SetupDataGridView()
        {
            
            
            dataGridView1.Columns.Clear();
            dataGridView1.AutoGenerateColumns = false;

            DataGridViewTextBoxColumn colId = new DataGridViewTextBoxColumn();
            colId.HeaderText = "ID";
            colId.DataPropertyName = "Id";
            colId.Width = 50;
            dataGridView1.Columns.Add(colId);

            DataGridViewTextBoxColumn colTitle = new DataGridViewTextBoxColumn();
            colTitle.HeaderText = "Название";
            colTitle.DataPropertyName = "Title";
            colTitle.Width = 200;
            dataGridView1.Columns.Add(colTitle);

            DataGridViewTextBoxColumn colAuthor = new DataGridViewTextBoxColumn();
            colAuthor.HeaderText = "Автор";
            colAuthor.DataPropertyName = "AuthorName";
            colAuthor.Width = 150;
            dataGridView1.Columns.Add(colAuthor);

            DataGridViewTextBoxColumn colGenre = new DataGridViewTextBoxColumn();
            colGenre.HeaderText = "Жанр";
            colGenre.DataPropertyName = "GenreName";
            colGenre.Width = 150;
            dataGridView1.Columns.Add(colGenre);

            DataGridViewCheckBoxColumn colDiscount = new DataGridViewCheckBoxColumn();
            colDiscount.HeaderText = "Скидка";
            colDiscount.DataPropertyName = "HasDiscount";
            colDiscount.Width = 70;
            dataGridView1.Columns.Add(colDiscount);

            dataGridView1.DataSource = books;
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void добавитьToolStripMenuItem_Click(object sender, EventArgs e)
        {

            FormAddBook addForm = new FormAddBook(authors, genres);

            DialogResult result = addForm.ShowDialog();

            if (result == DialogResult.OK)
            {
                Book newBook = addForm.NewBook;

                int maxBookId = 0;
                foreach (Book b in books)
                {
                    if (b.Id > maxBookId)
                        maxBookId = b.Id;
                }
                newBook.Id = maxBookId + 1;

                books.Add(newBook);

                dataGridView1.DataSource = null;
                dataGridView1.DataSource = books;

                SaveAllData();

                MessageBox.Show("Книга добавлена!");
            }

         
            addForm.Dispose();
        }

        // Метод для сохранения всех данных
        private void SaveAllData()
        {
            try
            {
                List<string> authorLines = new List<string>();
                foreach (Author author in authors)
                {
                    authorLines.Add(author.Id + "." + author.Name);
                }
                System.IO.File.WriteAllLines("Authors.txt", authorLines);

                List<string> bookLines = new List<string>();
                foreach (Book book in books)
                {
                    bookLines.Add(book.Id + "." + book.Title + "," +
                                 book.AuthorId + "," +
                                 book.GenreId + "," +
                                 book.HasDiscount);
                }
                System.IO.File.WriteAllLines("Books.txt", bookLines);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message);
            }
        }

        private void удалитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
    FormDeleteBook deleteForm = new FormDeleteBook(books);

            DialogResult result = deleteForm.ShowDialog();

            if (result == DialogResult.OK)
            {
                Book bookToDelete = deleteForm.BookToDelete;

                if (bookToDelete != null)
                {
                    books.Remove(bookToDelete);

                    dataGridView1.DataSource = null;
                    dataGridView1.DataSource = books;

                    SaveAllData();

                    MessageBox.Show($"Книга \"{bookToDelete.Title}\" успешно удалена!",
                        "Успех",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }

 
            deleteForm.Dispose();
        }
    }
}
