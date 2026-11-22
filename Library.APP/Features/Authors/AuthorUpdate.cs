using CORE.Domain;
using CORE.Models;
using CORE.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using Library.APP.Domain;

namespace Library.APP.Features.Authors
{
    public class AuthorUpdateRequest : Record, IRequest<CommandResponse>
    {
        [Required, StringLength(100)]
        public string Name { get; set; }

        public DateTime? BirthDate { get; set; }
    }

    public class AuthorUpdateHandler : DbService<Author>,
        IRequestHandler<AuthorUpdateRequest, CommandResponse>
    {
        public AuthorUpdateHandler(DbContext db) : base(db)
        {
        }

        public async Task<CommandResponse> Handle(AuthorUpdateRequest request,
            CancellationToken cancellationToken)
        {
            if (await DbQuery()
                .AnyAsync(authorEntity => authorEntity.Id != request.Id &&
                    authorEntity.Name == request.Name.Trim(),
                        cancellationToken))
                return Error($"{request.Name} author exists!");

            var authorEntity = await DbSingleAsync(request.Id, cancellationToken);
            if (authorEntity is null)
                return Error("Author not found!");

            authorEntity.Name = request.Name.Trim();
            authorEntity.BirthDate = request.BirthDate;
            await DbUpdateAsync(authorEntity, cancellationToken);

            return Success(authorEntity.Id,
                $"{authorEntity.Name} author updated successfully.");
        }
    }
}
