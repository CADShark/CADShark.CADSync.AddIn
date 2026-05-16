using System.IO;

namespace CADShark.CADSync;

public static class IconPaths
{
    private static readonly string BasePath =
        Path.GetDirectoryName(
            typeof(IconPaths).Assembly.Location)!;

    public static string Get(string fileName)
    {
        return Path.Combine(BasePath, "Icons", fileName);
    }
}