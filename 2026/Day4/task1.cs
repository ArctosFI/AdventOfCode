using System.Numerics;
using System.Text.RegularExpressions;

using StreamReader sr = File.OpenText("input.txt");

char[] colors = {'r','o','y','g','b','v'};

int result = 0;

string? line;
while((line = sr.ReadLine()) != null)
{
    int colormap = 0;
    foreach (char c in colors)
    {
        if (line.Contains(c))
        {
            colormap++;
        }

        colormap = colormap<<1;
    }

    if (BitOperations.IsPow2(colormap) || colormap == 0)
    {
        result++;
        continue;
    }

    for (int i = 1; i <= line.Length; i++)
    {
        string tempLine = line;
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
}
Console.WriteLine(result);