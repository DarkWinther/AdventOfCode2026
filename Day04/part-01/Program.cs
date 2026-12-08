using Day04.Util;

string[] barcodes = File.ReadAllLines("../input.txt");

// Sum minimal instruction lengths for all barcodes
Console.WriteLine(
    $"Minimum instructions: {barcodes.Sum(b => Util.MinimumInstructions(b.AsSpan()))}"
);
