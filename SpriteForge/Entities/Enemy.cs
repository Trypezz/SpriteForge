using SpriteForge.Entities.BaseType;

namespace SpriteForge.Entities;

public class Enemy(
    string name,
    int hp,
    int maxHp,
    bool isCollidable,
    bool isControllable,
    double x,
    double y,
    double width,
    double height)
    : Entity(name, hp, maxHp, isCollidable, isControllable, x, y, width, height) {
    // Initialize enemy-specific properties if needed
}