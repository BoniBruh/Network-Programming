using System.Collections.Generic;

namespace CodeFirst.Entity
{
    public class Book : BaseEntity
    {
        public string Title { get; set; }
        public string Author { get; set; }  

        public virtual ICollection<BookCategory> BookCategories { get; set; } = new List<BookCategory>();
    }
}
