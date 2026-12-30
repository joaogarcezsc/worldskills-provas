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

            if(program != null && program.Phases != null)
            {
                foreach (var phase in program.Phases)
                {
                    if(program.Conflicts != null)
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
