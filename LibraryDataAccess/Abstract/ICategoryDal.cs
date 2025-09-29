using LibraryEntities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryDataAccess.Abstract
{
    public interface ICategoryDal:IEntityRepository<Category>
    {
    }
}
