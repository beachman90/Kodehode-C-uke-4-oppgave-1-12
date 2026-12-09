List<Artifact> artifacts = new List<Artifact>
{
    new Artifact("Echo Stone", "Moon", 73),
    new Artifact("Broken Compass", "Earth", 12),
    new Artifact("Glass Seed", "Mars", 48),
    new Artifact("Signal Cube", "Moon", 91),
    new Artifact("Dust Crown", "Mars", 65),
    new Artifact("Cold Lens", "Europa", 28)
};

var highRisk = artifacts.Where(a => a.Risk >= 60);

foreach (Artifact artifact in highRisk)
{
    System.Console.WriteLine($"{artifact.Name} - Risk: {artifact.Risk}");
}

var fromMoon = artifacts.Where(a => a.Origin == "Moon");

foreach (Artifact artifact in fromMoon)
{
    System.Console.WriteLine($"From moon: {artifact.Name}");
}

var containsE = artifacts.Where(c => c.Name.ToLower().Contains("e"));

foreach (Artifact artifact in containsE)
{
    System.Console.WriteLine($"Contains e: {artifact.Name}");
}