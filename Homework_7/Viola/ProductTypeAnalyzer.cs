using Marketplace.Domain;

namespace Marketplace.Services;

public sealed class ProductTypeAnalyzer
{
    public string GetTypeName(Product product)
    {
        if (product is null)
            return "null";

        return product.GetType().Name;
    }

    public string Describe(Product product)
    {
        if (product is null)
            return "Объект отсутствует";

        return product switch
        {
            GiftCard gift => $"Подарочная карта: {gift.GetInfo()}",
            PromoProduct promo => $"Акционный товар: {promo.GetInfo()}",
            PhysicalProduct phys => $"Физический товар: {phys.GetInfo()}",
            DigitalProduct digital => $"Цифровой товар: {digital.GetInfo()}",
            Product p => $"Прочий товар: {p.GetInfo()}",
        };
    }

    public bool IsDigital(Product product)
    {
        return product is DigitalProduct;
    }

    public DigitalProduct? AsDigital(Product product)
    {
        return product as DigitalProduct;
    }
}
