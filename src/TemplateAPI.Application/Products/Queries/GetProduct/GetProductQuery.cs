using MediatR;
using TemplateAPI.Application.Common.Interfaces;
using TemplateAPI.Domain.Products;

namespace TemplateAPI.Application.Products.Queries.GetProduct;

public record GetProductQuery(Guid Id) : IQuery<ProductDto?>;

public class GetProductQueryHandler : IRequestHandler<GetProductQuery, ProductDto?>
{
    private readonly IApplicationDbContext _context;

    public GetProductQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ProductDto?> Handle(GetProductQuery request, CancellationToken cancellationToken)
    {
        var product = await _context.Products.FindAsync(request.Id);

        if (product == null)
            return null;

        return new ProductDto(
            product.Id,
            product.Name,
            product.Description,
            product.Price,
            product.Stock,
            product.Category,
            product.IsActive,
            product.CreatedAt,
            product.UpdatedAt
        );
    }
}

public record ProductDto(
    Guid Id,
    string Name,
    string Description,
    decimal Price,
    int Stock,
    string Category,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);
