using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace PXLHotel_11307703_METVIDEO.ModelValidations
{
    public class Country : Attribute, IModelValidator
    {
        public IEnumerable<ModelValidationResult> Validate(ModelValidationContext context)
        {

            var results = new List<ModelValidationResult>();

            var value = context.Model as string;

            // leeg of niet BE/NL => fout
            if (string.IsNullOrWhiteSpace(value) || (value != "BE" && value != "NL"))
            {
                results.Add(new ModelValidationResult(nameof(context.Model),
                    "Mag enkel BE of NL zijn."));
            }

            return results;


        }
    }
}
