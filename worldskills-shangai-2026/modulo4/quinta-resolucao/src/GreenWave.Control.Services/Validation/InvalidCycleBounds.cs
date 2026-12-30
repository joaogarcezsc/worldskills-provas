using GreenWave.Control.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GreenWave.Control.Services.Validation
{
    public static class InvalidCycleBounds
    {
        public static bool Validation(SignalProgram program)
        {
            bool isValid = true;

            if(program != null)
            {
                if(program.MinCycle <= 0 || program.MaxCycle <= 0 || program.MaxCycle < program.MinCycle)
                {
                    isValid = false;
                }
            }

            return isValid;
        }
    }
}
