namespace PPM2Gif
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PPMCreator ppm = new PPMCreator();
            //ppm.CreatePPM();    
            GifCreator gif = new GifCreator();
            gif.CreateGif();
            Console.WriteLine("Hello, World!");
        }
    }
}
