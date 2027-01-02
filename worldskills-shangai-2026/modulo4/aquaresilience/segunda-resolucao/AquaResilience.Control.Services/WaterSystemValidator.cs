using AquaResilience.Control.Contracts;
using AquaResilience.Control.Services.Validations;

namespace AquaResilience.Control.Services;

public class WaterSystemValidator : IWaterSystemValidator
{
    public ValidationResult Validate(WaterSystem system)
    {
        bool isValid = true;
        var issues = new List<string>();

        if (system == null ||
           system.Municipalities == null || system.Municipalities.Count == 0 || system.Municipalities.All(m => m == null) ||
           system.Reservoirs == null || system.Reservoirs.Count == 0 || system.Reservoirs.All(r => r == null)
           )
        {
            isValid = false;
            if (!issues.Contains("empty-system"))
            {
                issues.Add("empty-system");
            }
        }
        else
        {
            if (!Validation.DuplicateMunicipalityId(system))
            {
                isValid = false;
                if (!issues.Contains("duplicate-municipality-id"))
                {
                    issues.Add("duplicate-municipality-id");

                }
            }

            if (!Validation.DuplicateReservoirId(system))
            {
                isValid = false;
                if (!issues.Contains("duplicate-reservoir-id"))
                {
                    issues.Add("duplicate-reservoir-id");

                }
            }

            if (!Validation.InvalidPriority(system))
            {
                isValid = false;
                if (!issues.Contains("invalid-priority"))
                {
                    issues.Add("invalid-priority");

                }
            }

            if (!Validation.InvalidMinimumNeed(system))
            {
                isValid = false;
                if (!issues.Contains("invalid-minimum-need"))
                {
                    issues.Add("invalid-minimum-need");

                }
            }

            if (!Validation.InvalidReservoirVolume(system))
            {
                isValid = false;
                if (!issues.Contains("invalid-reservoir-volume"))
                {
                    issues.Add("unknown-municipality");

                }
            }
        }

        return new ValidationResult(isValid, issues);
    }
}
