using AquaResilience.Control.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AquaResilience.Control.Services.Validation
{
    public static class UnkonwMunicipality
    {
        public static bool Validation(WaterSystem system)
        {
            bool isValid = true;

            if(system != null && system.Reservoirs != null && system.Reservoirs.Count > 0)
            {
                foreach (var reservoir in system.Reservoirs)
                {
                    if(reservoir.MunicipalityId != null && system.Municipalities != null && system.Municipalities != null)
                    {
                        if(!system.Municipalities.Any(m => m.Id == reservoir.MunicipalityId))
                        {
                            isValid = false;
                            break;
                        }                          
                        
                    }
                }
            }

            return isValid;
        }
    }
}
