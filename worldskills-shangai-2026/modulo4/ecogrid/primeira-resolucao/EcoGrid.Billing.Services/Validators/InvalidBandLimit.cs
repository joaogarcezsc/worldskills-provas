using EcoGrid.Billing.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcoGrid.Billing.Services.Validators
{
    public static class InvalidBandLimit
    {
        public static bool Validator(EnergyPlan plan)
        {
            bool isValid = true;

            if(plan != null && plan.Bands != null && plan.Bands.Count > 0)
            {
                int? upToKwhAfter = 0;
                foreach (var band in plan.Bands)
                {
                    if(band.UpToKwh != null && band.UpToKwh <= 0 && band.UpToKwh <= upToKwhAfter)
                    {
                        isValid = false;
                        break;
                    }
                    upToKwhAfter = band.UpToKwh;
                }
            }

            return isValid;
        }
    }
}
