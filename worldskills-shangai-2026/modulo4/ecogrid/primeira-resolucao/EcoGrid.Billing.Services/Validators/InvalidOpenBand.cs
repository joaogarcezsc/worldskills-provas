using EcoGrid.Billing.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcoGrid.Billing.Services.Validators
{
    public static class InvalidOpenBand
    {
        public static bool Validator(EnergyPlan plan)
        {
            bool isValid = true;

            if (plan != null && plan.Bands != null && plan.Bands.Count > 0)
            {
                if (plan.Bands.LastOrDefault() != null || plan.Bands.Contains(null))
                {
                    isValid = false;
                }
                if(plan.Bands.LastOrDefault() != null)
                {
                    isValid = false;
                }
            }

            return isValid;
        }
    }
}
