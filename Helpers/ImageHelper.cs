using System;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace Pacman.Helpers;

/// <summary>
/// Utility class for loading embedded images (AvaloniaResources) 
/// and converting them into renderable Bitmaps for the UI.
/// </summary>
public static class ImageHelper
{
    /// <summary>
    /// Loads an image from the Assets folder.
    /// </summary>
    /// <param name="assetPath">The relative path inside the Assets folder (e.g., "pacman-right/1.png").</param>
    /// <returns>An Avalonia Bitmap ready to be displayed in the view.</returns>
    /// <exception cref="Exception">Thrown when the asset cannot be found or the stream cannot be read.</exception>
    public static Bitmap LoadFromAssets(string assetPath)
    {
        var uri = new Uri($"avares://Pacman/Assets/{assetPath}");
        
        try
        {
            using var stream = AssetLoader.Open(uri);
            return new Bitmap(stream);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ERROR] Could not load asset: {uri}. Please check the file name and path.");
            Console.WriteLine($"Details: {ex.Message}");
            
            throw; 
        }
    }
}