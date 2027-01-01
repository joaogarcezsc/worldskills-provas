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

            var wastedTime = program.Phases.Count * program.LostTimePerPhase;

            double sumCriticalRadio = 0;
            if(demand != null && demand.Count > 0)
            {
                sumCriticalRadio = demand.Sum(x => x.CriticalRatio);
            }

            double cycleIdeal = 0;
            if(sumCriticalRadio >= 1)
            {
                cycleIdeal = program.MaxCycle;
            }
            else
            {
                cycleIdeal = Math.Round((1.5 * wastedTime + 5) / (1 - sumCriticalRadio), 4, MidpointRounding.AwayFromZero);
                if(cycleIdeal < program.MinCycle)
                {
                    cycleIdeal = program.MinCycle;
                }
                if(cycleIdeal > program.MaxCycle)
                {
                    cycleIdeal = program.MaxCycle;
                }
            }

            var disponibleGreen = cycleIdeal - wastedTime;

            var tempDistribution = new Dictionary<string, double>();

            if(sumCriticalRadio != 0)
            {
                var constant = disponibleGreen / sumCriticalRadio;

                if(demand != null)
                {
                    foreach (var phase in program.Phases)
                    {
                        var phaseValid = demand.FirstOrDefault(x => x.PhaseId == phase.ID);

                        if (phaseValid != null)
                        {
                            tempDistribution.Add(phase.ID, phaseValid.CriticalRatio * constant);
                        }
                        else
                        {
                            tempDistribution.Add(phase.ID, 0);
                        }
                    }
                }
                else
                {
                    foreach (var phase in program.Phases)
                    {
                        tempDistribution.Add(phase.ID, 0);

                    }
                }
            }
            else
            {
                var constant = disponibleGreen / program.Phases.Count;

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
                double rest = distribution.Value - intDist;

                intDistribution.Add(distribution.Key, intDist);
                restDistribution.Add(distribution.Key, rest);
            }

            int faltant = (int)(disponibleGreen - intDistribution.Values.Sum());

            var restOrden = restDistribution.OrderByDescending(x => x.Value).ToList();

            foreach (var rest in restOrden)
            {
                if(faltant > 0)
                {
                    intDistribution[rest.Key]++;
                    faltant--;
                }
            }

            foreach (var phase in program.Phases)
            {
                foreach (var distribution in intDistribution)
                {
                    if(phase.ID == distribution.Key)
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

            cycleLength = intDistribution.Values.Sum() + intDistribution.Count() * program.LostTimePerPhase;

            foreach (var distribution in intDistribution)
            {
                var green = new PhaseGreen(distribution.Key, distribution.Value);
                greens.Add(green);
            }

            return new PhaseAllocation(cycleLength, greens);
        }
    }
}
