using LibraryCore.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryEntities.Concrete
{
    public class Book:IEntity
    {
        public int BookId { get; set; }
        public int AuthorId { get; set; }
        public int CategoryId { get; set; }
        public string BookTitle { get; set; }
        public string Publisher { get; set; }
        public int PublishYear { get; set; }
        public string ISBN { get; set; }
        public int Quantity { get; set; }

    }
}
