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

            if(program != null && program.Phases != null)
            {
                foreach (var phase in program.Phases)
                {
                    if(phase.MovementIds != null)
                    {
                        foreach (var phaseMovement in phase.MovementIds)
                        {
                            bool movementValid = program.Movements != null && program.Movements.Any(m => m.ID == phaseMovement);

                            if (!movementValid)
                            {
                                isValid = false;
                                break;
                            }
                        }
                    }
                    if (!isValid)
                    {
                        break;
                    }
                }
            }

            return isValid;
        }
    }
}
