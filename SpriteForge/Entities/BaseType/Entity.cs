using System.Numerics;
using Raylib_cs;
using SpriteForge.Config;
using SpriteForge.Core;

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
    private Color _color = Color.White; // Default color for rendering, can be changed by derived classes
    
    // Position properties
    private int _x;
    private int _y;
    private int _z = 0; // Only for 3D Rendering, not used in 2D
    
    // gravity properties
    private float _verticalVelocity; // Vertical velocity for gravity effects
    private float _gravity = 0f; // Gravity constant, can be adjusted for different effects
    private float _jumpForce = 0f; // Force applied when jumping, can be adjusted for different effects
    private bool _isOnGround; // Simple ground check, can be improved with actual collision detection
    private float _mass; // Mass of the entity, can be used for physics calculations
    
    // Hitbox properties
    private int _width;
    private int _height;
    private Rectangle Hitbox => new Rectangle(_x, _y, _width, _height);
    
    protected Entity (string name, int hp, int maxHp, bool isCollidable, bool isControllable, int x, int y, int z, int width, int height, float mass) {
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
        _isOnGround = false; // Initialize ground state
        _verticalVelocity = 0f; // Initialize vertical velocity
        _gravity = Configuration.Gravity; // Set gravity from configuration
        _jumpForce = Configuration.JumpForce; // Set jump force from configuration
        _mass = mass; // Set mass for physics calculations
    }

    /// <summary>
    /// This is the Entity's base update loop to update specific things for every Entity.
    /// </summary>
    /// <param name="deltaTime"></param>
    public virtual void Update(float deltaTime, Camera3D cam) {
        // Default update logic, can be overridden by derived classes
        if (Core.SpriteForge.Dimension == GameDimension.ThreeD) {
            handleGravity(deltaTime);
        }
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
            Raylib.DrawCube(center, _width, _height, _width, _color);
            if (Configuration.EnableDebugMode) {
                Raylib.DrawCubeWires(center, _width + 1 , _height + 1, _width + 1, Color.Blue);
            }
        }
        else {
            Raylib.DrawRectangle(_x, _y , _width, _height, _color);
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
            if (IsOnGround) {
                VerticalVelocity = 0; // Reset vertical velocity when on the ground
            }

            Raylib.DrawText(
                $"PosX: {X} / PosY: {Y} / PosZ: {Z} / Speed: {VerticalVelocity / 64}",
                (int)screenPos.X - Configuration.WorldUnit * 4,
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
        if (!_isAlive || !_isCollidable || !other.IsCollidable || !other.IsAlive) return;
        
        // 2D Collision Detection
        if (Core.SpriteForge.Dimension == GameDimension.TwoD) {
            if (Raylib.GetCollisionRec(this.Hitbox, other.Hitbox).Width > 0) {
                Console.WriteLine($"{_name} collided with {other.Name}");
                BlockPath(other);
            }
        }
        // 3D Collision Detection
        else {
            // For 3D, we use a more complex collision detection
            
            // Here we calculate the distance between the centers of the two entities
            Vector3 thisCenter = new Vector3(_x + _width / 2f, _y + _height / 2f, _z + _width / 2f);
            
            // Assuming other entity has the same properties for simplicity
            Vector3 otherCenter = new Vector3(other.X + other.Width / 2f, other.Y + other.Height / 2f, other.Z + other.Width / 2f);
            
            // Calculate the distance between the two centers
            float distance = Vector3.Distance(thisCenter, otherCenter);
            float combinedRadius = (_width + other.Width) / 2f; // Assuming both entities are cubes for simplicity
            
            // Check if the distance is less than the combined radius of the two entities
            if (distance < combinedRadius) {
                Console.WriteLine($"{_name} collided with {other.Name}");
                BlockPath(other);
            }
        }
    }
    
    private void BlockPath(Entity other) {
        if (Core.SpriteForge.Dimension == GameDimension.TwoD) {
            // TODO: Implement 2D collision blocking logic
        }
        else {
            // TODO: Implement 3D collision blocking logic
        }
    }
    
    /// <summary>
    /// This method handles gravity effects on the entity.
    /// </summary>
    /// <param name="deltaTime"></param>

    private void handleGravity(float deltaTime) {
        float gravityMult = 1f; // Reset gravity multiplier for normal physics
        if (!IsOnGround) {
            gravityMult = (Configuration.Gravity + Mass) * 5f; // Increase gravity multiplier when not flying
        }

        VerticalVelocity -= gravityMult * deltaTime;
        Y += (int)(VerticalVelocity * deltaTime); // Apply vertical movement

        if (Y < 0) {
            Y = 0; // Prevent going below ground level
            VerticalVelocity = 0; // Reset vertical velocity when hitting the ground
            IsOnGround = true; // Player is on the ground
        }
    }
    
    // Getters and Setters
    
    public Color Color {
        get => _color;
        set => _color = value; // Used for rendering
    }
    
    public float Mass {
        get => _mass;
        set => _mass = value; // Used for physics calculations
    }
    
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
    
    public bool IsOnGround {
        get => _isOnGround;
        set => _isOnGround = value; // Used for jumping and gravity effects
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
    
    public float VerticalVelocity {
        get => _verticalVelocity;
        set => _verticalVelocity = value; // Used for jumping and gravity effects
    }
    
    public float Gravity {
        get => _gravity;
        set => _gravity = value; // Used for gravity effects
    }

    public float JumpForce {
        get => _jumpForce;
        set => _jumpForce = value; // Used for jumping effects
    }
}
