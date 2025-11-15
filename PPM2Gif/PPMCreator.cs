using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Advanced;
using SixLabors.ImageSharp.ColorSpaces;
using SixLabors.ImageSharp.PixelFormats;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace PPM2Gif
{
    internal class PPMCreator
    {
        public int W;
        public int H;
        public int Count;
        public PPMCreator(int w, int h, int count)
        {
            W = w;
            H = h;
            Count = count;
        }


        public void CreatePPM()
        {
            for (int i = 0; i < Count; i++)
            {
                string fileName = $"output-{i:d4}.ppm";
                FileStream fs = new FileStream(fileName, FileMode.Create);
                int w = W;
                int h = H;
                fs.Write(ASCIIEncoding.ASCII.GetBytes("P6\n"));
                fs.Write(ASCIIEncoding.ASCII.GetBytes($"{w} {h}\n"));
                fs.Write(ASCIIEncoding.ASCII.GetBytes("255\n"));
                for (int y = 0; y < h; y++)
                {
                    for (int x = 0; x < w; x++)
                    {
                        //GLSL_XorDev(fs, x, y, i);
                        GLSL_My(fs, x, y, i);
                    }
                }
                fs.Flush();
                fs.Close();
            }
        }

        public List<Image<HalfVector4>> CreatePngV4()
        {
            List<Image<HalfVector4>> Images = new List<Image<HalfVector4>>();
            for (int i = 0; i < Count; i++)
            {
                Image<HalfVector4> image = new Image<HalfVector4>(W, H);
                int w = W;
                int h = H;
                for (int y = 0; y < h; y++)
                {
                    List<byte> list = new List<byte>();
                    for (int x = 0; x < w; x++)
                    {
                        HalfVector4 rgba = GLSL_MyPngV4(x, y, i);
                        image[x, y] = rgba;
                    }
                }
                Images.Add(image);
            }
            return Images;
        }

        public List<Image<Rgb24>> CreatePng(bool output)
        {
            List<Image<Rgb24>> Images = new List<Image<Rgb24>>();
            for (int i = 0; i < Count; i++)
            {
                Image<Rgb24> image = new Image<Rgb24>(W, H);
                int w = W;
                int h = H;
                for (int y = 0; y < h; y++)
                {
                    List<byte> list = new List<byte>();
                    for (int x = 0; x < w; x++)
                    {
                        Rgb24 rgba = ToRgb24(GLSL_MyPng(x, y, i));
                        image[x, y] = rgba;
                    }
                }
                Images.Add(image);
                if (output)
                {
                    string fileName = $"output-{i:d4}.png";
                    image.SaveAsPng(fileName);
                }
            }
            return Images;
        }

        public struct vec4
        {
            public static vec4 zero = new vec4(0, 0, 0, 0);
            public float x;
            public float y;
            public float z;
            public float w;

            public vec4(float x, float y, float z, float w)
            {
                this.x = x;
                this.y = y;
                this.z = z;
                this.w = w;
            }
            public vec4(int x, int y, int z, int w)
            {
                this.x = x;
                this.y = y;
                this.z = z;
                this.w = w;
            }
            public vec4(double x, double y, double z, double w)
            {
                this.x = (float)x;
                this.y = (float)y;
                this.z = (float)z;
                this.w = (float)w;
            }

            public byte[] rgb()
            {
                return new byte[] { (byte)(x * 255), (byte)(y * 255), (byte)(z * 255) };
            }

            public byte[] rgba()
            {
                return new byte[] { (byte)(x * 255), (byte)(y * 255), (byte)(z * 255), (byte)(w * 255) };
            }

            public HalfVector4 rgbaVector4()
            {
                return new HalfVector4(x, y, z, w);
            }


            public static vec4 operator *(vec4 a, float b)
            {
                return new vec4(a.x * b, a.y * b, a.z * b, a.w * b);
            }
            public static vec4 operator *(float a, vec4 b)
            {
                return b * a;
            }

            public static vec4 operator *(vec4 a, vec4 b)
            {
                return new vec4(a.x * b.x, a.y * b.y, a.z * b.z, a.w * b.w);
            }
            public static vec4 operator /(vec4 a, float b)
            {
                return new vec4(a.x / b, a.y / b, a.z / b, a.w / b);
            }
            public static vec4 operator /(vec4 a, vec4 b)
            {
                return new vec4(a.x / b.x, a.y / b.y, a.z / b.z, a.w / b.w);
            }

            public static vec4 operator +(vec4 a, vec4 b)
            {
                return new vec4(a.x + b.x, a.y + b.y, a.z + b.z, a.w + b.w);
            }
            public static vec4 operator +(vec4 a, float b)
            {
                return new vec4(a.x + b, a.y + b, a.z + b, a.w + b);
            }
            public static vec4 operator -(float a, vec4 b)
            {
                return new vec4(a - b.x, a - b.y, a - b.z, a - b.w);
            }


        }

        public static float dot(vec2 a, vec2 b)
        {
            return a.x * b.x + a.y * b.y;
        }
        public static vec2 cos(vec2 a)
        {
            return new vec2(MathF.Cos(a.x), MathF.Cos(a.y));
        }
        public static vec2 sin(vec2 a)
        {
            return new vec2(MathF.Sin(a.x), MathF.Sin(a.y));
        }
        public static vec2 abs(vec2 a)
        {
            return new vec2(MathF.Abs(a.x), MathF.Abs(a.y));
        }
        public static float abs(float a)
        {
            return MathF.Abs(a);
        }
        public static vec4 cos(vec4 a)
        {
            return new vec4(MathF.Cos(a.x), MathF.Cos(a.y), MathF.Cos(a.z), MathF.Cos(a.w));
        }
        public static vec4 sin(vec4 a)
        {
            return new vec4(MathF.Sin(a.x), MathF.Sin(a.y), MathF.Cos(a.z), MathF.Cos(a.w));
        }
        public static vec4 abs(vec4 a)
        {
            return new vec4(MathF.Abs(a.x), MathF.Abs(a.y), MathF.Abs(a.z), MathF.Abs(a.w));
        }
        public static vec4 exp(vec4 a)
        {
            return new vec4(MathF.Exp(a.x), MathF.Exp(a.y), MathF.Exp(a.z), MathF.Exp(a.w));
        }
        public static float exp(float a)
        {
            return MathF.Exp(a);
        }
        public static float exp(double a)
        {
            return MathF.Exp((float)a);
        }
        public static vec4 tanh(vec4 a)
        {
            return new vec4(MathF.Tanh(a.x), MathF.Tanh(a.y), MathF.Tanh(a.z), MathF.Tanh(a.w));
        }


        public static Rgba32 ToRgba32(byte[] rgba)
        {
            return new Rgba32() { R = rgba[0], G = rgba[1], B = rgba[2], A = 255 };
        }
        public static Rgb24 ToRgb24(byte[] rgba)
        {
            return new Rgb24() { R = rgba[0], G = rgba[1], B = rgba[2] };
        }

        public struct vec2
        {
            public static vec2 zero = new vec2(0, 0);

            public float x;
            public float y;

            public vec2 xy()
            {
                return new vec2(x, y);
            }
            public vec2 yx()
            {
                return new vec2(y, x);
            }

            public vec4 xyyx()
            {
                return new vec4(x, y, y, x);
            }


            public vec2(float x, float y)
            {
                this.x = x;
                this.y = y;
            }
            public vec2(int x, int y)
            {
                this.x = x;
                this.y = y;
            }

            public static vec2 operator +(vec2 a, vec2 b)
            {
                return new vec2(a.x + b.x, a.y + b.y);
            }

            public static vec2 operator +(vec2 a, float b)
            {
                return new vec2(a.x + b, a.y + b);
            }

            public static vec2 operator -(vec2 a, vec2 b)
            {
                return new vec2(a.x - b.x, a.y - b.y);
            }
            public static vec2 operator *(vec2 a, float b)
            {
                return new vec2(a.x * b, a.y * b);
            }
            public static vec2 operator *(vec2 a, vec2 b)
            {
                return new vec2(a.x * b.x, a.y * b.y);
            }
            public static vec2 operator /(vec2 a, float b)
            {
                return new vec2(a.x / b, a.y / b);
            }

            public static vec2 operator -(float a, vec2 b)
            {
                return new vec2(a - b.x, a - b.y);
            }


        }
        public virtual void GLSL_My(FileStream fs, int x, int y, int ii)
        {
            //vec2 p = (FC.xy * 2.- r) / r.y, l, v = p * (1.- (l += abs(.7 - dot(p, p)))) / .2;
            //for (float i; i++ < 8.; o += (sin(v.xyyx) + 1.) * abs(v.x - v.y) * .2)
            //  v += cos(v.yx * i + vec2(0, i) + t) / i + .7;
            //o = tanh(exp(p.y * vec4(1, -1, -2, 0)) * exp(-4.* l.x) / o);

            vec2 FC = new vec2(x, y);// 当前像素坐标
            vec2 r = new vec2(W, H); // w ,h
            float t = ii / 60F;
            vec4 o = vec4.zero;

            vec2 p = (FC.xy() * 2.0F - r) / r.y;
            vec2 l = vec2.zero;
            l += abs(0.7F - dot(p, p));
            vec2 v = p * (1.0F - l) / 0.2F;
            for (int i = 0; ++i < 8;)
            {
                v += cos(v.yx() * i + new vec2(0, i) + t) / i + 0.7F;
                o += (sin(v.xyyx()) + 1.0F) * abs(v.x - v.y) * 0.2F;
            }
            o = tanh(exp(p.y * new vec4(1, -1, -2, 0)) * exp(-4.0F * l.x) / o);
            byte[] rgb = o.rgb();
            fs.Write(rgb);
        }

        public virtual byte[] GLSL_MyPng(int x, int y, int ii)
        {
            //vec2 p = (FC.xy * 2.- r) / r.y, l, v = p * (1.- (l += abs(.7 - dot(p, p)))) / .2;
            //for (float i; i++ < 8.; o += (sin(v.xyyx) + 1.) * abs(v.x - v.y) * .2)
            //  v += cos(v.yx * i + vec2(0, i) + t) / i + .7;
            //o = tanh(exp(p.y * vec4(1, -1, -2, 0)) * exp(-4.* l.x) / o);

            vec2 FC = new vec2(x, y);// 当前像素坐标
            vec2 r = new vec2(W, H); // w ,h
            float t = ii / 60F;
            vec4 o = vec4.zero;

            vec2 p = (FC.xy() * 2.0F - r) / r.y;
            vec2 l = vec2.zero;
            l += abs(0.7F - dot(p, p));
            vec2 v = p * (1.0F - l) / 0.2F;
            for (int i = 0; ++i < 8;)
            {
                v += cos(v.yx() * i + new vec2(0, i) + t) / i + 0.7F;
                o += (sin(v.xyyx()) + 1.0F) * abs(v.x - v.y) * 0.2F;
            }
            o = tanh(exp(p.y * new vec4(1, -1, -2, 0)) * exp(-4.0F * l.x) / o);
            byte[] rgba = o.rgba();
            return rgba;
        }

        public virtual HalfVector4 GLSL_MyPngV4(int x, int y, int ii)
        {
            //vec2 p = (FC.xy * 2.- r) / r.y, l, v = p * (1.- (l += abs(.7 - dot(p, p)))) / .2;
            //for (float i; i++ < 8.; o += (sin(v.xyyx) + 1.) * abs(v.x - v.y) * .2)
            //  v += cos(v.yx * i + vec2(0, i) + t) / i + .7;
            //o = tanh(exp(p.y * vec4(1, -1, -2, 0)) * exp(-4.* l.x) / o);

            vec2 FC = new vec2(x, y);// 当前像素坐标
            vec2 r = new vec2(W, H); // w ,h
            float t = ii / 60F;
            vec4 o = vec4.zero;

            vec2 p = (FC.xy() * 2.0F - r) / r.y;
            vec2 l = vec2.zero;
            l += abs(0.7F - dot(p, p));
            vec2 v = p * (1.0F - l) / 0.2F;
            for (int i = 0; ++i < 8;)
            {
                v += cos(v.yx() * i + new vec2(0, i) + t) / i + 0.7F;
                o += (sin(v.xyyx()) + 1.0F) * abs(v.x - v.y) * 0.2F;
            }
            o = tanh(exp(p.y * new vec4(1, -1, -2, 0)) * exp(-4.0F * l.x) / o);
            return o.rgbaVector4();
        }

        void GLSL_MyXorDev(FileStream fs, int x, int y, int ii)
        {
            //vec2 p = (FC.xy * 2.- r) / r.y, l, v = p * (1.- (l += abs(.7 - dot(p, p)))) / .2;
            //for (float i; i++ < 8.; o += (sin(v.xyyx) + 1.) * abs(v.x - v.y) * .2)
            //  v += cos(v.yx * i + vec2(0, i) + t) / i + .7;
            //o = tanh(exp(p.y * vec4(1, -1, -2, 0)) * exp(-4.* l.x) / o);

            //Vector2 p = (FC.xy * 2.- r) / r.y;
            //Vector2 l ;
            //Vector2 v = p * (1.- (l += abs(.7 - dot(p, p)))) / .2; 
            //for (int i; i< 8;i++); 
            //{
            //   float i_float = i + 1; 
            //   v += cos(v.yx * i_float + vec2(0, i_float) + t) / i_float + .7;
            //   o += (sin(v.xyyx) + 1.) * abs(v.x - v.y) * .2) ;
            //}    
            //o = tanh(exp(p.y * vec4(1, -1, -2, 0)) * exp(-4.* l.x) / o);

            Vector2 r = new Vector2(W, H); // w ,h
            Vector2 FC = new Vector2(x, y);
            float t = (float)ii / Count;
            Vector2 p = (FC * 2.0F - r) / r.Y;
            Vector2 l = Vector2.Zero;
            l.X += MathF.Abs(0.7F - Vector2.Dot(p, p));
            Vector2 v = p * (1.0F - l.X) / 0.2F;
            Vector4 o = Vector4.Zero;

            for (int i = 0; i < 8; i++)
            {
                float i_float = i + 1;
                // v += cos(v.yx * i_float + new Vector2(0, i_float) + t) / i_float + 0.7f;
                // 注意：v.yx 相当于交换 v 的 x 和 y 分量
                Vector2 cosArg = new Vector2(v.Y, v.X) * i_float + new Vector2(0, i_float) + new Vector2(t, t);
                Vector2 cosVal = new Vector2(MathF.Cos(cosArg.X), MathF.Cos(cosArg.Y));
                v += cosVal / i_float + new Vector2(0.7f);

                // o += (sin(v.xyyx) + 1) * abs(v.x - v.y) * 0.2f;
                // v.xyyx 相当于 new Vector4(v.X, v.Y, v.Y, v.X)
                Vector4 sinVal = new Vector4(MathF.Sin(v.X), MathF.Sin(v.Y), MathF.Sin(v.Y), MathF.Sin(v.X));
                Vector4 sinPart = sinVal + new Vector4(1.0f); // (sin(v.xyyx) + 1)
                float absDiff = MathF.Abs(v.X - v.Y); // abs(v.x - v.y)
                o += sinPart * absDiff * 0.2f;
            }

            Vector4 expPart1 = new Vector4(MathF.Exp(p.Y * 1.0f), MathF.Exp(p.Y * -1.0f), MathF.Exp(p.Y * -2.0f), MathF.Exp(p.Y * 0.0f));// e^0 = 1 
            float expPart2 = MathF.Exp(-4.0f * l.X);
            Vector4 finalPreTanh = expPart1 * expPart2 / o; // 注意除法是逐分量的

            // 对 finalPreTanh 的每个分量应用 Tanh
            o = new Vector4(MathF.Tanh(finalPreTanh.X), MathF.Tanh(finalPreTanh.Y), MathF.Tanh(finalPreTanh.Z), MathF.Tanh(finalPreTanh.W));
            // 此时 o 包含了最终的 RGBA 颜色值，通常需要将其分量限制在 [0,1] 范围内以供显示。 例如，可以将其写入一个颜色缓冲区或纹理。
            byte[] rgb = new byte[] { (byte)(o.X * 255), (byte)(o.Y * 255), (byte)(o.Z * 255) };
            fs.Write(rgb);
        }
        void GLSL_XorDev(FileStream fs, int x, int y, int ii)
        {
            Vector2 r = new Vector2(W, H); // w ,h
            Vector2 FC = new Vector2(x, y);
            float t = (float)ii / Count;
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
            if (((x + i) / Count + (y + i) / Count) % 2 > 0)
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
