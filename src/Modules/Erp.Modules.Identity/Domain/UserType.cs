namespace Erp.Modules.Identity.Domain;

public class UserType
{
    public Guid UserTypeId { get; set; }
    public string UserTypeName { get; set; }= string.Empty;
    public string? UserTypeDescription { get; set; }
}