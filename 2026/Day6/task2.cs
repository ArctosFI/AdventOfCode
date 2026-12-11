using System.Diagnostics;

Stopwatch sw = Stopwatch.StartNew();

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

Dictionary<int, int[]> coords = new Dictionary<int, int[]>
{
    {1, new int[]{47,30}},
    {2, new int[]{29,59}},
    {3, new int[]{56,35}},
};

Dictionary<int, Dictionary<int,int>> distances = new Dictionary<int, Dictionary<int, int>>
{
    {1, GetDistances(1)},
    {2, GetDistances(2)},
    {3, GetDistances(3)},
    {2026, GetDistances(2026)}
};

HashSet<(int, int)> possibles = GetPossibles(2026);
if (possibles.Count == 1)
{
    Console.WriteLine("{0} {1}", possibles.FirstOrDefault().Item1, possibles.FirstOrDefault().Item2);
    Console.WriteLine("Runtime: {0}ms", sw.Elapsed.TotalMilliseconds);
    return;
}

int minX = possibles.Min(x => x.Item1);
int maxX = possibles.Max(x => x.Item1);
int minY = possibles.Min(x => x.Item2);
int maxY = possibles.Max(x => x.Item2);

bool positiveSlope;
List<(int, int)> sample = possibles.Take(2).ToList();
if (sample[0].Item1 - sample[0].Item2 == sample[1].Item1 - sample[1].Item2) {positiveSlope = true;}
else {positiveSlope = false;}


int maxId = connections.Keys.Max();
for (int i = 4; i < maxId; i++)
{
    if(!connections.ContainsKey(i)) {continue;}
    HashSet<(int, int)> tempPossibles = GetPossibles(i);
    if (tempPossibles.Count != 1) {continue;}
    (int, int) coord = tempPossibles.FirstOrDefault();

    bool validTieBreaker = positiveSlope
    ? (coord.Item1 <= minX && coord.Item2 <= minY) || (coord.Item1 >= maxX && coord.Item2 >= maxY)
    : (coord.Item1 <= minX && coord.Item2 >= maxY) || (coord.Item1 >= maxX && coord.Item2 <= minY);

    if (!validTieBreaker) { continue; }

    (int, int) result;
    if (!IsUnambicuous(i, coord, out result)) {continue;}
    Console.WriteLine("{0} {1}", result.Item1, result.Item2);
    Console.WriteLine("Runtime: {0}ms", sw.Elapsed.TotalMilliseconds);
    return;
}

Dictionary<int,int> GetDistances(int start)
{
    Dictionary<int,int> distances = new Dictionary<int, int>();

    List<int> currentDepth = new List<int>{start};
    HashSet<int> visited = new HashSet<int>{start};

    int depth = 0;

    while(currentDepth.Count > 0)
    {
        List<int> nextDepth = new List<int>();

        foreach (int i in currentDepth)
        {
            distances.Add(i, depth);

            foreach(int j in connections[i])
            {
                if (!visited.Contains(j))
                {
                    visited.Add(j);
                    nextDepth.Add(j);
                }
            }
        }

        currentDepth = nextDepth;
        depth++;
    }

    return distances;
}

HashSet<(int, int)> GetPossibles(int target)
{
    Dictionary<int, HashSet<(int, int)>> reachable = new Dictionary<int, HashSet<(int, int)>>
    {
        {1, new HashSet<(int, int)>()},
        {2, new HashSet<(int, int)>()},
        {3, new HashSet<(int, int)>()},
    };

    for (int i = 1; i <= 3; i++)
    {
        for (int x = 0; x <= distances[i][target]; x++)
        {
            int y = distances[i][target] - x;
            reachable[i].Add((coords[i][0] + x, coords[i][1] + y));
            reachable[i].Add((coords[i][0] + x, coords[i][1] - y));
            reachable[i].Add((coords[i][0] - x, coords[i][1] + y));
            reachable[i].Add((coords[i][0] - x, coords[i][1] - y));
        }
    }

    HashSet<(int, int)> pos = new HashSet<(int, int)>();
    foreach ((int, int) coord in reachable[1])
    {
        if(reachable[2].Contains(coord) && reachable[3].Contains(coord))
        {
            pos.Add(coord);
        }
    }

    return pos;
}

bool IsUnambicuous(int id, (int, int) coord, out (int, int) outCoords)
{
    HashSet<(int, int)> reachable = new HashSet<(int, int)>();
    for (int x = 0; x <= distances[2026][id]; x++)
    {
        int y = distances[2026][id] - x;
        reachable.Add((coord.Item1 + x, coord.Item2 + y));
        reachable.Add((coord.Item1 - x, coord.Item2 + y));
        reachable.Add((coord.Item1 + x, coord.Item2 - y));
        reachable.Add((coord.Item1 - x, coord.Item2 - y));
    }

    HashSet<(int, int)> outCoordsSet = new HashSet<(int, int)>();
    foreach ((int, int) c in possibles)
    {
        if(reachable.Contains(c))
        {
            outCoordsSet.Add(c);
        }
    }

    outCoords = outCoordsSet.FirstOrDefault();
    return outCoordsSet.Count == 1;
}