using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

class Program
{
    static void Main()
    {
        Console.Write("What are you generating? ");
        string entityName = Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(entityName))
        {
            Console.WriteLine("Invalid input.");
            return;
        }

        Console.Write($"How many {entityName} would you like to generate? ");
        if (!int.TryParse(Console.ReadLine(), out int count) || count <= 0)
        {
            Console.WriteLine("Invalid number.");
            return;
        }

        // Step 1: Gather traits and values
        Dictionary<string, List<string>> traits = new Dictionary<string, List<string>>();

        while (true)
        {
            Console.Write("Enter a trait name (or leave blank to finish): ");
            string trait = Console.ReadLine()?.Trim();
            if (string.IsNullOrWhiteSpace(trait))
                break;

            Console.Write($"Enter values for '{trait}' (comma-separated): ");
            string valuesInput = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(valuesInput))
            {
                Console.WriteLine("No values entered. Skipping.");
                continue;
            }

            List<string> values = new List<string>(valuesInput.Split(",", StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries));
            if (values.Count == 0)
            {
                Console.WriteLine("No valid values found. Skipping.");
                continue;
            }

            traits[trait] = values;
        }

        if (traits.Count == 0)
        {
            Console.WriteLine("No traits defined. Exiting.");
            return;
        }

        Console.Write("Enter a base name for the output file (no extension): ");
        string baseName = Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(baseName))
        {
            Console.WriteLine("Invalid file name.");
            return;
        }

        string txtPath = $"{baseName}.txt";
        string jsonPath = $"{baseName}.json";

        // Step 2: Generate entities
        List<Dictionary<string, string>> generated = new List<Dictionary<string, string>>();
        Random rng = new Random();

        for (int i = 1; i <= count; i++)
        {
            var instance = new Dictionary<string, string>();
            foreach (var trait in traits)
            {
                var options = trait.Value;
                string value = options[rng.Next(options.Count)];
                instance[trait.Key] = value;
            }
            generated.Add(instance);
        }

        // Step 3: Write .txt (CSV-style with header row)
        using (StreamWriter writer = new StreamWriter(txtPath))
        {
            // Header row: number plus all traits
            writer.Write("number");
            foreach (var trait in traits.Keys)
            {
                writer.Write($", {trait}");
            }
            writer.WriteLine();

            // Data rows
            for (int i = 0; i < generated.Count; i++)
            {
                writer.Write($"{i + 1}");
                foreach (var trait in traits.Keys)
                {
                    writer.Write($", {generated[i][trait]}");
                }
                writer.WriteLine();
            }
        }

        // Step 4: Write .json
        var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(generated, jsonOptions);
        File.WriteAllText(jsonPath, json);

        Console.WriteLine($"Generated {count} {entityName} written to:");
        Console.WriteLine($"  - {txtPath}");
        Console.WriteLine($"  - {jsonPath}");
    }
}
