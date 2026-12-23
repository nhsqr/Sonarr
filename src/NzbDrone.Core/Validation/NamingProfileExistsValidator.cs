using FluentValidation.Validators;
using NzbDrone.Core.Profiles.Naming;

namespace NzbDrone.Core.Validation
{
    public class NamingProfileExistsValidator : PropertyValidator
    {
        private readonly INamingProfileService _namingProfileService;

        public NamingProfileExistsValidator(INamingProfileService namingProfileService)
        {
            _namingProfileService = namingProfileService;
        }

        protected override string GetDefaultMessageTemplate() => "Naming Profile does not exist";

        protected override bool IsValid(PropertyValidatorContext context)
        {
            if (context?.PropertyValue == null || (int)context.PropertyValue == 0)
            {
                return true;
            }

            return _namingProfileService.Exists((int)context.PropertyValue);
        }
    }
}
