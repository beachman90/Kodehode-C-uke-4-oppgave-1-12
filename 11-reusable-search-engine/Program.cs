ArtifactArchive archive = new();
archive.Add(new Artifact("Echo Stone", "Moon", 73));
archive.Add(new Artifact("Broken Compass", "Earth", 12));
archive.Add(new Artifact("Glass Seed", "Mars", 48));
archive.Add(new Artifact("Signal Cube", "Moon", 91));

List<Artifact> highRisk = archive.FindArtifacts(a => a.Risk > 30);
foreach (Artifact artifact in highRisk)
{
    System.Console.WriteLine($"High risk: {artifact.Name} - {artifact.Risk}");
}

List<Artifact> onMoon = archive.FindArtifacts(a => a.Origin == "Moon");
foreach (Artifact artifact in onMoon)
{
    System.Console.WriteLine($"Located on the moon: {artifact.Name}");
}

List<Artifact> includesC = archive.FindArtifacts(a => a.Name.ToLower().Contains("c"));
foreach (Artifact artifact in includesC)
{
    System.Console.WriteLine($"Includes the letter c: {artifact.Name}");
}