
using System.ComponentModel.DataAnnotations;

namespace Erp.Modules.Identity.Domain;

public class User
{
    [Key]
    public Guid UserId { get; set; }
    public Guid RoleId { get; set; }
    public int FirstName { get; set; }
    public int LastName { get; set; }
    public DateTime DateOfBirth { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}