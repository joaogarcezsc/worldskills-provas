using EcoGrid.Billing.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcoGrid.Billing.Services.Validators
{
    public static class NegativePrice
    {
        public static bool Validator(EnergyPlan plan)
        {
            bool isValid = true;

            if (plan != null && plan.Bands != null && plan.Bands.Count > 0)
            {
                foreach (var band in plan.Bands)
                {
                    if(band.PricePerKwh < 0)
                    {
                        isValid = false;
                        break;
                    }
                }
            }

            return isValid;
        }
    }
}
