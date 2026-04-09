using System;

Console.WriteLine("URL Decoder");
Console.WriteLine("Enter a URL to decode. Press Ctrl+C to exit.");

while (true)
{
    Console.Write("Input URL: ");
    string? input = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(input))
    {
        Console.WriteLine("Please enter a non-empty URL.");
        Console.WriteLine();
        continue;
    }

    string decoded = Uri.UnescapeDataString(input);

    Console.WriteLine($"Decoded URL: {decoded}");
    Console.WriteLine();
}
