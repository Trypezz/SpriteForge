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
    double z,
    int width,
    int height,
    double jumpforce,
    double weight)
    : Entity(name, hp, maxHp, isCollidable, isControllable, x, y, z, width, height, jumpforce, weight) {
    // Initialize enemy-specific properties if needed
}