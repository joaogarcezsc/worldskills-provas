using GreenWave.Control.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GreenWave.Control.Services.Validations
{
    public static class InvalidGreenBounds
    {
        public static bool Validation(SignalProgram program)
        {
            bool isValid = true;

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
