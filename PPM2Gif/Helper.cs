using System.Diagnostics;

namespace PPM2Gif;

internal static class Helper
{
    static readonly bool SupportsUnicodeMark = DetectUnicodeSupport();

    static bool DetectUnicodeSupport()
    {
        // 明确的现代终端环境：Windows Terminal / ConEmu / VSCode 集成终端
        string? wt = Environment.GetEnvironmentVariable("WT_SESSION");
        string? conemu = Environment.GetEnvironmentVariable("ConEmuPID");
        string? vscode = Environment.GetEnvironmentVariable("VSCODE_INJECTION");
        if (!string.IsNullOrEmpty(wt) || !string.IsNullOrEmpty(conemu) || !string.IsNullOrEmpty(vscode))
            return true;

        // 输出编码已是 UTF-8 且不是被重定向到文件
        if (Console.OutputEncoding.CodePage == 65001 &&
            !Console.IsOutputRedirected)
            return true;

        // 否则走 ASCII 兼容路径（老式 cmd / PowerShell 默认字体很可能把 ✓ 显示成 ?）
        return false;
    }

    public static string DoneMark => SupportsUnicodeMark ? "✓" : "[OK]";
    static readonly string[] SpinFramesDefault = { "|", "/", "-", "\\" };

    public static void WriteGreenLine(string text)
    {
        var prev = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(text);
        Console.ForegroundColor = prev;
    }

    public static void RunWithSpinner(string label, Action action, Func<string>? doneSuffix = null)
    {
        string[] frames = SpinFramesDefault;
        string done = DoneMark;
        var prevColor = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.Green;

        bool finished = false;
        int tick = 0;
        var sw = Stopwatch.StartNew();

        using (var cts = new CancellationTokenSource())
        {
            var spinner = Task.Run(async () =>
            {
                while (!cts.IsCancellationRequested)
                {
                    string c = frames[tick % frames.Length];
                    double sec = sw.Elapsed.TotalSeconds;
                    string status = finished
                        ? $"{done} {sec:0.0}s"
                        : $"{c} {sec:0.0}s";
                    Console.Write($"\r{label}  {status}");
                    if (!finished)
                    {
                        tick++;
                        try { await Task.Delay(80, cts.Token); }
                        catch (OperationCanceledException) { break; }
                    }
                    else break;
                }
            }, cts.Token);

            try
            {
                action();
                finished = true;
                try { spinner.Wait(200); } catch { }
                cts.Cancel();
                try { spinner.Wait(200); } catch { }
            }
            catch
            {
                cts.Cancel();
                try { spinner.Wait(200); } catch { }
                Console.WriteLine();
                Console.ForegroundColor = prevColor;
                throw;
            }
        }

        double totalSec = sw.Elapsed.TotalSeconds;
        string line = $"\r{label}  {done} {totalSec:0.0}s";
        string? suffix = doneSuffix?.Invoke();
        if (!string.IsNullOrEmpty(suffix))
            line += $"  {suffix}";
        int pad = Math.Max(0, 80 - line.Length);
        line += new string(' ', pad);
        Console.WriteLine(line);
        Console.ForegroundColor = prevColor;
    }

    public static void OutPutMP4(string mp4, int framerate, string ext, string tempDir = "")
    {
        string inputPattern = Path.Combine(tempDir, $"output-%04d.{ext}");
        ProcessStartInfo startInfo = new ProcessStartInfo
        {
            FileName = "ffmpeg",
            Arguments = $"-framerate {framerate} -i \"{inputPattern}\" -c:v libx264 -pix_fmt yuv420p -y \"{mp4}\"",
            UseShellExecute = false,
            CreateNoWindow = true
        };
        using (Process proc = Process.Start(startInfo)!)
        {
            proc.WaitForExit();
        }
    }

    public static string ResolveOutput(string path, string outputDir)
    {
        return Path.IsPathRooted(path) ? path : Path.Combine(outputDir, path);
    }
}
