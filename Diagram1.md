## 解决方案Mermaid 

```mermaid
flowchart TD
  P["Program.cs 
  Program 类
  Main(args)
  OutPutMP4(mp4)"] 
  PPM["PPMCreator.cs
  PPMCreator 类
  字段: W,H,Count
  方法: CreatePPM(), CreatePng(output), CreatePngV4()
  像素函数: GLSL_My(), GLSL_MyPng(), GLSL_MyPngV4(), GLSL_XorDev(), GLSL_QG()
  嵌套类型: struct vec2, struct vec4
  工具: ToRgb24(), ToRgba32(), math helpers"]
  GIF["GifCreator.cs
  GifCreator 类
  (帧合成 / GIF 输出 - 方法示例: CreateGif(), CreateGifRgb24())"]
  IS["SixLabors.ImageSharp
  Type: Image<T>, PixelFormats (Rgb24, HalfVector4)"]
  IO["文件系统 / 输出文件
  output-%04d.png, output-XXXX.ppm, output.gif, output.mp4"]
  FFMPEG["外部进程: ffmpeg
  由 Program.OutPutMP4 调用"]

  P -->|创建并使用| PPM
  P -->|实例化| GIF
  P -->|调用外部命令| FFMPEG
  PPM -->|使用 Image<T>| IS
  PPM -->|写入| IO
  GIF -->|读取帧/写GIF| IO
  IS -->|提供像素格式| PPM

  classDef file fill:#F3f4,stroke:#334155,stroke-width:1px;
  class P,PPM,GIF,IS,IO,FFMPEG file;
```
--- 
```mermaid
graph TD
    A[开始] --> B{条件判断}
    B -->|是| C[执行操作]
    B -->|否| D[结束]

  classDef file fill:#F3f4,stroke:#334155,stroke-width:1px;
  class A,B,C,D,IO,FFMPEG file;
```
--- 

```mermaid
%%{init: {'theme':'base', 'themeVariables': { ... } } }%%
classDiagram
    class Animal
    class Dog
    Animal <|-- Dog
    Dog --> Owner
    class List~T~{
        +add(T item)
        +get(int index) T
    }
    class Animal{
        +String name
        +void eat()
    }
    style Animal fill:#1E3A8A,stroke:#60A5FA,stroke-width:2px,color:#E0F2FE
    style Dog fill:#065F46,stroke:#10B981,stroke-width:2px,color:#D1FAE5
    style Owner fill:#F3f4,stroke:#10B981,stroke-width:2px,color:#D1FAE5
    style List fill:#F3f4,stroke:#10B981,stroke-width:2px,color:#D1FAE5
```

---
```mermaid
flowchart TD
  A["Program.cs
  (应用入口)"] --> B["GifCreator.cs
  (管理GIF构建与帧合成)"]
  B --> C["PPMCreator.cs
  字段: W, H, Count
  构造: PPMCreator(int w,int h,int count)
  方法: CreatePPM(), CreatePng(bool output), CreatePngV4()
  嵌套类型: struct vec2, struct vec4
  帮助函数: ToRgb24(), ToRgba32(), dot/cos/sin/abs/exp/tanh等
  GLSL像素生成: GLSL_My, GLSL_MyPng, GLSL_MyPngV4, GLSL_MyXorDev, GLSL_XorDev, GLSL_QG"]
  C -.-> D["SixLabors.ImageSharp
  (依赖，用于 Image<T>与像素格式)"]
  C --> E["文件IO
  (写入.ppm或.png输出文件)"]
  style C fill:#f9ff00,stroke:#333,stroke-width:2px
```