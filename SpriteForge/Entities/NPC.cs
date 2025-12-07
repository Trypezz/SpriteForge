using SpriteForge.Entities.BaseType;

namespace SpriteForge.Entities;

public class NPC : Entity {
    public NPC(
        string name,
        int hp,
        int maxHp,
        bool isCollidable,
        bool isControllable,
        double x,
        double y,
        int width,
        int height,
        double jumpforce,
        double weight) :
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
    }
}