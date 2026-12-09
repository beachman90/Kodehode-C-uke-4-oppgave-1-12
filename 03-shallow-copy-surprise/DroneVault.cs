public class DroneVault
{
    private List<Drone> drones = new();
    public int Count => drones.Count;

    public void Add(Drone drone)
    {
        drones.Add(drone);
    }

    public List<Drone> GetDrones()
    {
        return new(drones);
    }

    public void PrintAll()
    {
        foreach (Drone drone in drones)
        {
            Console.WriteLine(drone.Name);
        }
    }
}
