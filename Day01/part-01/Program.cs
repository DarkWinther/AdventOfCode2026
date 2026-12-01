int[] numbers = [.. File.ReadAllLines("../input.txt").Select(int.Parse)];
Dictionary<int, int> occurrence = [];

foreach (int number in numbers)
{
    occurrence[number] = occurrence.GetValueOrDefault(number) + 1;
}

var topThree = occurrence.OrderByDescending(pair => pair.Value).Take(3);

long result = topThree
    .Select(pair => (long)pair.Key)
    .Aggregate(1L, (a, b) => a * b);

Console.WriteLine(result);
