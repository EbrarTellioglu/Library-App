using LibraryBuisness.Abstract;
using LibraryDataAccess.Abstract;
using LibraryDataAccess.Concrete.EntityFramework;
using LibraryEntities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryBuisness.Concrete
{
    public class BookManager : IBookService
    {
        IBookDal _bookDal;
        public BookManager(IBookDal bookDal)
        {
            _bookDal = bookDal;
            
        }
        public void Add(Book book)
        {

            _bookDal.Add(book);

        }

        public List<Book> GetAll()
        {
            return _bookDal.GetAll();
        }

        public Book GetById(int id)
        {
            return _bookDal.GetById(id);
        }

        public void Remove(Book book)
        {
            _bookDal.Remove(book);
        }

        public void Update(Book book)
        {
            _bookDal.Update(book);
        }
    }
}
