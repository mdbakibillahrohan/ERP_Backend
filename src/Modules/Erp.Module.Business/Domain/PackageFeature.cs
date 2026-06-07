using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Erp.Shared.Core.Domain;

namespace Erp.Module.Business.Domain;

public class PackageFeature:Entity
{
    [Key]
    public int PackageFeatureId  { get; set; }
    public Guid PackageId { get; set; }
    public Guid FeatureId { get; set; }
    [ForeignKey(nameof(PackageId))]
    public Package Package { get; set; } = null!;
}