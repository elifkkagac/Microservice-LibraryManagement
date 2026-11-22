using CORE.Domain;
using CORE.Models;
using CORE.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using Library.APP.Domain;

namespace Library.APP.Features.Categories
{
    public class CategoryAddRequest : Record, IRequest<CommandResponse>
    {
        [Required, StringLength(50)]
        public string Name { get; set; }
    }

    public class CategoryAddHandler : DbService<Category>,
        IRequestHandler<CategoryAddRequest, CommandResponse>
    {
        public CategoryAddHandler(DbContext db) : base(db)
        {
        }

        public async Task<CommandResponse> Handle(CategoryAddRequest request,
            CancellationToken cancellationToken)
        {
            if (await DbQuery()
                    .AnyAsync(categoryEntity =>
                            categoryEntity.Name == request.Name.Trim(),
                        cancellationToken))
                return Error(request.Name + " category exists!");

            var categoryEntity = new Category
            {
                Name = request.Name.Trim()
            };
            await DbAddAsync(categoryEntity, cancellationToken);

            return Success(categoryEntity.Id, categoryEntity.Name +
                                              " category created successfully.");
        }
    }
}