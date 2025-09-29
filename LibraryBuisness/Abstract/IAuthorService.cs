using LibraryEntities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryBuisness.Abstract
{
    public interface IAuthorService
    {
        List<Author> GetAll();
        Author GetById(int id);
        Author GetByName(string name);
        void Add(Author author);
        void Update(Author author);
        void Remove(Author author);
    }
}
