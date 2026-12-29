using GreenWave.Control.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GreenWave.Control.Services.Validators
{
    public static class ConflictingMovements
    {
        public static bool Validation(SignalProgram program)
        {
            var isValid = true;

            foreach (var phase in program.Phases)
            {
                var phaseConflict = false;
                foreach (var conflict in program.Conflicts)
                {
                    var mA = false;
                    var mB = false;
                    foreach (var phaseMovement in phase.MovementIds)
                    {
                        if(phaseMovement == conflict.MovementA)
                        {
                            mA = true;
                        }
                        if(phaseMovement == conflict.MovementB)
                        {
                            mB = true;
                        }
                    }
                    if(mA && mB)
                    {
                        phaseConflict = true;
                        break;
                    }
                }
                if (phaseConflict)
                {
                    isValid = false;
                    break;
                }
            }

            return isValid;
        }
    }
}
