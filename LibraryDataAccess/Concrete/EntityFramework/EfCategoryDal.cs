using LibraryDataAccess.Abstract;
using LibraryEntities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryDataAccess.Concrete.EntityFramework
{
    public class EfCategoryDal : ICategoryDal
    {
        public void Add(Category entity)
        {
            using (LibraryContext context = new LibraryContext())
            {
                context.Categories.Add(entity);
                context.SaveChanges();
            }
        }

        public List<Category> GetAll()
        {
            using (LibraryContext context = new LibraryContext())
            {
                return context.Categories.ToList();
            }
        }

        public Category GetById(int id)
        {
            using (LibraryContext context = new LibraryContext())
            {
                return context.Categories.SingleOrDefault(p=>p.CategoryId == id);
            }
        }

        public Category GetByName(string name)
        {
            using (LibraryContext context = new LibraryContext())
            {
                return context.Categories.SingleOrDefault(p => p.CategoryName == name);
            }
        }

        public void Remove(Category entity)
        {
            using (LibraryContext context = new LibraryContext())
            {
                context.Categories.Remove(context.Categories.SingleOrDefault(p=>p.CategoryId==entity.CategoryId));
                context.SaveChanges();
            }
        }

        public void Update(Category entity)
        {
            using (LibraryContext context = new LibraryContext())
            {
                var categoryUpdate = context.Categories.SingleOrDefault(p=>p.CategoryId==entity.CategoryId);
                categoryUpdate.CategoryName = entity.CategoryName;

                context.SaveChanges();
            }
        }
    }
}
