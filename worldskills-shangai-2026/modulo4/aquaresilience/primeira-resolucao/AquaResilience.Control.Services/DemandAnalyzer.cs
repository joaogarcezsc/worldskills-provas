using AquaResilience.Control.Contracts;

namespace AquaResilience.Control.Services;

public class DemandAnalyzer : IDemandAnalyzer
{
    public IReadOnlyList<MunicipalityDemand> CalculateAverageConsumption(
        WaterSystem system, IReadOnlyList<ConsumptionRecord> records)
    {
        var municipalitysDemands = new List<MunicipalityDemand>();

        var avarageCosumption = new Dictionary<string, double>();

        if (system != null && system.Municipalities != null && system.Municipalities.Count > 0)
        {
            foreach (var municipality in system.Municipalities)
            {
                double sum = 0;
                double count = 0;
                if (records != null && records.Count > 0)
                {
                    foreach (var consumptionRecord in records)
                    {
                        if( consumptionRecord != null && consumptionRecord.VolumeM3 >= 0 && municipality.Id == consumptionRecord.MunicipalityId)
                        {
                            sum += consumptionRecord.VolumeM3;
                            count++;
                        }
                    }
                }
                if (count == 0)
                {
                    avarageCosumption.Add(municipality.Id, 0);
                }
                else
                {
                    avarageCosumption.Add(municipality.Id, Math.Round(sum / count, 2, MidpointRounding.AwayFromZero));
                }
            }
        }

        foreach (var cosumption in avarageCosumption)
        {
            var demand = new MunicipalityDemand(cosumption.Key, cosumption.Value);
            municipalitysDemands.Add(demand);
        }

        return municipalitysDemands;
    }

    public double CalculateTotalDemand(IReadOnlyList<MunicipalityDemand> demands)
    {
        if(demands != null)
        {
            return Math.Round(demands.Where(d => d != null).Sum(d => d.AverageDailyConsumption), 2, MidpointRounding.AwayFromZero);
        }
        else
        {
            return 0;
        }
    }

    public IReadOnlyList<ReservoirAutonomy> CalculateAutonomy(
        WaterSystem system, IReadOnlyList<MunicipalityDemand> demands)
    {
        var autonomys = new List<ReservoirAutonomy>();

        if(system != null && system.Reservoirs != null && system.Reservoirs.Count > 0)
        {
            foreach (var reservoir in system.Reservoirs)
            {
                double autonomy = -1;
                if(demands != null && demands.Count > 0)
                {
                    MunicipalityDemand? demand = demands.FirstOrDefault(d => d != null && d.MunicipalityId == reservoir.MunicipalityId);

                    if(demand != null && demand.AverageDailyConsumption > 0 && reservoir.CurrentVolume > 0)
                    {
                        autonomy = Math.Round(reservoir.CurrentVolume / demand.AverageDailyConsumption, 1, MidpointRounding.AwayFromZero);
                    }
                    if(demand != null && demand.AverageDailyConsumption > 0 && reservoir.CurrentVolume <= 0)
                    {
                        autonomy = 0;
                    }
                }
                autonomys.Add(new ReservoirAutonomy(reservoir.Id, autonomy));
            }
        }

        return autonomys;
    }
}
