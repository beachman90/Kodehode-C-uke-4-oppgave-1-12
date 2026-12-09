public class SpecimenVault
{
    private List<string> specimens = new();

    public void Add(string specimen)
    {
        specimens.Add(specimen);
    }

    public bool Remove(string specimen)
    {
        return specimens.Remove(specimen);
    }

    public void PrintAll()
    {
        foreach (string specimen in specimens)
        {
            System.Console.WriteLine(specimen);
        }
    }
}