using FluentValidation;
using MediatR;
using TemplateAPI.Application.Common.Interfaces;
using TemplateAPI.Domain.Products;

namespace TemplateAPI.Application.Products.Commands.CreateProduct;

public record CreateProductCommand(
    string Name,
    string Description,
    decimal Price,
    int Stock,
    string Category
) : ICommand<Guid>;

public class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Nome é obrigatório")
            .MaximumLength(100).WithMessage("Nome deve ter no máximo 100 caracteres");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Descrição é obrigatória")
            .MaximumLength(500).WithMessage("Descrição deve ter no máximo 500 caracteres");

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("Preço deve ser maior que zero");

        RuleFor(x => x.Stock)
            .GreaterThanOrEqualTo(0).WithMessage("Estoque não pode ser negativo");

        RuleFor(x => x.Category)
            .NotEmpty().WithMessage("Categoria é obrigatória")
            .MaximumLength(50).WithMessage("Categoria deve ter no máximo 50 caracteres");
    }
}

public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Guid>
{
    private readonly IApplicationDbContext _context;
    private readonly IStructuredLogger<CreateProductCommandHandler> _logger;

    public CreateProductCommandHandler(IApplicationDbContext context, IStructuredLogger<CreateProductCommandHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Guid> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformationWithProperties("Creating new product", new { 
            Name = request.Name, 
            Category = request.Category, 
            Price = request.Price,
            Stock = request.Stock 
        });

        var product = new Product(
            request.Name,
            request.Description,
            request.Price,
            request.Stock,
            request.Category
        );

        _context.Products.Add(product);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformationWithProperties("Product created successfully", new { 
            ProductId = product.Id, 
            Name = product.Name 
        });

        return product.Id;
    }
}
