using System;
using System.Collections.Concurrent;
using System.IO;

namespace ByteBite_Express.MySQLstatements
{
    public static class SqlLoader
    {
        private static readonly ConcurrentDictionary<string, string> Cache = new();

        public static string Load(string relativeSqlPath)
        {
            if (string.IsNullOrWhiteSpace(relativeSqlPath))
            {
                throw new ArgumentException("SQL file path cannot be empty.", nameof(relativeSqlPath));
            }

            return Cache.GetOrAdd(relativeSqlPath, path =>
            {
                string cleaned = path.TrimStart('/', '\\')
                    .Replace('/', Path.DirectorySeparatorChar)
                    .Replace('\\', Path.DirectorySeparatorChar);

                // 1. Check output folder under Backend\MySQLstatements
                string outputPath = Path.Combine(
                    AppContext.BaseDirectory,
                    "Backend",
                    "MySQLstatements",
                    cleaned);

                if (File.Exists(outputPath))
                {
                    return File.ReadAllText(outputPath);
                }

                // 2. Fallback to project source folder (walks up from bin\Debug\net10.0-windows\)
                DirectoryInfo? dir = new DirectoryInfo(AppContext.BaseDirectory);
                while (dir != null)
                {
                    string candidate = Path.Combine(dir.FullName, "Backend", "MySQLstatements", cleaned);
                    if (File.Exists(candidate))
                    {
                        return File.ReadAllText(candidate);
                    }
                    dir = dir.Parent;
                }

                throw new FileNotFoundException(
                    $"SQL file not found. Checked output path: {outputPath}",
                    outputPath);
            });
        }
    }
}