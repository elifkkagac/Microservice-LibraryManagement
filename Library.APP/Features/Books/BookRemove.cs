using CORE.Domain;
using CORE.Models;
using CORE.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Library.APP.Domain;

namespace Library.APP.Features.Books
{
    public class BookRemoveRequest : Record, IRequest<CommandResponse>
    {
    }

    public class BookRemoveHandler : DbService<Book>,
        IRequestHandler<BookRemoveRequest, CommandResponse>
    {
        public BookRemoveHandler(DbContext db) : base(db)
        {
        }

        protected override IQueryable<Book> DbQuery()
        {
            return base.DbQuery().Include(bookEntity => bookEntity.BookAuthors);
        }

        public async Task<CommandResponse> Handle(BookRemoveRequest request,
            CancellationToken cancellationToken)
        {
            var bookEntity = await DbSingleAsync(request.Id, cancellationToken);
            if (bookEntity is null)
                return Error("Book not found!");

            DbRemove(bookEntity.BookAuthors);
            await DbRemoveAsync(bookEntity, cancellationToken);

            return Success(bookEntity.Id, "Book deleted successfully.");
        }
    }
}
