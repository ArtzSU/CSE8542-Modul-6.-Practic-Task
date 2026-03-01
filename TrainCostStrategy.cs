namespace Modul6
{
    public class TrainCostStrategy : ICostCalculationStrategy
    {
        public decimal CalculateCost(TravelRequest request)
        {
            decimal basePrice = (decimal)request.DistanceKm * 0.2m;

            if (request.ServiceClass == ServiceClass.Business)
                basePrice *= 1.4m;

            return ApplyDiscounts(basePrice, request);
        }

        private decimal ApplyDiscounts(decimal price, TravelRequest request)
        {
            if (request.HasChildDiscount)
                price *= 0.75m;

            if (request.HasSeniorDiscount)
                price *= 0.85m;

            return price * request.Passengers;
        }
    }
}