using LibraryCore.Entities;
using LibraryDataAccess.Abstract;
using LibraryEntities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryDataAccess.Concrete.EntityFramework
{
    public class EfAuthorDal : IAuthorDal
    {
        public void Add(Author entity)
        {
            using (LibraryContext context = new LibraryContext())
            {
                context.Authors.Add(entity);
                context.SaveChanges();  
            }
        }

        public List<Author> GetAll()
        {
            using (LibraryContext context = new LibraryContext())
            {
                return context.Authors.ToList();
            }
        }

        public Author GetById(int id)
        {
            using (LibraryContext context = new LibraryContext())
            {
                return context.Authors.SingleOrDefault(p=>p.AuthorId == id);
            }
        }

        public Author GetByName(string name)
        {
            using (LibraryContext context = new LibraryContext())
            {
                return context.Authors.SingleOrDefault(p => p.AuthorName == name);
            }
        }

        public void Remove(Author entity)
        {
            using (LibraryContext context = new LibraryContext())
            {
                context.Authors.Remove(context.Authors.SingleOrDefault(p=>p.AuthorId == entity.AuthorId));
                context.SaveChanges();
            }
        }

        public void Update(Author entity)
        {
            using (LibraryContext context = new LibraryContext())
            {
                var authorUpdate = context.Authors.SingleOrDefault(p=>p.AuthorId == entity.AuthorId);
                authorUpdate.AuthorName = entity.AuthorName;

                context.SaveChanges();
            }
        }
    }
}
