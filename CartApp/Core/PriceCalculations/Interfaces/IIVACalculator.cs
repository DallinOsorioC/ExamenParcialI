namespace CartApp.Core.Calcs.Interfaces
{
    public interface IIVACalculator
    {
        decimal Calculate(decimal subtotalAfterDiscount);
    }
}
