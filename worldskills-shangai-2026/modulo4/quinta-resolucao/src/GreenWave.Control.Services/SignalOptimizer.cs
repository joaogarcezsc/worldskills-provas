using GreenWave.Control.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GreenWave.Control.Services
{
    public class SignalOptimizer : ISignalOptimizer
    {
        public PhaseAllocation Optimize(SignalProgram program, IReadOnlyList<PhaseDemand> demand)
        {
            int cycleLength = 0;
            var greens = new List<PhaseGreen>();

            if(program != null && program.Phases != null && program.Phases.Count > 0)
            {
                int wastedTime = program.Phases.Count * program.LostTimePerPhase;

                double totDemand = 0;
                if(demand != null && demand.Count > 0)
                {
                    totDemand = demand.Sum(d => d.CriticalRatio);
                }

                int idealCycle = 0;
                if(totDemand >= 1)
                {
                    idealCycle = program.MaxCycle;
                }
                else
                {
                    idealCycle = (int)Math.Round((1.5 * wastedTime + 5) / (1 - totDemand), MidpointRounding.AwayFromZero);
                    if(idealCycle < program.MinCycle)
                    {
                        idealCycle = program.MinCycle;
                    }
                    if(idealCycle > program.MaxCycle)
                    {
                        idealCycle = program.MaxCycle;
                    }
                }

                int disponibleGreen = idealCycle - wastedTime;

                var tempDistribution = new Dictionary<string, double>();

                if(totDemand != 0)
                {
                    var constant = disponibleGreen / totDemand;

                    if(demand != null)
                    {
                        foreach (var phase in program.Phases)
                        {
                            if (!tempDistribution.ContainsKey(phase.ID))
                            {
                                PhaseDemand? phaseDemand = demand.FirstOrDefault(d => d.PhaseId == phase.ID);

                                if (phaseDemand == null)
                                {
                                    tempDistribution.Add(phase.ID, 0);
                                }
                                else
                                {
                                    tempDistribution.Add(phase.ID, phaseDemand.CriticalRatio * constant);
                                }
                            }

                        }
                    }

                }
                else
                {
                    var constant = (double)disponibleGreen / program.Phases.Count;

                    foreach (var phase in program.Phases)
                    {
                        tempDistribution.Add(phase.ID, constant);
                    }
                }

                var intDistribution = new Dictionary<string, int>();
                var restDistribution = new Dictionary<string, double>();

                foreach (var distribution in tempDistribution)
                {
                    int intDist = (int)Math.Floor(distribution.Value);
                    double restDist = distribution.Value - intDist;

                    intDistribution.Add(distribution.Key, intDist);
                    restDistribution.Add(distribution.Key, restDist);
                }

                int faltant = disponibleGreen - intDistribution.Sum(i => i.Value);
                var ordenRest = restDistribution.OrderByDescending(x => x.Value).ToList();

                foreach (var rest in ordenRest)
                {
                    if(faltant > 0)
                    {
                        intDistribution[rest.Key]++;
                        faltant--;
                    }
                }

                foreach (var distribution in intDistribution)
                {
                    foreach (var phase in program.Phases)
                    {
                        if(distribution.Key == phase.ID)
                        {
                            if(distribution.Value < phase.MinGreen)
                            {
                                intDistribution[distribution.Key] = phase.MinGreen;
                            }
                            if(distribution.Value > phase.MaxGreen)
                            {
                                intDistribution[distribution.Key] = phase.MaxGreen;
                            }
                        }
                    }
                }

                cycleLength = intDistribution.Sum(d => d.Value) + intDistribution.Count * program.LostTimePerPhase;

                foreach (var distribution in intDistribution)
                {
                    var green = new PhaseGreen(distribution.Key, distribution.Value);
                    greens.Add(green);
                }
            }

            return new PhaseAllocation(cycleLength, greens);
        }
    }
}
