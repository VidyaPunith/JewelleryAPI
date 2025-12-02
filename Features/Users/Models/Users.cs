namespace JewelleryAPI.Features.Users.Models;

public class User
{
    public int UserId { get; set; }
    public string UserName { get; set; }
    public string? Email { get; set; }
    public string PhoneNumber { get; set; }
    public string PasswordHash { get; set; }
    public bool IsAdmin { get; set; }
    public DateTime CreatedOn { get; set; }
}