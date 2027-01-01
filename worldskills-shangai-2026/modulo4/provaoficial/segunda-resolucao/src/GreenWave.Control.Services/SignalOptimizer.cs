using GreenWave.Control.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace GreenWave.Control.Services
{
    public class SignalOptimizer : ISignalOptimizer
    {
        public PhaseAllocation Optimize(SignalProgram program, IReadOnlyList<PhaseDemand>? demands)
        {
            int cycleLength = 0;
            List<PhaseGreen> greens = new List<PhaseGreen>();

            if (program != null && program.Phases != null && program.Phases.Count > 0 && demands != null)
            {
                int l = program.Phases.Count * program.LostTimePerPhase;

                double y = 0;
                foreach (var phase in program.Phases)
                {
                    foreach (var demand in demands)
                    {
                        if (demand.PhaseId == phase.ID)
                        {
                            y += demand.CriticalRatio;
                        }
                    }
                }

                int c = 0;
                if (y >= 1)
                {
                    c = program.MaxCycle;
                }
                else
                {
                    c = (int)Math.Round((1.5 * l + 5) / (1 - y), MidpointRounding.AwayFromZero); //Areedonda para cima
                    if (c > program.MaxCycle)
                    {
                        c = program.MaxCycle;
                    }
                    if (c < program.MinCycle)
                    {
                        c = program.MinCycle;
                    }
                }

                int g = c - l; //Verde disponível para ser distribuido


                Dictionary<string, int> greenDistribution = new Dictionary<string, int>();
                Dictionary<string, double> tempDistribution = new Dictionary<string, double>();

                if (y != 0)
                {
                    double constant = g / y;
                    Dictionary<string, double> tempDistributionOne = new Dictionary<string, double>();

                    foreach (var phase in program.Phases) //Precisa percorrer as fases primeiros, pois se houver alguma fase sme demanda, coloca valor = 0
                    {
                        bool containsDemand = false;
                        foreach (var demand in demands)
                        {
                            if(phase.ID == demand.PhaseId)
                            {
                                if (!tempDistributionOne.ContainsKey(demand.PhaseId))
                                {
                                    tempDistributionOne.Add(demand.PhaseId, demand.CriticalRatio * constant);
                                    containsDemand = true;
                                }
                            }
                        }
                        if (!containsDemand)
                        {
                            if (!tempDistributionOne.ContainsKey(phase.ID))
                            {
                                tempDistributionOne.Add(phase.ID, 0);
                            }
                        }
                    }

                    
                    tempDistribution = tempDistributionOne;
                }
                else
                {
                    double division = (double)g / program.Phases.Count;

                    Dictionary<string, double> tempDistributionTwo = new Dictionary<string, double>();

                    foreach (var phase in program.Phases)
                    {
    
                        if (!tempDistributionTwo.ContainsKey(phase.ID))
                        {
                            tempDistributionTwo.Add(phase.ID, division);
                        }
                    }

                    tempDistribution = tempDistributionTwo;
                }

                Dictionary<string, int> intDistribution = new Dictionary<string, int>();
                Dictionary<string, double> restDistribution = new Dictionary<string, double>();

                foreach (var distribution in tempDistribution)
                {
                    int intDis = (int)Math.Floor(distribution.Value);
                    double restDis = distribution.Value - intDis;

                    if (!intDistribution.ContainsKey(distribution.Key))
                    {
                        intDistribution.Add(distribution.Key, intDis);
                    }

                    if (!restDistribution.ContainsKey(distribution.Key))
                    {
                        restDistribution.Add(distribution.Key, restDis);
                    }
                }

                var ordenRestDistribution = restDistribution.OrderByDescending(x => x.Value).ToList();

                int sumGreens = 0;
                foreach (var distribution in intDistribution)
                {
                    sumGreens += distribution.Value;
                }

                int diference = g - sumGreens;

                int contDiference = 0;
                foreach (var distribution in ordenRestDistribution)
                {
                    if (contDiference < diference)
                    {
                        intDistribution[distribution.Key]++;
                        contDiference++;
                    }
                }
                
                foreach (var greenDist in intDistribution)
                {
                    foreach (var phase in program.Phases)
                    {
                        if(greenDist.Key == phase.ID)
                        {
                            if(greenDist.Value < phase.MinGreen)
                            {
                                intDistribution[greenDist.Key] = phase.MinGreen;
                            }

                            if(greenDist.Value > phase.MaxGreen)
                            {
                                intDistribution[greenDist.Key] = phase.MaxGreen;
                            }
                        }
                    }
                }

                greenDistribution = intDistribution;

                foreach (var greenDist in greenDistribution)
                {
                    PhaseGreen green = new PhaseGreen(greenDist.Key, greenDist.Value);
                    cycleLength += greenDist.Value + program.LostTimePerPhase;
                    greens.Add(green);
                }
           
            }

            return new PhaseAllocation(cycleLength, greens);

        }
    }

}
