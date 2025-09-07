using testi.Core.Resources;
using testi.Core.Resources.Messages;
using System.Text.RegularExpressions;
using Zamin.Core.Domain.Exceptions;
using Zamin.Core.Domain.ValueObjects;

namespace testi.Core.Domain.Users.ValueObjects;

public class Username : BaseValueObject<Username>
{
    #region Properties
    public string Value { get; private set; }
    #endregion

    #region Constant(s)
    public const int MinLength = 3;

    public const int MaxLength = 20;

    public const string RegularExpression = "^[a-zA-Z0-9_-]{8,20}$";
    #endregion /Constant(s)


    #region Constructors and Factories
    public static Username FromString(string value) => new Username(value);
    public Username(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidValueObjectStateException(Validations.Required, DataDictionary.Username);
        }

        if (value.Length < MinLength)
        {
            throw new InvalidValueObjectStateException(Validations.MinLength, nameof(Username), MinLength.ToString());
        }
        if (value.Length > MaxLength)
        {
            throw new InvalidValueObjectStateException(Validations.MaxLength, nameof(Username), MaxLength.ToString());
        }
        if (Regex.IsMatch
                (input: value, pattern: RegularExpression) == false)
        {
            throw new InvalidValueObjectStateException(Validations.Username);
        }
        Value = value;
    }
    private Username()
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
    public static explicit operator string(Username username) => username.Value;
    public static implicit operator Username(string value) => new(value);
    #endregion

    #region Methods
    public override string ToString() => Value;

    #endregion
}
