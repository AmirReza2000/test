using testi.Core.RequestResponse.Users.Queries.GetById;
using testi.Core.RequestResponse.Users.Queries.GetCurrentUser;
using testi.Core.RequestResponse.Users.Queries.GetPagedFilter;
using testi.Core.RequestResponse.Users.Queries.GetSelectList;
using System.ComponentModel.DataAnnotations;

namespace testi.Infra.Data.Sql.Queries.Users.Entities;

public sealed class User
{

    #region Properties
    public int Id { get; set; }
    public Guid BusinessId { get; set; }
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
    public string? CreatedByUserId { get; set; }
    public DateTime? CreatedDateTime { get; set; }
    public string? ModifiedByUserId { get; set; }
    public DateTime? ModifiedDateTime { get; set; }
    public DateTime? LockoutEnd { get; set; }

    public DateTime? LastLogin { get; set; }

    public DateTime? OTPCreationDate { get; set; }

    #endregion

    public static explicit operator UserQr(User entity) => new()
    {
        Id = entity.Id,
        BusinessId = entity.BusinessId,
        EmailAddress = entity.EmailAddress,
        FirstName = entity.FirstName,
        LastName = entity.LastName,
        PhoneNumber = entity.PhoneNumber,
        PhoneNumberConfirmed = entity.PhoneNumberConfirmed,
        IsLockout = entity.IsLockout,
        Role = entity.Role,
        CreatedByUserId = entity.CreatedByUserId,
        CreatedDateTime = entity.CreatedDateTime,
        ModifiedByUserId = entity.ModifiedByUserId,
        ModifiedDateTime = entity.ModifiedDateTime,
        LockoutEnd = entity.LockoutEnd,
        LastLogin = entity.LastLogin,
        OTPCreationDate = entity.OTPCreationDate,
    };

    public static explicit operator CurrentUserQr(User entity) => new()
    {
        Id = entity.Id,
        EmailAddress = entity.EmailAddress,
        FirstName = entity.FirstName,
        LastName = entity.LastName,
        PhoneNumber = entity.PhoneNumber,
    };
    public static explicit operator UserSelectItemQr(User entity) => new()
    {
        Id = entity.Id
    };

    public static explicit operator UserListItemQr(User entity) => new()
    {
        Id = entity.Id,
        BusinessId = entity.BusinessId,
        EmailAddress = entity.EmailAddress,
        FirstName = entity.FirstName,
        LastName = entity.LastName,
        PhoneNumber = entity.PhoneNumber,
        PhoneNumberConfirmed = entity.PhoneNumberConfirmed,
        IsLockout = entity.IsLockout,
        Role = entity.Role,
        CreatedByUserId = entity.CreatedByUserId,
        CreatedDateTime = entity.CreatedDateTime,
        ModifiedByUserId = entity.ModifiedByUserId,
        ModifiedDateTime = entity.ModifiedDateTime,
        LockoutEnd = entity.LockoutEnd,
        LastLogin = entity.LastLogin,
        OTPCreationDate = entity.OTPCreationDate,
    };
}
