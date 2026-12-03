using StreamReader sr = File.OpenText("input.txt");

List<char[]> map = new List<char[]>();

string? line;
while((line = sr.ReadLine()) != null)
{
    map.Add(line.ToCharArray());
}

sr.Close();

int width = map[0].Length;
int height = map.Count;

int result = 0;

for (int y = 0; y < height - 1; y++)
{
    for (int x = 0; x < width - 1; x++)
    {
        if (map[y][x] == '.') {continue;}

        int maxDist = int.Min(height - y, width - x);

        for (int i = 1; i < maxDist; i++)
        {
            if (map[y+i][x+i] == '.') {continue;}

            if (map[y][x+i] == '#' && map[y+i][x] == '#') {result++;}
        }
    }
}

Console.WriteLine(result);