using testi.Core.Resources;
using testi.Core.Resources.Messages;
using Zamin.Core.Domain.Exceptions;
using Zamin.Core.Domain.ValueObjects;

namespace testi.Core.Domain.Users.ValueObjects;

public class LastName : BaseValueObject<LastName>
{
    #region Properties
    public string Value { get; private set; }
    #endregion

    #region Constant(s)

    public const int MaxLength = 30;

    #endregion /Constant(s)


    #region Constructors and Factories
    public static LastName FromString(string value) => new LastName(value);
    private LastName(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidValueObjectStateException(Validations.Required, DataDictionary.LastName);
        }

        if (value.Length > MaxLength)
        {
            throw new InvalidValueObjectStateException
                (Validations.MaxLength, nameof(LastName), MaxLength.ToString());
        }

        Value = value;
    }
    private LastName()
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
    public static explicit operator string(LastName lastName) => lastName.Value;
    public static implicit operator LastName(string value) => new(value);
    #endregion

    #region Methods
    public override string ToString() => Value;

    #endregion
}
