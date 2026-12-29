using GreenWave.Control.Contracts;
using GreenWave.Control.Services.Validators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GreenWave.Control.Services
{
    public class SignalProgramValidator: ISignalProgramValidator
    {
        public ValidationResult Validate(SignalProgram? program)
        {
            bool isValid = true;
            var issues = new List<string>();

            if(program == null || program.Phases == null) //FALTOU O "program.Phases.Count == 0" FASES VAZIAS TAMBÉM DEVEM RETORNAR "empty-program"
            {
                isValid = false;
                if (!issues.Contains("empty-program"))
                {
                    issues.Add("empty-program");
                }
            }
            else
            {
                if (!UnknowMovement.Validation(program))
                {
                    isValid = false;
                    if (!issues.Contains("unknown-movement"))
                    {
                        issues.Add("unknown-movement");
                    }
                }

                if (!ConflictingMovements.Validation(program))
                {
                    isValid = false;
                    if (!issues.Contains("conflicting-movements"))
                    {
                        issues.Add("conflicting-movements");
                    }
                }

                if (!InvalidGreens.Validation(program))
                {
                    isValid = false;
                    if (!issues.Contains("invalid-green-bounds ")) //ESPAÇOS EXTRAS DA VARIÁVEL, ERRO GRAVE!
                    {
                        issues.Add("invalid-green-bounds ");
                    }
                }

                if (!InvalidCycle.Validation(program))
                {
                    isValid = false;
                    if (!issues.Contains("invalid-cycle-bounds"))
                    {
                        issues.Add("invalid-cycle-bounds");
                    }
                }

                if (!MissingPedestrianWalk.Validation(program))
                {
                    isValid = false;
                    if (!issues.Contains("missing-pedestrian-walk"))
                    {
                        issues.Add("missing-pedestrian-walk");
                    }
                }
            }

            return new ValidationResult(isValid, issues);
        }
    }
}
