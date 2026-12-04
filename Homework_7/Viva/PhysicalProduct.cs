using System;

namespace Marketplace.Domain;

public class PhysicalProduct : Product
{
    private double weightKg;

    public string WarehouseCode { get; init; } = string.Empty;

    public double WeightKg
    {
        get => weightKg;
        init
        {
            EnsureWeight(value);
            weightKg = value;
        }
    }

    public override string GetInfo() => base.GetInfo() + $", вес: {WeightKg} кг, склад: {WarehouseCode}";

    private static void EnsureWeight(double weightKg)
    {
        if (!double.IsFinite(weightKg) || weightKg <= 0)
            throw new ArgumentOutOfRangeException(nameof(weightKg), "Вес должен быть положительным конечным числом.");
    }
}
