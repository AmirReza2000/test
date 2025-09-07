using testi.Core.Resources;
using testi.Core.Resources.Messages;
using System.Text.RegularExpressions;
using Zamin.Core.Domain.Exceptions;
using Zamin.Core.Domain.ValueObjects;

namespace testi.Core.Domain.Users.ValueObjects;

public class CellPhoneNumber : BaseValueObject<CellPhoneNumber>
{
    #region Properties
    public string Value { get; private set; }

    public bool IsVerified { get; private set; }

    public string VerificationKey { get; private set; }
    #endregion

    #region Constant(s)

    public const int FixLength = 11;

    public const int VerificationKeyFixLength = 6;

    public const string RegularExpression = @"09\d{9}";
    #endregion /Constant(s)


    #region Constructors and Factories
    public static CellPhoneNumber FromString(string value) => new CellPhoneNumber(value);
    private CellPhoneNumber(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidValueObjectStateException(Validations.Required, DataDictionary.CellPhoneNumber);
        }

        if (Regex.IsMatch
                (input: value, pattern: RegularExpression) == false)
        {
            throw new InvalidValueObjectStateException(Validations.CellPhoneNumber);
        }

        Value = value;
        IsVerified = false;
        VerificationKey = "123456";
    }
    private CellPhoneNumber()
    {

    }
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
