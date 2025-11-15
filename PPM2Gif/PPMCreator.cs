using System;
using System.Collections.Generic;
using System.Text;

namespace PPM2Gif
{
    internal class PPMCreator
    {
        public void CreatePPM()
        {
            for (int i = 0; i < 60; i++)
            {
                string fileName = $"output-{i:d2}.ppm";
                FileStream fs = new FileStream(fileName, FileMode.Create);
                int w = 16 * 60;
                int h = 9 * 60;
                fs.Write(ASCIIEncoding.ASCII.GetBytes("P6\n"));
                string cmnt = $"{w} {h}\n";
                fs.Write(ASCIIEncoding.ASCII.GetBytes(cmnt));
                fs.Write(ASCIIEncoding.ASCII.GetBytes("255\n"));
                for (int y = 0; y < h; ++y)
                {
                    for (int x = 0; x < w; ++x)
                    {
                        if (((x + i) / 60 + (y + i) / 60) % 2 > 0)
                        {
                            byte r = (byte)(0xFF);
                            byte g = (byte)(0);
                            byte b = (byte)(0);
                            byte[] rgb = new byte[] { r, g, b };
                            fs.Write(rgb);
                        }
                        else
                        {
                            byte[] rgb = new byte[] { 0, 0, 0 };
                            fs.Write(rgb);
                        }
                    }
                }
                fs.Flush();
                fs.Close();
            }
        }
    }
}
