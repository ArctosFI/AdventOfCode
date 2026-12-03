string path = "input.txt";

StreamReader sr = File.OpenText(path);

Dictionary<int,int> IDCounts = new Dictionary<int, int>();

string? line;
while((line = sr.ReadLine()) != null)
{
    int num = int.Parse(line);

    if (!IDCounts.ContainsKey(num))
    {
        IDCounts.Add(num, 0);
    }

    IDCounts[num]++;
}

sr.Close();

int result = 1;
List<KeyValuePair<int,int>> ordered = IDCounts.OrderByDescending(x => x.Value).ToList();
for (int i = 0; i < 3; i++)
{
    result *= ordered[i].Key;
}

Console.WriteLine(result);