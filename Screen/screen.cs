using System.Drawing;
using System.Drawing.Imaging;
using System.Threading.Tasks;
namespace SHARP{
    class Screenchik
    {
        public static async Task GetScreen(string SDir)
        {
            int width = System.Windows.Forms.Screen.PrimaryScreen.Bounds.Width;
            int height = System.Windows.Forms.Screen.PrimaryScreen.Bounds.Height;
            Bitmap bitmap = new Bitmap(width, height);
            Graphics.FromImage(bitmap).CopyFromScreen(0, 0, 0, 0, bitmap.Size);
            bitmap.Save(SDir + $"\\$creen.jpeg", ImageFormat.Jpeg);
        }
    }
}
