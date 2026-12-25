using GreenWave.Control.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GreenWave.Control.Services
{
    public class DemandCalculator: IDemandCalculator
    {
        public IReadOnlyList<PhaseDemand> Calculate(SignalProgram? program, IReadOnlyList<DetectorFrame>? frames)
        {
            List<PhaseDemand> demands = new List<PhaseDemand>();

            if(program != null && program.Phases != null && program.Phases.Count() > 0)
            {
                foreach (var phase in program.Phases)
                {
                    List<Movement> movements = new List<Movement>();
                    foreach (var phaseMovement in phase.MovementIds)
                    {
                        foreach (var programMovemnt in program.Movements)
                        {
                            if (phaseMovement == programMovemnt.ID)
                            {
                                movements.Add(programMovemnt);
                            }
                        }
                    }

                    Dictionary<string, double> movementsMed = new Dictionary<string, double>();
                    foreach (var movement in movements)
                    {
                        if (frames != null)
                        {
                            int contMovement = 0;
                            int sumMovement = 0;
                            foreach (var frame in frames)
                            {
                                if (frame.ArrivalsByMovement.ContainsKey(movement.ID))
                                {
                                    contMovement++;
                                    sumMovement += frame.ArrivalsByMovement[movement.ID];
                                }
                            }
                            if (contMovement != 0)
                            {
                                movementsMed.Add(movement.ID, (double)sumMovement / contMovement);
                            }
                            else
                            {
                                movementsMed.Add(movement.ID, 0);
                            }
                        }
                        else
                        {
                            movementsMed.Add(movement.ID, 0);
                        }
                    }

                    Dictionary<string, double> movementsProp = new Dictionary<string, double>();
                    foreach (var movementCurrent in movementsMed)
                    {
                        foreach (var movement in movements)
                        {
                            if (movementCurrent.Key == movement.ID)
                            {
                                movementsProp.Add(movement.ID, Math.Round(movementCurrent.Value / movement.SaturationFlow, 4, MidpointRounding.AwayFromZero));
                            }
                        }
                    }

                    double criticalRadio = 0;
                    foreach (var prop in movementsProp)
                    {
                        if (prop.Value > criticalRadio)
                        {
                            criticalRadio = prop.Value;
                        }
                    }

                    PhaseDemand phaseDemand = new PhaseDemand(phase.ID, criticalRadio);
                    demands.Add(phaseDemand);
                }
            }
    
            return demands;
        }
    }
}
