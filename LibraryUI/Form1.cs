using LibraryBuisness.Concrete;
using LibraryDataAccess.Abstract;
using LibraryDataAccess.Concrete.EntityFramework;
using LibraryEntities.Concrete;

namespace LibraryUI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        BookManager bookManager = new BookManager(new EfBookDal());
        AuthorManager authorManager = new AuthorManager(new EfAuthorDal());
        CategoryManager categoryManager = new CategoryManager(new EfCategoryDal());
        private void Form1_Load(object sender, EventArgs e)
        {
            dgrwBooks.DataSource = bookManager.GetAll();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            int authorId;
            var aid = authorManager.GetByName(tbxAuthorName.Text);
            if (aid == null)
            {
                Author author = new Author
                {
                    AuthorName = tbxAuthorName.Text
                };
                authorManager.Add(author);
                authorId = author.AuthorId;
                MessageBox.Show("This author is not exist. We added the author.");

            }
            else
            {
                authorId = aid.AuthorId;
            }

            int categoryId;
            var cid = categoryManager.GetByName(tbxCategoryName.Text);
            if (cid == null)
            {
                Category category = new Category
                {
                    CategoryName = tbxCategoryName.Text
                };
                categoryManager.Add(category);
                categoryId = category.CategoryId;
                MessageBox.Show("This category is not exist. We added the category.");

            }
            else
            {
                categoryId = cid.CategoryId;
            }



            Book book1 = new Book();
            book1.BookTitle = tbxTitle.Text;
            book1.AuthorId = authorId;
            book1.CategoryId = categoryId;
            book1.Publisher = tbxPublisher.Text;
            book1.PublishYear = Convert.ToInt32(tbxPublishYear.Text);
            book1.ISBN = tbxISBN.Text;
            book1.Quantity = Convert.ToInt32(tbxQuantity.Text);

            bookManager.Add(book1);
            dgrwBooks.DataSource = null;
            dgrwBooks.DataSource = bookManager.GetAll();

        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dgrwBooks.CurrentRow != null)
            {
                int bookId = Convert.ToInt32(dgrwBooks.CurrentRow.Cells["BookId"].Value);

                Book book = new Book { BookId = bookId };
                bookManager.Remove(book);

                MessageBox.Show("Book deleted successfully.");

                dgrwBooks.DataSource = null;
                dgrwBooks.DataSource = bookManager.GetAll();
            }
            else
            {
                MessageBox.Show("Please select a book to delete.");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgrwBooks.CurrentRow == null)
            {
                MessageBox.Show("Please select a book to update.");
                return;
            }

            int bookId = Convert.ToInt32(dgrwBooks.CurrentRow.Cells["BookId"].Value);
            var author = authorManager.GetByName(tbxAuthorName.Text);
            if (author == null)
            {
                MessageBox.Show("This author does not exist. Please add the author first.");
                return;
            }

            var category = categoryManager.GetByName(tbxCategoryName.Text);
            if (category == null)
            {
                MessageBox.Show("This category does not exist. Please add the category first.");
                return;
            }

            Book book = new Book
            {
                BookId = bookId, 
                BookTitle = tbxTitle.Text,
                AuthorId = author.AuthorId,
                CategoryId = category.CategoryId,
                Publisher = tbxPublisher.Text,
                PublishYear = Convert.ToInt32(tbxPublishYear.Text),
                ISBN = tbxISBN.Text,
                Quantity = Convert.ToInt32(tbxQuantity.Text)
            };

            bookManager.Update(book);
           
            MessageBox.Show("Book updated successfully.");

            dgrwBooks.DataSource = null;
            dgrwBooks.DataSource = bookManager.GetAll();
        }
    }
    
}
