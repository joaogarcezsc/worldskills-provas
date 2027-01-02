using AquaResilience.Control.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AquaResilience.Control.Services.Validation
{
    public static class DuplicateMunicipalityId
    {
        public static bool Validation(WaterSystem system)
        {
            bool isValid = true;

            if (system != null && system.Municipalities != null && system.Municipalities.Count > 0)
            {
                foreach (var municipalityId in system.Municipalities)
                {
                    int countId = 0;
                    foreach (var municipalityDuplicateId in system.Municipalities)
                    {
                        if(municipalityId.Id == municipalityDuplicateId.Id)
                        {
                            countId++;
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
