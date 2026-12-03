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

for (int fy = 0; fy < height - 1; fy++)
{
    for (int fx = 0; fx < width - 1; fx++)
    {
        int maxDist = int.Min(height - fy, width - fx);

        for (int i = 1; i < maxDist; i++)
        {
            int sx = fx+i;
            int sy = fy+i;

            for (int j = 0; j < i; j++)
            {
                
                if (map[fy][fx+j] == '.') {continue;}
                if (map[fy+j][sx] == '.') {continue;}
                if (map[sy][sx-j] == '.') {continue;}
                if (map[sy-j][fx] == '.') {continue;}

                result++;
            }
        }
    }
}

Console.WriteLine(result);