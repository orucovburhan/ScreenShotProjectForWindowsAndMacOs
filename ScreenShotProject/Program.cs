using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;

#if WINDOWS
using System.Windows.Forms;
#endif

class Program
{
    static string folderPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "images");

    static void Main()
    {
        Directory.CreateDirectory(folderPath);

        Console.WriteLine("Press Enter to take a screenshot. Press X to exit.");

        Console.WriteLine(GetFiles());
        while (true)
        {
            ConsoleKey key = Console.ReadKey(true).Key;

            if (key == ConsoleKey.Enter)
            {
                if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                    TakeScreenshotWindows();
                else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
                    TakeScreenshotMac();
                else
                    Console.WriteLine("Unsupported OS");
            }
            else if (key == ConsoleKey.X)
            {
                Console.WriteLine("Exiting...");
                break;
            }
        }

        Console.WriteLine("\nImage Files:");
        foreach (var file in GetFiles())
        {
            Console.WriteLine(file);
        }
    }

    //Windows
    static void TakeScreenshotWindows()
    {
#if WINDOWS
        try
        {
            string fileName = $"screenshot_{Guid.NewGuid()}.jpg";
            string filePath = Path.Combine(folderPath, fileName);

            Bitmap bmp = new Bitmap(Screen.PrimaryScreen.Bounds.Width, Screen.PrimaryScreen.Bounds.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.CopyFromScreen(0, 0, 0, 0, bmp.Size);
            }

            bmp.Save(filePath, ImageFormat.Jpeg);
            Console.WriteLine($"Saved: {filePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
#else
        Console.WriteLine("System.Windows.Forms not supported outside Windows.");
#endif
    }

    //macos
    static void TakeScreenshotMac()
    {
        try
        {
            string fileName = $"screenshot_{Guid.NewGuid()}.jpg";
            string filePath = Path.Combine(folderPath, fileName);

            Process.Start("screencapture", $"\"{filePath}\"");
            Console.WriteLine($"Saved: {filePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static string[] GetFiles()
    {
        if (Directory.Exists(folderPath))
        {
            return Directory.GetFiles(folderPath);
        }
        return Array.Empty<string>();
    }

}
