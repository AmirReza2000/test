using System.ComponentModel.DataAnnotations;

namespace testi.Core.RequestResponse.Users.Queries.GetSelectList;

public sealed class UserSelectItemQr
{
    public int Id { get; set; }
    [Required]
    public string EmailAddress { get; set; }
    [Required]
    public string FirstName { get; set; }

    [Required]
    public string LastName { get; set; }

    [Required]
    public string PhoneNumber { get; set; }

    [Required]
    public bool PhoneNumberConfirmed { get; set; } = false;

    public string? HashedOTP { get; set; }

    [Required]
    public string HashedPassword { get; set; } = string.Empty;

    public bool IsLockout { get; set; } = false;

    [Required]
    public string Role { get; set; }

    public DateTime? LockoutEnd { get; set; }

    public DateTime? LastLogin { get; set; }

    public DateTime? OTPCreationDate { get; set; }


}