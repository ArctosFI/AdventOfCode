using StreamReader sr = File.OpenText("input.txt");

Dictionary<int, HashSet<int>> connections = new Dictionary<int, HashSet<int>>();

string? line;
while((line = sr.ReadLine()) != null)
{
    int id = int.Parse(line.Split('-')[0]);
    if (!connections.ContainsKey(id))
    {
        connections.Add(id, new HashSet<int>());
    }

    string[] rest = line.Split('-')[1].Split(',');
    foreach (string s in rest)
    {
        int i = int.Parse(s);
        if (!connections.ContainsKey(i))
        {
            connections.Add(i, new HashSet<int>());
        }

        connections[id].Add(i);
        connections[i].Add(id);
    }
}

int sideLenght = Convert.ToInt32(Math.Sqrt(connections.Count));

HashSet<int> corners = connections.Where(x => x.Value.Count == 2).Select(x => x.Key).ToHashSet();

foreach (int i in connections.Keys)
{
    if (connections[i].Count != 4) {continue;}

    List<int> currentDepth = new List<int>{i};
    HashSet<int> visited = new HashSet<int>();

    bool center = true;

    for (int depth = 0; depth < sideLenght - 2; depth++)
    {
        List<int> nextDepth = new List<int>();
        foreach (int j in currentDepth)
        {
            foreach(int k in connections[j])
            {
                if (corners.Contains(k))
                {
                    center = false;
                    break;
                }

                if (!visited.Contains(k))
                {
                    visited.Add(k);
                    nextDepth.Add(k);
                }
            }

            if (!center) {break;}
        }

        if (!center) {break;}

        currentDepth = nextDepth;
    }

    if (!center) {continue;}

    Console.WriteLine(i);
}