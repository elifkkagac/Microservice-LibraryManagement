using Microsoft.EntityFrameworkCore;

namespace Library.APP.Domain
{
    public class LibraryDb : DbContext
    {
        public DbSet<Book> Books { get; set; }

        public DbSet<Author> Authors { get; set; }

        public DbSet<BookAuthor> BookAuthors { get; set; }

        public DbSet<Category> Categories { get; set; }

        public LibraryDb(DbContextOptions options) : base(options)
        {
        }
    }
}