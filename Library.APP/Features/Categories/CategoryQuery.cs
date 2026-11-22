using CORE.Domain;
using CORE.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Library.APP.Domain;

namespace Library.APP.Features.Categories
{
    public class CategoryQueryRequest : Record,
        IRequest<IQueryable<CategoryQueryResponse>>
    {
    }

    public class CategoryQueryResponse : Record
    {
        public string Name { get; set; }
    }

    public class CategoryQueryHandler : DbService<Category>,
        IRequestHandler<CategoryQueryRequest, IQueryable<CategoryQueryResponse>>
    {
        public CategoryQueryHandler(DbContext db) : base(db)
        {
        }

        public Task<IQueryable<CategoryQueryResponse>> Handle(
            CategoryQueryRequest request, CancellationToken cancellationToken)
        {
            var query =
                DbQuery()
                    .Select(categoryEntity => new CategoryQueryResponse()
                    {
                        Id = categoryEntity.Id,
                        Name = categoryEntity.Name
                    });

            return Task.FromResult(query);
        }
    }
}