using System;

namespace Marketplace.Domain;

public class PromoProduct : Product
{
    private int discountPercent;

    public int DiscountPercent
    {
        get => discountPercent;
        init
        {
            EnsureDiscount(value);
            discountPercent = value;
        }
    }

    public new string GetInfo() => base.GetInfo() + $", скидка: {DiscountPercent}%";

    public string ExplainDifference() =>
        "Скрытие через new выбирает метод по типу ссылки. Переопределение через override — по типу объекта.";

    private static void EnsureDiscount(int discountPercent)
    {
        if (discountPercent < 0 || discountPercent > 50)
            throw new ArgumentOutOfRangeException(nameof(discountPercent), "Скидка должна быть от 0 до 50 процентов.");
    }
}
