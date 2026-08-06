using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using System;
using System.Collections.Generic;

namespace PPM2Gif;

/// <summary>
/// 四维球体（S³ 三维球面）→ 赛博科幻风太极图 渲染器
/// 颜色风格：阳=青蓝霓虹渐变 + 发光，阴=紫粉霓虹渐变 + 发光，分界线叠加强烈辉光
/// </summary>
internal class Taiji4DCreator : PPMCreatorBase
{
    // ===== 可调参数 =====
    const float SphereRadius = 0.92f;
    const float CameraDist = 2.0f;
    const float FisheyeRadius = 0.14f;
    const float YangDotY = 0.5f;
    const float YinDotY = -0.5f;
    const float RotSpeed1 = 1.0f;
    const float RotSpeed2 = 1.618f;
    const float RotSpeed3 = 0.5f;
    const float RotSpeed4 = 0.707f;

    public Taiji4DCreator(int w, int h, int count) : base(w, h, count) { }

    protected override vec4 RenderPixel(int x, int y, int frameIdx)
    {
        return RenderPixelInternal(x, y, frameIdx);
    }

    // ============ 颜色工具：HSV → RGB（色相 0~1，饱和 0~1，明度 0~1） ============
    static vec3 HSV2RGB(float h, float s, float v)
    {
        h = (h - MathF.Floor(h)) * 6f;
        int i = (int)h;
        float f = h - i;
        float p = v * (1f - s);
        float q = v * (1f - s * f);
        float t = v * (1f - s * (1f - f));
        return i switch
        {
            0 => new vec3(v, t, p),
            1 => new vec3(q, v, p),
            2 => new vec3(p, v, t),
            3 => new vec3(p, q, v),
            4 => new vec3(t, p, v),
            _ => new vec3(v, p, q)
        };
    }

    // ============ 太极判定 + 返回到分界线的带符号距离（用于辉光） ============
    /// <summary>
    /// 返回：isYang（阴阳）, dist（到S分界线的带符号距离：正=远离分界在阳侧，负=远离分界在阴侧，绝对值≈距离）
    /// isFisheye：0=普通，1=阳鱼眼（原阴区中的白点，应发光），-1=阴鱼眼（原阳区中的黑点）
    /// </summary>
    static (bool isYang, float dist, int fisheye) YangAndDist(vec2 p)
    {
        float tx = p.x, ty = p.y;
        float rC1 = tx * tx + (ty - 0.5f) * (ty - 0.5f);
        float rC2 = tx * tx + (ty + 0.5f) * (ty + 0.5f);

        // 鱼眼判定（优先于区域判定）
        if (rC1 <= FisheyeRadius * FisheyeRadius)
        {
            // C1 中心的小白点（阳鱼眼）：在阴(黑)中发光的白
            float d = MathF.Sqrt(rC1) - FisheyeRadius; // 内部为负
            return (isYang: true, dist: -d, fisheye: 1);
        }
        if (rC2 <= FisheyeRadius * FisheyeRadius)
        {
            // C2 中心的小黑点（阴鱼眼）：在阳(白)中发光的黑
            float d = MathF.Sqrt(rC2) - FisheyeRadius;
            return (isYang: false, dist: -d, fisheye: -1);
        }

        // 阴阳判定（无鱼眼影响的区域）
        bool yang;
        float distToBoundary;
        float dC1 = MathF.Sqrt(rC1) - 0.5f; // 到 C1 边界的距离（外正内负）
        float dC2 = MathF.Sqrt(rC2) - 0.5f;

        if (rC1 <= 0.25f)
        {
            // C1 内部（不含鱼眼部分）= 阴
            yang = false;
            // 边界到 C1 的内边缘：距离 = -dC1（内部越深越负）
            distToBoundary = -dC1;
        }
        else if (rC2 <= 0.25f)
        {
            // C2 内部（不含鱼眼部分）= 阳
            yang = true;
            distToBoundary = -dC2;
        }
        else
        {
            // 不在 C1/C2：按 x*y 判定。分界线就是 x*y=0 + 两个半圆
            // 近似距离：到 x*y=0（两条坐标轴）的最小距离，再和 dC1/dC2 取最大
            float dAxisX = MathF.Abs(tx); // 到 y 轴距离
            float dAxisY = MathF.Abs(ty); // 到 x 轴距离
            float toXY0 = MathF.Min(dAxisX, dAxisY);

            // 现在真正的分界线在这里：x*y=0 但只取半圆之间的部分
            // 简化：到分界线的距离 = min(到C1边界, 到C2边界, 到x*y=0) 并带上符号
            float minDist = MathF.Min(MathF.Abs(dC1), MathF.Min(MathF.Abs(dC2), toXY0));
            yang = (tx * ty >= 0f);
            // 符号：如果是阳，dist为正（远离分界=阳侧内部深度）；阴则为负
            // 实际深度取到分界线的最小外距 + 一点圆内距离
            float r = MathF.Sqrt(tx * tx + ty * ty);
            float inBig = 1f - r;
            distToBoundary = (yang ? 1f : -1f) * (minDist + 0.01f * inBig);
        }

        return (yang, distToBoundary, 0);
    }

