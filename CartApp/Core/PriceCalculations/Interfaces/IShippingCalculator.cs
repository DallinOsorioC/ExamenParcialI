namespace CartApp.Core.Calcs.Interfaces
{
    public interface IShippingCalculator
    {
        decimal Calculate(decimal cartSubtotal);
    }
}
