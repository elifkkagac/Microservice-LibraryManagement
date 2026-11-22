using CORE.Domain;
using System.ComponentModel.DataAnnotations;

namespace Library.APP.Domain
{
    public class Author : Record
    {
        [Required, StringLength(100)]
        public string Name { get; set; }

        public DateTime? BirthDate { get; set; }

        public List<BookAuthor> BookAuthors { get; set; }
            = new();
    }
}