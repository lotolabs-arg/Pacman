using System;
using System.Collections.Generic;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace Pacman.Helpers;

/// <summary>
/// Optimized utility class for loading and caching image assets.
/// Ensures images are loaded into RAM only once and reused to improve rendering performance.
/// </summary>
public static class ImageHelper
{
    private static readonly Dictionary<string, Bitmap> _cache = new();

    /// <summary>
    /// Retrieves a bitmap image from the asset folder. 
    /// If the image has been requested previously, it returns the cached instance instead of accessing the disk.
    /// </summary>
    /// <param name="assetPath">The relative path to the image asset (e.g., "ghosts/blinky/blinky-down.png").</param>
    /// <returns>The loaded or cached <see cref="Bitmap"/>.</returns>
    /// <exception cref="Exception">Thrown if the asset cannot be found or loaded.</exception>
    public static Bitmap LoadFromAssets(string assetPath)
    {
        if (_cache.TryGetValue(assetPath, out var cachedBitmap))
        {
            return cachedBitmap;
        }

        var uri = new Uri($"avares://Pacman/Assets/{assetPath}");
        
        try
        {
            using var stream = AssetLoader.Open(uri);
            var bitmap = new Bitmap(stream);

            _cache[assetPath] = bitmap;
            
            return bitmap;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ERROR] Could not load asset: {uri}. Details: {ex.Message}");
            throw; 
        }
    }
}