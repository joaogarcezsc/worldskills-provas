using GreenWave.Control.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GreenWave.Control.Services
{
    public class DemandCalculator : IDemandCalculator
    {
        public IReadOnlyList<PhaseDemand> Calculate(SignalProgram program, IReadOnlyList<DetectorFrame> frames)
        {
            var demands = new List<PhaseDemand>();

            if(program != null && program.Phases != null && program.Phases.Count > 0)
            {
                foreach (var phase in program.Phases)
                {
                    var movementFlow = new Dictionary<string, double>();

                    if(phase.MovementIds != null)
                    {
                        foreach (var phaseMovement in phase.MovementIds)
                        {
                            int count = 0;
                            double sum = 0;
                            if(frames != null)
                            {
                                foreach (var frame in frames)
                                {
                                    if(frame.ArrivalsByMovement != null)
                                    {
                                        foreach (var movementFrame in frame.ArrivalsByMovement)
                                        {
                                            if(movementFrame.Key == phaseMovement)
                                            {
                                                count++;
                                                sum += movementFrame.Value;
                                            }
                                        }
                                    }
                                }
                            }
                            if (!movementFlow.ContainsKey(phaseMovement))
                            {
                                if(count > 0)
                                {
                                    movementFlow.Add(phaseMovement, Math.Round(sum / count, 4, MidpointRounding.AwayFromZero));
                                }
                                else
                                {
                                    movementFlow.Add(phaseMovement, 0);
                                }
                            }
                        }           
                    }
                    var movementProp = new Dictionary<string, double>();

                    foreach (var flow in movementFlow)
                    {
                        if(program.Movements != null)
                        {
                            foreach (var movement in program.Movements)
                            {
                                if(flow.Key == movement.ID)
                                {
                                    if (!movementProp.ContainsKey(flow.Key))
                                    {
                                        if (movement.SaturationFlow <= 0)
                                        {
                                            movementProp.Add(flow.Key, 0);
                                        }
                                        else
                                        {
                                            movementProp.Add(flow.Key, Math.Round((double)flow.Value / movement.SaturationFlow, 4, MidpointRounding.AwayFromZero));
                                        }
                                    }
                                }
                            }
                        }
                        if (!movementProp.ContainsKey(flow.Key))
                        {
                            movementProp.Add(flow.Key, 0);
                        }
                    }

                    var criticalRadio = movementProp.Max(prop => prop.Value);

                    var demand = new PhaseDemand(phase.ID, criticalRadio);
                    demands.Add(demand);
                }            
            }

            return demands;
        }
    }
}
