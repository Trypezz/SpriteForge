using System.Numerics;
using Raylib_cs;
using SpriteForge.Config;

namespace SpriteForge.Entities.BaseType;

/// <summary>
/// This is an abstract Entity Class. It is used to update and render Objects as Entites.
/// </summary>
public abstract class Entity {
    // Entity properties
    private string _name;
    private int _hp;
    private int _maxHp;
    private bool _isAlive;
    private bool _isCollidable;
    private bool _isControllable;
    
    // Position properties
    private int _x;
    private int _y;
    private int _z = 0; // Only for 3D Rendering, not used in 2D
    
    // Hitbox properties
    private int _width;
    private int _height;
    private Rectangle Hitbox => new Rectangle(_x, _y, _width, _height);
    
    protected Entity (string name, int hp, int maxHp, bool isCollidable, bool isControllable, int x, int y, int z, int width, int height) {
        _name = name;
        this._hp = hp;
        this._maxHp = maxHp;
        _isAlive = hp > 0;
        _isCollidable = isCollidable;
        _isControllable = isControllable;
        _x = x;
        _y = y;
        _z = z; // Not used in 2D, but can be useful for 3D entities
        _width = width;
        _height = height;
    }
    
    /// <summary>
    /// This is the Entity's base update loop to update specific things for every Entity.
    /// </summary>
    /// <param name="deltaTime"></param>
    public virtual void Update(float deltaTime) {
        // Default update logic, can be overridden by derived classes
    }
    
    
    /// <summary>
    /// This is the Entity's base Render loop. It renders base components of every Entity.
    /// </summary>
    public virtual void Render() {
        // Default render logic, can be overridden by derived classes
        if (Core.SpriteForge.Dimension == Core.GameDimension.ThreeD) {
            Vector3 center = new Vector3(
                _x + _width / 2f,
                _y + _height / 2f,
                _z + _width / 2f
            );
            Raylib.DrawCube(center, _width, _height, _width, Color.White);
            if (Configuration.EnableDebugMode) {
                Raylib.DrawCubeWires(center, _width + 1 , _height + 1, _width + 1, Color.Blue);
            }
        }
        else {
            Raylib.DrawRectangle(_x, _y , _width, _height, Color.White);
            if (Configuration.EnableDebugMode) {
                Raylib.DrawRectangleLines(X, Y, Width +1 , Height + 1, Color.Red);
            }
        }
        
        if (Configuration.EnableDebugMode && Core.SpriteForge.Dimension == Core.GameDimension.TwoD) {
            Raylib.DrawText($"PosX: {X} / PosY: {Y}", X, Y - 40, 10, Color.White);
        }
    }
    
    /// <summary>
    /// Renders 2D overlay elements after the 3D scene was drawn.
    /// </summary>
    /// <param name="camera">Current 3D camera</param>
    public virtual void RenderDebugInfos(Camera3D camera) {
        if (!Configuration.EnableDebugMode) return;

        if (Core.SpriteForge.Dimension == Core.GameDimension.ThreeD) {
            Vector3 aboveEntity = new Vector3(
                _x + _width / 2f,
                _y + _height + 5,
                _z
                );
            Vector2 screenPos = Raylib.GetWorldToScreen(aboveEntity, camera);

            // Use a fixed font size and offset in pixels for readability
            int fontSize = 24;

            Raylib.DrawText(
                $"PosX: {X} / PosY: {Y} / PosZ: {Z}",
                (int)screenPos.X - Configuration.WorldUnit,
                (int)screenPos.Y - Configuration.WorldUnit,
                fontSize,
                Color.White
            );
        }
    }
    
    /// <summary>
    /// This is the Entity's base OnCollision method. It's a simple collision check between Entities if both of them are collidable.
    /// </summary>
    /// <param name="other"></param>
    public virtual void OnCollision(Entity other) {
        // Default collision logic, can be overridden by derived classes
        if (!_isAlive || !_isCollidable) return;
        if (Raylib.GetCollisionRec(this.Hitbox, other.Hitbox).Width > 0) {
            Console.WriteLine($"{_name} collided with {other.Name}");
        }
    }
    
    // Getters and Setters
    
    public string Name {
        get => _name;
        set => _name = value;
    }
    
    public int Hp {
        get => _hp;
        set {
            _hp = value;
            _isAlive = _hp > 0;
        }
    }
    
    public int MaxHp {
        get => _maxHp;
        set => _maxHp = value;
    }
    
    public bool IsAlive {
        get => _isAlive;
        set => _isAlive = value;
    }
    
    public bool IsCollidable {
        get => _isCollidable;
        set => _isCollidable = value;
    }
    
    public bool IsControllable {
        get => _isControllable;
        set => _isControllable = value;
    }
    
    public int X {
        get => _x;
        set => _x = value;
    }
    
    public int Y {
        get => _y;
        set => _y = value;
    }
    
    public int Z {
        get => _z;
        set => _z = value; // Not used in 2D, but can be useful for 3D entities
    }
    
    public int Width {
        get => _width;
        set => _width = value;
    }
    
    public int Height {
        get => _height;
        set => _height = value;
    }
}
