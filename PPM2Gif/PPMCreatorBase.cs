using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace PPM2Gif;

/// <summary>
/// PPM/PNG 帧创建器抽象基类。
/// 子类通过实现 <see cref="RenderPixel"/> 提供逐像素颜色计算，
/// 基类负责统一的 PPM / PNG / HalfVector4 输出骨架。
/// </summary>
internal abstract class PPMCreatorBase
{
    public int W;
    public int H;
    public int Count;
    public string TempDir = "";

    protected PPMCreatorBase(int w, int h, int count)
    {
        W = w;
        H = h;
        Count = count;
    }

    // ============ 像素渲染（子类实现） ============
    /// <summary>计算指定像素/帧的 RGBA 颜色（分量 0~1）。</summary>
    protected abstract vec4 RenderPixel(int x, int y, int frameIdx);

    // ============ 输出骨架 ============
    public void CreatePPM()
    {
        for (int i = 0; i < Count; i++)
        {
            string fileName = $"output-{i:d4}.ppm";
            using FileStream fs = new FileStream(fileName, FileMode.Create);
            int w = W, h = H;
            fs.Write(ASCIIEncoding.ASCII.GetBytes("P6\n"));
            fs.Write(ASCIIEncoding.ASCII.GetBytes($"{w} {h}\n"));
            fs.Write(ASCIIEncoding.ASCII.GetBytes("255\n"));
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                vec4 c = RenderPixel(x, y, i);
                fs.Write(c.rgb());
            }
            fs.Flush();
        }
    }

    public List<Image<HalfVector4>> CreatePngV4()
    {
        List<Image<HalfVector4>> Images = new();
        for (int i = 0; i < Count; i++)
        {
            Image<HalfVector4> image = new(W, H);
            for (int y = 0; y < H; y++)
            for (int x = 0; x < W; x++)
            {
                vec4 c = RenderPixel(x, y, i);
                image[x, y] = c.rgbaVector4();
            }
            Images.Add(image);
        }
        return Images;
    }

    public List<Image<Rgb24>> CreatePng(bool output)
    {
        List<Image<Rgb24>> Images = new();
        for (int i = 0; i < Count; i++)
        {
            Image<Rgb24> image = new(W, H);
            for (int y = 0; y < H; y++)
            for (int x = 0; x < W; x++)
            {
                vec4 c = RenderPixel(x, y, i);
                byte[] rgb = c.rgb();
                image[x, y] = new Rgb24(rgb[0], rgb[1], rgb[2]);
            }
            Images.Add(image);
            if (output)
            {
                string fileName = Path.Combine(TempDir, $"output-{i:d4}.png");
                image.SaveAsPng(fileName);
            }
        }
        return Images;
    }

    // ============ 共享向量类型 ============
    public struct vec2
    {
        public static vec2 zero = new(0, 0);

        public float x;
        public float y;

        public vec2 xy() => new(x, y);
        public vec2 yx() => new(y, x);
        public vec4 xyyx() => new(x, y, y, x);

        public vec2(float x, float y) { this.x = x; this.y = y; }
        public vec2(int x, int y) { this.x = x; this.y = y; }

        public static vec2 operator +(vec2 a, vec2 b) => new(a.x + b.x, a.y + b.y);
        public static vec2 operator +(vec2 a, float b) => new(a.x + b, a.y + b);
        public static vec2 operator -(vec2 a, vec2 b) => new(a.x - b.x, a.y - b.y);
        public static vec2 operator *(vec2 a, float b) => new(a.x * b, a.y * b);
        public static vec2 operator *(vec2 a, vec2 b) => new(a.x * b.x, a.y * b.y);
        public static vec2 operator /(vec2 a, float b) => new(a.x / b, a.y / b);
        public static vec2 operator -(float a, vec2 b) => new(a - b.x, a - b.y);
        public static float dot(vec2 a, vec2 b) => a.x * b.x + a.y * b.y;
        public float lengthSq() => x * x + y * y;
        public float length() => MathF.Sqrt(lengthSq());
    }

    public struct vec3
    {
        public float x, y, z;
        public vec3(float x, float y, float z) { this.x = x; this.y = y; this.z = z; }
        public static vec3 operator +(vec3 a, vec3 b) => new(a.x + b.x, a.y + b.y, a.z + b.z);
        public static vec3 operator -(vec3 a, vec3 b) => new(a.x - b.x, a.y - b.y, a.z - b.z);
        public static vec3 operator *(vec3 a, float s) => new(a.x * s, a.y * s, a.z * s);
        public static float dot(vec3 a, vec3 b) => a.x * b.x + a.y * b.y + a.z * b.z;
        public float length() => MathF.Sqrt(dot(this, this));
    }

    public struct vec4
    {
        public static vec4 zero = new(0, 0, 0, 0);
        public float x;
        public float y;
        public float z;
        public float w;

        public vec4(float x, float y, float z, float w) { this.x = x; this.y = y; this.z = z; this.w = w; }
        public vec4(int x, int y, int z, int w) { this.x = x; this.y = y; this.z = z; this.w = w; }
        public vec4(double x, double y, double z, double w) { this.x = (float)x; this.y = (float)y; this.z = (float)z; this.w = (float)w; }

        public byte[] rgb() => new byte[]
        {
            (byte)(Math.Clamp(x, 0f, 1f) * 255),
            (byte)(Math.Clamp(y, 0f, 1f) * 255),
            (byte)(Math.Clamp(z, 0f, 1f) * 255)
        };
        public byte[] rgba() => new byte[]
        {
            (byte)(Math.Clamp(x, 0f, 1f) * 255),
            (byte)(Math.Clamp(y, 0f, 1f) * 255),
            (byte)(Math.Clamp(z, 0f, 1f) * 255),
            (byte)(Math.Clamp(w, 0f, 1f) * 255)
        };
        public HalfVector4 rgbaVector4() => new(x, y, z, w);

        public static vec4 operator *(vec4 a, float b) => new(a.x * b, a.y * b, a.z * b, a.w * b);
        public static vec4 operator *(float a, vec4 b) => b * a;
        public static vec4 operator *(vec4 a, vec4 b) => new(a.x * b.x, a.y * b.y, a.z * b.z, a.w * b.w);
        public static vec4 operator /(vec4 a, float b) => new(a.x / b, a.y / b, a.z / b, a.w / b);
        public static vec4 operator /(vec4 a, vec4 b) => new(a.x / b.x, a.y / b.y, a.z / b.z, a.w / b.w);
        public static vec4 operator +(vec4 a, vec4 b) => new(a.x + b.x, a.y + b.y, a.z + b.z, a.w + b.w);
        public static vec4 operator +(vec4 a, float b) => new(a.x + b, a.y + b, a.z + b, a.w + b);
        public static vec4 operator -(float a, vec4 b) => new(a - b.x, a - b.y, a - b.z, a - b.w);
        public static float dot(vec4 a, vec4 b) => a.x * b.x + a.y * b.y + a.z * b.z + a.w * b.w;
        public float lengthSq() => dot(this, this);
        public float length() => MathF.Sqrt(lengthSq());
    }

    // ============ 共享数学工具函数 ============
    public static float dot(vec2 a, vec2 b) => a.x * b.x + a.y * b.y;
    public static vec2 cos(vec2 a) => new(MathF.Cos(a.x), MathF.Cos(a.y));
    public static vec2 sin(vec2 a) => new(MathF.Sin(a.x), MathF.Sin(a.y));
    public static vec2 abs(vec2 a) => new(MathF.Abs(a.x), MathF.Abs(a.y));
    public static float abs(float a) => MathF.Abs(a);
    public static vec4 cos(vec4 a) => new(MathF.Cos(a.x), MathF.Cos(a.y), MathF.Cos(a.z), MathF.Cos(a.w));
    public static vec4 sin(vec4 a) => new(MathF.Sin(a.x), MathF.Sin(a.y), MathF.Cos(a.z), MathF.Cos(a.w)); // 保留原始实现
    public static vec4 abs(vec4 a) => new(MathF.Abs(a.x), MathF.Abs(a.y), MathF.Abs(a.z), MathF.Abs(a.w));
    public static vec4 exp(vec4 a) => new(MathF.Exp(a.x), MathF.Exp(a.y), MathF.Exp(a.z), MathF.Exp(a.w));
    public static float exp(float a) => MathF.Exp(a);
    public static float exp(double a) => MathF.Exp((float)a);
    public static vec4 tanh(vec4 a) => new(MathF.Tanh(a.x), MathF.Tanh(a.y), MathF.Tanh(a.z), MathF.Tanh(a.w));

    public static Rgba32 ToRgba32(byte[] rgba) => new() { R = rgba[0], G = rgba[1], B = rgba[2], A = 255 };
    public static Rgb24 ToRgb24(byte[] rgba) => new() { R = rgba[0], G = rgba[1], B = rgba[2] };
}
