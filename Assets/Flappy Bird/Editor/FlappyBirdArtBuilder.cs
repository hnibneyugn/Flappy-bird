using System.IO;
using UnityEngine;

public static class FlappyBirdArtBuilder
{
    public const string Art = "Assets/Flappy Bird/Sprites/Generated";
    private static Texture2D ReadTexture(string path)
    {
        var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        texture.LoadImage(File.ReadAllBytes(path));
        return texture;
    }

    public static void Create()
    {
        Directory.CreateDirectory(Art);
        var pipe = ReadTexture("Assets/Flappy Bird/Sprites/Pipe.png");
        var colors = pipe.GetPixels32();
        for (var i = 0; i < colors.Length; i++)
        {
            if (colors[i].a == 0) continue;
            Color.RGBToHSV(colors[i], out _, out var saturation, out var value);
            var green = Color.HSVToRGB(.225f, Mathf.Clamp01(saturation * .85f + .12f), Mathf.Min(1, value + .04f));
            green.a = colors[i].a / 255f;
            colors[i] = green;
        }
        pipe.SetPixels32(colors);
        pipe.Apply();
        File.WriteAllBytes(Art + "/GreenPipe.png", pipe.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(pipe);
        var sheet = ReadTexture("Assets/Flappy Bird/Sprites/Bird.png");
        var bounds = new RectInt[3];
        var canvasWidth = 0;
        var canvasHeight = 0;
        for (var frame = 0; frame < 3; frame++)
        {
            var start = frame * sheet.width / 3;
            var end = (frame + 1) * sheet.width / 3;
            var minX = end; var maxX = start; var minY = sheet.height; var maxY = 0;
            for (var y = 0; y < sheet.height; y++)
            for (var x = start; x < end; x++)
            {
                if (sheet.GetPixel(x, y).a <= .01f) continue;
                minX = Mathf.Min(minX, x); maxX = Mathf.Max(maxX, x);
                minY = Mathf.Min(minY, y); maxY = Mathf.Max(maxY, y);
            }
            bounds[frame] = new RectInt(minX, minY, maxX - minX + 1, maxY - minY + 1);
            canvasWidth = Mathf.Max(canvasWidth, bounds[frame].width);
            canvasHeight = Mathf.Max(canvasHeight, bounds[frame].height);
        }
        for (var frame = 0; frame < 3; frame++)
        {
            var rect = bounds[frame];
            var texture = new Texture2D(canvasWidth, canvasHeight, TextureFormat.RGBA32, false);
            texture.SetPixels(new Color[canvasWidth * canvasHeight]);
            texture.SetPixels((canvasWidth - rect.width) / 2, (canvasHeight - rect.height) / 2,
                rect.width, rect.height, sheet.GetPixels(rect.x, rect.y, rect.width, rect.height));
            texture.Apply();
            File.WriteAllBytes(Art + "/Bird" + frame + ".png", texture.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(texture);
        }
        UnityEngine.Object.DestroyImmediate(sheet);

        const int width = 288, height = 512;
        var sky = new Color32(78, 192, 202, 255);
        var pixels = new Color32[width * height];
        for (var i = 0; i < pixels.Length; i++) pixels[i] = sky;
        var random = new System.Random(17);
        // Low-resolution opaque shapes keep the same pixel-art language as the source sprites.
        Rect(pixels, width, height, 0, 100, width, 56, new Color32(215, 245, 198, 255));
        for (var x = -15; x < width + 20; x += 22)
            Circle(pixels, width, height, x, 155 + random.Next(0, 14), random.Next(14, 23), new Color32(231, 251, 211, 255));
        for (var x = -5; x < width; x += 17)
        {
            var h = random.Next(25, 48);
            Rect(pixels, width, height, x, 92, 15, h, new Color32(151, 213, 171, 255));
            Rect(pixels, width, height, x + 2, 92, 11, h - 2, new Color32(207, 237, 185, 255));
            for (var y = 98; y < 90 + h; y += 7)
                Rect(pixels, width, height, x + 4, y, 6, 2, new Color32(165, 220, 176, 255));
        }
        Rect(pixels, width, height, 0, 0, width, 94, new Color32(133, 225, 109, 255));
        for (var x = -10; x < width + 10; x += 16)
            Circle(pixels, width, height, x, 90 + random.Next(0, 10), random.Next(10, 18), new Color32(151, 232, 124, 255));
        var background = new Texture2D(width, height, TextureFormat.RGBA32, false);
        background.SetPixels32(pixels);
        background.Apply();
        File.WriteAllBytes(Art + "/DayBackground.png", background.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(background);
    }

    private static void Rect(Color32[] pixels, int width, int height, int x, int y, int w, int h, Color32 color)
    {
        for (var py = Mathf.Max(0, y); py < Mathf.Min(height, y + h); py++)
        for (var px = Mathf.Max(0, x); px < Mathf.Min(width, x + w); px++) pixels[py * width + px] = color;
    }

    private static void Circle(Color32[] pixels, int width, int height, int x, int y, int radius, Color32 color)
    {
        for (var py = Mathf.Max(0, y - radius); py < Mathf.Min(height, y + radius); py++)
        for (var px = Mathf.Max(0, x - radius); px < Mathf.Min(width, x + radius); px++)
            if ((px - x) * (px - x) + (py - y) * (py - y) < radius * radius) pixels[py * width + px] = color;
    }
}
