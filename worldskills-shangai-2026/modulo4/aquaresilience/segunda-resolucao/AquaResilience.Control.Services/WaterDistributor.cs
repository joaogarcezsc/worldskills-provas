using AquaResilience.Control.Contracts;

namespace AquaResilience.Control.Services;

public class WaterDistributor : IWaterDistributor
{
    public DistributionResult Distribute(WaterSystem system, int availableVolume)
    {
        int totalDistributed = 0;
        int remaining = 0;
        var allocations = new List<Allocation>();

        if (system != null && system.Municipalities != null &&
            system.Municipalities.Count > 0 &&
            !system.Municipalities.All(m => m == null))
        {
            var ordenMunicipalities = system.Municipalities.Where(m => m != null).OrderBy(m => m.Priority).ToList();

            int initialVol = Math.Max(availableVolume, 0);

            foreach (var municipality in ordenMunicipalities)
            {
                if(municipality.MinimumNeed < initialVol)
                {
                    allocations.Add(new Allocation(municipality.Id, municipality.MinimumNeed, Math.Max(municipality.MinimumNeed,0)));
                    initialVol -= municipality.MinimumNeed;  
                    totalDistributed += Math.Max(municipality.MinimumNeed, 0);
                }
                else
                {
                    allocations.Add(new Allocation(municipality.Id, municipality.MinimumNeed, initialVol));
                    totalDistributed += initialVol;
                    initialVol = 0;
                }
            }
            remaining = initialVol;
        }

        return new DistributionResult(totalDistributed, remaining, allocations);
    }
}
