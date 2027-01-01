using AquaResilience.Control.Contracts;

namespace AquaResilience.Control.Services;

public class WaterDistributor : IWaterDistributor
{
    public DistributionResult Distribute(WaterSystem system, int availableVolume)
    {
        int totalDistributed = 0;
        int remaning = Math.Max(0, availableVolume);
        var allocations = new List<Allocation>();

        var municipalytsPrioritys = new List<Municipality>();
        if(system != null && system.Municipalities != null && system.Municipalities.Count > 0)
        {
            foreach (var municipality in system.Municipalities)
            {
                if(municipality != null)
                {
                    municipalytsPrioritys.Add(municipality);
                }
            }
            var ordenPrioritys = municipalytsPrioritys.OrderBy(p => p.Priority).ThenBy(p => p.Id, StringComparer.Ordinal).ToList();

            foreach (var municipality in ordenPrioritys)
            {
                int request = Math.Max(municipality.MinimumNeed, 0);
                int allocated;
                if (request <= remaning)
                {
                    allocated = request;
                    remaning -= allocated;
                }
                else
                {
                    allocated = remaning;
                    remaning -= allocated;
                }
                totalDistributed += allocated;
                var allocation = new Allocation(municipality.Id, request, allocated);
                allocations.Add(allocation);
            }
        }

        return new DistributionResult(totalDistributed, remaning, allocations);
    }
}
