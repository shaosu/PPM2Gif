namespace PPM2Gif
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string outputGifPath = "output.gif";
            if (args.Length > 0) outputGifPath = args[0];
            int frameCount = 60;
            PPMCreator ppm = new PPMCreator(512, 512, frameCount);
            GifCreator gif = new GifCreator();
            ppm.CreatePPM();
            Console.WriteLine($"PPM Output OK:{frameCount}");
            gif.CreateGif(frameCount, outputGifPath);
            Console.WriteLine($"Output:{outputGifPath}");
            Console.WriteLine("Done!");
        }
    }
}
