using EcoGrid.Billing.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcoGrid.Billing.Services.Validators
{
    public static class InvalidMeter
    {
        public static bool Validator(EnergyPlan plan)
        {
            bool isValid = true;

            if(plan != null && plan.Meters != null && plan.Meters.Count > 0)
            {
                foreach (var meter in plan.Meters)
                {
                    if(String.IsNullOrWhiteSpace(meter.Id) || String.IsNullOrWhiteSpace(meter.EstablishmentId))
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
