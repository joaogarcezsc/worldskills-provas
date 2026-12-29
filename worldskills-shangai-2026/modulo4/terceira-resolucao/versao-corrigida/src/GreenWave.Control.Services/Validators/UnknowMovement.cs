using GreenWave.Control.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GreenWave.Control.Services.Validators
{
    public static class UnknowMovement
    {
        public static bool Validation(SignalProgram program)
        {
            var isValid = true;

            foreach (var phase in program.Phases)
            {
                var invalidMoveent = false;
                foreach (var phaseMovement in phase.MovementIds)
                {
                    if(!program.Movements.Any(m => m.ID == phaseMovement))
                    {
                        invalidMoveent = true;
                        break;
                    }
                }
                if (invalidMoveent)
                {
                    isValid = false;
                    break;
                }
            }

            return isValid;
        }
    }
}
