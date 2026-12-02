string pattern = "roygbv";
string target = File.ReadAllText("../input.txt").Trim();

int targetIndex = 0;
int distance = 0;
int patternIndex = 0;

while (targetIndex < target.Length)
{
    // Move one position forward
    patternIndex = (patternIndex + 1) % pattern.Length;
    distance++;

    // Check whether we found the next target character
    if (pattern[patternIndex] == target[targetIndex])
    {
        targetIndex++;
    }
}

Console.WriteLine(distance);
