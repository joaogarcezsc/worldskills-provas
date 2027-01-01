namespace AquaResilience.Control.Contracts;

public record Municipality(string Id, string Name, int Priority, int MinimumNeed);
public record Reservoir(string Id, string Name, int Capacity, int CurrentVolume, string MunicipalityId);
public record WaterSystem(IReadOnlyList<Municipality> Municipalities, IReadOnlyList<Reservoir> Reservoirs);
public record ConsumptionRecord(string MunicipalityId, int Day, int VolumeM3);
public record MunicipalityDemand(string MunicipalityId, double AverageDailyConsumption);
public record ReservoirAutonomy(string ReservoirId, double AutonomyDays);
public record ValidationResult(bool IsValid, IReadOnlyList<string> Issues);
public record Allocation(string MunicipalityId, int Requested, int Allocated);
public record DistributionResult(int TotalDistributed, int Remaining, IReadOnlyList<Allocation> Allocations);
