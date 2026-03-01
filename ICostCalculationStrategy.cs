namespace Modul6
{
    public interface ICostCalculationStrategy
    {
        decimal CalculateCost(TravelRequest request);
    }
}