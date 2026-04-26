using System;

namespace CodeFirst.Entity
{
    public class Biography : BaseEntity
    {
        public string Text { get; set; }
        public DateTime? BirthDate { get; set; }  
        public string BirthPlace { get; set; }
        public string Nationality { get; set; }


        public int AuthorId { get; set; }


        public virtual Author Author { get; set; }
    }
}

