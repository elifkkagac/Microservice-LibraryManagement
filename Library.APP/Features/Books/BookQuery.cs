using CORE.Domain;
using CORE.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Library.APP.Domain;
using Library.APP.Features.Authors;

namespace Library.APP.Features.Books
{
    public class BookQueryRequest : Record,
        IRequest<IQueryable<BookQueryResponse>>
    {
    }

    public class BookQueryResponse : Record
    {
        public string Title { get; set; }
        public string ISBN { get; set; }
        public decimal Price { get; set; }
        public DateTime PublicationDate { get; set; }
        public bool IsAvailable { get; set; }
        public int CategoryId { get; set; }
        public string CategoryNameR { get; set; }
        public List<AuthorQueryResponse> AuthorsR { get; set; }
    }

    public class BookQueryHandler : DbService<Book>,
        IRequestHandler<BookQueryRequest, IQueryable<BookQueryResponse>>
    {
        public BookQueryHandler(DbContext db) : base(db)
        {
        }

        protected override IQueryable<Book> DbQuery()
        {
            return base.DbQuery()
                .Include(bookEntity => bookEntity.Category)
                .Include(bookEntity => bookEntity.BookAuthors)
                .ThenInclude(bookAuthorEntity => bookAuthorEntity.Author)
                .OrderBy(bookEntity => bookEntity.Title);
        }

        public Task<IQueryable<BookQueryResponse>> Handle(
            BookQueryRequest request, CancellationToken cancellationToken)
        {
            return Task.FromResult(DbQuery().Select(bookEntity => new BookQueryResponse
            {
                Id = bookEntity.Id,
                Title = bookEntity.Title,
                ISBN = bookEntity.ISBN,
                Price = bookEntity.Price,
                PublicationDate = bookEntity.PublicationDate,
                IsAvailable = bookEntity.IsAvailable,
                CategoryId = bookEntity.CategoryId,
                CategoryNameR = bookEntity.Category.Name,
                AuthorsR = bookEntity.BookAuthors
                    .OrderBy(bookAuthorEntity => bookAuthorEntity.Author.Name)
                    .Select(bookAuthorEntity => new AuthorQueryResponse
                    {
                        Id = bookAuthorEntity.Author.Id,
                        Name = bookAuthorEntity.Author.Name,
                        BirthDate = bookAuthorEntity.Author.BirthDate
                    }).ToList()
            }));
        }
    }
}
