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
        public IReadOnlyList<PhaseDemand> Calculate(SignalProgram? program, IReadOnlyList<DetectorFrame>? frames)
        {
            var demands = new List<PhaseDemand>();

            if(program != null && program.Phases != null && program.Phases.Count > 0)
            {
                foreach (var phase in program.Phases)
                {
                    var movementsFlow = new Dictionary<string, double>();

                    foreach (var phaseMovement in phase.MovementIds) //NÃO PODE CONTAR MOVIMENTOS DUPLICADOS E PRECISA TRATAR MOVIMENTOS NULOS!
                    {
                        var movementCount = 0;
                        var movementSum = 0;

                        if(frames != null && frames.Count > 0)
                        {
                            foreach (var frame in frames)
                            {
                                foreach (var frameMovement in frame.ArrivalsByMovement)
                                {
                                   if(phaseMovement == frameMovement.Key)
                                    {
                                        movementCount++;
                                        movementSum += frameMovement.Value;
                                    } 
                                }
                            }
                        }

                        if(movementCount > 0)
                        {
                            movementsFlow.Add(phaseMovement, Math.Round((double)movementSum / movementCount, 4, MidpointRounding.AwayFromZero));
                        }
                        else
                        {
                            movementsFlow.Add(phaseMovement, 0);
                        }
                    }

                    var movementsProp = new Dictionary<string, double>();
                    foreach (var flow in movementsFlow)
                    {
                        foreach (var programMovement in program.Movements)
                        {
                            if(flow.Key == programMovement.ID)
                            {
                                if(programMovement.SaturationFlow > 0)
                                {
                                    movementsProp.Add(flow.Key, Math.Round((double)flow.Value / programMovement.SaturationFlow, 4, MidpointRounding.AwayFromZero));
                                }
                                else
                                {
                                    movementsProp.Add(flow.Key, 0);
                                }
                            }
                        }
                    }

                    double criticalRadio = 0;
                    foreach (var prop in movementsProp)
                    {
                        if(prop.Value > criticalRadio)
                        {
                            criticalRadio = prop.Value;
                        }
                    }

                    PhaseDemand demand;
                    if (frames == null || frames.Count < 0)//ISSO NÃO FAZ SENTIDO
                    {
                        demand = new PhaseDemand(phase.ID, 0);
                    }
                    else
                    {
                        demand = new PhaseDemand(phase.ID, criticalRadio);
                    }

                    demands.Add(demand);
                }
            }
            return demands;
        }
    }
}
