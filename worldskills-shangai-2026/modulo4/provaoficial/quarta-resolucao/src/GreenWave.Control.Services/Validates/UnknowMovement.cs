using GreenWave.Control.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GreenWave.Control.Services.Validates
{
    public static class UnknowMovement
    {
        public static bool Validation(SignalProgram program)
        {
            bool isValid = true;

            foreach (var phase in program.Phases)
            {
                if(phase.MovementIds != null)
                {
                    foreach (var phaseMovement in phase.MovementIds)
                    {
                        bool movementValid = false;
                        if(program.Movements != null)
                        {
                            foreach (var movement in program.Movements)
                            {
                                if(phaseMovement  == movement.ID)
                                {
                                    movementValid = true;
                                    break;
                                }
                            }
                        }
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

            return isValid;
        }
    }
}
