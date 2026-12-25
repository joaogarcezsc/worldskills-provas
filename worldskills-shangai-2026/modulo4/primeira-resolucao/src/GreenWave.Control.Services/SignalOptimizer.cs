using GreenWave.Control.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GreenWave.Control.Services
{
    public class SignalOptimizer:ISignalOptimizer
    {
        public PhaseAllocation Optimize(SignalProgram? program, IReadOnlyList<PhaseDemand>? demand)
        {
            if(program != null && program.Phases != null && program.Phases.Count() > 0)
            {
                int wastedTime = program.LostTimePerPhase * program.Phases.Count();

                double sumCurrentRadio = 0;
                foreach (var phase in program.Phases)
                {
                    foreach (var demandCurrent in demand)
                    {
                        if(phase.ID == demandCurrent.PhaseId)
                        {
                            sumCurrentRadio += demandCurrent.CriticalRatio;
                        }
                    }
                }

                double cycle;

                if (sumCurrentRadio >= 1)
                {
                    cycle = program.MaxCycle;
                }
                else
                {
                    cycle = (1.5 * wastedTime + 5) / (1 - sumCurrentRadio);
                    cycle = Math.Round(cycle, MidpointRounding.AwayFromZero);

                    if (cycle < program.MinCycle)
                        cycle = program.MinCycle;

                    if (cycle > program.MaxCycle)
                        cycle = program.MaxCycle;
                }

                double disponibleGreen = cycle - wastedTime;

                Dictionary<string, double> proportionDivision = new Dictionary<string, double>();

                if (sumCurrentRadio != 0)
                {
                    Dictionary<string, double> tempDivision = new Dictionary<string, double>();
                    double constant = disponibleGreen / sumCurrentRadio;

                    foreach (var phaseDivision in program.Phases)
                    {
                        double phaseDemand = 0;

                        foreach (var currentDemand in demand ?? Array.Empty<PhaseDemand>())
                        {
                            if (currentDemand.PhaseId == phaseDivision.ID)
                            {
                                phaseDemand = currentDemand.CriticalRatio;
                                break;
                            }
                        }

                        tempDivision.Add(phaseDivision.ID, phaseDemand * constant);      
                    }

                    Dictionary<string, int> tempDivisionInt = new Dictionary<string, int>();
                    Dictionary<string, double> tempDivisionRest = new Dictionary<string, double>();
                    int totDivision = 0;

                    foreach (var division in tempDivision)
                    {
                        int intDivision = (int)Math.Floor(division.Value);
                        totDivision += intDivision;
                        tempDivisionInt.Add(division.Key, intDivision);
                        tempDivisionRest.Add(division.Key, division.Value - intDivision);
                    }

                    var ordenTempDivision = tempDivisionRest.OrderByDescending(x => x.Value).ToList();

                    int faltant = (int)disponibleGreen - totDivision;

                    int contFaltant = 0;

                    foreach (var division in ordenTempDivision)
                    {
                        if(contFaltant < faltant)
                        {
                            tempDivisionInt[division.Key] += 1;
                            contFaltant++;
                        }
                    }

                    Dictionary<string, double> definitiveDivision = new Dictionary<string, double>();
                    foreach (var division in tempDivision)
                    {
                        definitiveDivision.Add(division.Key, tempDivisionInt[division.Key]);
                    }

                    proportionDivision = definitiveDivision;
                }
                else
                {
                    double partDivision = disponibleGreen / program.Phases.Count();

                    Dictionary<string, double> tempDivisionInt = new Dictionary<string, double>();

                    foreach (var demandDivision in program.Phases)
                    {
                        tempDivisionInt.Add(demandDivision.ID, Math.Round(partDivision, 4, MidpointRounding.AwayFromZero));
                    }

                    proportionDivision = tempDivisionInt;
                }

                List<PhaseGreen> greens = new List<PhaseGreen>();

                foreach (var phase in program.Phases)
                {
                    int valueGreen = 0;

                    if (proportionDivision.ContainsKey(phase.ID))
                    {
                        valueGreen = (int)proportionDivision[phase.ID];
                    }

                    if(valueGreen < phase.MinGreen)
                    {
                        valueGreen = phase.MinGreen;
                    }

                    if(valueGreen > phase.MaxGreen)
                    {
                        valueGreen = phase.MaxGreen;
                    }

                    greens.Add(new PhaseGreen(phase.ID, valueGreen));
                }

                return new PhaseAllocation((int)Math.Floor(disponibleGreen), greens);
            }           
        }
    }
}
