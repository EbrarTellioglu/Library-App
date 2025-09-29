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
    public class CategoryManager : ICategoryService
    {
        ICategoryDal _categorydal;
        public CategoryManager(ICategoryDal categorydal)
        {
            _categorydal = categorydal;
        }
        public void Add(Category category)
        {
            _categorydal.Add(category);
        }

        public List<Category> GetAll()
        {
            return _categorydal.GetAll();
        }

        public Category GetById(int id)
        {
            return _categorydal.GetById(id);
        }

        public Category GetByName(string name)
        {
            return _categorydal.GetByName(name);
        }

        public void Remove(Category category)
        {
            _categorydal.Remove(category);
        }

        public void Update(Category category)
        {
            _categorydal.Update(category);
        }

       
    }
}
