using GreenWave.Control.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace GreenWave.Control.Services
{
    public class DemandCalculator : IDemandCalculator
    {
        public IReadOnlyList<PhaseDemand> Calculate(SignalProgram program, IReadOnlyList<DetectorFrame> frames)
        {
            var demands = new List<PhaseDemand>();

            foreach (var phase in program.Phases)
            {
                var movementFlow = new Dictionary<string, double>();
                if(phase.MovementIds != null)
                {
                    foreach (var phaseMovement in phase.MovementIds)
                    {
                        if (!movementFlow.ContainsKey(phaseMovement))
                        {
                            var sumMovement = 0;
                            var contMovement = 0;
                            if (frames != null)
                            {
                                foreach (var frame in frames)
                                {
                                    if (frame != null && frame.ArrivalsByMovement != null)
                                    {
                                        foreach (var frameMovement in frame.ArrivalsByMovement)
                                        {
                                            if (phaseMovement == frameMovement.Key)
                                            {
                                                sumMovement += frameMovement.Value;
                                                contMovement++;
                                            }
                                        }
                                    }
                                }
                            }
                            if(contMovement == 0)
                            {
                                movementFlow.Add(phaseMovement, 0);
                            }
                            else
                            {
                                movementFlow.Add(phaseMovement, Math.Round((double)sumMovement / contMovement, 4, MidpointRounding.AwayFromZero));
                            }
                        } 
                        
                    }
                }

                var movementProp = new Dictionary<string, double>();
                foreach (var flow in movementFlow)
                {
                    if(program.Movements != null)
                    {
                        foreach (var validMovement in program.Movements)
                        {
                            if(flow.Key == validMovement.ID)
                            {
                                if(validMovement.SaturationFlow > 0)
                                {
                                    movementProp.Add(flow.Key, Math.Round((double)flow.Value / validMovement.SaturationFlow, 4, MidpointRounding.AwayFromZero));
                                }
                                else
                                {
                                    movementProp.Add(flow.Key, 0);
                                }
                            }
                        }
                    }
                    if (!movementProp.ContainsKey(flow.Key))
                    {
                        movementProp.Add(flow.Key, 0);
                    }
                }

                var criticalRaio = 0.0;
                if(movementProp != null && movementProp.Count > 0)
                {
                    foreach (var prop in movementProp)
                    {
                        if (prop.Value > criticalRaio)
                        {
                            criticalRaio = prop.Value;
                        }
                    }
                }

                var demand = new PhaseDemand(phase.ID, criticalRaio);
                demands.Add(demand);
            }

            return demands;
        }
    }
}
