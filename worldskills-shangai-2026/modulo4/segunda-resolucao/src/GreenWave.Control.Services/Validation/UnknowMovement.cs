using GreenWave.Control.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GreenWave.Control.Services.Validation
{
    public static class UnknowMovement
    {
        public static bool Validation(SignalProgram program)
        {
            bool isValid = true;

            foreach (var phase in program.Phases)
            {
                foreach (var phaseMovement in phase.MovementIds)
                {
                    bool movementContain = false;
                    foreach (var programMovement in program.Movements)
                    {
                        if (phaseMovement == programMovement.ID)
                        {
                            movementContain = true;
                            break;
                        }
                    }
                    if (!movementContain)
                    {
                        isValid = false;
                        break;
                    }
                }
                if (!isValid)
                {
                    break;
                }
            }
            return isValid;
        }
    }
}
