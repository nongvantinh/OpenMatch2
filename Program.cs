using System;
using System.IO;
using System.Linq;

class Program
{
    static void Main()
    {
        string objDir = "obj";

        if (!Directory.Exists(objDir))
        {
            Console.WriteLine("No 'obj' directory found.");
            return;
        }

        var configDirs = Directory.GetDirectories(objDir);
        if (configDirs.Length == 0)
        {
            Console.WriteLine("No build configuration directories found inside 'obj'.");
            return;
        }

        string configDir = configDirs[0];

        var frameworkDirs = Directory.GetDirectories(configDir);
        if (frameworkDirs.Length == 0)
        {
            Console.WriteLine($"No framework directories found inside '{configDir}'.");
            return;
        }

        string frameworkDir = frameworkDirs[0];

        Console.WriteLine($"Using output directory: {frameworkDir}");

        var csFiles = Directory.GetFiles(frameworkDir, "*.cs", SearchOption.AllDirectories);

        // Filter: file name must contain only one dot and end with ".cs"
        var filteredFiles = csFiles.Where(f =>
        {
            var filename = Path.GetFileName(f);
            // Count number of dots in filename
            int dotCount = filename.Count(c => c == '.');
            return dotCount == 1 && filename.EndsWith(".cs", StringComparison.OrdinalIgnoreCase);
        });

        if (!filteredFiles.Any())
        {
            Console.WriteLine("No matching .cs files found in output directory.");
            return;
        }

        Console.WriteLine("Filtered C# files found:");

        foreach (var file in filteredFiles)
        {
            Console.WriteLine(Path.GetRelativePath(frameworkDir, file));
        }
    }
}
