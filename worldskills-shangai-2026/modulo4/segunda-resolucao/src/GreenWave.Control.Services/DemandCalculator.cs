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
        public IReadOnlyList<PhaseDemand> Calculate(SignalProgram program, IReadOnlyList<DetectorFrame> frames)
        {
            List<PhaseDemand> demands = new List<PhaseDemand>();

            if(frames != null)
            {
                if(frames.Count > 0)
                {
                    foreach (var i in program.Phases)
                    {
                        Dictionary<string, double> qms = new Dictionary<string, double>();
                        foreach (var movement in i.MovementIds)
                        {
                            int sumMovement = 0;
                            int contMovement = 0;
                            foreach (var frame in frames)
                            {
                                if (frame.ArrivalsByMovement.ContainsKey(movement))
                                {
                                    contMovement++;
                                    sumMovement += frame.ArrivalsByMovement[movement];
                                }
                            }
                            if (sumMovement > 0 && contMovement > 0)
                            {
                                qms.Add(movement, Math.Round((double)sumMovement / contMovement, 4, MidpointRounding.AwayFromZero));
                            }
                            if (sumMovement <= 0 || contMovement <= 0)
                            {
                                qms.Add(movement, 0);
                            }
                        }

                        Dictionary<string, double> propMovement = new Dictionary<string, double>();
                        foreach (var qm in qms)
                        {
                            foreach (var movementProgram in program.Movements)
                            {
                                if (qm.Key == movementProgram.ID)
                                {
                                    if (movementProgram.SaturationFlow <= 0)
                                    {
                                        propMovement.Add(qm.Key, 0);
                                    }
                                    else
                                    {
                                        propMovement.Add(qm.Key, Math.Round((double)qm.Value / movementProgram.SaturationFlow, 4, MidpointRounding.AwayFromZero));
                                    }
                                }
                            }
                        }
                        //TESTE
                        foreach (var item in propMovement)
                        {
                            //Console.WriteLine($"{item.Key}: {item.Value}");
                        }

                        double criticalRadio = 0;
                        foreach (var prop in propMovement)
                        {
                            if (prop.Value > criticalRadio)
                            {
                                criticalRadio = prop.Value;
                            }
                        }
                        PhaseDemand demand = new PhaseDemand(i.ID, criticalRadio);
                        //TESTE
                        //Console.WriteLine($"{demand.PhaseId}: {demand.CriticalRatio}");
                        demands.Add(demand);
                    }
                }
                else
                {
                    foreach (var phase in program.Phases)
                    {
                        PhaseDemand demand = new PhaseDemand(phase.ID, 0);
                        demands.Add(demand);
                    }
                }
                
            }
            return demands;
        }
    }
}
