List<Artifact> artifacts = new List<Artifact>
{
    new Artifact("Echo Stone", "Moon", 73),
    new Artifact("Broken Compass", "Earth", 12),
    new Artifact("Glass Seed", "Mars", 48),
    new Artifact("Signal Cube", "Moon", 91),
    new Artifact("Dust Crown", "Mars", 65),
    new Artifact("Cold Lens", "Europa", 28)
};

var result = artifacts
    .Where(a => a.Risk >= 30)
    .OrderBy(a => a.Name)
    .Select(a => $"{a.Name}: {a.Risk}");


var result2 = artifacts
    .OrderBy(a => a.Risk)
    .Select(a => $"{a.Name}: {a.Risk}");

foreach (string line in result)
{
    System.Console.WriteLine(line);
}

System.Console.WriteLine("---------------");

foreach (string line in result2)
{
    System.Console.WriteLine(line);
}