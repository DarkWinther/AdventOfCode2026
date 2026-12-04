char[][] grid = [.. File.ReadAllLines("../input.txt").Select(line => line.ToCharArray())];

int rows = grid.Length;
int cols = grid[0].Length;

// Collect all '#' coordinates
var points = new List<(int, int)>();

for (int row = 0; row < rows; row++)
{
    for (int col = 0; col < cols; col++)
    {
        if (grid[row][col] == '#')
            points.Add((row, col));
    }
}

// Store unique squares
var squares = new HashSet<string>();

// Check every pair of points
for (int i = 0; i < points.Count; i++)
{
    for (int j = i + 1; j < points.Count; j++)
    {
        var (rowA, colA) = points[i];
        var (rowB, colB) = points[j];
        int dr = rowB - rowA;
        int dc = colB - colA;

        // Try both perpendicular directions
        for (int direction = -1; direction <= 1; direction += 2)
        {
            int perpendicularRow = -dc * direction;
            int perpendicularCol = dr * direction;

            var (c1, c2) = (rowB + perpendicularRow, colB + perpendicularCol);
            var (d1, d2) = (rowA + perpendicularRow, colA + perpendicularCol);

            if (
                // Check grid boundaries
                c1 < 0
                || c1 >= rows
                || c2 < 0
                || c2 >= cols
                || d1 < 0
                || d1 >= rows
                || d2 < 0
                || d2 >= cols
                // Check whether the other two corners are '#'
                || grid[c1][c2] != '#'
                || grid[d1][d2] != '#'
            )
            {
                continue;
            }

            // Create a unique representation of the square
            int[] corners =
            [
                rowA * cols + colA,
                rowB * cols + colB,
                c1 * cols + c2,
                d1 * cols + d2,
            ];

            Array.Sort(corners);

            squares.Add(string.Join(",", corners));
        }
    }
}

Console.WriteLine($"Number of squares: {squares.Count}");
