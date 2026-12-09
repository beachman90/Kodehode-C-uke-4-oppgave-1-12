Archive archive = new Archive();
archive.Add("A-1");
archive.Add("A-2");
archive.Add("A-3");

List<string> outsideList = archive.GetEntries();

System.Console.WriteLine($"Before clear: {archive.Count}");

outsideList.Clear();

System.Console.WriteLine($"After clear: {archive.Count}");
