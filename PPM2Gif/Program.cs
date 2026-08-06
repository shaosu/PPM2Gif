namespace PPM2Gif;

internal class Program
{
    static void Main(string[] args)
    {
        Options opt = Options.ParseArgs(args);
        if (opt.PrintHelp)
        {
            Options.ShowHelp();
            return;
        }

        int frameCount = Math.Clamp(opt.Frames, 10, 1024);
        int W = Math.Clamp(opt.Width, 128, 4096);
        int H = Math.Clamp(opt.Height, 128, 4096);

        string baseDir = AppContext.BaseDirectory;
        string tempDir = Path.Combine(baseDir, "Temp");
        string outputDir = Path.Combine(baseDir, "Output");
        Directory.CreateDirectory(tempDir);
        Directory.CreateDirectory(outputDir);

        // 清理上次运行的临时帧，避免残留旧帧（尺寸/数量变化）混入输出
        foreach (var f in Directory.EnumerateFiles(tempDir))
            File.Delete(f);

        Taiji4DCreator ppm = new Taiji4DCreator(W, H, frameCount);
        ppm.TempDir = tempDir;
        GifCreator gif = new GifCreator();

        int pngCount = 0;
        Helper.RunWithSpinner($"生成 PNG 帧 ({frameCount}张 {W}x{H})", () =>
        {
            var imgs = ppm.CreatePng(true);
            pngCount = imgs.Count;
        },
        doneSuffix: () => $"OK:{pngCount}  Temp:{tempDir}");

        bool makeGif = opt.Formats.Contains("gif");
        bool makeMp4 = opt.Formats.Contains("mp4");

        if (makeGif)
        {
            string gifPath = Helper.ResolveOutput(opt.OutputGif, outputDir);
            Helper.RunWithSpinner($"合成 GIF  -> {Path.GetFileName(gifPath)}",
                () => gif.CreateGif(frameCount, gifPath, "png", tempDir),
                doneSuffix: () => $"{gifPath}");
        }

        if (makeMp4)
        {
            string mp4Path = Helper.ResolveOutput(opt.OutputMp4, outputDir);
            Helper.RunWithSpinner($"合成 MP4  -> {Path.GetFileName(mp4Path)} ({opt.Framerate}fps)",
                () => Helper.OutPutMP4(mp4Path, opt.Framerate, "png", tempDir),
                doneSuffix: () => $"{mp4Path}");
        }

        Helper.WriteGreenLine($"\n全部完成! {Helper.DoneMark}");
    }
}
