using System.Numerics;
using Raylib_cs;
using SpriteForge.Config.Core;

namespace SpriteForge.Entities.BaseType;

/// <summary>
/// This is a fallback Entity Class. It is used when the requested Entity type is not registered.
/// It provides default properties and a specific rendering method to prevent null references and to identify unregistered entities in the Environment.
/// </summary>
public class DefaultEntity : Entity {
    public DefaultEntity(
        string name,
        int hp,
        int maxHp,
        bool isCollidable,
        bool isControllable,
        double x,
        double y,
        double z,
        int width,
        int height,
        double jumpforce,
        double weight)
        : base(name, hp, maxHp, isCollidable, isControllable, x, y, z, width, height, jumpforce, weight) {
        // Initialize default entity properties if needed
    }

    public override void Update(float deltaTime, Camera3D cam) {
        // Default update logic for entities
    }

    public override void Render() {
        // Render a placeholder for unregistered entities
        if (SpriteForge.Core.Dimension == GameDimension.ThreeD) {
            Raylib.DrawCube(
                new Vector3((float)X + Width / 2f, (float)Y + Height / 2f, (float)Z + Width / 2f),
                Width, Height, Width,
                Color.Red
            );
            Raylib.DrawCubeWires(
                new Vector3((float)X + Width / 2f, (float)Y + Height / 2f, (float)Z + Width / 2f),
                Width + 1, Height + 1, Width + 1,
                Color.Blue
            );
        } else {
            Raylib.DrawRectangle(
                (int)X, (int)Y, Width, Height,
                Color.Red
            );
            Raylib.DrawRectangleLines(
                (int)X, (int)Y,
                Width + 1,
                Height + 1
                , Color.Blue
            );
        }
    }
    
}