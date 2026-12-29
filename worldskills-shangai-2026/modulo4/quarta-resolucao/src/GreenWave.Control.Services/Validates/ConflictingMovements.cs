using GreenWave.Control.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GreenWave.Control.Services.Validates
{
    public static class ConflictingMovements
    {
        public static bool Validation(SignalProgram program)
        {
            bool isValid = true;

            foreach (var phase in program.Phases)
            {
                bool movementConflict = false;
                if (program.Conflicts != null)
                {
                    foreach (var conflict in program.Conflicts)
                    {
                        bool mA = false;
                        bool mB = false;
                        if(phase.MovementIds != null)
                        {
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
                        }
                        if(mA && mB)
                        {
                            movementConflict = true;
                            break;
                        }
                    }
                }
                if (movementConflict)
                {
                    isValid = false;
                    break;
                }
            }

            return isValid;
        }
    }
}
