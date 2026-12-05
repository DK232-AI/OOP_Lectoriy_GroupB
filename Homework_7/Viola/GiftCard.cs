namespace Marketplace.Domain;

public class GiftCard : DigitalProduct
{
    public int Nominal { get; init; }

    public sealed override string GetInfo()
    {
        return base.GetInfo() + $", номинал: {Nominal} руб.";
    }
}
