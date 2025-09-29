using LibraryDataAccess.Abstract;
using LibraryEntities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryDataAccess.Concrete.EntityFramework
{
    public class EfBookDal : IBookDal
    {
        public void Add(Book entity)
        {
            using (LibraryContext context = new LibraryContext())
            {
                context.Books.Add(entity);
                context.SaveChanges();
            }
        }

        public List<Book> GetAll()
        {
            using (LibraryContext context = new LibraryContext())
            {
                return context.Books.ToList();
            }
        }

        public Book GetById(int id)
        {
            using (LibraryContext context = new LibraryContext())
            {
                return context.Books.SingleOrDefault(p=>p.BookId == id);
            }
        }

        public Book GetByName(string name)
        {
            throw new NotImplementedException();
        }

        public void Remove(Book entity)
        {
            using (LibraryContext context = new LibraryContext())
            {
                context.Books.Remove(context.Books.SingleOrDefault(p=>p.BookId == entity.BookId));
                context.SaveChanges();
            }
        }

        public void Update(Book entity)
        {
            using (LibraryContext context = new LibraryContext())
            {
                var bookUpdate = context.Books.SingleOrDefault(p=>p.BookId==entity.BookId);
                bookUpdate.BookTitle = entity.BookTitle;
                bookUpdate.CategoryId = entity.CategoryId;
                bookUpdate.AuthorId = entity.AuthorId;
                bookUpdate.ISBN = entity.ISBN;
                bookUpdate.Publisher = entity.Publisher;
                bookUpdate.PublishYear = entity.PublishYear;
                bookUpdate.Quantity = entity.Quantity;

                context.SaveChanges();
            }
        }
    }
}