    // ===== 四维平面旋转 =====
    static vec4 RotateZW(vec4 p, float angle)
    {
        float c = MathF.Cos(angle), s = MathF.Sin(angle);
        return new vec4(p.x, p.y, p.z * c - p.w * s, p.z * s + p.w * c);
    }
    static vec4 RotateXY(vec4 p, float angle)
    {
        float c = MathF.Cos(angle), s = MathF.Sin(angle);
        return new vec4(p.x * c - p.y * s, p.x * s + p.y * c, p.z, p.w);
    }
    static vec4 RotateXW(vec4 p, float angle)
    {
        float c = MathF.Cos(angle), s = MathF.Sin(angle);
        return new vec4(p.x * c - p.w * s, p.y, p.z, p.x * s + p.w * c);
    }
    static vec4 RotateYZ(vec4 p, float angle)
    {
        float c = MathF.Cos(angle), s = MathF.Sin(angle);
        return new vec4(p.x, p.y * c - p.z * s, p.y * s + p.z * c, p.w);
    }
    static vec4 Apply4DRotation(vec4 p, float t)
    {
        p = RotateZW(p, t * RotSpeed1);
        p = RotateXY(p, t * RotSpeed2);
        p = RotateXW(p, t * RotSpeed3);
        p = RotateYZ(p, t * RotSpeed4);
        return p;
    }

    static float IntersectRay4DSphere(vec4 O, vec4 D, float R)
    {
        float a = vec4.dot(D, D);
        float b = 2f * vec4.dot(O, D);
        float c = vec4.dot(O, O) - R * R;
        float disc = b * b - 4f * a * c;
        if (disc < 0f) return -1f;
        float sq = MathF.Sqrt(disc);
        float t1 = (-b - sq) / (2f * a);
        float t2 = (-b + sq) / (2f * a);
        if (t1 > 1e-4f) return t1;
        if (t2 > 1e-4f) return t2;
        return -1f;
    }

    // ============ 科幻配色 ============
    // 阳（白）→ 青蓝色系；阴（黑）→ 紫粉色系
    // 加入四维坐标驱动的色相扰动，让颜色随旋转流动

    /// <summary>阳：青蓝霓虹基调色，返回 RGB（0~1）</summary>
    static vec3 YangBase(vec2 tp, vec4 Prot, float t)
    {
        // 基础色相：青色 0.5 附近（蓝-青-绿过渡）
        // 用四维坐标 z,w + 时间做色相微扰，让颜色流动
        float hue = 0.52f + 0.06f * MathF.Sin(Prot.z * 3.1f + t) + 0.05f * MathF.Cos(Prot.w * 2.3f - t * 1.7f);
        float sat = 0.75f + 0.15f * MathF.Sin(tp.x * 4f + tp.y * 3f + t);
        // 明度：到圆心越近越亮，有发光中心感
        float r = tp.length();
        float val = 0.72f + 0.28f * MathF.Exp(-r * r * 2.2f);
        vec3 c = HSV2RGB(hue, sat, val);
        // 叠加强青色基调（保证青色主色）
        c = c * 0.7f + new vec3(0.1f, 0.95f, 1.0f) * 0.3f;
        return c;
    }

