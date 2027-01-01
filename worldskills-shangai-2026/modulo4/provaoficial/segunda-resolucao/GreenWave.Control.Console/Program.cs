
using GreenWave.Control.Contracts;
using GreenWave.Control.Services;

var optimizer = new SignalOptimizer();

// TESTE 01 — Exemplo oficial do CIS
var program1 = CreateProgram(
    new[]
    {
        CreatePhase("P1", 10, 60),
        CreatePhase("P2", 10, 60),
        CreatePhase("P3", 10, 60)
    },
    lostTime: 4,
    minCycle: 40,
    maxCycle: 120
);

var demand1 = new List<PhaseDemand>
{
    new("P1", 0.30),
    new("P2", 0.25),
    new("P3", 0.20)
};

Test("01 - Exemplo oficial", program1, demand1);


// TESTE 02 — Y maior ou igual a 1
var program2 = CreateProgram(
    new[]
    {
        CreatePhase("P1", 10, 80),
        CreatePhase("P2", 10, 80)
    },
    lostTime: 4,
    minCycle: 40,
    maxCycle: 120
);

var demand2 = new List<PhaseDemand>
{
    new("P1", 0.60),
    new("P2", 0.50)
};

Test("02 - Interseção saturada", program2, demand2);


// TESTE 03 — Ciclo limitado pelo mínimo
var program3 = CreateProgram(
    new[]
    {
        CreatePhase("P1", 10, 60),
        CreatePhase("P2", 10, 60)
    },
    lostTime: 4,
    minCycle: 60,
    maxCycle: 120
);

var demand3 = new List<PhaseDemand>
{
    new("P1", 0.10),
    new("P2", 0.10)
};

Test("03 - Ciclo mínimo", program3, demand3);


// TESTE 04 — Ciclo limitado pelo máximo
var program4 = CreateProgram(
    new[]
    {
        CreatePhase("P1", 10, 80),
        CreatePhase("P2", 10, 80)
    },
    lostTime: 4,
    minCycle: 40,
    maxCycle: 60
);

var demand4 = new List<PhaseDemand>
{
    new("P1", 0.30),
    new("P2", 0.30)
};

Test("04 - Ciclo máximo", program4, demand4);


// TESTE 05 — Demanda zero: distribuição igualitária
var program5 = CreateProgram(
    new[]
    {
        CreatePhase("P1", 10, 60),
        CreatePhase("P2", 10, 60),
        CreatePhase("P3", 10, 60)
    },
    lostTime: 4,
    minCycle: 40,
    maxCycle: 120
);

Test("05 - Demanda zero", program5, new List<PhaseDemand>());


// TESTE 06 — Maiores restos e desempate
var program6 = CreateProgram(
    new[]
    {
        CreatePhase("P1", 10, 60),
        CreatePhase("P2", 10, 60),
        CreatePhase("P3", 10, 60)
    },
    lostTime: 4,
    minCycle: 40,
    maxCycle: 120
);

var demand6 = new List<PhaseDemand>
{
    new("P1", 0.25),
    new("P2", 0.25),
    new("P3", 0.25)
};

Test("06 - Empate nos restos", program6, demand6);


// TESTE 07 — Limites mínimos e máximos de verde
var program7 = CreateProgram(
    new[]
    {
        CreatePhase("P1", 20, 25),
        CreatePhase("P2", 10, 60),
        CreatePhase("P3", 10, 60)
    },
    lostTime: 4,
    minCycle: 40,
    maxCycle: 120
);

var demand7 = new List<PhaseDemand>
{
    new("P1", 0.60),
    new("P2", 0.10),
    new("P3", 0.10)
};

Test("07 - Limites de verde", program7, demand7);


// TESTE 08 — Programa sem fases
var program8 = CreateProgram(
    Array.Empty<Phase>(),
    lostTime: 4,
    minCycle: 40,
    maxCycle: 120
);

Test("08 - Programa sem fases", program8, demand1);


// MÉTODOS AUXILIARES

Phase CreatePhase(string id, int minGreen, int maxGreen)
{
    return new Phase(
        id,
        Array.Empty<string>(),
        false,
        minGreen,
        maxGreen
    );
}

SignalProgram CreateProgram(
    IReadOnlyList<Phase> phases,
    int lostTime,
    int minCycle,
    int maxCycle)
{
    return new SignalProgram(
        Array.Empty<Movement>(),
        phases,
        lostTime,
        minCycle,
        maxCycle,
        Array.Empty<Conflict>()
    );
}

void Test(
    string name,
    SignalProgram program,
    IReadOnlyList<PhaseDemand> demand)
{
    var result = optimizer.Optimize(program, demand);

    Console.WriteLine(name);
    Console.WriteLine($"CycleLength: {result.CycleLength}");

    foreach (var green in result.Greens)
    {
        Console.WriteLine($"{green.PhaseId}: {green.Green}");
    }

    Console.WriteLine("---------------------------");
}
