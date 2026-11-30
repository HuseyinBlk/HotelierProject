using Microsoft.AspNetCore.Identity;

namespace HotelierProject.Entity.Concrete;

public class AppUser : IdentityUser<int>
{
    public string Name { get; set; } = string.Empty;
    public string Surname { get; set; } = string.Empty;
    public string? City { get; set; }
    public string? ImageUrl { get; set; }
    public string? WorkDepartment { get; set; }
}