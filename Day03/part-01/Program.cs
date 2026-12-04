char[][] grid = [.. File.ReadAllLines("../input.txt").Select(line => line.ToCharArray())];

int rows = grid.Length;
int cols = grid[0].Length;
int count = 0;

// Iterate through possible top-left corners
for (int row = 0; row < rows - 1; row++)
{
    for (int col = 0; col < cols - 1; col++)
    {
        if (grid[row][col] != '#')
            continue;

        // Try different square sizes
        for (int size = 1; row + size < rows && col + size < cols; size++)
        {
            if (
                grid[row][col + size] == '#'
                && grid[row + size][col] == '#'
                && grid[row + size][col + size] == '#'
            )
            {
                count++;
            }
        }
    }
}

Console.WriteLine($"Number of squares: {count}");
