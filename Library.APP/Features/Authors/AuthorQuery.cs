using CORE.Domain;
using CORE.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Library.APP.Domain;

namespace Library.APP.Features.Authors
{
    public class AuthorQueryRequest : Record,
        IRequest<IQueryable<AuthorQueryResponse>>
    {
    }

    public class AuthorQueryResponse : Record
    {
        public string Name { get; set; }
        public DateTime? BirthDate { get; set; }
    }

    public class AuthorQueryHandler : DbService<Author>,
        IRequestHandler<AuthorQueryRequest, IQueryable<AuthorQueryResponse>>
    {
        public AuthorQueryHandler(DbContext db) : base(db)
        {
        }

        public Task<IQueryable<AuthorQueryResponse>> Handle(
            AuthorQueryRequest request, CancellationToken cancellationToken)
        {
            var query =
                DbQuery()
                .Select(authorEntity => new AuthorQueryResponse()
                {
                    Id = authorEntity.Id,
                    Name = authorEntity.Name,
                    BirthDate = authorEntity.BirthDate
                });

            return Task.FromResult(query);
        }
    }
}
