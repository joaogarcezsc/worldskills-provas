using GreenWave.Control.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GreenWave.Control.Services.Validations
{
    public static class ConflictMovements
    {
        public static bool Validation(SignalProgram program)
        {
            bool isValid = true;

            foreach (var phase in program.Phases)
            {
                foreach (var conflic in program.Conflicts)
                {
                    int contConflict = 0;
                    foreach (var phaseMovement in phase.MovementIds)
                    {
                        if (phaseMovement == conflic.MovementA || phaseMovement == conflic.MovementB)
                        {
                            contConflict++;
                        }
                    }
                    if(contConflict == 2)
                    {
                        isValid = false;
                        break;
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
