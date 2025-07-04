using Raylib_cs;
using SpriteForge.Entities.BaseType;

namespace SpriteForge.Entities;

public class NPC : Entity {
    public NPC(string name, int hp, int maxHp, bool isCollidable, bool isControllable, int x, int y, int width, int height) :
        base(name, hp, maxHp, isCollidable, isControllable, x, y, width, height) {
    }
    
    public override void Update(float deltaTime) {
        // NPC-specific update logic can be added here
        // For now, just call the base update method
        base.Update(deltaTime);
    }
    
    public override void Render() {
        // NPC-specific render logic can be added here
        // Draw player sprite or representation
        Raylib.DrawRectangle(X, Y, Width, Height, Color.Pink);
        // Draw Hitbox for debugging
        Raylib.DrawRectangleLines(X, Y, Width + 1, Height + 1, Color.Red);
        // For now, just call the base render method
        base.Render();
    }
}