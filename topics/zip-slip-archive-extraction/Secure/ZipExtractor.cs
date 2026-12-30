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

        Directory.CreateDirectory(rootPath);

        using ZipArchive archive = new(zipStream, ZipArchiveMode.Read, leaveOpen: true);
        foreach (ZipArchiveEntry entry in archive.Entries)
        {
            string candidate = Path.GetFullPath(Path.Combine(rootPath, entry.FullName));

            if (!candidate.StartsWith(rootWithSeparator, StringComparison.Ordinal) &&
                !string.Equals(candidate, rootPath, StringComparison.Ordinal))
            {
                throw new InvalidDataException(
                    "Archive entry resolves outside the extraction root directory.");
            }

            if (string.IsNullOrEmpty(entry.Name))
            {
                Directory.CreateDirectory(candidate);
                continue;
            }

            string? directory = Path.GetDirectoryName(candidate);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            entry.ExtractToFile(candidate, overwrite: true);
        }
    }
}
