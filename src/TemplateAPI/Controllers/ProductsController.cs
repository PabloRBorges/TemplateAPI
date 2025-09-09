using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TemplateAPI.Application.Products.Commands.CreateProduct;
using TemplateAPI.Application.Products.Commands.DeleteProduct;
using TemplateAPI.Application.Products.Commands.UpdateProduct;
using TemplateAPI.Application.Products.Queries.GetProduct;
using TemplateAPI.Application.Products.Queries.GetProducts;
using TemplateAPI.Application.Common.Interfaces;

namespace TemplateAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProductsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IStructuredLogger<ProductsController> _logger;

    public ProductsController(IMediator mediator, IStructuredLogger<ProductsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Obtém todos os produtos com paginação
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PaginatedList<ProductDto>>> GetProducts(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? category = null,
        [FromQuery] bool? isActive = null)
    {
        _logger.LogInformationWithProperties(
            "Getting products with pagination",
            new { Page = page, PageSize = pageSize, Category = category, IsActive = isActive });

        var query = new GetProductsQuery(page, pageSize, category, isActive);
        var result = await _mediator.Send(query);
        
        _logger.LogInformationWithProperties(
            "Products retrieved successfully",
            new { TotalCount = result.TotalCount, Page = result.Page, PageSize = result.PageSize });

        return Ok(result);
    }

    /// <summary>
    /// Obtém um produto por ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<ProductDto>> GetProduct(Guid id)
    {
        _logger.LogInformationWithProperties("Getting product by ID", new { ProductId = id });

        var query = new GetProductQuery(id);
        var result = await _mediator.Send(query);

        if (result == null)
        {
            _logger.LogWarningWithProperties("Product not found", new { ProductId = id });
            return NotFound();
        }

        _logger.LogInformationWithProperties("Product retrieved successfully", new { ProductId = id, ProductName = result.Name });
        return Ok(result);
    }

    /// <summary>
    /// Cria um novo produto
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Guid>> CreateProduct(CreateProductCommand command)
    {
        _logger.LogInformationWithProperties("Creating new product", new { 
            Name = command.Name, 
            Category = command.Category, 
            Price = command.Price 
        });

        var result = await _mediator.Send(command);
        
        _logger.LogInformationWithProperties("Product created successfully", new { ProductId = result, Name = command.Name });
        
        return CreatedAtAction(nameof(GetProduct), new { id = result }, result);
    }

    /// <summary>
    /// Atualiza um produto existente
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProduct(Guid id, UpdateProductCommand command)
    {
        if (id != command.Id)
            return BadRequest("ID do produto não confere com o ID da URL");

        await _mediator.Send(command);
        return NoContent();
    }

    /// <summary>
    /// Remove um produto
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduct(Guid id)
    {
        var command = new DeleteProductCommand(id);
        await _mediator.Send(command);
        return NoContent();
    }
}
