using Raylib_cs;
using SpriteForge.Config;

namespace SpriteForge.Config.Utils;

/// <summary>
/// Utility class for common helper methods used throughout SpriteForge.
/// </summary>
public static class Helper {
    
    /// <summary>
    /// This method draws centered text on the screen.
    /// </summary>
    /// <param name="text">The desired Text</param>
    /// <param name="fontsize">The desired FontSize</param>
    /// <param name="color">The desired Color</param>
    public static void DrawCenteredText(string text, int fontsize, Color color) {
        int textWidth = Raylib.MeasureText(text, fontsize);
        int screenX = Configuration.CenterX - textWidth / 2;
        int screenY = Configuration.CenterY - fontsize / 2;
        Raylib.DrawText(text, screenX, screenY, fontsize, color);
    }
}