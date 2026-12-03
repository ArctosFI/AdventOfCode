StreamReader sr = File.OpenText("input.txt");

string? line = sr.ReadLine();
sr.Close();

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

Console.WriteLine(result);