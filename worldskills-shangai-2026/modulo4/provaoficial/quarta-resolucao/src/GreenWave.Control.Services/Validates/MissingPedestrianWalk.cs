using GreenWave.Control.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GreenWave.Control.Services.Validates
{
    public static class MissingPedestrianWalk
    {
        public static bool Validation(SignalProgram program)
        {
            bool isValid = true;

            foreach (var phase in program.Phases)
            {
                if(phase.IsPedestrian && phase.PedestrianWalk == null || phase.PedestrianWalk <= 0)
                {
                    isValid = false;
                    break;
                }
            }

            return isValid;
        }
    }
}
