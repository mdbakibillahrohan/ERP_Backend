using Erp.Shared.Core.Domain;

namespace Erp.Module.Business.Domain;

public class BusinessConfig:Entity
{
    public Guid BusinessConfigId { get; set; }
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
}