using testi.Core.Domain.Carts.Entities;
using testi.Core.Domain.Orders.Entities;
using testi.Core.Domain.Users.Events;
using testi.Core.Resources.Utility;
using System.ComponentModel.DataAnnotations;
using Zamin.Core.Domain.Entities;

namespace testi.Core.Domain.Users.Entities;

public sealed class User : AggregateRoot<int>
{

    #region Properties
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


    public Cart Cart { get; set; }
    public ICollection<Order> Orders { get; set; }
    #endregion
    private User() { }
    private User(string firstName, string lastName,
        string phoneNumber, string role, string emailAddress)
    {
        EmailAddress = emailAddress;
        FirstName = firstName;
        LastName = lastName;
        PhoneNumber = phoneNumber;
        Role = role;
    }



    #region Commands

    public static User Create(string firstName, string lastName,
        string phoneNumber, string role, string emailAddress)
        => new(firstName, lastName, phoneNumber, role, emailAddress);

    public void Delete()
    {
        AddEvent(new UserDeleted(BusinessId.Value));
    }
    public void UpdateInfo(string firstName, string lastName, string phoneNumber, string nationalCode)
    {
        FirstName = firstName;
        LastName = lastName;
        PhoneNumber = phoneNumber;
        AddEvent(new UserUpdatedInfo(BusinessId.Value, FirstName, LastName, PhoneNumber));
    }
    public void UpdateAccount(string userName, string hashedPassword)
    {
        HashedPassword = hashedPassword;
        AddEvent(new UserUpdatedAccount(BusinessId.Value, HashedPassword));
    }
    public void Lockout(DateTime lockoutDate)
    {
        IsLockout = true;
        LockoutEnd = lockoutDate;
    }

    public void Unlock()
    {
        IsLockout = false;
        LockoutEnd = null;
    }

    public void SetOTP(string OTP)
    {
        HashedOTP = OTP.HashString();
        OTPCreationDate = DateTime.Now;
    }

    public void UserLogin()
    {
        LastLogin = DateTime.Now;
    }

    public bool OTPisVaild(string OTP, int OTPExpirationInMinutes)
    {
        if (HashedOTP == OTP.HashString())
        {
            if (OTPCreationDate.Value.AddMinutes(OTPExpirationInMinutes) > DateTime.Now)
            {
                if (PhoneNumberConfirmed == false)
                    PhoneNumberConfirmed = true;
                return true;
            }
        }
        return false;
    }

    #endregion

}