using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace PPM2Gif;

internal class PPMCreator : PPMCreatorBase
{
    public PPMCreator(int w, int h, int count) : base(w, h, count) { }

    // ============ 子类差异：像素渲染抽象实现 ============
    protected override vec4 RenderPixel(int x, int y, int frameIdx)
    {
        byte[] rgba = GLSL_MyPng(x, y, frameIdx);
        return new vec4(rgba[0] / 255f, rgba[1] / 255f, rgba[2] / 255f, rgba[3] / 255f);
    }

    // ============ 原有 GLSL 风格渲染实现（差异保留） ============
    public virtual void GLSL_My(FileStream fs, int x, int y, int ii)
    {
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
        Vector2 r = new Vector2(W, H);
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
            Vector2 cosArg = new Vector2(v.Y, v.X) * i_float + new Vector2(0, i_float) + new Vector2(t, t);
            Vector2 cosVal = new Vector2(MathF.Cos(cosArg.X), MathF.Cos(cosArg.Y));
            v += cosVal / i_float + new Vector2(0.7f);

            Vector4 sinVal = new Vector4(MathF.Sin(v.X), MathF.Sin(v.Y), MathF.Sin(v.Y), MathF.Sin(v.X));
            Vector4 sinPart = sinVal + new Vector4(1.0f);
            float absDiff = MathF.Abs(v.X - v.Y);
            o += sinPart * absDiff * 0.2f;
        }

        Vector4 expPart1 = new Vector4(MathF.Exp(p.Y * 1.0f), MathF.Exp(p.Y * -1.0f), MathF.Exp(p.Y * -2.0f), MathF.Exp(p.Y * 0.0f));
        float expPart2 = MathF.Exp(-4.0f * l.X);
        Vector4 finalPreTanh = expPart1 * expPart2 / o;

        o = new Vector4(MathF.Tanh(finalPreTanh.X), MathF.Tanh(finalPreTanh.Y), MathF.Tanh(finalPreTanh.Z), MathF.Tanh(finalPreTanh.W));
        byte[] rgb = new byte[] { (byte)(o.X * 255), (byte)(o.Y * 255), (byte)(o.Z * 255) };
        fs.Write(rgb);
    }
    void GLSL_XorDev(FileStream fs, int x, int y, int ii)
    {
        Vector2 r = new Vector2(W, H);
        Vector2 FC = new Vector2(x, y);
        float t = (float)ii / Count;
        Vector2 fragCoord = new Vector2(x, y);
        float aspectRatio = r.X / r.Y;

        Vector2 p = (fragCoord * 2.0f - r) / r.Y;

        float l = 0.0f;
        l += MathF.Abs(0.7f - Vector2.Dot(p, p));

        Vector2 v = p * (1.0f - l) / 0.2f;
        Vector4 o = Vector4.Zero;

        for (int i = 0; i < 8; i++)
        {
            float i_float = i + 1;

            Vector2 cosArg = new Vector2(v.Y, v.X) * i_float + new Vector2(0, i_float) + new Vector2(t, t);
            Vector2 cosVal = new Vector2(MathF.Cos(cosArg.X), MathF.Cos(cosArg.Y));
            v += cosVal / i_float + new Vector2(0.7f);

            Vector4 sinVal = new Vector4(
                MathF.Sin(v.X),
                MathF.Sin(v.Y),
                MathF.Sin(v.Y),
                MathF.Sin(v.X)
            );
            Vector4 sinPart = sinVal + new Vector4(1.0f);
            float absDiff = MathF.Abs(v.X - v.Y);
            o += sinPart * absDiff * 0.2f;
        }

        Vector4 expPart1 = new Vector4(
            MathF.Exp(p.Y * 1.0f),
            MathF.Exp(p.Y * -1.0f),
            MathF.Exp(p.Y * -2.0f),
            MathF.Exp(p.Y * 0.0f)
        );
        float expPart2 = MathF.Exp(-4.0f * l);
        Vector4 finalPreTanh = expPart1 * expPart2 / o;

        o = new Vector4(
            MathF.Tanh(finalPreTanh.X),
            MathF.Tanh(finalPreTanh.Y),
            MathF.Tanh(finalPreTanh.Z),
            MathF.Tanh(finalPreTanh.W)
        );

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
