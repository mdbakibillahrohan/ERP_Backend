using System.ComponentModel.DataAnnotations;

namespace Erp.Modules.Identity.Domain;

public class Role
{
    public Guid Id { get; set; }
    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;
    [MaxLength(300)]
    public string Description { get; set; } = string.Empty;
    public ICollection<User> Users { get; set; } = new HashSet<User>();
}