namespace EcoGrid.Billing.Contracts;

public interface IPlanValidator
{
    ValidationResult Validate(EnergyPlan plan);
}

public interface IConsumptionCalculator
{
    IReadOnlyList<EstablishmentConsumption> Calculate(
        EnergyPlan plan, IReadOnlyList<MeterReading> readings);
}

public interface IBillCalculator
{
    IReadOnlyList<EnergyBill> Calculate(
        EnergyPlan plan, IReadOnlyList<EstablishmentConsumption> consumption);
}
