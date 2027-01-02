using EcoGrid.Billing.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcoGrid.Billing.Services.Validators
{
    public static class EmptyTariff
    {
        public static bool Validator(EnergyPlan plan)
        {
            bool isValid = true;

            if(plan != null)
            {
                if(plan.Bands == null || plan.Bands.Count <= 0)
                {
                    isValid = false;
                }
            }

            return isValid;
        }
    }
}
