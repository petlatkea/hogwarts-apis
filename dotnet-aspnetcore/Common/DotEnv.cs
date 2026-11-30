namespace Hogwarts.Api.Common;

/// <summary>
/// Minimal .env loader. ASP.NET Core does not read .env files on its own, so this copies
/// KEY=VALUE pairs into process environment variables, where the default configuration
/// system picks them up.
///
/// Priority (highest first): real environment variables, ../.env (repo root), ./.env.
/// Paths are relative to the working directory, which is the project folder under `dotnet run`.
/// </summary>
public static class DotEnv
{
    public static void Load()
    {
        var workingDirectory = Directory.GetCurrentDirectory();

        // The repo-root file is loaded first: variables are only set if still unset,
        // so the first file to define a key wins.
        LoadFile(Path.Combine(workingDirectory, "..", ".env"));
        LoadFile(Path.Combine(workingDirectory, ".env"));
    }

    private static void LoadFile(string path)
    {
        if (!File.Exists(path))
        {
            return;
        }

        foreach (var rawLine in File.ReadLines(path))
        {
            var line = rawLine.Trim();
            if (line.Length == 0 || line.StartsWith('#'))
            {
                continue;
            }

            if (line.StartsWith("export "))
            {
                line = line["export ".Length..].TrimStart();
            }

            var separator = line.IndexOf('=');
            if (separator <= 0)
            {
                continue;
            }

            var key = line[..separator].Trim();
            var value = line[(separator + 1)..].Trim();

            if (value.Length >= 2 &&
                ((value[0] == '"' && value[^1] == '"') || (value[0] == '\'' && value[^1] == '\'')))
            {
                value = value[1..^1];
            }

            if (Environment.GetEnvironmentVariable(key) is null)
            {
                Environment.SetEnvironmentVariable(key, value);
            }
        }
    }
}
