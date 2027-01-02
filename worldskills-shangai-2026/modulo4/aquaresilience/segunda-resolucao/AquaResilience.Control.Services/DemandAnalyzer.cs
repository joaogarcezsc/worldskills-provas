using AquaResilience.Control.Contracts;

namespace AquaResilience.Control.Services;

public class DemandAnalyzer : IDemandAnalyzer
{
    public IReadOnlyList<MunicipalityDemand> CalculateAverageConsumption(
        WaterSystem system, IReadOnlyList<ConsumptionRecord> records)
    {
        var demands = new List<MunicipalityDemand>();

        if (system != null && system.Municipalities != null &&
            system.Municipalities.Count > 0 &&
            !system.Municipalities.All(m => m == null))
        {
            foreach (var municipality in system.Municipalities)
            {
                int cont = 0;
                int sum = 0;
                if (records != null && records.Count > 0)
                {
                    foreach (var record in records)
                    {
                        if (record != null && record.VolumeM3 >= 0 &&
                           record.MunicipalityId == municipality.Id)
                        {
                            cont++;
                            sum += record.VolumeM3;
                        }
                    }
                }
                if (cont == 0)
                {
                    demands.Add(new MunicipalityDemand(municipality.Id, 0));
                }
                else
                {
                    demands.Add(new MunicipalityDemand(municipality.Id, Math.Round((double)sum / cont, 2, MidpointRounding.AwayFromZero)));
                }
            }
        }

        return demands;
    }

    public double CalculateTotalDemand(IReadOnlyList<MunicipalityDemand> demands)
    {
        double sum = 0;

        if (demands != null &&
            demands.Count > 0 &&
            demands.All(m => m == null))
        {
            sum = demands.Sum(d => d.AverageDailyConsumption);
        }

        return sum;
    }

    public IReadOnlyList<ReservoirAutonomy> CalculateAutonomy(
        WaterSystem system, IReadOnlyList<MunicipalityDemand> demands)
    {
        var autonomys = new List<ReservoirAutonomy>();

        if (system != null && system.Reservoirs != null &&
            system.Reservoirs.Count > 0 &&
            !system.Reservoirs.All(m => m == null))
        {
            foreach (var reservoir in system.Reservoirs)
            {
                if (system != null && system.Municipalities != null &&
                system.Municipalities.Count > 0 &&
                !system.Municipalities.All(m => m == null))
                {
                    string? municipalityId = system.Municipalities.FirstOrDefault(m => m.Id == reservoir.MunicipalityId)?.Id;
                    if (municipalityId != null)
                    {
                        if (demands != null &&
                        demands.Count > 0 &&
                        demands.All(m => m == null))
                        {
                            double? municipalityDemand = demands.FirstOrDefault(d => d.MunicipalityId == municipalityId)?.AverageDailyConsumption;
                            if(municipalityDemand == null || municipalityDemand <= 0)
                            {
                                autonomys.Add(new ReservoirAutonomy(reservoir.Id, -1));
                            }
                            else
                            {
                                if(reservoir.CurrentVolume <= 0)
                                {
                                    autonomys.Add(new ReservoirAutonomy(reservoir.Id, 0));
                                }
                                else
                                {
                                    autonomys.Add(new ReservoirAutonomy(reservoir.Id, Math.Round((double)reservoir.CurrentVolume / (double)municipalityDemand, 2, MidpointRounding.AwayFromZero)));
                                }
                            }
                        }
                    }
                }
            }   
        }
        return autonomys;
    }
}


