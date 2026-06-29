using System.IO;

namespace SHARP
{
    internal sealed class Filemanager
    {
        public static void CopyDirectory(string sourceDir, string targetDir)
        {
            if (!Directory.Exists(sourceDir))
            {
                throw new DirectoryNotFoundException(sourceDir);
            }
            if (!Directory.Exists(targetDir))
            {
                Directory.CreateDirectory(targetDir);
            }
            foreach (string dirPath in Directory.EnumerateDirectories(sourceDir))
            {
                string newDirPath = Path.Combine(targetDir, Path.GetFileName(dirPath));
                CopyDirectory(dirPath, newDirPath);
            }
            foreach (string filePath in Directory.EnumerateFiles(sourceDir))
            {
                string newFilePath = Path.Combine(targetDir, Path.GetFileName(filePath));
                File.Copy(filePath, newFilePath, true);
            }
        }
    }
}
