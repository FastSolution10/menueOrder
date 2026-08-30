using MenueOrder.Domain.Common;

namespace MenueOrder.Domain.Entities;

public class Restaurant : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? LegalName { get; set; }
    public string? LogoUrl { get; set; }
    public string DefaultCurrency { get; set; } = string.Empty;

    public ICollection<Branch> Branches { get; set; } = new List<Branch>();
}
