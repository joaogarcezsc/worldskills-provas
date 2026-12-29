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
        public PhaseAllocation Optimize(SignalProgram? program, IReadOnlyList<PhaseDemand> demand)
        {
            int cycleLength = 0;
            List<PhaseGreen> greens = new List<PhaseGreen>();

            if(program != null && program.Phases != null && program.Phases.Count > 0)
            {
                var n = program.Phases.Count;
                var l = program.LostTimePerPhase;

                var L = n * l;

                var y = 0.0;
                if(demand != null)
                {
                    foreach (var phaseDemand in demand)
                    {
                        y += phaseDemand.CriticalRatio;
                    }
                }

                var c = 0.0;
                if(y >= 1)
                {
                    c = program.MaxCycle;
                }
                else
                {
                    c = Math.Round((1.5 * l) / (1 - y), 2, MidpointRounding.AwayFromZero); //FORMULA INCORRETA, ESQUECI DE ADICIONAR 5 AO NUMERADOR
                    if(c < program.MinCycle)
                    {
                        c = program.MinCycle;
                    }
                    if(c > program.MaxCycle)
                    {
                        c = program.MaxCycle;
                    }
                }

                var g = c - l; //FIZ O CALCULO COM A VARIÁVEL ERRADA: ERA "L" E NÃO "l"

                var tempDivision = new Dictionary<string, double>();

                if(y != 0)
                {
                    var constant = g / y;

                    foreach (var phase in program.Phases)
                    {
                        if(demand != null)
                        {
                            var demandContains = demand.FirstOrDefault(x => x.PhaseId == phase.ID);

                            if (demandContains != null)
                            {
                                tempDivision.Add(phase.ID, constant * demandContains.CriticalRatio);
                            }
                            else
                            {
                                tempDivision.Add(phase.ID, 0);
                            }
                        }
                    }
                }
                else
                {
                    var constant = g / program.Phases.Count;

                    foreach (var phase in program.Phases)
                    {
                        tempDivision.Add(phase.ID, constant);
                    }
                }

                var intDistribution = new Dictionary<string, int>();
                var restDistribution = new Dictionary<string, double>();

                foreach (var division in tempDivision)
                {
                    int intDist = (int)Math.Floor(division.Value);
                    double restDist = division.Value - intDist; //ESQUECI DE ADICIONAR OS VALORES AOS SEUS RESPECTIVOS DICIONÁRIOS
                }

                int totInt = intDistribution.Values.Sum();
                var faltant = g - totInt;

                var ordenList = restDistribution.OrderByDescending(x => x.Value).ToList();

                foreach (var distribution in ordenList)
                {
                    if(faltant > 0)
                    {
                        intDistribution[distribution.Key]++;
                        faltant--;
                    }
                }
              
                var tempGeens = new Dictionary<string, int>();
                foreach (var phase in program.Phases)
                {
                    int green;
                    if (intDistribution.ContainsKey(phase.ID))
                    {
                        green = intDistribution[phase.ID];
                    }
                    else
                    {
                        green = 0;
                    }

                    if(green < phase.MinGreen)
                    {
                        green = phase.MinGreen;
                    }

                    if(green > phase.MaxGreen)
                    {
                        green = phase.MaxGreen;
                    }

                    tempGeens.Add(phase.ID, green);
                }

                cycleLength = tempGeens.Values.Sum() + tempGeens.Count() * program.LostTimePerPhase;

                foreach (var green in tempGeens)
                {
                    PhaseGreen phase = new PhaseGreen(green.Key, green.Value);
                    greens.Add(phase);
                }
            }

            return new PhaseAllocation(cycleLength, greens);
        }
    }
}
