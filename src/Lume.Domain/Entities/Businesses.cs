using Lume.Domain.Enum;
using Lume.Domain.ValueObjects;

namespace Lume.Domain.Entities
{
    public class Business
    {
        public Guid Id { get; set; }
        public string ShortName { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
        public Address Address { get; set; } = new Address();
        public Sector Sector { get; set; } 
    }
}
