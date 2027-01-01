using System.Collections.Generic;

namespace GreenWave.Control.Contracts;

public enum TurnType
{
    Through,
    Left,
    Right
}

public record Movement(
    string ID,
    TurnType Turn,
    int SaturationFlow
);

public record Phase(
    string ID,
    IReadOnlyList<string> MovementIds,
    bool IsPedestrian,
    int MinGreen,
    int MaxGreen,
    int? PedestrianWalk = null
);

public record Conflict(
    string MovementA,
    string MovementB
);

public record SignalProgram(
    IReadOnlyList<Movement> Movements,
    IReadOnlyList<Phase> Phases,
    int LostTimePerPhase,
    int MinCycle,
    int MaxCycle,
    IReadOnlyList<Conflict> Conflicts
);

public record DetectorFrame(
    int TimeSecond,
    IReadOnlyDictionary<string, int> ArrivalsByMovement
);

public record PhaseDemand(
    string PhaseId,
    double CriticalRatio
);

public record PhaseGreen(
    string PhaseId,
    int Green
);

public record PhaseAllocation(
    int CycleLength,
    IReadOnlyList<PhaseGreen> Greens
);

public record ValidationResult(
    bool IsValid,
    IReadOnlyList<string> Issues
);
