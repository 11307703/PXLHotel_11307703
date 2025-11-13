using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace PXLHotel_11307703_METVIDEO.ModelValidations
{
    public class NoNumbers : Attribute, IModelValidator
    {
        public IEnumerable<ModelValidationResult> Validate(ModelValidationContext context)
        {

            List<ModelValidationResult> results = new List<ModelValidationResult>();

            if (context.Model.ToString().Any(char.IsDigit))
            {
                var result = new ModelValidationResult("", "Geen cijfers aub.");
                results.Add(result);
            }

            return results;
        }
    }
}
