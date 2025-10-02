using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Swashbuckle.AspNetCore.Annotations;

namespace Request_Time_Tracking_Middleware.Models;

public class Profile
{
    [BindNever]
    public int Id { get; set; }

    [Required]
    public required string UserName { get; set; }

    [Required]
    public required string Password { get; set; }

    [EmailAddress]
    public string? Email { get; set; }

    /// <example>1-800-123-4567</example>
    [Phone]
    public string? PhoneNumber { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public string? UserInfo { get; set; }

    public Profile Clone()
    {
        return new Profile
        {
            Id = this.Id,
            UserName = this.UserName,
            Password = this.Password,
            Email = this.Email,
            PhoneNumber = this.PhoneNumber,
            CreatedAt = this.CreatedAt,
            UserInfo = this.UserInfo
        };
    }
}
