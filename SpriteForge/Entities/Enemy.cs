using SpriteForge.Config.Entities.BaseType;

namespace SpriteForge.Config.Entities;

public class Enemy(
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
    double mass)
    : Entity(name, hp, maxHp, isCollidable, isControllable, x, y, z, width, height, mass) {
    // Initialize enemy-specific properties if needed
}