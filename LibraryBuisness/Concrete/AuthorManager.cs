using LibraryBuisness.Abstract;
using LibraryDataAccess.Abstract;
using LibraryEntities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryBuisness.Concrete
{
    public class AuthorManager : IAuthorService
    {
        IAuthorDal _authordal;
        public AuthorManager(IAuthorDal authordal)
        {
            _authordal = authordal;
        }
        public void Add(Author author)
        {
            _authordal.Add(author);
        }

        public List<Author> GetAll()
        {
            return _authordal.GetAll();
        }

        public Author GetById(int id)
        {
            return _authordal.GetById(id);
        }

        public Author GetByName(string name)
        {
            return _authordal.GetByName(name);
        }

        public void Remove(Author author)
        {
            _authordal.Remove(author);
        }

        public void Update(Author author)
        {
            _authordal.Update(author);
        }
    }
}
