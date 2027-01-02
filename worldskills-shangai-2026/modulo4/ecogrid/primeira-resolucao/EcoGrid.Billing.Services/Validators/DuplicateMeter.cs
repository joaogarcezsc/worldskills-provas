using EcoGrid.Billing.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcoGrid.Billing.Services.Validators
{
    public static class DuplicateMeter
    {
        public static bool Validator(EnergyPlan plan)
        {
            bool isValid = true;

            if(plan != null && plan.Meters != null && plan.Meters.Count > 0)
            {
                foreach (var meter in plan.Meters)
                {
                    int countId = 0;
                    if (!String.IsNullOrWhiteSpace(meter.Id))
                    {
                        foreach (var meterDuplicate in plan.Meters)
                        {
                            if (meter.Id == meterDuplicate.Id)
                            {
                                countId++;
                            }
                        }
                    }
                    if(countId > 1)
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
