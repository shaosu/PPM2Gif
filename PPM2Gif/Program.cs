using System.Diagnostics;

namespace PPM2Gif
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string outputGifPath = "output.gif";
            int frameCount = 120;
            int W = 512;
            int H = 256;
            if (args.Length > 0) outputGifPath = args[0];
            if (args.Length > 1) int.TryParse(args[1], out frameCount);
            if (args.Length > 3)
            {
                int.TryParse(args[2], out W);
                int.TryParse(args[3], out H);
            }
            frameCount = Math.Clamp(frameCount, 10, 1024);
            W = Math.Clamp(W, 128, 4096);
            H = Math.Clamp(H, 128, 4096);

            PPMCreator ppm = new PPMCreator(W, H, frameCount);
            GifCreator gif = new GifCreator();

            //ppm.CreatePPM();
            //Console.WriteLine($"PPM Output OK:{frameCount} W:{W} H:{H}");
            var imgs = ppm.CreatePng(true);
            Console.WriteLine($"Png Output OK:{imgs.Count} W:{W} H:{H}");

            //gif.CreateGifRgb24(10, outputGifPath, W, H);
            //gif.CreateGif(frameCount, outputGifPath, "png");
            // ffmpeg -framerate 25 -i output-%04d.png -c:v libx264 -pix_fmt yuv420p -y output.mp4
            OutPutMP4("output003.mp4");
            Console.WriteLine($"Output:{outputGifPath}");
            Console.WriteLine("Done!");
        }

        public static void OutPutMP4(string mp4)
        {
            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = "ffmpeg",
                Arguments = $"-framerate 25 -i output-%04d.png -c:v libx264 -pix_fmt yuv420p -y {mp4}",
                UseShellExecute = false,
                CreateNoWindow = true
            };
            using (Process proc = Process.Start(startInfo))
            {
                proc.WaitForExit();
            }
        }

    }
}
