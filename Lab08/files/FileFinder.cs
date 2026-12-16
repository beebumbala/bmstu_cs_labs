using System.IO.Compression;

namespace Lab08.files;

public class FileFinder
{
    public IEnumerable<string> Find(string path, string name)
    {
        if (!Directory.Exists(path))
            throw new Exception("directory not found");

        EnumerationOptions options = new EnumerationOptions
        {
            RecurseSubdirectories = true,
            IgnoreInaccessible = true,
            AttributesToSkip = FileAttributes.ReparsePoint
        };

        foreach (string file in Directory.EnumerateFiles(path, "*", options))
            if (string.Equals(Path.GetFileName(file), name, StringComparison.OrdinalIgnoreCase))
                yield return file;
    }

    public void Show(string path)
    {
        using FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read);
        using StreamReader reader = new StreamReader(stream);
        Console.WriteLine(reader.ReadToEnd());
    }

    public string Compress(string path)
    {
        string archive = path + ".gz";
        using FileStream source = new FileStream(path, FileMode.Open, FileAccess.Read);
        using FileStream target = new FileStream(archive, FileMode.Create, FileAccess.Write);
        using GZipStream zip = new GZipStream(target, CompressionMode.Compress);
        source.CopyTo(zip);
        return archive;
    }
}
