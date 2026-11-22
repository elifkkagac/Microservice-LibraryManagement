using CORE.Domain;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Library.APP.Domain
{
    public class Book : Record
    {
        [Required, StringLength(200)]
        public string Title { get; set; }

        [StringLength(20)]
        public string ISBN { get; set; }

        public decimal Price { get; set; }

        public DateTime PublicationDate { get; set; }

        public bool IsAvailable { get; set; }

        public int CategoryId { get; set; }

        public Category Category { get; set; }

        public List<BookAuthor> BookAuthors { get; set; }
            = new();

        [NotMapped]
        public List<int> AuthorIds
        {
            get => BookAuthors.Select(bookAuthorEntity
                => bookAuthorEntity.AuthorId).ToList();

            set => BookAuthors = value.Select(authorIdValue => new BookAuthor
            {
                AuthorId = authorIdValue
            }).ToList();
        }
    }
}