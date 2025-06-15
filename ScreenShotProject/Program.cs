using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        string folderPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "images");
        Directory.CreateDirectory(folderPath);

        Console.WriteLine("Press Enter to take a screenshot. Press X to exit.");

        while (true)
        {
            var key = Console.ReadKey(true).Key;

            if (key == ConsoleKey.Enter)
            {
                try
                {
                    string fileName = $"screenshot_{Guid.NewGuid()}.jpg";
                    string filePath = Path.Combine(folderPath, fileName);

                    Bitmap screenshot = new Bitmap(Screen.PrimaryScreen.Bounds.Width, Screen.PrimaryScreen.Bounds.Height);
                    using (Graphics g = Graphics.FromImage(screenshot))
                    {
                        g.CopyFromScreen(0, 0, 0, 0, screenshot.Size);
                    }

                    screenshot.Save(filePath, ImageFormat.Jpeg);

                    Console.WriteLine($"Screenshot saved to: {filePath}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error taking screenshot: {ex.Message}");
                }
            }
            else if (key == ConsoleKey.X)
            {
                break;
            }
        }
    }
}