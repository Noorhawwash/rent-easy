namespace RentEasy.Models.ViewModels;

public class UserRoleViewModel
{
    public string UserId { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsAdmin { get; set; }
    public bool IsLandlord { get; set; }
    public bool IsTenant { get; set; }
}
