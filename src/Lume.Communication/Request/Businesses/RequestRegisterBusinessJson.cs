using Lume.Domain.Enum;
using Lume.Domain.ValueObjects;

namespace Lume.Communication.Request.Businesses
{
    public class RequestRegisterBusinessJson
    {
        public string ShortName { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public Address Address { get; set; } = new Address();
        public Sector Sector { get; set; }
    }
}
