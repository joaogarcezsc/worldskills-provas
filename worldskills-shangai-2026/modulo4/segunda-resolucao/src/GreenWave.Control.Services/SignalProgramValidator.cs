using GreenWave.Control.Contracts;
using GreenWave.Control.Services.Validation;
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
            List<string> issues = new List<string>();

            if(program == null || program.Phases == null || program.Phases.Count <= 0)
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

                if (!ConflictingMovement.Validation(program))
                {
                    isValid = false;
                    if (!issues.Contains("conflicting-movements"))
                    {
                        issues.Add("conflicting-movements");
                    }
                }

                if (!InvalidGreenBounds.Validation(program))
                {
                    isValid = false;
                    if (!issues.Contains("invalid-green-bounds"))
                    {
                        issues.Add("invalid-green-bounds");
                    }
                }

                if (!InvalidCycleBounds.Validation(program))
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
