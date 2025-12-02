namespace JewelleryAPI.Features.Users.RequestDTOs;

public class SignupRequest
{
    public string FullName { get; set; }
    public string PhoneNumber { get; set; }
    public string? Email { get; set; }
    public string Password { get; set; }
}