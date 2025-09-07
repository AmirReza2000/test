using testi.Core.Resources;
using testi.Core.Resources.Messages;
using System.Text.RegularExpressions;
using Zamin.Core.Domain.Exceptions;
using Zamin.Core.Domain.ValueObjects;

namespace testi.Core.Domain.Users.ValueObjects;

public class Password : BaseValueObject<Password>
{
    #region Properties
    public string Value { get; private set; }
    #endregion

    #region Constant(s)
    public const int MinLength = 8;

    public const int MaxLength = 20;

    public const string RegularExpression = @"^[a-zA-Z0-9_!@#$%^&]{8,20}$";
    #endregion /Constant(s)


    #region Constructors and Factories
    public static Password FromString(string value) => new Password(value);
    public Password(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidValueObjectStateException(Validations.Required, DataDictionary.Password);
        }

        if (value.Length < MinLength)
        {
            throw new InvalidValueObjectStateException(Validations.MinLength, nameof(Password), MinLength.ToString());
        }
        if (value.Length > MaxLength)
        {
            throw new InvalidValueObjectStateException(Validations.MaxLength, nameof(Password), MaxLength.ToString());
        }
        if (Regex.IsMatch
                (input: value, pattern: RegularExpression) == false)
        {
            throw new InvalidValueObjectStateException(Validations.Password);
        }
        Value = value;
    }
    private Password()
    {

    }
    #endregion


    #region Equality Check
    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
    #endregion

    #region Operator Overloading

    public static explicit operator string(Password password) => password.Value;
    public static implicit operator Password(string value) => new(value);

    #endregion

    #region Methods
    public override string ToString() => Value;

    #endregion
}
