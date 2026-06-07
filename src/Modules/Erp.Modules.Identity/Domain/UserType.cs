using System.ComponentModel.DataAnnotations;

namespace Erp.Modules.Identity.Domain;

public class UserType
{
    public Guid UserTypeId { get; set; }
    [Required]
    [MaxLength(50)]
    public string UserTypeName { get; set; }= string.Empty;
    [MaxLength(200)]
    public string? UserTypeDescription { get; set; }
}