using Day04.Util;

string[] barcodes = File.ReadAllLines("../input.txt");
string barcode = string.Join("", barcodes);

Console.WriteLine($"Minimum instructions: {Util.MinimumInstructions(barcode.AsSpan())}");
