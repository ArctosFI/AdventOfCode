using System.Text.RegularExpressions;

using StreamReader sr = File.OpenText("input.txt");

string? line = sr.ReadLine();
if (line == null) {return;}

string[] elements = line.Split(" ");

List<string> regexCollection = new List<string>();
regexCollection.Add(@"^\[\w\]$");
regexCollection.Add(@"^\[\*\w\]$");
regexCollection.Add(@"^\[/\w\]$");
regexCollection.Add(@"^\[\w\-\>\w\]$");
regexCollection.Add(@"^\[oct\]$");
regexCollection.Add(@"^\[bksp\]$");

HashSet<int> values = new HashSet<int>{0};
HashSet<int> oldValues = new HashSet<int>();

do
{
    oldValues = values.ToHashSet();

    foreach (int val in oldValues)
    {
        for (int i = 0; i < elements.Length; i++)
        {
            int instruction = 0;
            for (int j = 0; j < regexCollection.Count; j++)
            {
                if (Regex.IsMatch(elements[i], regexCollection[j]))
                {
                    instruction = j;
                    break;
                }
            }

            int value = val;

            switch (instruction)
            {
                case 0:
                    value = Append(value, int.Parse(elements[i].Substring(1,1)));
                    break;
                case 1:
                    value = Multiply(value, int.Parse(elements[i].Substring(2,elements[i].Length-3)));
                    break;
                case 2:
                    value = Divide(value, int.Parse(elements[i].Substring(2,elements[i].Length-3)));
                    break;
                case 3:
                    value = Replace(value, int.Parse(elements[i].Substring(1,1)), int.Parse(elements[i].Substring(4,1)));   
                    break;
                case 4:
                    value = Octal(value);
                    break;
                case 5:
                    value = Bksp(value);
                    break;
            }

            values.Add(value);
        }
    }
} while (values.Count != oldValues.Count);


int result = 0;
foreach (int i in values)
{
    result += i;
}

Console.WriteLine(result);



int Append (int input, int a)
{
    int ret = input;
    ret *= 10;
    ret += a;
    return ret < 10000 ? ret : input;
}

int Multiply (int input, int a)
{
    int ret = input;
    ret *= a;
    return ret < 10000 ? ret : input;
}

int Divide (int input, int a)
{
    input /= a;
    return input;
}

int Replace (int input, int a, int b)
{
    return int.Parse(input.ToString().Replace(a.ToString(), b.ToString()));
}

int Octal (int input)
{
    int ret = int.Parse(Convert.ToString(input, 8));
    return ret < 10000 ? ret : input;
}

int Bksp (int input)
{
    input /= 10;
    return input;
}