using StreamReader sr = File.OpenText("input.txt");

List<char> word;
int start;
int lenght;

string? line = sr.ReadLine();
word = line.Split(" ")[1].ToCharArray().ToList();

line = sr.ReadLine();
start = int.Parse(line.Split(" ")[2]);

line = sr.ReadLine();
lenght = int.Parse(line.Split(" ")[2]);

int counter = 0;
while (word.Count < start + lenght)
{
    List<char> partial = word.Slice(counter, counter+1);
    partial.Reverse();
    partial.ForEach(x => word.Add(x));
    counter++;
}

word.Slice(start-1, lenght).ForEach(x => Console.Write(x));
Console.WriteLine();