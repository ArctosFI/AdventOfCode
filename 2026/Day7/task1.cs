using StreamReader sr = File.OpenText("input.txt");

Dictionary<string, string> instructions = new Dictionary<string, string>();

string? line;
while((line = sr.ReadLine()) != null)
{
    string[] split = line.Split("is");
    if (!instructions.ContainsKey(split[0].TrimEnd()))
    {
        instructions.Add(split[0].TrimEnd(), split[1].TrimStart());
    }
}

Dictionary<string, (int x, int y)> coordinates = new Dictionary<string, (int x, int y)>();

Queue<string> q = new Queue<string>();
foreach (string s in instructions.Keys)
{
    q.Enqueue(s);
}

int iterationCount = 0;
while (q.Count != 0 && iterationCount < 10000)
{
    iterationCount++;

    string inst = q.Dequeue();

    if (instructions[inst].Contains("at"))
    {
        string[] split = instructions[inst].Split(" ");
        At(inst, split[1]);
        continue;
    }

    if (instructions[inst].Contains("from"))
    {
        string[] split = instructions[inst].Split(" ");
        if (coordinates.ContainsKey(split[2])) {From(inst, split[2], split[0]);}
        else {q.Enqueue(inst);}
    }

    if (instructions[inst].Contains("between"))
    {
        string[] split = instructions[inst].Split(" ");
        if (coordinates.ContainsKey(split[1]) && coordinates.ContainsKey(split[3])) {Between(inst, split[1], split[3]);}
        else {q.Enqueue(inst);}
    }
}

Console.WriteLine("{0} {1}", coordinates["SHOVEL"].x, coordinates["SHOVEL"].y);

void At(string point, string coords)
{
    string[] split = coords.Split(",");
    (int, int) coord = (int.Parse(split[0]), int.Parse(split[1]));
    coordinates.Add(point, coord);
}

void Between(string point, string pointA, string pointB)
{
    (int x, int y) coordA = coordinates[pointA];
    (int x, int y) coordB = coordinates[pointB];

    int x = int.Max(coordA.x, coordB.x) - (int.Abs(coordA.x - coordB.x) / 2);
    int y = int.Max(coordA.y, coordB.y) - (int.Abs(coordA.y - coordB.y) / 2);

    coordinates.Add(point, (x, y));
}

void From(string point, string from, string displacement)
{
    string[] split = displacement.Split(",");
    int x = int.Parse(split[0]);
    int y = int.Parse(split[1]);

    coordinates.Add(point, (coordinates[from].x + x, coordinates[from].y + y));
}