namespace PPM2Gif;

internal class Options
{
    public int Frames = 60;
    public int Width = 512;
    public int Height = 512;
    public int Framerate = 25;
    public string OutputGif = "output.gif";
    public string OutputMp4 = "output.mp4";
    public HashSet<string> Formats = new(StringComparer.OrdinalIgnoreCase) { "gif" };
    public bool FormatExplicit = false;
    public bool PrintHelp = false;

    public static Options ParseArgs(string[] args)
    {
        Options opt = new Options();
        List<string> positional = new List<string>();

        for (int i = 0; i < args.Length; i++)
        {
            string a = args[i];
            string Next()
            {
                return (i + 1 < args.Length) ? args[++i] : string.Empty;
            }

            switch (a)
            {
                case "-o":
                case "--output":
                    opt.OutputGif = Next();
                    break;
                case "-f":
                case "--frames":
                    if (int.TryParse(Next(), out int f)) opt.Frames = f;
                    break;
                case "-w":
                case "--width":
                    if (int.TryParse(Next(), out int w)) opt.Width = w;
                    break;
                case "-h":
                case "--height":
                    if (int.TryParse(Next(), out int hh)) opt.Height = hh;
                    break;
                case "-r":
                case "--framerate":
                    if (int.TryParse(Next(), out int r)) opt.Framerate = r;
                    break;
                case "--mp4-path":
                    opt.OutputMp4 = Next();
                    break;
                case "--gif":
                    opt.Formats.Add("gif");
                    opt.FormatExplicit = true;
                    break;
                case "--mp4":
                    opt.Formats.Add("mp4");
                    opt.FormatExplicit = true;
                    break;
                case "--format":
                    {
                        string fmt = Next();
                        opt.Formats.Clear();
                        foreach (var s in fmt.Split(',', StringSplitOptions.RemoveEmptyEntries))
                            opt.Formats.Add(s.Trim());
                        opt.FormatExplicit = true;
                        break;
                    }
                case "--help":
                case "-?":
                    opt.PrintHelp = true;
                    break;
                default:
                    positional.Add(a);
                    break;
            }
        }

        // 位置参数向后兼容: output [frames] [W H]
        if (positional.Count > 0) opt.OutputGif = positional[0];
        if (positional.Count > 1 && int.TryParse(positional[1], out int pf)) opt.Frames = pf;
        if (positional.Count > 2 && int.TryParse(positional[2], out int pw)) opt.Width = pw;
        if (positional.Count > 3 && int.TryParse(positional[3], out int ph)) opt.Height = ph;

        // 未显式指定格式时，根据主输出路径扩展名自动推断
        if (!opt.FormatExplicit)
        {
            if (opt.OutputGif.EndsWith(".mp4", StringComparison.OrdinalIgnoreCase))
            {
                opt.OutputMp4 = opt.OutputGif;
                opt.Formats.Clear();
                opt.Formats.Add("mp4");
            }
            else if (opt.OutputGif.EndsWith(".gif", StringComparison.OrdinalIgnoreCase))
            {
                opt.Formats.Clear();
                opt.Formats.Add("gif");
            }
        }

        return opt;
    }

    public static void ShowHelp()
    {
        Console.WriteLine("PPM2Gif - 由程序化帧生成动画 GIF / MP4");
        Console.WriteLine();
        Console.WriteLine("用法: PPM2Gif [options]");
        Console.WriteLine();
        Console.WriteLine("选项:");
        Console.WriteLine("  -o, --output <path>    主输出路径 (默认: output.gif，.mp4 自动切换为 MP4)");
        Console.WriteLine("      --mp4-path <path>  MP4 输出路径 (默认: output.mp4)");
        Console.WriteLine("  -f, --frames <n>       帧数 (默认: 60,  范围: 10-1024)");
        Console.WriteLine("  -w, --width <n>        宽度 (默认: 512,  范围: 128-4096)");
        Console.WriteLine("  -h, --height <n>       高度 (默认: 512,  范围: 128-4096)");
        Console.WriteLine("  -r, --framerate <n>    MP4 帧率 (默认: 25)");
        Console.WriteLine("      --format <a,b>     输出格式: gif / mp4 / gif,mp4");
        Console.WriteLine("      --gif              输出 GIF");
        Console.WriteLine("      --mp4              输出 MP4");
        Console.WriteLine("      --help, -?         显示帮助");
        Console.WriteLine();
        Console.WriteLine("示例:");
        Console.WriteLine("  PPM2Gif -o anim.gif -f 60");
        Console.WriteLine("  PPM2Gif --format gif,mp4 -f 100 -w 640 -h 360");
        Console.WriteLine("  PPM2Gif --mp4 --mp4-path video.mp4 -r 30");
        Console.WriteLine("  PPM2Gif output.mp4 120 640 360   (位置参数，自动识别 mp4)");
        Console.WriteLine();
        Console.WriteLine("路径说明:");
        Console.WriteLine("  临时 PNG 帧 -> <程序目录>/Temp/");
        Console.WriteLine("  最终输出    -> <程序目录>/Output/  (指定绝对路径时按原路径)");
    }
}
