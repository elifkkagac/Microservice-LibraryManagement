using CORE.Domain;
using CORE.Models;
using CORE.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using Library.APP.Domain;

namespace Library.APP.Features.Authors
{
    public class AuthorAddRequest : Record, IRequest<CommandResponse>
    {
        [Required, StringLength(100)]
        public string Name { get; set; }

        public DateTime? BirthDate { get; set; }
    }

    public class AuthorAddHandler : DbService<Author>,
        IRequestHandler<AuthorAddRequest, CommandResponse>
    {
        public AuthorAddHandler(DbContext db) : base(db)
        {
        }

        public async Task<CommandResponse> Handle(AuthorAddRequest request,
            CancellationToken cancellationToken)
        {
            if (await DbQuery()
                .AnyAsync(authorEntity =>
                    authorEntity.Name == request.Name.Trim(),
                        cancellationToken))
                return Error(request.Name + " author exists!");

            var authorEntity = new Author
            {
                Name = request.Name.Trim(),
                BirthDate = request.BirthDate
            };
            await DbAddAsync(authorEntity, cancellationToken);

            return Success(authorEntity.Id, authorEntity.Name +
                " author created successfully.");
        }
    }
}
