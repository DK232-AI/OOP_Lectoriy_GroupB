using System.Text;
using Marketplace.Domain;

namespace Marketplace.Services;

public class ProductInfoService
{
    public string BuildCatalogReport(Product[] products)
    {
        if (products is null || products.Length == 0)
            return "Каталог пуст.";

        var sb = new StringBuilder();
        sb.AppendLine("- Отчёт по каталогу:");

        for (int i = 0; i < products.Length; i++)
        {
            sb.AppendLine(BuildLine(products[i], i + 1));
        }

        sb.AppendLine($"Всего товаров: {CountTotal(products)}");
        return sb.ToString();
    }

    private string BuildLine(Product product, int position)
    {
        if (product is null)
            return $"{position}. [null]";

        return $"{position}. {product.GetInfo()}";
    }

    private int CountTotal(Product[] products)
    {
        int total = 0;
        for (int i = 0; i < products.Length; i++)
        {
            if (products[i] is not null)
                total++;
        }
        return total;
    }
}
