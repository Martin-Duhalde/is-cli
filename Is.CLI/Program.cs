using System;
using System.IO;
using System.Linq;

namespace Is
{
    internal static class Program
    {
        static int Main(string[] args)
        {
            if (args.Length == 0)
            {
                PrintHelp();
                return 0;
            }

            var command = args[0].ToLowerInvariant();
            var commandArgs = args.Skip(1).ToArray();

            return command switch
            {
                "tree" => RunTree(commandArgs),
                "help" => RunHelp(commandArgs),
                _ => UnknownCommand(command)
            };
        }

        static void PrintHelp()
        {
            Console.WriteLine("is - internal tools CLI");
            Console.WriteLine();
            Console.WriteLine("Usage:");
            Console.WriteLine("  is <command> [options]");
            Console.WriteLine();
            Console.WriteLine("Commands:");
            Console.WriteLine("  tree   Print a simplified repo tree (csproj, sln, cs)");
            Console.WriteLine("  help   Show help");
        }

        static int RunHelp(string[] args)
        {
            PrintHelp();
            return 0;
        }

        static int UnknownCommand(string command)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Unknown command: {command}");
            Console.ResetColor();
            PrintHelp();
            return 1;
        }

        static int RunTree(string[] args)
        {
            var root = args.Length > 0 ? args[0] : Directory.GetCurrentDirectory();

            if (!Directory.Exists(root))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Directory not found: {root}");
                Console.ResetColor();
                return 1;
            }

            Console.WriteLine($"Repo tree for: {root}");
            Console.WriteLine();

            PrintDirectory(root, "", isLast: true);
            return 0;
        }

        // ---- Lógica del "tree" simplificado ----

        static readonly string[] ExcludedDirs =
        {
            ".git", "bin", "obj", ".vs", "node_modules", "packages"
        };

        static readonly string[] HighlightExtensions =
        {
            ".sln", ".csproj"
        };

        static void PrintDirectory(string path, string indent, bool isLast)
        {
            var dirName = Path.GetFileName(path.TrimEnd(Path.DirectorySeparatorChar));
            if (string.IsNullOrEmpty(dirName))
                dirName = path;

            // La raíz no la dibujo como rama, solo las hijas
            if (!string.IsNullOrEmpty(indent))
            {
                Console.Write(indent);
                Console.Write(isLast ? "└─ " : "├─ ");
                Console.WriteLine(dirName);
                indent += isLast ? "   " : "│  ";
            }

            var subDirs = Directory.EnumerateDirectories(path)
                .Where(d => !ExcludedDirs.Contains(Path.GetFileName(d), StringComparer.OrdinalIgnoreCase))
                .OrderBy(d => d)
                .ToList();

            var files = Directory.EnumerateFiles(path)
                .Where(f =>
                {
                    var ext = Path.GetExtension(f);
                    return HighlightExtensions.Contains(ext, StringComparer.OrdinalIgnoreCase)
                           || ext.Equals(".cs", StringComparison.OrdinalIgnoreCase);
                })
                .OrderBy(f => f)
                .ToList();

            // Archivos primero
            for (int i = 0; i < files.Count; i++)
            {
                var file = files[i];
                var fileName = Path.GetFileName(file);
                var isLastFile = (i == files.Count - 1) && subDirs.Count == 0;

                Console.Write(indent);
                Console.Write(isLastFile ? "└─ " : "├─ ");
                Console.WriteLine(fileName);
            }

            // Luego directorios
            for (int i = 0; i < subDirs.Count; i++)
            {
                var sub = subDirs[i];
                var last = (i == subDirs.Count - 1);
                PrintDirectory(sub, indent, last);
            }
        }
    }
}
