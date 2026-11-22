using CORE.Domain;
using CORE.Models;
using CORE.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using Library.APP.Domain;

namespace Library.APP.Features.Books
{
    public class BookUpdateRequest : Record, IRequest<CommandResponse>
    {
        [Required, StringLength(200)]
        public string Title { get; set; }

        [StringLength(20)]
        public string ISBN { get; set; }

        [Range(0, 1000000)]
        public decimal Price { get; set; }

        public DateTime PublicationDate { get; set; }

        public bool IsAvailable { get; set; }

        [Required]
        public int? CategoryId { get; set; }

        [Required]
        public List<int> AuthorIds { get; set; }
    }

    public class BookUpdateHandler : DbService<Book>,
        IRequestHandler<BookUpdateRequest, CommandResponse>
    {
        public BookUpdateHandler(DbContext db) : base(db)
        {
        }

        protected override IQueryable<Book> DbQuery()
        {
            return base.DbQuery().Include(bookEntity => bookEntity.BookAuthors);
        }

        public async Task<CommandResponse> Handle(BookUpdateRequest request,
            CancellationToken cancellationToken)
        {
            if (await DbQuery().AnyAsync(bookEntity => bookEntity.Id != request.Id &&
                bookEntity.Title == request.Title.Trim(), cancellationToken))
                return Error("Book with the same title exists!");

            var bookEntity = await DbSingleAsync(request.Id, cancellationToken);
            if (bookEntity is null)
                return Error("Book not found!");

            if (request.AuthorIds is not null)
                DbRemove(bookEntity.BookAuthors);

            bookEntity.Title = request.Title.Trim();
            bookEntity.ISBN = request.ISBN?.Trim();
            bookEntity.Price = request.Price;
            bookEntity.PublicationDate = request.PublicationDate;
            bookEntity.IsAvailable = request.IsAvailable;
            bookEntity.CategoryId = request.CategoryId ?? 0;
            bookEntity.AuthorIds = request.AuthorIds;
            await DbUpdateAsync(bookEntity, cancellationToken);

            return Success(bookEntity.Id, "Book updated successfully!");
        }
    }
}