    /// <summary>阴：紫粉霓虹基调色，返回 RGB（0~1）</summary>
    static vec3 YinBase(vec2 tp, vec4 Prot, float t)
    {
        // 基础色相：紫红 0.82 ~ 0.92
        float hue = 0.86f + 0.06f * MathF.Cos(Prot.z * 2.7f - t * 1.3f) + 0.05f * MathF.Sin(Prot.w * 2.9f + t);
        float sat = 0.8f + 0.1f * MathF.Cos(tp.x * 5f - tp.y * 3.5f - t * 0.8f);
        float r = tp.length();
        float val = 0.46f + 0.3f * MathF.Exp(-r * r * 2.0f);
        vec3 c = HSV2RGB(hue, sat, val);
        // 叠加紫红霓虹基调
        c = c * 0.7f + new vec3(1.0f, 0.18f, 0.7f) * 0.3f;
        return c;
    }

    // ============ 渲染主函数 ============
    vec4 RenderPixelInternal(int x, int y, int frameIdx)
    {
        float u = (2f * x - W) / H;
        float v = (H - 2f * y) / H;
        float t = (float)frameIdx / Count * MathF.PI * 2f;

        vec4 O = new(0f, 0f, 0f, -CameraDist);
        vec4 D = new(u, v, 0f, CameraDist);
        float thit = IntersectRay4DSphere(O, D, SphereRadius);

        // ===== 背景：星空/星云渐变 =====
        vec3 bg = RenderSpaceBackground(u, v, t);

        if (thit < 0f)
        {
            // 大圆外的辉光：如果接近大球（用屏幕距离），让背景发光
            float screenR = MathF.Sqrt(u * u + v * v);
            float glow = MathF.Exp(-(screenR - SphereRadius) * (screenR - SphereRadius) * 40f);
            bg += new vec3(0.45f, 0.2f, 0.9f) * glow * 0.6f; // 紫色外圈光晕
            bg = ClampRGB(bg);
            return new vec4(bg.x, bg.y, bg.z, 1f);
        }

        vec4 P = O + D * thit;
        vec4 Prot = Apply4DRotation(P, t);

        vec2 tp = new(Prot.x, Prot.y);
        float tpr = tp.length();

        // 大圆外保护
        if (tpr > 1.001f)
        {
            return new vec4(bg.x * 0.8f, bg.y * 0.8f, bg.z * 0.9f, 1f);
        }

        // ===== 判定阴阳 & 获取到分界线距离 =====
        var (yang, dist, fisheye) = YangAndDist(tp);

        // ===== 基础颜色（青蓝 / 紫粉） =====
        vec3 col = yang ? YangBase(tp, Prot, t) : YinBase(tp, Prot, t);

        // ===== 阴影/立体感：用 z,w 做明暗 =====
        float shade = 0.65f + 0.35f * Math.Clamp((Prot.z + Prot.w * 0.5f + 1f) * 0.5f, 0f, 1f);
        col *= shade;

        // ===== 分界线辉光 =====
        float absDist = MathF.Abs(dist);
        // 近距离（分界线上）强辉光，远距离淡出
        float glowCore = MathF.Exp(-absDist * absDist * 900f);   // 极细的亮线核心
        float glowMid = MathF.Exp(-absDist * absDist * 160f);   // 中等宽度辉光
        float glowOuter = MathF.Exp(-absDist * absDist * 35f);  // 外溢光晕

        // 辉光颜色：分界线两侧用对方补色，产生"能量撕裂"感
        vec3 glowCol = yang
            ? new vec3(1.0f, 0.45f, 0.9f)  // 阳侧辉光 = 紫粉
            : new vec3(0.4f, 1.0f, 1.0f);  // 阴侧辉光 = 青蓝
        // 核心超亮（过曝白）
        vec3 coreWhite = new vec3(1f, 1f, 1f);

        col += glowCol * (glowMid * 1.2f + glowOuter * 0.55f);
        col += coreWhite * glowCore * 1.8f;

        // ===== 鱼眼：发光球效果 =====
        if (fisheye != 0)
        {
            float glowD = absDist; // 到鱼眼边界距离（越小越内）
            float fishCore = MathF.Exp(-glowD * glowD * 1200f);
            float fishHalo = MathF.Exp(-glowD * glowD * 120f);
            if (fisheye > 0)
            {
                // 阳鱼眼（白中的发光点）：纯白+紫光晕（能量球）
                col = new vec3(1f, 1f, 1f) * (0.85f + fishCore * 1.1f);
                col += new vec3(0.9f, 0.5f, 1.0f) * fishHalo * 0.8f;
            }
            else
            {
                // 阴鱼眼（黑中的发光点）：深紫黑+深青光晕
                col = new vec3(0.05f, 0.02f, 0.15f) * (1f - fishCore * 0.2f);
                col += new vec3(0.3f, 0.9f, 1.0f) * fishHalo * 0.7f;
                col += new vec3(1f, 0.3f, 0.9f) * fishCore * 0.9f;
            }
        }

        // ===== 大圆外边缘：霓虹描边 =====
        float edge = 1f - tpr;
        if (edge < 0.035f)
        {
            float edgeSharp = MathF.Exp(-edge * edge * 5000f); // 极细亮边
            float edgeHalo = MathF.Exp(-edge * edge * 400f);   // 外发光
            vec3 edgeCol = yang
                ? new vec3(0.7f, 1.0f, 1.0f)  // 阳区边 = 青
                : new vec3(1.0f, 0.5f, 0.95f); // 阴区边 = 粉
            col = col * 0.3f + edgeCol * (edgeSharp * 1.5f + edgeHalo * 0.85f);
            col += new vec3(1f, 1f, 1f) * edgeSharp * 1.2f;
        }

        // ===== 加一点屏幕外背景的柔光晕（让球像浮在空中） =====
        float bigEdge = 1f - tpr;
        if (bigEdge < 0.15f && edge >= 0.035f)
        {
            float f = MathF.Exp(-bigEdge * bigEdge * 50f);
            col += new vec3(0.55f, 0.3f, 1f) * f * 0.25f;
        }

        col = ClampRGB(col);
        return new vec4(col.x, col.y, col.z, 1f);
    }

