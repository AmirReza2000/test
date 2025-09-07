namespace testi.Core.Resources.Entity;

public sealed class UserConsts
{
    public const byte UsernameMinLength = 2;
    public const byte UsernameMaxLength = 200;

    public const byte FirstNameMinLength = 2;
    public const byte FirstNameMaxLength = 200;

    public const byte LastNameMinLength = 2;
    public const byte LastNameMaxLength = 200;

    public const byte PasswordMinLength = 2;
    public const byte PasswordMaxLength = 200;

    public const string RegexPhoneNumberIran = @"^((0?9)|(\+?989))\d{9}$";

    public const string RegexOtpCode = @"^[0-9]{1,6}$";

    public const string RegexEmailAddress = @"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$";

    public const int LengthOtpCode = 6;

    public const string charsAllowdOtoCode = "0123456789";

}
