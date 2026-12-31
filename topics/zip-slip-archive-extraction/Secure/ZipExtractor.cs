using System.IO.Compression;

namespace AppSecSample;

public static class ZipExtractor
{
    public static void ExtractToDirectory(Stream zipStream, string destinationDirectory)
    {
        ArgumentNullException.ThrowIfNull(zipStream);
        ArgumentException.ThrowIfNullOrWhiteSpace(destinationDirectory);

        string rootPath = Path.GetFullPath(destinationDirectory);
        string rootWithSeparator = Path.EndsInDirectorySeparator(rootPath)
            ? rootPath
            : rootPath + Path.DirectorySeparatorChar;

        using ZipArchive archive = new(zipStream, ZipArchiveMode.Read, leaveOpen: true);

        // Pass 1: validate every entry before anything touches the disk.
        var targets = new List<(ZipArchiveEntry Entry, string Target)>(archive.Entries.Count);
        foreach (ZipArchiveEntry entry in archive.Entries)
        {
            string candidate = Path.GetFullPath(Path.Combine(rootPath, entry.FullName));

            if (!candidate.StartsWith(rootWithSeparator, StringComparison.Ordinal) &&
                !string.Equals(candidate, rootPath, StringComparison.Ordinal))
            {
                throw new InvalidDataException(
                    "Archive entry resolves outside the extraction root directory.");
            }

            targets.Add((entry, candidate));
        }

        Directory.CreateDirectory(rootPath);

        // Pass 2: extract only after the whole archive passed validation.
        foreach ((ZipArchiveEntry entry, string target) in targets)
        {
            if (string.IsNullOrEmpty(entry.Name))
            {
                Directory.CreateDirectory(target);
                continue;
            }

            string? directory = Path.GetDirectoryName(target);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            entry.ExtractToFile(target, overwrite: true);
        }
    }
}
