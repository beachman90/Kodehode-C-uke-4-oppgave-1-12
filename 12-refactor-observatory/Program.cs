ArtifactService service = new();


while (true)
{
    Console.WriteLine();
    Console.WriteLine("1 - Show all");
    Console.WriteLine("2 - Show high risk");
    Console.WriteLine("3 - Search origin");
    Console.WriteLine("4 - Quit");
    Console.Write("Choice: ");

    string? choice = Console.ReadLine();

    if (choice == "1")
    {
        foreach (Artifact artifact in service.GetAll())
        {
            System.Console.WriteLine($"{artifact.Name} | {artifact.Origin} - {artifact.Risk}");
        }
    }
    else if (choice == "2")
    {
        foreach (Artifact artifact in service.GetHighRisk())
        {
            System.Console.WriteLine($"High risk: {artifact.Name} - {artifact.Risk}");
        }
        ;
    }
    else if (choice == "3")
    {
        Console.Write("Origin: ");
        string? origin = Console.ReadLine();
        foreach (Artifact artifact in service.FindByOrigin(origin))
        {
            System.Console.WriteLine(artifact.Name);
        }

        service.FindByOrigin(origin);
    }
    else if (choice == "4")
    {
        break;
    }
    else
    {
        Console.WriteLine("Unknown choice.");
    }
}