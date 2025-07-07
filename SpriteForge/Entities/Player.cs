using System.Numerics;
using Raylib_cs;
using SpriteForge.Config;
using SpriteForge.Core;
using SpriteForge.Entities.BaseType;

namespace SpriteForge.Entities;

public class Player : Entity {
    private int _xp;
    private int _maxXp;
    private int _level;
    private int _gold;
    private float _movementSpeed = 200f; // Default movement speed
    
    public Player(
        string name,
        int hp,
        int maxHp,
        bool isCollidable,
        bool isControllable,
        int x,
        int y,
        int width,
        int height)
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
        if (IsControllable) {
            float dx = 0, dy = 0, dz = 0;

            if (Core.SpriteForge.Dimension == Core.GameDimension.ThreeD) {
                if (Raylib.IsKeyDown(KeyboardKey.Q)) dy += 1f; // Move up Y (Up in 3D)
                if (Raylib.IsKeyDown(KeyboardKey.E)) dy -= 1f; // Move down Y (Down in 3D)
                if (Raylib.IsKeyDown(KeyboardKey.A) || Raylib.IsKeyDown(KeyboardKey.Left)) dx -= 1f; // Move left X
                if (Raylib.IsKeyDown(KeyboardKey.D) || Raylib.IsKeyDown(KeyboardKey.Right)) dx += 1f; // Move right X
                if (Raylib.IsKeyDown(KeyboardKey.S)|| Raylib.IsKeyDown(KeyboardKey.Down)) dz -= 1f; // Move Down Z (Backward in 3D)
                if (Raylib.IsKeyDown(KeyboardKey.W)|| Raylib.IsKeyDown(KeyboardKey.Up)) dz += 1f; // Move Up Z (Forward in 3D)
            }
            else {
                if (Raylib.IsKeyDown(KeyboardKey.W) || Raylib.IsKeyDown(KeyboardKey.Up)) dy -= 1f;
                if (Raylib.IsKeyDown(KeyboardKey.S) || Raylib.IsKeyDown(KeyboardKey.Down)) dy += 1f;
                if (Raylib.IsKeyDown(KeyboardKey.A) || Raylib.IsKeyDown(KeyboardKey.Left)) dx -= 1f;
                if (Raylib.IsKeyDown(KeyboardKey.D) || Raylib.IsKeyDown(KeyboardKey.Right)) dx += 1f;
            }
            
            // Normalize movement vector
            float length = (float) Math.Sqrt(dx * dx + dy * dy + dz * dz);
            if (length > 1) {
                dx /= length;
                dy /= length;
                dz /= length;
            }
            
            // Update position based on movement speed and delta time
            X += (int)(dx * _movementSpeed * deltaTime);
            Y += (int)(dy * _movementSpeed * deltaTime);
            Z += (int)(dz * _movementSpeed * deltaTime); // Only for 3D
            
            // Clamp player position to the world boundaries
            X = Math.Clamp(X, 0, Configuration.WorldWidth - Width);
            Y = Math.Clamp(Y, 0, Configuration.WorldHeight - Height);
            if (Core.SpriteForge.Dimension == Core.GameDimension.ThreeD)
                Z = Math.Clamp(Z, 0, Configuration.WorldDepth);
        }
        
        if (_xp >= _maxXp) {
            LevelUp();
        }
        
        // For default operations, call the base Update method
        base.Update(deltaTime);
    }
    
    public override void Render() {
        // Player-specific render logic
        base.Render();
        if (Core.SpriteForge.Dimension == Core.GameDimension.ThreeD) {
            Raylib.DrawCubeWires(new Vector3(X, Y, Z), Width + 1 , Height + 1, Width + 1, Color.Blue);
        }
        else {
            Raylib.DrawRectangle(X, Y, Width, Height, Color.White);
            Raylib.DrawRectangleLines(X, Y, Width +1 , Height + 1, Color.Red);
            Raylib.DrawText($"Level: {Level} XP: {Xp}/{MaxXp} Gold: {Gold}", X, Y - 20, 10, Color.White);
        }
    }

    public override void RenderDebugInfos(Camera3D camera) {
        base.RenderDebugInfos(camera);
        if (Core.SpriteForge.Dimension == GameDimension.ThreeD) {
            Vector2 screenPos = Raylib.GetWorldToScreen(new Vector3(X, Y, Z), camera);
            Raylib.DrawText($"Level: {Level} XP: {Xp}/{MaxXp} Gold: {Gold}", (int)screenPos.X, (int)screenPos.Y - Height - 40, 10, Color.White);
        }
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
