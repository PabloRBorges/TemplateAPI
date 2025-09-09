using FluentAssertions;
using Moq;
using TemplateAPI.Application.Common.Interfaces;
using TemplateAPI.Application.Products.Commands.CreateProduct;
using TemplateAPI.Domain.Products;
using Xunit;

namespace TemplateAPI.Tests.Products.Commands;

public class CreateProductCommandTests
{
    [Fact]
    public async Task Handle_ShouldCreateProduct_WhenValidCommand()
    {
        // Arrange
        var mockContext = new Mock<IApplicationDbContext>();
        var mockProducts = new Mock<DbSet<Product>>();
        
        mockContext.Setup(c => c.Products).Returns(mockProducts.Object);
        mockContext.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
                  .ReturnsAsync(1);

        var command = new CreateProductCommand(
            "Produto Teste",
            "Descrição do produto teste",
            99.99m,
            10,
            "Categoria Teste"
        );

        var handler = new CreateProductCommandHandler(mockContext.Object);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeEmpty();
        mockProducts.Verify(p => p.Add(It.IsAny<Product>()), Times.Once);
        mockContext.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData("", "Descrição", 99.99, 10, "Categoria", "Nome é obrigatório")]
    [InlineData("Nome", "", 99.99, 10, "Categoria", "Descrição é obrigatória")]
    [InlineData("Nome", "Descrição", 0, 10, "Categoria", "Preço deve ser maior que zero")]
    [InlineData("Nome", "Descrição", 99.99, -1, "Categoria", "Estoque não pode ser negativo")]
    [InlineData("Nome", "Descrição", 99.99, 10, "", "Categoria é obrigatória")]
    public void Validate_ShouldReturnError_WhenInvalidData(
        string name, string description, decimal price, int stock, string category, string expectedError)
    {
        // Arrange
        var command = new CreateProductCommand(name, description, price, stock, category);
        var validator = new CreateProductCommandValidator();

        // Act
        var result = validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorMessage == expectedError);
    }
}