    static vec3 ClampRGB(vec3 c) => new(
        Math.Clamp(c.x, 0f, 1f),
        Math.Clamp(c.y, 0f, 1f),
        Math.Clamp(c.z, 0f, 1f));

    // ===== 背景：深空星云 =====
    static vec3 RenderSpaceBackground(float u, float v, float t)
    {
        float r = MathF.Sqrt(u * u + v * v);

        // 深空深蓝紫底色
        vec3 base0 = new vec3(0.04f, 0.02f, 0.12f);
        vec3 base1 = new vec3(0.02f, 0.06f, 0.16f);
        // 四角渐变
        float grd = (u * 0.5f + v * 0.5f + 1f) * 0.5f;
        vec3 c = base0 * (1f - grd) + base1 * grd;

        // 星云纹理（用多层三角函数模拟）
        float n1 = MathF.Sin(u * 3.2f + t * 0.2f) * MathF.Cos(v * 2.7f - t * 0.17f);
        float n2 = MathF.Sin((u + v) * 4.1f + t * 0.31f) * MathF.Cos((u - v) * 3.5f);
        float nebula = (n1 + n2 * 0.6f) * 0.5f + 0.5f;
        vec3 nebulaCol = HSV2RGB(0.72f + 0.08f * MathF.Sin(t), 0.75f, nebula * 0.35f);
        c += nebulaCol * 0.5f;

        // 星点（用伪随机 hash 生成几百颗稳定星）
        float starSum = 0f;
        for (int k = 0; k < 60; k++)
        {
            float hx = Hash21(k * 131.1f, k * 17.7f) * 2f - 1f;
            float hy = Hash21(k * 311.3f + 0.1f, k * 53.9f) * 2f - 1f;
            float sz = 0.003f + Hash21(k * 97.3f, k * 29.1f) * 0.008f;
            float twinkle = 0.7f + 0.3f * MathF.Sin(t * (1.5f + Hash21(k, k * 3f) * 4f));
            float dx = u - hx * 1.8f;
            float dy = v - hy * 1.8f;
            float d2 = dx * dx + dy * dy;
            starSum += MathF.Exp(-d2 / (sz * sz)) * twinkle;
        }
        c += new vec3(1f, 0.98f, 0.92f) * Math.Clamp(starSum, 0f, 1f) * 0.95f;

        // 中心微弱紫光（朝向太极球）
        float centerGlow = MathF.Exp(-r * r * 1.8f);
        c += new vec3(0.35f, 0.15f, 0.7f) * centerGlow * 0.45f;

        return ClampRGB(c);
    }

    // 值域 [0,1] 的伪随机 hash
    static float Hash21(float x, float y)
    {
        float v = MathF.Sin(x * 127.1f + y * 311.7f) * 43758.5453f;
        return v - MathF.Floor(v);
    }
}
