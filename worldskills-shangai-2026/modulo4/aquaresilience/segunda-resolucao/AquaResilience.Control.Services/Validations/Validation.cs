using AquaResilience.Control.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AquaResilience.Control.Services.Validations
{
    public static class Validation
    {
        public static bool DuplicateMunicipalityId(WaterSystem system)
        {
            bool isValid = true;

            if(system != null && system.Municipalities != null &&
               system.Municipalities.Count > 0 &&
               !system.Municipalities.All(m => m == null))
            {
                foreach (var municipality in system.Municipalities)
                {
                    int contId = 0;
                    foreach (var municipality1 in system.Municipalities)
                    {
                        if(municipality.Id == municipality1.Id)
                        {
                            contId++;
                        }
                    }
                    if(contId > 1)
                    {
                        isValid = false;
                        break;
                    }
                }
            }

            return isValid;
        }

        public static bool DuplicateReservoirId(WaterSystem system)
        {
            bool isValid = true;

            if (system != null && system.Reservoirs != null &&
               system.Reservoirs.Count > 0 &&
               !system.Reservoirs.All(m => m == null))
            {
                foreach (var reservoir in system.Reservoirs)
                {
                    int contId = 0;
                    foreach (var reservoir1 in system.Reservoirs)
                    {
                        if (reservoir.Id == reservoir1.Id)
                        {
                            contId++;
                        }
                    }
                    if (contId > 1)
                    {
                        isValid = false;
                        break;
                    }
                }
            }

            return isValid;
        }

        public static bool InvalidPriority(WaterSystem system)
        {
            bool isValid = true;

            if (system != null && system.Municipalities != null &&
              system.Municipalities.Count > 0 &&
              !system.Municipalities.All(m => m == null))
            {
                foreach (var municipality in system.Municipalities)
                {
                    if(municipality.Priority < 1)
                    {
                        isValid = false;
                        break;
                    }
                }
            }

            return isValid;
        }

        public static bool InvalidMinimumNeed(WaterSystem system)
        {
            bool isValid = true;

            if (system != null && system.Municipalities != null &&
              system.Municipalities.Count > 0 &&
              !system.Municipalities.All(m => m == null))
            {
                foreach (var municipality in system.Municipalities)
                {
                    if (municipality.MinimumNeed <= 0)
                    {
                        isValid = false;
                        break;
                    }
                }
            }

            return isValid;
        }

        public static bool InvalidReservoirVolume(WaterSystem system)
        {
            bool isValid = true;

            if (system != null && system.Reservoirs != null &&
               system.Reservoirs.Count > 0 &&
               !system.Reservoirs.All(m => m == null))
            {
                foreach (var reservoir in system.Reservoirs)
                {
                    if(reservoir.Capacity <= 0 ||
                       reservoir.CurrentVolume < 0 ||
                       reservoir.CurrentVolume > reservoir.Capacity)
                    {
                        isValid = false;
                        break;
                    }
                }
            }

            return isValid;
        }

        public static bool UnknowMunicipality(WaterSystem system)
        {
            bool isValid = true;

            if (system != null && system.Reservoirs != null &&
               system.Reservoirs.Count > 0 &&
               !system.Reservoirs.All(m => m == null))
            {
                foreach (var reservoir in system.Reservoirs)
                {
                    string municipalityId = reservoir.MunicipalityId;
                    if (system != null && system.Municipalities != null &&
                    system.Municipalities.Count > 0 &&
                    !system.Municipalities.All(m => m == null))
                    {
                        if(!system.Municipalities.All(m => m.Id == municipalityId))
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
