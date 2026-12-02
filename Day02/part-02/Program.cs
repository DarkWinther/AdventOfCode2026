string pattern = "roygbv";
string target = File.ReadAllText("../input.txt").Trim();

int currentIndex = 0;
int totalDistance = 0;

// Count occurrences of each target character
var remaining = target.GroupBy(c => c).ToDictionary(g => g.Key, g => g.Count());

while (remaining.Count > 0)
{
    char bestCharacter = '\0';
    int bestDistance = -1;

    foreach (char character in remaining.Keys)
    {
        int characterIndex = pattern.IndexOf(character);

        int distance = (characterIndex - currentIndex + pattern.Length) % pattern.Length;

        if (distance == 0)
            distance = pattern.Length;

        if (distance > bestDistance)
        {
            bestDistance = distance;
            bestCharacter = character;
        }
    }

    // Traverse to the selected character
    totalDistance += bestDistance;
    currentIndex = pattern.IndexOf(bestCharacter);

    // Remove one occurrence
    remaining[bestCharacter]--;

    if (remaining[bestCharacter] == 0)
        remaining.Remove(bestCharacter);
}

Console.WriteLine(totalDistance);
