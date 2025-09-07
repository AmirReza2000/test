using testi.Core.Domain.Users.ValueObjects;
using testi.Core.Resources;
using testi.Core.Resources.Entity;
using FluentValidation;
using Zamin.Extensions.Translations.Abstractions;

namespace testi.Core.RequestResponse.Users.FluentUserValidation
{
    public static class FluentUserValidation
    {
        public static IRuleBuilderOptions<T, string?> ValidatePassword<T>(this IRuleBuilder<T, string?> ruleBuilder, ITranslator translator)
        {
            return ruleBuilder
                .NotEmpty().WithMessage(translator[ProjectValidationError.VALIDATION_ERROR_REQUIRED, arguments: ProjectTranslation.Password])
                .Length(UserConsts.PasswordMinLength, UserConsts.PasswordMaxLength)
                .WithMessage(translator[ProjectValidationError.VALIDATION_ERROR_STRING_LENGTH_BETWEEN, UserConsts.PasswordMinLength.ToString(), UserConsts.PasswordMaxLength.ToString()]);
        }

        public static IRuleBuilderOptions<T, string?> ValidateUsername<T>(this IRuleBuilder<T, string?> ruleBuilder, ITranslator translator)
        {
            return ruleBuilder
                 .NotEmpty().WithMessage(translator[ProjectValidationError.VALIDATION_ERROR_REQUIRED, arguments: ProjectTranslation.Username])
             .Length(UserConsts.UsernameMinLength, UserConsts.UsernameMaxLength)
             .WithMessage(translator[ProjectValidationError.VALIDATION_ERROR_STRING_LENGTH_BETWEEN,
             UserConsts.UsernameMinLength.ToString(), UserConsts.UsernameMaxLength.ToString()]);
        }

        public static IRuleBuilderOptions<T, string?> ValidateFirstName<T>(this IRuleBuilder<T, string?> ruleBuilder, ITranslator translator)
        {
            return ruleBuilder
              .NotEmpty().WithMessage(translator[ProjectValidationError.VALIDATION_ERROR_REQUIRED, arguments: ProjectTranslation.FirstName])
             .Length(UserConsts.FirstNameMinLength, UserConsts.FirstNameMaxLength)
             .WithMessage(translator[ProjectValidationError.VALIDATION_ERROR_STRING_LENGTH_BETWEEN, UserConsts.FirstNameMinLength.ToString(), UserConsts.FirstNameMaxLength.ToString()]);
        }
        public static IRuleBuilderOptions<T, string?> ValidateLastName<T>(this IRuleBuilder<T, string?> ruleBuilder, ITranslator translator)
        {
            return ruleBuilder
              .NotEmpty().WithMessage(translator[ProjectValidationError.VALIDATION_ERROR_REQUIRED, arguments: ProjectTranslation.LastName])
             .Length(UserConsts.LastNameMinLength, UserConsts.LastNameMaxLength)
             .WithMessage(translator[ProjectValidationError.VALIDATION_ERROR_STRING_LENGTH_BETWEEN, UserConsts.LastNameMinLength.ToString(), UserConsts.LastNameMaxLength.ToString()]);
        }
        public static IRuleBuilderOptions<T, string?> ValidatePhoneNumber<T>(this IRuleBuilder<T, string?> ruleBuilder, ITranslator translator)
        {
            return ruleBuilder.NotEmpty()
            .WithMessage(translator[ProjectValidationError.VALIDATION_ERROR_REQUIRED, arguments: ProjectTranslation.PhoneNumber])
               .Matches(UserConsts.RegexPhoneNumberIran).WithMessage(translator[ProjectValidationError.INVALID_PHONENUMBER]);
        }
        public static IRuleBuilderOptions<T, string?> ValidateEmailAddress<T>(this IRuleBuilder<T, string?> ruleBuilder, ITranslator translator)
        {
            return ruleBuilder.NotEmpty()
             .WithMessage(translator[ProjectValidationError.VALIDATION_ERROR_REQUIRED, arguments: ProjectTranslation.EMAILADDRESS])
               .Matches(UserConsts.RegexEmailAddress).WithMessage(translator[ProjectValidationError.INVALID_EMAILADDRESS]);
        }
        public static IRuleBuilderOptions<T, string?> ValidateOTPCode<T>(this IRuleBuilder<T, string?> ruleBuilder, ITranslator translator)
        {
            return ruleBuilder
             .NotEmpty()
             .WithMessage(translator[ProjectValidationError.VALIDATION_ERROR_REQUIRED, arguments: ProjectTranslation.OTPCode])
             .Length(UserConsts.LengthOtpCode)
             .WithMessage(translator[ProjectValidationError.INVALID_OTPCode])
             .Must(a => a.ToCharArray().All(a => UserConsts.charsAllowdOtoCode.Contains(a)))
             .WithMessage(translator[ProjectValidationError.INVALID_OTPCode]);
            ;

        }
        public static IRuleBuilderOptionsConditions<T, string> ValidateNationalCode<T>(
         this IRuleBuilder<T, string> ruleBuilder,
         ITranslator translator)
        {
            return ruleBuilder.Custom((a, b) =>
            {
                try
                {
                    char[] chArray = a.ToCharArray();
                    int[] numArray = new int[chArray.Length];
                    for (int i = 0; i < chArray.Length; i++)
                    {
                        numArray[i] = (int)char.GetNumericValue(chArray[i]);
                    }
                    int num2 = numArray[9];
                    switch (a)
                    {
                        case "0000000000":
                        case "1111111111":
                        case "22222222222":
                        case "33333333333":
                        case "4444444444":
                        case "5555555555":
                        case "6666666666":
                        case "7777777777":
                        case "8888888888":
                        case "9999999999":
                            b.AddFailure(translator[ProjectValidationError.INVALID_NationalCode]);
                            break;
                    }
                    int num3 = ((((((((numArray[0] * 10) + (numArray[1] * 9)) + (numArray[2] * 8)) + (numArray[3] * 7)) + (numArray[4] * 6)) + (numArray[5] * 5)) + (numArray[6] * 4)) + (numArray[7] * 3)) + (numArray[8] * 2);
                    int num4 = num3 - ((num3 / 11) * 11);
                    if (!((((num4 == 0) && (num2 == num4)) || ((num4 == 1) && (num2 == 1))) || ((num4 > 1) && (num2 == Math.Abs((int)(num4 - 11))))))
                    {
                        b.AddFailure(translator[ProjectValidationError.INVALID_NationalCode]);
                    }
                }
                catch
                {
                    b.AddFailure(translator[ProjectValidationError.INVALID_NationalCode]);
                }

            });
        }

        public static IRuleBuilderOptions<T, eRole> ValidateRole<T>(this IRuleBuilder<T, eRole> ruleBuilder, ITranslator translator)
        {
            return ruleBuilder
                .NotEmpty()
                 .WithMessage(translator[ProjectValidationError.VALIDATION_ERROR_REQUIRED, arguments: "role"])
                 .IsInEnum()
                 .WithMessage("value role is invalid");

        }
    }
}
