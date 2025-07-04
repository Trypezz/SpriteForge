using Raylib_cs;
using SpriteForge.Entities.BaseType;

namespace SpriteForge.Entities;

public class Player : Entity {
    private int xp;
    private int maxXp;
    private int level;
    private int gold;
    private float movementSpeed = 200f; // Default movement speed
    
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
        xp = 0;
        maxXp = 100; // Default max XP for level up
        level = 1;
        gold = 0;
    }
    
    public override void Update(float deltaTime) {
        // Player-specific update logic
        if (IsControllable) {
            float dx = 0, dy = 0;
            if (Raylib.IsKeyDown(KeyboardKey.W) || Raylib.IsKeyDown(KeyboardKey.Up)) dy -= 1f;
            if (Raylib.IsKeyDown(KeyboardKey.S) || Raylib.IsKeyDown(KeyboardKey.Down)) dy += 1f;
            if (Raylib.IsKeyDown(KeyboardKey.A) || Raylib.IsKeyDown(KeyboardKey.Left)) dx -= 1f;
            if (Raylib.IsKeyDown(KeyboardKey.D) || Raylib.IsKeyDown(KeyboardKey.Right)) dx += 1f;
            
            // Normalize movement vector
            if (dx != 0 && dy != 0) {
                float inverse = 1f / (float)Math.Sqrt(2);
                dx *= inverse;
                dy *= inverse;
            }
            
            // Update position based on movement speed and delta time
            X += (int)(dx * movementSpeed * deltaTime);
            Y += (int)(dy * movementSpeed * deltaTime);
        }
        
        if (xp >= maxXp) {
            LevelUp();
        }
        
        // For default operations, call the base Update method
        base.Update(deltaTime);
    }
    
    public override void Render() {
        // Player-specific render logic
        base.Render();
        // Draw player sprite or representation
        Raylib.DrawRectangle(X, Y, Width, Height, Color.White);
        // Draw Hitbox for debugging
        Raylib.DrawRectangleLines(X, Y, Width + 1, Height + 1, Color.Red);
        
        // Example: Draw player stats
        Raylib.DrawText($"Player: {Name} | Level: {level} | HP: {Hp}/{MaxHp} | XP: {xp}/{maxXp} | Gold: {gold}", 125, 50, 20, Color.White);
    }
    
    public void GainXp(int amount) {
        if (amount < 0) return; // Prevent negative XP gain
        xp += amount;
        if (xp > maxXp) xp = maxXp; // Cap XP at maxXp
    }
    
    private void LevelUp() {
        level++;
        xp -= maxXp; // Reset XP after leveling up
        maxXp += 50; // Increase max XP for next level (example logic)
        Console.WriteLine($"{Name} leveled up to level {level}!");
    }
    
    public void AddGold(int amount) {
        if (amount < 0) return; // Prevent negative gold gain
        gold += amount;
    }
    
    public void SpendGold(int amount) {
        if (amount < 0 || amount > gold) return; // Prevent negative spending or overspending
        gold -= amount;
    }
    
    // Getters and Setters for Player-specific properties
    
    public int Xp {
        get => xp;
        set => xp = value < 0 ? 0 : value; // Prevent negative XP
    }
    
    public int MaxXp {
        get => maxXp;
        set => maxXp = value < 0 ? 0 : value; // Prevent negative max XP
    }
    
    public int Level {
        get => level;
        set => level = value < 1 ? 1 : value; // Prevent level below 1
    }
    
    public int Gold {
        get => gold;
        set => gold = value < 0 ? 0 : value; // Prevent negative gold
    }
}
