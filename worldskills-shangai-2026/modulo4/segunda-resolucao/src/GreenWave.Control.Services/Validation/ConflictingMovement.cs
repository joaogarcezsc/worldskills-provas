using GreenWave.Control.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GreenWave.Control.Services.Validation
{
    public static class ConflictingMovement
    {
        public static bool Validation(SignalProgram program)
        {
            bool isValid = true;

            foreach (var phase in program.Phases)
            {
                bool ca = false;
                bool cb = false;
                foreach (var phaseMovement in phase.MovementIds)
                {
                    foreach (var conflict in program.Conflicts)
                    {
                        if (phaseMovement == conflict.MovementA)
                        {
                            ca = true;
                        }
                        if (phaseMovement == conflict.MovementB)
                        {
                            cb = true;
                        }
                    }
                }
                if (ca && cb)
                {
                    isValid = false;
                    break;
                }
            }           
            return isValid;
        }
    }
}
