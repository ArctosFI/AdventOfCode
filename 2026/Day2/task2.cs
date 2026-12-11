StreamReader sr = File.OpenText("input.txt");

string? line = sr.ReadLine();
sr.Close();

char[] order = {'r','v','b','g','y','o'};

Dictionary<char,char> nextWaypoint = new Dictionary<char, char>
{
    {'r','o'},
    {'o','y'},
    {'y','g'},
    {'g','b'},
    {'b','v'},
    {'v','r'}
};

if (line == null)
{
    Console.WriteLine("Coudn't read line!");
    return;
}

List<char> steps = line.ToCharArray().ToList();

Dictionary<char,int> counts = new Dictionary<char, int>();

foreach (char c in steps)
{
    if (!counts.ContainsKey(c))
    {
        counts.Add(c, 0);
    }

    counts[c]++;
}

steps.Clear();

foreach (char c in order)
{
    if (!counts.ContainsKey(c)) { continue; }

    for (int i = 0; i < counts[c]; i++)
    {
        steps.Add(c);
    }
}

int result = 0;
char state = 'r';
foreach (char c in steps)
{
    do
    {
        state = nextWaypoint[state];
        result++;
    } while (state != c);
}

Console.WriteLine("\n" + result);