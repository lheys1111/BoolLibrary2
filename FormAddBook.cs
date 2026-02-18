using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Drawing;
using DZ1.Classes;

namespace DZ1
{
    public partial class FormAddBook : Form
    {
        public Book NewBook { get; private set; }

        private List<Author> authors;
        private List<Genre> genres;

      
        private TextBox txtTitle;
        private TextBox txtAuthor;  // TextBox для ручного ввода автора
        private ComboBox cmbGenre;
        private CheckBox chkDiscount;
        private Button btnOK;
        private Button btnCancel;

        public FormAddBook(List<Author> authors, List<Genre> genres)
        {
            this.authors = authors;
            this.genres = genres;

           
            this.Text = "Добавление новой книги";
            this.Size = new Size(450, 250);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

         
            CreateControls();

            LoadGenres();
        }

        private void CreateControls()
        {
            Label lblTitle = new Label();
            lblTitle.Text = "Название книги:";
            lblTitle.Location = new Point(20, 20);
            lblTitle.Size = new Size(100, 25);

            txtTitle = new TextBox();
            txtTitle.Location = new Point(130, 20);
            txtTitle.Size = new Size(250, 25);

            Label lblAuthor = new Label();
            lblAuthor.Text = "Автор:";
            lblAuthor.Location = new Point(20, 55);
            lblAuthor.Size = new Size(100, 25);

            txtAuthor = new TextBox();
            txtAuthor.Location = new Point(130, 55);
            txtAuthor.Size = new Size(250, 25);

            Label lblGenre = new Label();
            lblGenre.Text = "Жанр:";
            lblGenre.Location = new Point(20, 90);
            lblGenre.Size = new Size(100, 25);

            cmbGenre = new ComboBox();
            cmbGenre.Location = new Point(130, 90);
            cmbGenre.Size = new Size(250, 25);
            cmbGenre.DropDownStyle = ComboBoxStyle.DropDownList;

            Label lblDiscount = new Label();
            lblDiscount.Text = "Скидка:";
            lblDiscount.Location = new Point(20, 125);
            lblDiscount.Size = new Size(100, 25);

            chkDiscount = new CheckBox();
            chkDiscount.Location = new Point(130, 125);
            chkDiscount.Size = new Size(150, 25);
            chkDiscount.Text = "Есть скидка";

            btnOK = new Button();
            btnOK.Text = "Добавить";
            btnOK.Location = new Point(140, 170);
            btnOK.Size = new Size(100, 30);
            btnOK.Click += BtnOK_Click;
            btnOK.DialogResult = DialogResult.OK;

            btnCancel = new Button();
            btnCancel.Text = "Отмена";
            btnCancel.Location = new Point(260, 170);
            btnCancel.Size = new Size(100, 30);
            btnCancel.DialogResult = DialogResult.Cancel;

            // Добавляем все элементы на форму
            this.Controls.Add(lblTitle);
            this.Controls.Add(txtTitle);
            this.Controls.Add(lblAuthor);
            this.Controls.Add(txtAuthor);
            this.Controls.Add(lblGenre);
            this.Controls.Add(cmbGenre);
            this.Controls.Add(lblDiscount);
            this.Controls.Add(chkDiscount);
            this.Controls.Add(btnOK);
            this.Controls.Add(btnCancel);
        }

        private void LoadGenres()
        {
            cmbGenre.DataSource = genres;
            cmbGenre.DisplayMember = "Name";
            cmbGenre.ValueMember = "Id";
        }

        private void BtnOK_Click(object sender, EventArgs e)
        {
            if (txtTitle.Text.Trim() == "")
            {
                MessageBox.Show("Введите название книги!");
                this.DialogResult = DialogResult.None;
                return;
            }

            if (txtAuthor.Text.Trim() == "")
            {
                MessageBox.Show("Введите имя автора!");
                this.DialogResult = DialogResult.None;
                return;
            }

            if (cmbGenre.SelectedItem == null)
            {
                MessageBox.Show("Выберите жанр!");
                this.DialogResult = DialogResult.None;
                return;
            }

            
            string authorName = txtAuthor.Text.Trim();

            Author foundAuthor = null;
            foreach (Author a in authors)
            {
                if (a.Name.ToLower() == authorName.ToLower())
                {
                    foundAuthor = a;
                    break;
                }
            }

            if (foundAuthor == null)
            {
              
                int maxId = 0;
                foreach (Author a in authors)
                {
                    if (a.Id > maxId)
                        maxId = a.Id;
                }

                foundAuthor = new Author();
                foundAuthor.Id = maxId + 1;
                foundAuthor.Name = authorName;
                authors.Add(foundAuthor);
            }

          
            Genre selectedGenre = (Genre)cmbGenre.SelectedItem;

           
            NewBook = new Book();
            NewBook.Title = txtTitle.Text.Trim();
            NewBook.AuthorId = foundAuthor.Id;
            NewBook.AuthorName = foundAuthor.Name;
            NewBook.GenreId = selectedGenre.Id;
            NewBook.GenreName = selectedGenre.Name;
            NewBook.HasDiscount = chkDiscount.Checked;
        }
    }
}