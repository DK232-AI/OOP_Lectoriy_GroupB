using System;
using ProductId = System.Int32;

namespace Marketplace.Domain;

public class Product
{
    public const int MaxPrice = 1_000_000;

    private static int nextId;
    private decimal price;

    public static int CreatedCount => nextId;
    public ProductId Id { get; }
    public required string Title { get; init; }
    public string? Description { get; set; }

    public decimal Price
    {
        get => price;
        init
        {
            if (value < 0m || value > MaxPrice)
                throw new ArgumentOutOfRangeException(nameof(value), $"Цена должна быть от 0 до {MaxPrice}.");

            price = value;
        }
    }

    public Product()
    {
        Id = checked(++nextId);
    }

    public string GetDescription() => Description ?? "описание не указано";

    public virtual string GetInfo() => $"#{Id} {Title} — {Price} руб.";
}
