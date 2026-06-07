using System.ComponentModel.DataAnnotations;
using Erp.Shared.Core.Domain;

namespace Erp.Module.Business.Domain;

public class Business:Entity
{
    [Key]
    public Guid BusinessId { get; set; }
    public string BusinessName { get; set; } = string.Empty;
    public string BusinessDescription { get; set; } = string.Empty;
}