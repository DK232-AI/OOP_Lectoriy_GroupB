using Marketplace.Domain;

namespace Marketplace.Services;

public class ProductStorage
{
    private readonly Product[] items;
    private int count;

    public ProductStorage(int capacity)
    {
        if (capacity < 0)
            throw new ArgumentOutOfRangeException(nameof(capacity), "Ёмкость не может быть отрицательной.");

        items = new Product[capacity];
    }

    public int Count => count;

    public bool Add(Product product)
    {
        if (product is null)
            return false;

        if (!HasFreeSlot())
            return false;

        items[count] = product;
        count++;
        return true;
    }

    public Product? GetAt(int index)
    {
        if (!IsValidIndex(index))
            return null;

        return items[index];
    }

    public string CountByType()
    {
        int digital = 0;
        int physical = 0;
        int promo = 0;

        for (int i = 0; i < count; i++)
        {
            if (items[i] is PromoProduct)
                promo++;
            else if (items[i] is DigitalProduct)
                digital++;
            else if (items[i] is PhysicalProduct)
                physical++;
        }

        return $"Цифровых товаров: {digital}, физических товаров: {physical}, акционных товаров: {promo}";
    }

    public DigitalProduct? FindDigitalByTitle(string title)
    {
        for (int i = 0; i < count; i++)
        {
            if (items[i].Title == title)
            {
                return items[i] as DigitalProduct;
            }
        }

        return null;
    }

    private bool HasFreeSlot() => count < items.Length;

    private bool IsValidIndex(int index) => index >= 0 && index < count;
}
