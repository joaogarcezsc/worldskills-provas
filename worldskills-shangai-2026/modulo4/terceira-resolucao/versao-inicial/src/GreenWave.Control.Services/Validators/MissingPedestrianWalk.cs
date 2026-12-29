using GreenWave.Control.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GreenWave.Control.Services.Validators
{
    public static class MissingPedestrianWalk
    {
        public static bool Validation(SignalProgram program)
        {
            var isValid = true;

            foreach (var phase in program.Phases)
            {
                if (phase.IsPedestrian && phase.PedestrianWalk <= 0) //ESSA VALIDAÇÃO NÃO COBRE UM VALOR NULO
                {
                    isValid = false;
                    break;
                }
            }

            return isValid;
        }
    }
}
