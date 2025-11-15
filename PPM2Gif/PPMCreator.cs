using System;
using System.Collections.Generic;
using System.Numerics;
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
                        GLSL_XorDev(fs, x, y, i);
                        //GLSL_XorDevMy(fs, x, y, i);
                    }
                }
                fs.Flush();
                fs.Close();
            }

        }


        void GLSL_XorDevMy(FileStream fs, int x, int y, int ii)
        {
            //Vector2 p = (FC.xy * 2.- r) / r.y;
            //Vector2 l = p * (1.- (l += abs(.7 - dot(p, p)))) / .2;
            //Vector2 v = p * (1.- (l += abs(.7 - dot(p, p)))) / .2; 
            //for (float i; i++ < 8.0; o += (sin(v.xyyx) + 1.) * abs(v.x - v.y) * .2) 
            //    v += cos(v.yx * i + vec2(0, i) + t) / i + .7; 
            //o = tanh(exp(p.y * vec4(1, -1, -2, 0)) * exp(-4.* l.x) / o);

            //Vector2 r = new Vector2(16 * 60, 9 * 60);
            //Vector2 FC = new Vector2(x, y);
            //float t = ii / 60f;

        }
        void GLSL_XorDev(FileStream fs, int x, int y, int ii)
        {
            Vector2 r = new Vector2(16 * 60, 9 * 60);
            Vector2 FC = new Vector2(x, y);
            float t = ii / 60f;
            // ... 假设变量 r (分辨率) 和 t (时间) 已定义
            Vector2 fragCoord = new Vector2(x, y); // 当前像素坐标
            float aspectRatio = r.X / r.Y;

            // 1. 坐标变换：将像素坐标归一化到一个基于屏幕高度的坐标系
            Vector2 p = (fragCoord * 2.0f - r) / r.Y;

            float l = 0.0f;
            // 计算到中心点的距离的某种函数，这里用绝对值操作
            l += MathF.Abs(0.7f - Vector2.Dot(p, p));

            // 2. 初始化变量 v 和输出颜色 o
            Vector2 v = p * (1.0f - l) / 0.2f;
            Vector4 o = Vector4.Zero; // 初始化输出颜色为0

            // 3. 循环迭代 (模拟GLSL中的for循环)
            // 注意：GLSL循环条件 i++<8. 意味着 i 从0开始到小于8，但C#中通常从0开始计数
            for (int i = 0; i < 8; i++)
            {
                float i_float = i + 1; // 因为原GLSL代码中 i 从1开始到8

                // v += cos(v.yx * i_float + new Vector2(0, i_float) + t) / i_float + 0.7f;
                // 注意：v.yx 相当于交换 v 的 x 和 y 分量
                Vector2 cosArg = new Vector2(v.Y, v.X) * i_float + new Vector2(0, i_float) + new Vector2(t, t);
                Vector2 cosVal = new Vector2(MathF.Cos(cosArg.X), MathF.Cos(cosArg.Y));
                v += cosVal / i_float + new Vector2(0.7f);

                // o += (sin(v.xyyx) + 1) * abs(v.x - v.y) * 0.2f;
                // v.xyyx 相当于 new Vector4(v.X, v.Y, v.Y, v.X)
                Vector4 sinVal = new Vector4(
                    MathF.Sin(v.X),  // v.x
                    MathF.Sin(v.Y),  // v.y
                    MathF.Sin(v.Y),  // v.y (再次)
                    MathF.Sin(v.X)   // v.x (再次)
                );
                Vector4 sinPart = sinVal + new Vector4(1.0f); // (sin(v.xyyx) + 1)
                float absDiff = MathF.Abs(v.X - v.Y); // abs(v.x - v.y)
                o += sinPart * absDiff * 0.2f;
            }

            // 4. 后处理：应用 tanh 和 exp 等函数
            // o = tanh(exp(p.y * vec4(1,-1,-2,0)) * exp(-4.*l) / o);
            // 注意：这里需要逐分量计算
            Vector4 expPart1 = new Vector4(
                MathF.Exp(p.Y * 1.0f),
                MathF.Exp(p.Y * -1.0f),
                MathF.Exp(p.Y * -2.0f),
                MathF.Exp(p.Y * 0.0f) // e^0 = 1
            );
            float expPart2 = MathF.Exp(-4.0f * l);
            Vector4 finalPreTanh = expPart1 * expPart2 / o; // 注意除法是逐分量的

            // 对 finalPreTanh 的每个分量应用 Tanh
            o = new Vector4(
                MathF.Tanh(finalPreTanh.X),
                MathF.Tanh(finalPreTanh.Y),
                MathF.Tanh(finalPreTanh.Z),
                MathF.Tanh(finalPreTanh.W)
            );

            // 此时 o 包含了最终的 RGBA 颜色值，通常需要将其分量限制在 [0,1] 范围内以供显示。
            // 例如，可以将其写入一个颜色缓冲区或纹理。
            byte[] rgb = new byte[] { (byte)(o.X * 255), (byte)(o.Y * 255), (byte)(o.Z * 255) };
            fs.Write(rgb);
        }


        void GLSL_QG(FileStream fs, int x, int y, int i)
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
}
