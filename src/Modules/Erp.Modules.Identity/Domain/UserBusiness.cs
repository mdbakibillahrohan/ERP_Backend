using System.ComponentModel.DataAnnotations;

namespace Erp.Modules.Identity.Domain;

public class UserBusiness
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid BusinessId { get; set; }
    public DateTime CreatedOn { get; set; }
    public bool IsDeleted { get; set; } = false;
    public bool IsBlocked { get; set; } = false;
    public Guid? DeletedBy { get; set; }
    public DateTime? DeletedAt  { get; set; }
    public Guid ? BlockedBy { get; set; }
    public DateTime? BlockedAt { get; set; }
    [MaxLength(200)]
    public string? BlockedReason { get; set; }
}