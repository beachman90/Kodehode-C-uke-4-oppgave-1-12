DroneVault vault = new();
vault.Add(new Drone("Delta"));
vault.Add(new Drone("Echo"));

List<Drone> copy = vault.GetDrones();

copy[0].Name = "CHANGED";
copy.RemoveAt(1);

Console.WriteLine($"Copy count: {copy.Count}");

Console.WriteLine($"Vault count: {vault.Count}");
vault.PrintAll();