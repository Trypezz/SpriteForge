using System.Numerics;
using Raylib_cs;
using SpriteForge.Core;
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
        base.Render();
        if (Core.SpriteForge.Dimension == Core.GameDimension.ThreeD) {
            Raylib.DrawCubeWires(new Vector3(X, Y, Z), Width + 1, Height + 1, Width + 1 , Color.Green);
        }
        else {
            Raylib.DrawRectangle(X, Y, Width, Height, Color.Pink);
            Raylib.DrawRectangleLines(X, Y, Width + 1, Height + 1, Color.Red);
        }
    }
}