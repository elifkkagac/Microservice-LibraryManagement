using CORE.Domain;
using CORE.Models;
using CORE.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Library.APP.Domain;

namespace Library.APP.Features.Categories
{
    public class CategoryRemoveRequest : Record, IRequest<CommandResponse>
    {
    }

    public class CategoryRemoveHandler : DbService<Category>,
        IRequestHandler<CategoryRemoveRequest, CommandResponse>
    {
        public CategoryRemoveHandler(DbContext db) : base(db)
        {
        }

        protected override IQueryable<Category> DbQuery()
        {
            return base.DbQuery().Include(categoryEntity => categoryEntity.Books);
        }

        public async Task<CommandResponse> Handle(CategoryRemoveRequest request,
            CancellationToken cancellationToken)
        {
            var categoryEntity = await DbSingleAsync(request.Id, cancellationToken);
            if (categoryEntity is null)
                return Error("Category not found!");

            if (categoryEntity.Books.Any())
                return Error("Category has relational books!");

            await DbRemoveAsync(categoryEntity, cancellationToken);

            return Success(categoryEntity.Id, "Category deleted successfully.");
        }
    }
}
