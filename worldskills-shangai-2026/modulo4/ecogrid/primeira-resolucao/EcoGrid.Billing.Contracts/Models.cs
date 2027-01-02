namespace EcoGrid.Billing.Contracts;

public record Meter(string Id, string EstablishmentId);
public record TariffBand(int? UpToKwh, decimal PricePerKwh);
public record EnergyPlan(IReadOnlyList<Meter> Meters, IReadOnlyList<TariffBand> Bands);
public record MeterReading(string MeterId, DateTime Timestamp, int TotalKwh);
public record EstablishmentConsumption(string EstablishmentId, int Kwh);
public record EnergyBill(string EstablishmentId, decimal TotalCost, IReadOnlyList<int> KwhByBand);
public record ValidationResult(bool IsValid, IReadOnlyList<string> Issues);
