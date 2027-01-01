using AquaResilience.Control.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AquaResilience.Control.Services.Validation
{
    public static class DuplicateReservoirId
    {
        public static bool Validation(WaterSystem system)
        {
            bool isValid = true;

            if(system != null && system.Reservoirs != null && system.Reservoirs.Count > 0)
            {
                foreach (var reservoirId in system.Reservoirs)
                {
                    int countId = 0;
                    foreach (var reservoirDuplicateId in system.Reservoirs)
                    {
                        if (reservoirId.Id == reservoirDuplicateId.Id)
                        {
                            countId++;
                        }
                    }
                    if (countId > 1)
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
