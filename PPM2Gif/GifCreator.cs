using ImageMagick;

namespace PPM2Gif;

internal class GifCreator
{

    public void CreateGif()
    {
        List<string> ppmImagePaths = new List<string>();
        for (int i = 0; i < 60; i++)
        {
            string fileName = $"output-{i:d2}.ppm";
            ppmImagePaths.Add(fileName);
        }


        // 设置输出GIF路径
        string outputGifPath = "output.gif";
        using (MagickImageCollection collection = new MagickImageCollection())
        {
            foreach (string imagePath in ppmImagePaths)
            {
                // 读取PPM图片
                MagickImage image = new MagickImage(imagePath);

                // （可选）统一调整图片尺寸，例如调整为256x256
                //image.Resize(256, 256);

                // 设置帧延迟（例如，10/100秒，即0.1秒）
                image.AnimationDelay = 10;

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
}
