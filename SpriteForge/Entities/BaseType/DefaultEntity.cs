using Raylib_cs;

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
        double width,
        double height)
        : base(name, hp, maxHp, isCollidable, isControllable, x, y,width, height) {
        // Initialize default entity properties if needed
    }

    public override void Update(float deltaTime) {
        // Default update logic for entities
    }

    public override void Render() {
        // Render a placeholder for unregistered entities
        Raylib.DrawRectangle(
            (int)X, (int)Y, (int)Width, (int)Height,
            Color.Red
        );
        Raylib.DrawRectangleLines(
            (int)X, (int)Y,
            (int)Width + 1,
            (int)Height + 1
            , Color.Blue
        );
    }
    
}