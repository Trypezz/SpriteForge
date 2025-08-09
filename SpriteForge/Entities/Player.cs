using System.Numerics;
using Raylib_cs;
using SpriteForge.Config;
using SpriteForge.Config.Core;
using SpriteForge.Config.Entities.BaseType;

namespace SpriteForge.Config.Entities;

public class Player : Entity {
    private int _xp;
    private int _maxXp;
    private int _level;
    private int _gold;
    private float _movementSpeed = 200f; // Default movement speed
    
    // Physics properties
    private bool _isFlying = false;
    private float _lastSpacePressTime = 0f;
    private int _spacePressCount = 0;
    private const float DoublePressThreshold = 0.3f; // Time in seconds to consider a double press
    
    public Player(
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
        double mass)
        : base(name, hp, maxHp, isCollidable, isControllable, x, y, z, width, height, jumpforce, mass) {
        InitPlayer();
    }
    
    private void InitPlayer() {
        _xp = 0;
        _maxXp = 100; // Default max XP for level up
        _level = 1;
        _gold = 0;
    }
    
    public override void Update(float deltaTime, Camera3D cam) {
        // Player-specific update logic
        float dx = 0, dy = 0;

        if (SpriteForge.Core.Dimension == GameDimension.ThreeD) {
            Vector3 forward = Vector3.Normalize(new Vector3(cam.Target.X - cam.Position.X, 0, cam.Target.Z - cam.Position.Z));
            Vector3 right = Vector3.Normalize(Vector3.Cross(forward, Vector3.UnitY));
            Vector3 moveDir = Vector3.Zero;

            if (Raylib.IsKeyDown(KeyboardKey.W) || Raylib.IsKeyDown(KeyboardKey.Up)) moveDir += forward;
            if (Raylib.IsKeyDown(KeyboardKey.S) || Raylib.IsKeyDown(KeyboardKey.Down)) moveDir -= forward;
            if (Raylib.IsKeyDown(KeyboardKey.A) || Raylib.IsKeyDown(KeyboardKey.Left)) moveDir -= right;
            if (Raylib.IsKeyDown(KeyboardKey.D) || Raylib.IsKeyDown(KeyboardKey.Right)) moveDir += right;
            
            // Handle flying/jumping mode
            if (Raylib.IsKeyPressed(KeyboardKey.Space)) {
                if (IsOnGround() && !_isFlying) {
                    HandleJump();
                }
                if (Configuration.EnableDebugMode) {
                    HandleDoubleSpace();
                }
                
            }
            
            if (_isFlying) {
                SpriteForge.Core.EnableGravity = false;
                HandleFlying(deltaTime);
            }
            else {
                SpriteForge.Core.EnableGravity = true;
            }
            
            // Remove Y movement from controls; let physics handle Y
            if (moveDir != Vector3.Zero) {
                moveDir = Vector3.Normalize(moveDir);
            }

            X += (int)(moveDir.X * _movementSpeed * deltaTime);
            Z += (int)(moveDir.Z * _movementSpeed * deltaTime);
            // Do not update Y here!
        }
        else {
            // 2D movement logic
            if (Raylib.IsKeyDown(KeyboardKey.W) || Raylib.IsKeyDown(KeyboardKey.Up)) dy -= _movementSpeed * deltaTime;
            if (Raylib.IsKeyDown(KeyboardKey.S) || Raylib.IsKeyDown(KeyboardKey.Down)) dy += _movementSpeed * deltaTime;
            if (Raylib.IsKeyDown(KeyboardKey.A) || Raylib.IsKeyDown(KeyboardKey.Left)) dx -= _movementSpeed * deltaTime;
            if (Raylib.IsKeyDown(KeyboardKey.D) || Raylib.IsKeyDown(KeyboardKey.Right)) dx += _movementSpeed * deltaTime;

            X += (int)dx;
            Y += (int)dy;
        }
        
        // Clamp player position to the world boundaries
        X = Math.Clamp(X, 0, Configuration.WorldWidth - Width);
        Y = Math.Clamp(Y, 0, Configuration.WorldHeight - Height);
        if (SpriteForge.Core.Dimension == GameDimension.ThreeD) {
            Z = Math.Clamp(Z, 0, Configuration.WorldDepth - Width); // Only for 3D
        }
        
        if (_xp >= _maxXp) {
            LevelUp();
        }
        
        // For default operations, call the base Update method
        base.Update(deltaTime, cam);
    }

    private void HandleJump() {
        VerticalVelocity = JumpForce; // Apply jump force
    }

    private void HandleDoubleSpace() {
        double currentTime = Raylib.GetTime();
        if (currentTime - _lastSpacePressTime <= DoublePressThreshold) {
            _spacePressCount++;
        }
        else {
            _spacePressCount = 1; // Reset count if time exceeded
        }

        _lastSpacePressTime = (float)currentTime;

        if (_spacePressCount == 2) {
            _isFlying = !_isFlying; // Toggle flying mode on double space press
            Console.WriteLine($"[SpriteForge] Player is flying: {_isFlying}");
            _spacePressCount = 0; // Reset count after toggling
            VerticalVelocity = 0; // Reset vertical velocity when toggling flying
        }
    }

    private void HandleFlying(float deltaTime) {
        if (Raylib.IsKeyDown(KeyboardKey.Space)) {
            Y += (int)(_movementSpeed * deltaTime); // Move up when flying
        }
        else if (Raylib.IsKeyDown(KeyboardKey.LeftShift)) {
            Y -= (int)(_movementSpeed * deltaTime); // Move down when flying
        }
    }
    
    public override void Render() {
        // Player-specific render logic
        base.Render();
    }

    public override void RenderDebugInfos(Camera3D camera) {
        base.RenderDebugInfos(camera);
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
