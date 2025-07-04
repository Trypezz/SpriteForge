using SpriteForge.Entities.BaseType;

namespace SpriteForge.Entities;

public class NPC : Entity {
    public NPC(string name, int hp, int maxHp, bool isCollidable, bool isControllable, int x, int y, int width, int height) :
        base(name, hp, maxHp, isCollidable, isControllable, x, y, width, height) {
    }
}