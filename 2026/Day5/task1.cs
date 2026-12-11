using System.Text.RegularExpressions;

using StreamReader sr = File.OpenText("input.txt");

string? line = sr.ReadLine();
if (line == null) {return;}

string[] elements = line.Split(" ");
List<int[]> permutations = GetPermutations(elements);

List<string> regexCollection = new List<string>();
regexCollection.Add(@"^\[\w\]$");
regexCollection.Add(@"^\[\*\w\]$");
regexCollection.Add(@"^\[/\w\]$");
regexCollection.Add(@"^\[\w\-\>\w\]$");
regexCollection.Add(@"^\[oct\]$");
regexCollection.Add(@"^\[bksp\]$");

HashSet<int> reachable = new HashSet<int>();
foreach (int[] combination in permutations)
{
    int value = 0;
    foreach (int i in combination)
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
    }

    reachable.Add(value);
}

int result = 0;
foreach (int i in reachable)
{
    result += i;
}

Console.WriteLine(result);



List<int[]> GetPermutations (string[] elements)
{
    List<int[]> returnList = new List<int[]>();

    for (int i = 0; i < elements.Count(); i++)
    {
        for (int j = 0; j < elements.Count(); j++)
        {
            for (int k = 0; k < elements.Count(); k++)
            {
                returnList.Add(new int[]{i, j, k});
            }
        }
    }

    return returnList;
}

int Append (int input, int a)
{
    input *= 10;
    input += a;
    return input;
}

int Multiply (int input, int a)
{
    input *= a;
    return input;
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
    return int.Parse(Convert.ToString(input, 8));
}

int Bksp (int input)
{
    input /= 10;
    return input;
}