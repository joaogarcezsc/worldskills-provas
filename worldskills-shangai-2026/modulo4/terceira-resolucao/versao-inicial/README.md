# Datafiles — Sessão 4 (GreenWave)

Estrutura de apoio para resolução da Sessão 4 (Competência 09 - WSC2026):

- `GreenWave.sln`: Solution .NET 8 reunindo os contratos e o projeto de serviços.
- `src/GreenWave.Control.Contracts/`: Biblioteca com os `record` imutáveis (`Movement`, `Phase`, `Conflict`, `SignalProgram`, `DetectorFrame`, `PhaseDemand`, `PhaseGreen`, `PhaseAllocation`, `ValidationResult`), o enum `TurnType` e as 3 interfaces (`ISignalProgramValidator`, `IDemandCalculator`, `ISignalOptimizer`).
- `src/GreenWave.Control.Services/`: Projeto de biblioteca pronto para você implementar as classes de serviço.
- `tests/test_scenarios.json`: Casos de teste estruturados com os exemplos do enunciado para validar sua implementação.
