namespace testi.Core.RequestResponse.Users.Queries.GetPagedFilter;

public sealed class UserListItemQr
{
    public int Id { get; set; }
    public Guid BusinessId { get; set; }
    public string? EmailAddress { get; set; }
    public string? FirstName { get; set; }

    public string? LastName { get; set; }
    public string? PhoneNumber { get; set; }

    public bool PhoneNumberConfirmed { get; set; }

    public bool IsLockout { get; set; } = false;
    public string? Role { get; set; }
    public string? CreatedByUserId { get; set; }
    public DateTime? CreatedDateTime { get; set; }
    public string? ModifiedByUserId { get; set; }
    public DateTime? ModifiedDateTime { get; set; }
    public DateTime? LockoutEnd { get; set; }

    public DateTime? LastLogin { get; set; }

    public DateTime? OTPCreationDate { get; set; }
}