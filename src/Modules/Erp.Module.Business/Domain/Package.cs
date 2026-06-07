using Erp.Shared.Core.Domain;

namespace Erp.Module.Business.Domain;

public class Package:Entity
{
    public Guid PackageId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public float Price { get; set; }
    public bool IsEnabled { get; set; } = true;
    public ICollection<PackageFeature> Features { get; set; } = new List<PackageFeature>();
}