using AquaResilience.Control.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AquaResilience.Control.Services.Validation
{
    public static class InvalidPriority
    {
        public static bool Validation(WaterSystem system)
        {
            bool isValid = true;

            if(system != null && system.Municipalities != null && system.Municipalities.Count > 0)
            {
                foreach (var municipality in system.Municipalities)
                {
                    if(municipality != null)
                    {
                        if (municipality.Priority < 1)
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
