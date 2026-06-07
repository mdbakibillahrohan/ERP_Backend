using System.ComponentModel.DataAnnotations;

namespace Erp.Modules.Identity.Domain;

public class UserToken
{
    [Key]
    public Guid UserTokenId { get; set; }
    public Guid UserId { get; set; }
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public bool IsBlocked { get; set; } = false;
    public DateTime? BlockedAt { get; set; }
    public Guid? BlockedBy { get; set; }
    public DateTime CreatedAt { get; set; }
}