using AquaResilience.Control.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AquaResilience.Control.Services.Validation
{
    public static class InvalidReservoirVolume
    {
        public static bool Validation(WaterSystem system)
        {
            bool isValid = true;

            if(system != null && system.Reservoirs != null && system.Reservoirs.Count > 0)
            {
                foreach (var reservoir in system.Reservoirs)
                {
                    if(reservoir.Capacity <= 0 ||  reservoir.CurrentVolume < 0 || reservoir.CurrentVolume > reservoir.Capacity)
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
