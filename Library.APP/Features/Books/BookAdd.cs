using CORE.Domain;
using CORE.Models;
using CORE.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using Library.APP.Domain;

namespace Library.APP.Features.Books
{
    public class BookAddRequest : Record, IRequest<CommandResponse>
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

    public class BookAddHandler : DbService<Book>,
        IRequestHandler<BookAddRequest, CommandResponse>
    {
        public BookAddHandler(DbContext db) : base(db)
        {
        }

        public async Task<CommandResponse> Handle(BookAddRequest request,
            CancellationToken cancellationToken)
        {
            if (await DbQuery().AnyAsync(bookEntity =>
                bookEntity.Title == request.Title.Trim(), cancellationToken))
                return Error("Book with the same title exists!");

            var bookEntity = new Book
            {
                Title = request.Title.Trim(),
                ISBN = request.ISBN?.Trim(),
                Price = request.Price,
                PublicationDate = request.PublicationDate,
                IsAvailable = request.IsAvailable,
                CategoryId = request.CategoryId ?? 0,
                AuthorIds = request.AuthorIds
            };
            await DbAddAsync(bookEntity, cancellationToken);

            return Success(bookEntity.Id, "Book created successfully.");
        }
    }
}
