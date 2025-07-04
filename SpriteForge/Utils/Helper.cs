using Raylib_cs;
using SpriteForge.Config;

namespace SpriteForge.Utils;

public static class Helper {
    public static void DrawCenteredText(string text, int fontsize, Color color) {
        int textWidth = Raylib.MeasureText(text, fontsize);
        int screenX = Configuration.CenterX - textWidth / 2;
        int screenY = Configuration.CenterY - fontsize / 2;
        Raylib.DrawText(text, screenX, screenY, fontsize, color);
    }
}