using EcoGrid.Billing.Contracts;
using EcoGrid.Billing.Services.Validators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcoGrid.Billing.Services
{
    public class PlanValidator : IPlanValidator
    {
        public ValidationResult Validate(EnergyPlan plan)
        {
            bool isValid = true;
            var issues = new List<string>();

            if(plan == null || plan.Meters == null || plan.Meters.Count <= 0)
            {
                isValid = false;
                if (!issues.Contains("empty-plan"))
                {
                    issues.Add("empty-plan");
                }
            }
            else
            {
                if (!InvalidMeter.Validator(plan))
                {
                    isValid = false;
                    if (!issues.Contains("invalid-meter"))
                    {
                        issues.Add("invalid-meter");
                    }
                }

                if (!DuplicateMeter.Validator(plan))
                {
                    isValid = false;
                    if (!issues.Contains("duplicate-meter"))
                    {
                        issues.Add("duplicate-meter");
                    }
                }

                if (!EmptyTariff.Validator(plan))
                {
                    isValid = false;
                    if (!issues.Contains("empty-tariff"))
                    {
                        issues.Add("empty-tariff");
                    }
                }

                if (!InvalidBandLimit.Validator(plan))
                {
                    isValid = false;
                    if (!issues.Contains("invalid-band-limit"))
                    {
                        issues.Add("invalid-band-limit");
                    }
                }

                if (!InvalidOpenBand.Validator(plan))
                {
                    isValid = false;
                    if (!issues.Contains("invalid-open-band"))
                    {
                        issues.Add("invalid-open-band");
                    }
                }

                if (!NegativePrice.Validator(plan))
                {
                    isValid = false;
                    if (!issues.Contains("negative-price"))
                    {
                        issues.Add("negative-price");
                    }
                }
            }

            return new ValidationResult(isValid, issues);
        }
    }
}
