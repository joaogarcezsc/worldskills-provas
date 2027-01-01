using System.Collections.Generic;

namespace GreenWave.Control.Contracts;

public interface ISignalProgramValidator
{
    ValidationResult Validate(SignalProgram program);
}

public interface IDemandCalculator
{
    IReadOnlyList<PhaseDemand> Calculate(SignalProgram program, IReadOnlyList<DetectorFrame> frames);
}

public interface ISignalOptimizer
{
    PhaseAllocation Optimize(SignalProgram program, IReadOnlyList<PhaseDemand> demand);
}
