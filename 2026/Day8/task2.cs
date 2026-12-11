#pragma warning disable
using System.Numerics;

using StreamReader sr = File.OpenText("input.txt");

List<char> word = new List<char>();
BigInteger start;
int lenght;

string? line = sr.ReadLine();
line.Split(" ")[1].ToCharArray().ToList().ForEach(x => word.Add(x));

line = sr.ReadLine();
start = int.Parse(line.Split(" ")[2]);
start += 100000000000000;

line = sr.ReadLine();
lenght = int.Parse(line.Split(" ")[2]);

int reqLenght = 0;
BigInteger size = word.Count;
BigInteger startIndex = 0;
while (true)
{
    reqLenght++;
    size += reqLenght;
    if (size > start + lenght)
    {
        startIndex = size - reqLenght;
        break;
    }
}

int counter = 0;
while (word.Count < 2*reqLenght)
{
    List<char> partial = word.Slice(counter, counter+1);
    partial.Reverse();
    partial.ForEach(x => word.Add(x));
    counter++;
}

List<char> slice = word.Slice(reqLenght-1, reqLenght);
slice.Reverse();

for (BigInteger i = start-startIndex; i < start-startIndex+lenght; i++)
{
    Console.Write(slice[int.Parse(i.ToString()) - 1]);
}
Console.WriteLine();