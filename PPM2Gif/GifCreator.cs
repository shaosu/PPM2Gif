using ImageMagick;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Gif;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;

namespace PPM2Gif;

internal class GifCreator
{

    public void CreateGif(int count, string outputGifPath, string ext, string tempDir = "")
    {
        List<string> ppmImagePaths = new List<string>();
        for (int i = 0; i < count; i++)
        {
            string fileName = Path.Combine(tempDir, $"output-{i:d4}.{ext}");
            ppmImagePaths.Add(fileName);
        }

        using (MagickImageCollection collection = new MagickImageCollection())
        {
            foreach (string imagePath in ppmImagePaths)
            {
                // 读取PPM图片
                MagickImage image = new MagickImage(imagePath);

                // （可选）统一调整图片尺寸，例如调整为256x256
                //image.Resize(256, 256);

                // 设置帧延迟（例如，10/100秒，即0.1秒）
                image.AnimationDelay = 1;

                // 将图片添加到集合中作为一帧
                collection.Add(image);
            }

            // 设置GIF的循环次数（0为无限循环）
            if (collection.Count > 0)
            {
                collection[0].AnimationIterations = 0;
            }

            // 保存为GIF
            collection.Write(outputGifPath);
        }
    }

    public void CreateGif(List<Image<Rgba32>> Images, string outputGifPath)
    {
        var first = Images[0];
        // 1. 创建图像帧集合
        using (Image<Rgba32> gif = new Image<Rgba32>(first.Width, first.Height))
        {
            // 2. 添加多张图片作为帧
            foreach (var frame in Images)
            {
                // 添加帧到GIF，并设置帧延迟（毫秒）
                GifFrameMetadata frameMeta = frame.Frames.RootFrame.Metadata.GetGifMetadata();
                frameMeta.FrameDelay = 10; // 100毫秒，约10帧/秒
                gif.Frames.AddFrame(frame.Frames.RootFrame);
            }

            // 3. 设置GIF元数据（循环次数）
            GifMetadata gifMeta = gif.Metadata.GetGifMetadata();
            gifMeta.RepeatCount = 0; // 0表示无限循环

            // 4. 保存为GIF
            gif.Save("output.gif", new GifEncoder());
        }
    }

    public void CreateGif(List<Image<Rgb24>> Images, string outputGifPath)
    {
        var first = Images[0];
        // 1. 创建图像帧集合
        using (Image<Rgb24> gif = new Image<Rgb24>(first.Width, first.Height))
        {
            // 2. 添加多张图片作为帧
            foreach (var frame in Images)
            {
                // 添加帧到GIF，并设置帧延迟（毫秒）
                GifFrameMetadata frameMeta = frame.Frames.RootFrame.Metadata.GetGifMetadata();
                frameMeta.FrameDelay = 10; // 100毫秒，约10帧/秒
                gif.Frames.AddFrame(frame.Frames.RootFrame);
            }

            // 3. 设置GIF元数据（循环次数）
            GifMetadata gifMeta = gif.Metadata.GetGifMetadata();
            gifMeta.RepeatCount = 0; // 0表示无限循环

            // 4. 保存为GIF
            gif.Save("output.gif", new GifEncoder());
        }
    }

    public void CreateGifRgb24(int count, string outputGifPath, int W, int H)
    {
        List<string> pngImagePaths = new List<string>();
        for (int i = 0; i < count; i++)
        {
            string fileName = $"output-{i:d4}.png";
            pngImagePaths.Add(fileName);
        }

        // 1. 创建图像帧集合
        using (Image<Rgb24> gif = new Image<Rgb24>(W, H))
        {
            // 2. 添加多张图片作为帧
            foreach (var imagePath in pngImagePaths)
            {
                using (Image<Rgb24> frame = Image.Load<Rgb24>(imagePath))
                {
                    // 添加帧到GIF，并设置帧延迟（毫秒）
                    GifFrameMetadata frameMeta = frame.Frames.RootFrame.Metadata.GetGifMetadata();
                    frameMeta.FrameDelay = 10; // 100毫秒，约10帧/秒
                    gif.Frames.AddFrame(frame.Frames.RootFrame);
                }
            }

            // 3. 设置GIF元数据（循环次数）
            GifMetadata gifMeta = gif.Metadata.GetGifMetadata();
            gifMeta.RepeatCount = 0; // 0表示无限循环

            // 4. 保存为GIF
            gif.Save("output.gif", new GifEncoder());
        }
    }


    public void CreateGif(List<Image<HalfVector4>> Images, string outputGifPath)
    {
        var first = Images[0];
        // 1. 创建图像帧集合
        using (Image<HalfVector4> gif = new Image<HalfVector4>(first.Width, first.Height))
        {
            // 2. 添加多张图片作为帧
            foreach (var frame in Images)
            {
                // 添加帧到GIF，并设置帧延迟（毫秒）
                GifFrameMetadata frameMeta = frame.Frames.RootFrame.Metadata.GetGifMetadata();
                frameMeta.FrameDelay = 100; // 100毫秒，约10帧/秒
                gif.Frames.AddFrame(frame.Frames.RootFrame);
            }

            // 3. 设置GIF元数据（循环次数）
            GifMetadata gifMeta = gif.Metadata.GetGifMetadata();
            gifMeta.RepeatCount = 0; // 0表示无限循环

            // 4. 保存为GIF
            gif.Save("output.gif", new GifEncoder());
        }
    }


}
