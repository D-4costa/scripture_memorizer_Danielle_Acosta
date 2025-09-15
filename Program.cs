using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        var rng = new Random();
        var library = LoadScriptures();
        var scripture = library[rng.Next(library.Count)];

        while (true)
        {
            Console.Clear();
            Console.WriteLine(scripture.GetDisplayText());
            Console.WriteLine();

            if (scripture.IsCompletelyHidden())
            {
                Console.WriteLine("All words are hidden. Program finished!");
                break;
            }

            Console.WriteLine("Press Enter to hide a few words or type 'quit' to exit.");
            string? input = Console.ReadLine();
            if (input == null) break;
            if (input.Trim().Equals("quit", StringComparison.OrdinalIgnoreCase)) break;

            scripture.HideRandomWords(3);
        }
    }

    static List<Scripture> LoadScriptures()
    {
        var list = new List<Scripture>();
        string file = "scriptures.txt";

        if (File.Exists(file))
        {
            try
            {
                var lines = File.ReadAllLines(file);
                for (int i = 0; i < lines.Length; i += 2)
                {
                    if (i + 1 < lines.Length)
                    {
                        var reference = new Reference(lines[i]);
                        var scripture = new Scripture(reference, lines[i + 1]);
                        list.Add(scripture);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reading file: {ex.Message}");
            }
        }

        // Default BOM scriptures if file missing/empty
        if (list.Count == 0)
        {
            list.Add(new Scripture(new Reference("2 Nephi 2:25"), "Adam fell that men might be; and men are, that they might have joy."));
            list.Add(new Scripture(new Reference("Mosiah 2:17"), "When ye are in the service of your fellow beings ye are only in the service of your God."));
            list.Add(new Scripture(new Reference("Ether 12:27"), "My grace is sufficient for all men that humble themselves before me."));
            list.Add(new Scripture(new Reference("Moroni 10:4-5"), "When ye shall receive these things, I would exhort you that ye would ask God... And by the power of the Holy Ghost ye may know the truth of all things."));
        }

        return list;
    }
}
