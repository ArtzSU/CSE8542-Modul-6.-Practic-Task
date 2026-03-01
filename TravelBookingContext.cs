namespace Modul6
{
    public class TravelBookingContext
    {
        private ICostCalculationStrategy _strategy;

        public void SetStrategy(ICostCalculationStrategy strategy)
        {
            _strategy = strategy ?? throw new ArgumentNullException("Strategy cannot be null");
        }

        public decimal Calculate(TravelRequest request)
        {
            if (_strategy == null)
                throw new InvalidOperationException("Strategy not set");

            if (request.DistanceKm <= 0 || request.Passengers <= 0)
                throw new ArgumentException("Invalid travel data");

            return _strategy.CalculateCost(request);
        }
    }
}