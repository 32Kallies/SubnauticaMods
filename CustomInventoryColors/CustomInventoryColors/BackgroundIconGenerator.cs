using System.IO;
using UnityEngine;

namespace CustomInventoryColors;

internal static class BackgroundIconGenerator
{
    // grayscale texture that can be "painted" to your liking
    private static Texture2D LightnessReferenceTexture
    {
        get
        {
            if (_lightnessReferenceTexture == null)
            {
                _lightnessReferenceTexture = LoadTextureFromFile(Plugin.GetPathInAssetsFolder("Grayscale.png"));
            }
            return _lightnessReferenceTexture;
        }
    }

    private static Texture2D _lightnessReferenceTexture;
    
    private static Texture2D SaturationReferenceTexture
    {
        get
        {
            if (_saturationReferenceTexture == null)
            {
                _saturationReferenceTexture = LoadTextureFromFile(Plugin.GetPathInAssetsFolder("SaturationSource.png"));
            }
            return _saturationReferenceTexture;
        }
    }

    private static Texture2D _saturationReferenceTexture;


    public static Sprite TextureToBackgroundSprite(Texture2D texture)
    {
        if (texture == null)
        {
            throw new FileNotFoundException("Attempting to create background sprite from null texture");
        }
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.filterMode = FilterMode.Bilinear;
        var sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), Vector2.one * 0.5f);
        SpriteManager.slice9GridSprites.Add(sprite);
        return sprite;
    }

    public static Texture2D LoadTextureFromFile(string filePathToImage)
    {
        if (File.Exists(filePathToImage))
        {
            byte[] array = File.ReadAllBytes(filePathToImage);
            Texture2D texture2D = new Texture2D(2, 2, TextureFormat, false, LinearColorSpace);
            texture2D.LoadImage(array);
            return texture2D;
        }
        return null;
    }

    private static bool LinearColorSpace
    {
        get
        {
            return true;
        }
    }

    private static TextureFormat TextureFormat
    {
        get
        {
            return TextureFormat.BC7;
        }
    }

    public static Sprite CreatePaintedIcon(Color color)
    {
        return TextureToBackgroundSprite(PaintGrayscaleTexture(color));
    }

    private static Color PaintGrayPixel(Color newColor, float value, float sourceSaturation, float alpha)
    {
        Color.RGBToHSV(newColor, out float hue, out float colorSaturation, out float colorValue);
        Color finalColor = Color.HSVToRGB(hue, sourceSaturation * colorSaturation, value * colorValue)
            .WithAlpha(alpha);
        return finalColor;
    }

    private static Texture2D PaintGrayscaleTexture(Color newColor) // give life to a grayscale image!!!
    {
        if (LightnessReferenceTexture.GetSize() != SaturationReferenceTexture.GetSize())
        {
            throw new InvalidDataException("Lightness/grayscale image is a different size from the saturation image");
        }
        
        Texture2D newTex = new Texture2D(LightnessReferenceTexture.width, LightnessReferenceTexture.height,
            TextureFormat.ARGB32, false, LinearColorSpace);

        var fillPixels = new Color[newTex.width * newTex.height];

        for (int i = 0; i < fillPixels.Length; i++)
        {
            fillPixels[i] = Color.clear;
        }

        newTex.SetPixels(fillPixels);

        for (int x = 0; x < LightnessReferenceTexture.width; x++)
        {
            for (int y = 0; y < LightnessReferenceTexture.height; y++)
            {
                var value = LightnessReferenceTexture.GetPixel(x, y).r;
                var alpha = LightnessReferenceTexture.GetPixel(x, y).a;
                var saturatedColor = SaturationReferenceTexture.GetPixel(x, y);
                Color.RGBToHSV(saturatedColor, out _, out float saturation, out _);
                newTex.SetPixel(x, y, PaintGrayPixel(newColor, value, saturation, alpha));
            }
        }

        newTex.Apply();

        return newTex;
    }

    public static Color GetRepresentationalColor(Texture2D texture)
    {
        Color pixel = texture.GetPixel(0, 0);
        if (texture.height > 3)
        {
            var verticalPositionToCheck = texture.height - 3;
            pixel = texture.GetPixel(0, verticalPositionToCheck);
        }
        return new Color(pixel.r, pixel.g, pixel.b, 1f);
    }
}