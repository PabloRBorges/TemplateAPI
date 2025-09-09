using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using TemplateAPI.Application.Common.Interfaces;
using TemplateAPI.Application.Products.Queries.GetProduct;
using TemplateAPI.Domain.Products;
using Xunit;

namespace TemplateAPI.Tests.Products.Queries;

public class GetProductQueryTests
{
    [Fact]
    public async Task Handle_ShouldReturnProduct_WhenProductExists()
    {
        // Arrange
        var productId = Guid.NewGuid();
        var product = new Product("Produto Teste", "Descrição", 99.99m, 10, "Categoria");
        
        var mockContext = new Mock<IApplicationDbContext>();
        var mockProducts = new Mock<DbSet<Product>>();
        
        mockProducts.Setup(p => p.FindAsync(productId, It.IsAny<CancellationToken>()))
                   .ReturnsAsync(product);
        mockContext.Setup(c => c.Products).Returns(mockProducts.Object);

        var query = new GetProductQuery(productId);
        var handler = new GetProductQueryHandler(mockContext.Object);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(product.Id);
        result.Name.Should().Be(product.Name);
        result.Description.Should().Be(product.Description);
        result.Price.Should().Be(product.Price);
        result.Stock.Should().Be(product.Stock);
        result.Category.Should().Be(product.Category);
    }

    [Fact]
    public async Task Handle_ShouldReturnNull_WhenProductDoesNotExist()
    {
        // Arrange
        var productId = Guid.NewGuid();
        
        var mockContext = new Mock<IApplicationDbContext>();
        var mockProducts = new Mock<DbSet<Product>>();
        
        mockProducts.Setup(p => p.FindAsync(productId, It.IsAny<CancellationToken>()))
                   .ReturnsAsync((Product?)null);
        mockContext.Setup(c => c.Products).Returns(mockProducts.Object);

        var query = new GetProductQuery(productId);
        var handler = new GetProductQueryHandler(mockContext.Object);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().BeNull();
    }
}
