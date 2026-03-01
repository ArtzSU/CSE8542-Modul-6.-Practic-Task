namespace Modul6
{
    public class BusCostStrategy : ICostCalculationStrategy
    {
        public decimal CalculateCost(TravelRequest request)
        {
            decimal basePrice = (decimal)request.DistanceKm * 0.1m;

            return ApplyDiscounts(basePrice, request);
        }

        private decimal ApplyDiscounts(decimal price, TravelRequest request)
        {
            if (request.HasChildDiscount)
                price *= 0.8m;

            if (request.HasSeniorDiscount)
                price *= 0.9m;

            return price * request.Passengers;
        }
    }   
}