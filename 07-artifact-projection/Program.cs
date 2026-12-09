List<Artifact> artifacts = new List<Artifact>
{
    new Artifact("Echo Stone", "Moon", 73),
    new Artifact("Broken Compass", "Earth", 12),
    new Artifact("Glass Seed", "Mars", 48),
    new Artifact("Signal Cube", "Moon", 91),
    new Artifact("Dust Crown", "Mars", 65),
    new Artifact("Cold Lens", "Europa", 28)
};

var names = artifacts.Select(a => a.Name);
foreach (string name in names)
{
    System.Console.WriteLine(name);
}

var risks = artifacts.Select(a => a.Risk);
foreach (int risk in risks)
{
    System.Console.WriteLine(risk);
}

var labels = artifacts.Select(a => $"{a.Name} ({a.Origin})");

foreach (string label in labels)
{
    System.Console.WriteLine(label);
}