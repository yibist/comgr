using System;
using System.IO;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;

public static class TextureLoader
{
    public static Texture LoadFromFile(string path)
    {
        using var image = Image.Load<Rgba32>(path);
        return FromImage(image);
    }

    public static Texture FromImage(Image<Rgba32> image)
    {
        int width = image.Width;
        int height = image.Height;
        var pixels = new byte[width * height * 4];

        image.ProcessPixelRows(accessor =>
        {
            for (int y = 0; y < height; y++)
            {
                Span<Rgba32> row = accessor.GetRowSpan(y);
                int dstOffset = y * width * 4;

                for (int x = 0; x < width; x++)
                {
                    Rgba32 p = row[x];
                    int j = dstOffset + x * 4;
                    pixels[j + 0] = p.R;
                    pixels[j + 1] = p.G;
                    pixels[j + 2] = p.B;
                    pixels[j + 3] = p.A;
                }
            }
        });

        return new Texture(width, height, pixels);
    }
}

public class Texture
{
    public readonly int Width;
    public readonly int Height;

    public readonly byte[] Pixels;

    public Texture(int width, int height, byte[] pixels)
    {
        Width = width;
        Height = height;
        Pixels = pixels;
    }
}