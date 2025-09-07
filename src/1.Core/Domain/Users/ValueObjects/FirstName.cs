using testi.Core.Resources;
using testi.Core.Resources.Messages;
using Zamin.Core.Domain.Exceptions;
using Zamin.Core.Domain.ValueObjects;

namespace testi.Core.Domain.Users.ValueObjects;

public class FirstName : BaseValueObject<FirstName>
{
    #region Properties
    public string Value { get; private set; }
    #endregion

    #region Constant(s)

    public const int MaxLength = 30;

    #endregion /Constant(s)


    #region Constructors and Factories
    public static FirstName FromString(string value) => new FirstName(value);
    private FirstName(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidValueObjectStateException(Validations.Required, DataDictionary.FirstName);
        }

        if (value.Length > MaxLength)
        {
            throw new InvalidValueObjectStateException
                (Validations.MaxLength, nameof(FirstName), MaxLength.ToString());
        }

        Value = value;
    }
    private FirstName()
    {

    }
    #endregion

    #region Operator Overloading
    public static explicit operator string(FirstName firstName) => firstName.Value;
    public static implicit operator FirstName(string value) => new(value);
    #endregion

    #region Equality Check
    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
    #endregion

    #region Methods
    public override string ToString() => Value;

    #endregion
}
