using System.Numerics;
using Raylib_cs;
using SpriteForge.Core;
using SpriteForge.Entities.BaseType;

namespace SpriteForge.Entities;

public class NPC : Entity {
    public NPC(
        string name,
        int hp,
        int maxHp,
        bool isCollidable,
        bool isControllable,
        int x,
        int y,
        int z,
        int width,
        int height,
        float mass) :
        base(name, hp, maxHp, isCollidable, isControllable, x, y, z, width, height, mass) {
    }
    
    public override void Update(float deltaTime, Camera3D cam) {
        // NPC-specific update logic can be added here
        // For now, just call the base update method
        base.Update(deltaTime, cam);
    }
    
    public override void Render() {
        // NPC-specific render logic can be added here
        base.Render();
    }
}