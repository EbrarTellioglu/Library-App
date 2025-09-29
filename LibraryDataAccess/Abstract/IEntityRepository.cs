using LibraryCore.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryDataAccess.Abstract
{
    public interface IEntityRepository<T> where T: class,IEntity,new()
    {
        List<T> GetAll();
        T GetById(int id);
        T GetByName(string name);
        void Add(T entity);
        void Update(T entity);
        void Remove(T entity);

    }
}
