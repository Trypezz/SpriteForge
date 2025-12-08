using System.Numerics;
using Raylib_cs;
using SpriteForge.Config;
using SpriteForge.Entities.BaseType;

namespace SpriteForge.Entities;

public class Player : Entity {
    private int _xp;
    private int _maxXp;
    private int _level;
    private int _gold;
    private float _movementSpeed = 15f; // Default movement speed
    
    // Physics properties
    private bool _isFlying = false;
    
    public Player(
        string name,
        int hp,
        int maxHp,
        bool isCollidable,
        bool isControllable,
        double x,
        double y,
        double width,
        double height)
        : base(name, hp, maxHp, isCollidable, isControllable, x, y, width, height) {
        InitPlayer();
    }
    
    private void InitPlayer() {
        _xp = 0;
        _maxXp = 100; // Default max XP for level up
        _level = 1;
        _gold = 0;
    }
    
    public override void Update(float deltaTime) {
        // Player-specific update logic
        float dx = 0, dy = 0;
        
        
        // 2D movement logic
        if (Raylib.IsKeyDown(KeyboardKey.W) || Raylib.IsKeyDown(KeyboardKey.Up)) dy -= _movementSpeed;
        if (Raylib.IsKeyDown(KeyboardKey.S) || Raylib.IsKeyDown(KeyboardKey.Down)) dy += _movementSpeed;
        if (Raylib.IsKeyDown(KeyboardKey.A) || Raylib.IsKeyDown(KeyboardKey.Left)) dx -= _movementSpeed;
        if (Raylib.IsKeyDown(KeyboardKey.D) || Raylib.IsKeyDown(KeyboardKey.Right)) dx += _movementSpeed;

        X += dx * deltaTime;
        Y += dy * deltaTime;
        
        
        // Clamp player position to the world boundaries
        X = Math.Clamp(X, 0, Configuration.WorldWidth - Width);
        Y = Math.Clamp(Y, 0, Configuration.WorldHeight - Height);
        
        if (_xp >= _maxXp) {
            LevelUp();
        }
        
        // For default operations, call the base Update method
        base.Update(deltaTime);
    }
    
    public override void Render() {
        // Player-specific render logic
        base.Render();
    }

    public override void OnCollision(Entity other) {
        // Player-specific collision logic
        base.OnCollision(other);
    }
    
    public void GainXp(int amount) {
        if (amount < 0) return; // Prevent negative XP gain
        _xp += amount;
        if (_xp > _maxXp) _xp = _maxXp; // Cap XP at maxXp
    }
    
    private void LevelUp() {
        _level++;
        _xp -= _maxXp; // Reset XP after leveling up
        _maxXp += 50; // Increase max XP for next level (example logic)
        Console.WriteLine($"{Name} leveled up to level {_level}!");
    }

    public bool IsFlying() {
        return _isFlying;
    }
    
    public void AddGold(int amount) {
        if (amount < 0) return; // Prevent negative gold gain
        _gold += amount;
    }
    
    public void SpendGold(int amount) {
        if (amount < 0 || amount > _gold) return; // Prevent negative spending or overspending
        _gold -= amount;
    }
    
    // Getters and Setters for Player-specific properties
    
    public int Xp {
        get => _xp;
        set => _xp = value < 0 ? 0 : value; // Prevent negative XP
    }
    
    public int MaxXp {
        get => _maxXp;
        set => _maxXp = value < 0 ? 0 : value; // Prevent negative max XP
    }
    
    public int Level {
        get => _level;
        set => _level = value < 1 ? 1 : value; // Prevent level below 1
    }
    
    public int Gold {
        get => _gold;
        set => _gold = value < 0 ? 0 : value; // Prevent negative gold
    }
}
