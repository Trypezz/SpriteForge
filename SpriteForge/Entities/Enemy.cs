using SpriteForge.Entities.BaseType;

namespace SpriteForge.Entities;

public class Enemy(
    string name,
    int hp,
    int maxHp,
    bool isCollidable,
    bool isControllable,
    int x,
    int y,
    int width,
    int height)
    : Entity(name, hp, maxHp, isCollidable, isControllable, x, y, width, height) {
    // Initialize enemy-specific properties if needed
}