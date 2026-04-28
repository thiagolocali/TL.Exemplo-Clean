using TL.Domain.Events;
using TL.Domain.Exceptions;

namespace TL.Domain.Entities;

public class Product : BaseEntity
{
    public string Name { get; private set; } = null!;
    public string Description { get; private set; } = null!;
    public decimal Price { get; private set; }
    public int StockQuantity { get; private set; }
    public string Category { get; private set; } = null!;
    public string Sku { get; private set; } = null!;

    private Product() { }

    public static Product Create(string name, string description, decimal price, int stockQuantity, string category, string sku)
    {
        ValidatePrice(price);
        ValidateStock(stockQuantity);

        var product = new Product
        {
            Name = name.Trim(),
            Description = description.Trim(),
            Price = price,
            StockQuantity = stockQuantity,
            Category = category.Trim(),
            Sku = sku.Trim().ToUpperInvariant()
        };

        product.AddDomainEvent(new ProductCriadoEvent(product.Id, product.Sku, product.Name));
        return product;
    }

    public void Update(string name, string description, decimal price, int stockQuantity, string category)
    {
        ValidatePrice(price);
        ValidateStock(stockQuantity);

        Name = name.Trim();
        Description = description.Trim();
        Price = price;
        StockQuantity = stockQuantity;
        Category = category.Trim();
        SetUpdatedAt();

        AddDomainEvent(new ProductAtualizadoEvent(Id, Name));
    }

    public void Delete()
    {
        Deactivate();
        AddDomainEvent(new ProductRemovidoEvent(Id));
    }

    public void AddStock(int quantity)
    {
        if (quantity <= 0)
            throw new DomainException("A quantidade a adicionar deve ser maior que zero.");
        StockQuantity += quantity;
        SetUpdatedAt();
        AddDomainEvent(new EstoqueAdicionadoEvent(Id, quantity, StockQuantity));
    }

    public void RemoveStock(int quantity)
    {
        if (quantity <= 0)
            throw new DomainException("A quantidade a remover deve ser maior que zero.");
        if (quantity > StockQuantity)
            throw new DomainException($"Estoque insuficiente. Disponível: {StockQuantity}, Solicitado: {quantity}.");
        StockQuantity -= quantity;
        SetUpdatedAt();
        AddDomainEvent(new EstoqueRemovidoEvent(Id, quantity, StockQuantity));
    }

    private static void ValidatePrice(decimal price)
    {
        if (price < 0)
            throw new DomainException("O preço não pode ser negativo.");
    }

    private static void ValidateStock(int stock)
    {
        if (stock < 0)
            throw new DomainException("A quantidade em estoque não pode ser negativa.");
    }
}
