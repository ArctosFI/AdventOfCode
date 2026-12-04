using System.Numerics;
using System.Text.RegularExpressions;

using StreamReader sr = File.OpenText("input.txt");

int result = 0;
string input = "";

string? line;
while((line = sr.ReadLine()) != null)
{
    input += line;
}

for (int i = 1; i <= input.Length; i++)
{
    string tempLine = input;
    while (tempLine.Length%i != 0)
    {
        tempLine += "?";
    }

    while (tempLine[0] == '?')
    {
        tempLine = tempLine.Substring(1) + tempLine.Substring(0,1);
    }

    bool collision = false;
    char[] pattern = tempLine.Substring(0, i).ToCharArray();
    for (int j = 1; j < tempLine.Length / i; j++)
    {
        char[] TempPattern = tempLine.Substring(i*j, i).ToCharArray();

        for (int k = 0; k < i; k++)
        {
            if (TempPattern[k] == '?') {continue;}

            if (pattern[k] == '?')
            {
                pattern[k] = TempPattern[k];
            }

            if (pattern[k] != TempPattern[k])
            {
                collision = true;
                break;
            }
        }

        if (collision) {break;}
    }

    if (collision) {continue;}

    result += i;

    break;
}
Console.WriteLine(result);