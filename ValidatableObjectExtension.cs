using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace EcoSQL.Request
{
    /// <summary>Provides extension methods for validating objects that implement <see cref="IValidatableObject"/>.</summary>
    public static class ValidatableObjectExtension
    {
        /// <summary>Validates the object and optionally sets a message in the provided <see cref="IMessageUnit"/>.</summary>
        /// <param name="validatableObject">The object to validate.</param>
        /// <param name="messageUnit">The message unit to set the validation message in.</param>
        /// <returns>True if the object is valid; otherwise, false.</returns>
        public static bool IsValid(
            this IValidatableObject validatableObject,
            IMessageUnit? messageUnit = null)
        {
            IEnumerable<ValidationResult> errors =
                validatableObject.Validate(new ValidationContext(validatableObject));
    
            if (errors.Any())
            {
                foreach (var error in errors)
                {
                    if (!(messageUnit is null))
                        messageUnit.Message = error.ErrorMessage;
                }
    
                return false;
            }
    
            return true;
        }
    }
}