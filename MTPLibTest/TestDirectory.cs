using System.IO;

namespace MTPLibTest
{
    public static class TestDirectory
    {
        public static string InitializeDirectory(string directoryPath)
        {
            if (Directory.Exists(directoryPath))
                Directory.Delete(directoryPath, true);

            Directory.CreateDirectory(directoryPath);
            return directoryPath;
        }
    }
}
