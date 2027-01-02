using AquaResilience.Control.Contracts;
using AquaResilience.Control.Services.Validation;

namespace AquaResilience.Control.Services;

public class WaterSystemValidator : IWaterSystemValidator
{
    public ValidationResult Validate(WaterSystem system)
    {
        bool isValid = true;
        var issues = new List<string>();

        if(system == null ||
           system.Municipalities == null ||
           system.Municipalities.Count <= 0 ||
           system.Reservoirs == null ||
           system.Reservoirs.Count <= 0)
        {
            isValid = false;
            if (!issues.Contains("empty-system"))
            {
                issues.Add("empty-system");
            }
        }
        else
        {
            if (!DuplicateMunicipalityId.Validation(system))
            {
                isValid = false;
                if (!issues.Contains("duplicate-municipality-id"))
                {
                    issues.Add("duplicate-municipality-id");
                }
            }

            if (!DuplicateReservoirId.Validation(system))
            {
                isValid = false;
                if (!issues.Contains("duplicate-reservoir-id"))
                {
                    issues.Add("duplicate-reservoir-id");
                }
            }

            if (!InvalidPriority.Validation(system))
            {
                isValid = false;
                if (!issues.Contains("invalid-priority"))
                {
                    issues.Add("invalid-priority");
                }
            }

            if (!InvalidMinimumNeed.Validation(system))
            {
                isValid = false;
                if (!issues.Contains("invalid-minimum-need"))
                {
                    issues.Add("invalid-minimum-need");
                }
            }

            if (!InvalidReservoirVolume.Validation(system))
            {
                isValid = false;
                if (!issues.Contains("invalid-reservoir-volume"))
                {
                    issues.Add("invalid-reservoir-volume");
                }
            }

            if (!UnkonwMunicipality.Validation(system))
            {
                isValid = false;
                if (!issues.Contains("unknown-municipality"))
                {
                    issues.Add("unknown-municipality");
                }
            }
        }


        return new ValidationResult(isValid, issues);
    }
}
