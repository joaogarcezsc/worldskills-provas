using GreenWave.Control.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GreenWave.Control.Services.Validators
{
    public static class InvalidGreens
    {
        public static bool Validation(SignalProgram program)
        {
            var isValid = true;

            foreach (var phase in program.Phases)
            {
                if(phase.MinGreen <= 0 || phase.MaxGreen <= 0 || phase.MaxGreen < phase.MinGreen)
                {
                    isValid = false;
                    break;
                }
            }

            return isValid;
        }
    }
}
