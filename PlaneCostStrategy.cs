namespace Modul6
{
    public class PlaneCostStrategy : ICostCalculationStrategy
    {
        public decimal CalculateCost(TravelRequest request)
        {
            decimal basePrice = (decimal)request.DistanceKm * 0.5m;

            if (request.ServiceClass == ServiceClass.Business)
                basePrice *= 1.8m;

            if (request.ExtraBaggage)
                basePrice += 50;

            return ApplyDiscounts(basePrice, request);
        }

        private decimal ApplyDiscounts(decimal price, TravelRequest request)
        {
            if (request.HasChildDiscount)
                price *= 0.7m;

            if (request.HasSeniorDiscount)
                price *= 0.8m;

            return price * request.Passengers;
        }
    }   
}