namespace Lume.Domain.ValueObjects
{
    public class Address
    {
        public int Cep { get; set; }
        public string Country { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Neighborhood { get; set; } = string.Empty;
        public string Street { get; set; } = string.Empty;
        public int Number { get; set; }
        public string? AdditionalInformation { get; set; }
    }
}