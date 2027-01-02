namespace AquaResilience.Control.Contracts;

public interface IWaterSystemValidator
{
    ValidationResult Validate(WaterSystem system);
}

public interface IDemandAnalyzer
{
    IReadOnlyList<MunicipalityDemand> CalculateAverageConsumption(
        WaterSystem system, IReadOnlyList<ConsumptionRecord> records);
    double CalculateTotalDemand(IReadOnlyList<MunicipalityDemand> demands);
    IReadOnlyList<ReservoirAutonomy> CalculateAutonomy(
        WaterSystem system, IReadOnlyList<MunicipalityDemand> demands);
}

public interface IWaterDistributor
{
    DistributionResult Distribute(WaterSystem system, int availableVolume);
}
