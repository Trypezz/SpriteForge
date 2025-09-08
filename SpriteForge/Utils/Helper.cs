using System.Numerics;
using Raylib_cs;
using SpriteForge.Config;
using SpriteForge.Entities.BaseType;

namespace SpriteForge.Config.Utils;

/// <summary>
/// Utility class for common helper methods used throughout SpriteForge.
/// </summary>
public static class Helper {
    
    internal class Ui {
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

        public static void DrawTextCenterTop(string text, int fontsize, Color color) {
            int textWidth = Raylib.MeasureText(text, fontsize);
            int screenX = Configuration.CenterX - textWidth / 2;
            int screenY = Configuration.CenterY - fontsize / 2;
            Raylib.DrawText(text, screenX, screenY / 5, fontsize, color);
        }
    }
    
    internal class Utility {
        /// <summary>
        /// This returns the Players position in the World
        /// </summary>
        /// <returns>Vector3 with the Players position</returns>
        public static Vector3 GetEntityCenter3D(Entity entity) {
            float depth = entity.Width; // Is only a cube at the moment.
            return new Vector3(
                (float)entity.X + entity.Width * 0.5f,
                (float)entity.Y + entity.Height * 0.5f,
                (float)entity.Z + depth * 0.5f
            );
        }

        /// <summary>
        /// This returns the Players position in the World
        /// </summary>
        /// <returns>Vector2 with the Player position</returns>
        public static Vector2 GetEntityCenter2D(Entity entity) {
            return new Vector2(
                (float)entity.X + entity.Width * 0.5f,
                (float)entity.Y + entity.Height * 0.5f
            );
        }
    }
}