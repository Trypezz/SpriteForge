using System.Numerics;
using Raylib_cs;
using SpriteForge.Config.Entities.BaseType;
using SpriteForge.Config.Core;

namespace SpriteForge.Config.Entities;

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
        double jumpforce,
        double mass) :
        base(name, hp, maxHp, isCollidable, isControllable, x, y, z, width, height, jumpforce, mass) {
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