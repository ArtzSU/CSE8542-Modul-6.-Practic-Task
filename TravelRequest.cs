namespace Modul6
{
    public enum ServiceClass
    {
        Economy,
        Business
    }

    public class TravelRequest
    {
        public double DistanceKm { get; set; }
        public ServiceClass ServiceClass { get; set; }
        public int Passengers { get; set; }
        public bool HasChildDiscount { get; set; }
        public bool HasSeniorDiscount { get; set; }
        public bool ExtraBaggage { get; set; }
    }
}