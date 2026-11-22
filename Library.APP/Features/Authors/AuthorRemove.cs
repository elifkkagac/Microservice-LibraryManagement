using CORE.Domain;
using CORE.Models;
using CORE.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Library.APP.Domain;

namespace Library.APP.Features.Authors
{
    public class AuthorRemoveRequest : Record, IRequest<CommandResponse>
    {
    }

    public class AuthorRemoveHandler : DbService<Author>,
        IRequestHandler<AuthorRemoveRequest, CommandResponse>
    {
        public AuthorRemoveHandler(DbContext db) : base(db)
        {
        }

        protected override IQueryable<Author> DbQuery()
        {
            return base.DbQuery().Include(authorEntity => authorEntity.BookAuthors);
        }

        public async Task<CommandResponse> Handle(AuthorRemoveRequest request,
            CancellationToken cancellationToken)
        {
            var authorEntity = await DbSingleAsync(request.Id, cancellationToken);
            if (authorEntity is null)
                return Error("Author not found!");

            DbRemove(authorEntity.BookAuthors);
            await DbRemoveAsync(authorEntity, cancellationToken);

            return Success(authorEntity.Id, "Author deleted successfully.");
        }
    }
}
