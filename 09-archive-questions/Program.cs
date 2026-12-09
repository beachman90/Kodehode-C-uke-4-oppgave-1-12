List<Artifact> artifacts = new List<Artifact>
{
    new Artifact("Echo Stone", "Moon", 73),
    new Artifact("Broken Compass", "Earth", 12),
    new Artifact("Glass Seed", "Mars", 48),
    new Artifact("Signal Cube", "Moon", 91),
    new Artifact("Dust Crown", "Mars", 65),
    new Artifact("Cold Lens", "Europa", 28)
};

bool highRisk = artifacts.Any(a => a.Risk > 90);

if (highRisk)
{
    System.Console.WriteLine("Contain's at least one high risk artifact");
}
else
{
    System.Console.WriteLine("No high risk artifact included");
}

int fromMars = artifacts.Count(a => a.Origin == "Mars");

System.Console.WriteLine($"From Mars: {fromMars}");

System.Console.WriteLine($"Nr of artifacts using .Count: {artifacts.Count}");
// Count er en property på en liste, og listen vet selv antallet.

System.Console.WriteLine($"Nr of artifacts using .Count(): {artifacts.Count()}");
// Count() er en LINQ-metode som virker på alle sekvenser.
// Begge alternativ gir i dette tilfelle samme svar.

bool fromVenus = artifacts.Any(a => a.Origin == "Venus");

Console.WriteLine($"Any from Venus: {fromVenus}");