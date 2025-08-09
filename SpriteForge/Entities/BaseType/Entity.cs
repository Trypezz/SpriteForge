using System.Numerics;
using Raylib_cs;
using SpriteForge.Config;
using SpriteForge.Config.Core;

namespace SpriteForge.Config.Entities.BaseType;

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
    /// <summary>
    /// Vertical velocity for gravity effects. It is used to simulate falling and jumping.
    /// </summary>
    private double _verticalVelocity; // Vertical velocity for gravity effects
    
    /// <summary>
    /// This is the gravity constant used for the Entity. It is used to simulate gravity effects on the Entity.
    /// </summary>
    private double _gravity = 0; // Gravity constant, can be adjusted for different effects
    
    /// <summary>
    /// This is the jump force applied to the Entity when jumping. It is used to simulate jumping effects.
    /// </summary>
    private double _jumpForce = 0f; // Force applied when jumping, can be adjusted for different effects
    
    /// <summary>
    /// This is a simple ground check to determine if the Entity is on the ground. It is used to prevent jumping when not on the ground.
    /// </summary>
    private bool _isOnGround; // Simple ground check, can be improved with actual collision detection
    
    /// <summary>
    /// This is the mass of the Entity. It is used for physics calculations, such as gravity and jumping.
    /// </summary>
    private double _mass; // Mass of the entity, can be used for physics calculations
    
    // Hitbox properties
    /// <summary>
    /// This is the Entity's Width. It is used to determine the size of the Entity and their Hitbox in the game world.
    /// </summary>
    private int _width;
    
    /// <summary>
    /// This is the Entity's Height. It is used to determine the size of the Entity and their Hitbox in the game world.
    /// </summary>
    private int _height;
    
    /// <summary>
    /// This is the Entity's Hitbox. It is used to determine the collision area of the Entity in the game world.
    /// </summary>
    private Rectangle Hitbox => new Rectangle(_x, _y, _width, _height);
    
    /// <summary>
    /// This is the Entity's Base Constructor. It initializes the Entity with basic properties such as name, health, position, size, and physics properties.
    /// </summary>
    protected Entity (string name, int hp, int maxHp, bool isCollidable, bool isControllable, int x, int y, int z, int width, int height, double mass) {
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
        _verticalVelocity = 0; // Initialize vertical velocity
        _gravity = Configuration.GravityG; // Set gravity from configuration
        _jumpForce = Configuration.JumpForce; // Set jump force from configuration
        _mass = mass; // Set mass for physics calculations
    }

    /// <summary>
    /// This is the Entity's base update loop to update specific things for every Entity.
    /// </summary>
    /// <param name="deltaTime"></param>
    public virtual void Update(float deltaTime, Camera3D cam) {
        // Default update logic, can be overridden by derived classes
        if (SpriteForge.Core.Dimension == GameDimension.ThreeD) {
            HandleGravity(deltaTime);
        }
    }


    /// <summary>
    /// This is the Entity's base Render loop. It renders base components of every Entity.
    /// </summary>
    public virtual void Render() {
        // Default render logic, can be overridden by derived classes
        if (SpriteForge.Core.Dimension == Core.GameDimension.ThreeD) {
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
        
        if (Configuration.EnableDebugMode && SpriteForge.Core.Dimension == GameDimension.TwoD) {
            Raylib.DrawText($"PosX: {X} / PosY: {Y}", X, Y - 40, 10, Color.White);
        }
    }
    
    /// <summary>
    /// Renders 2D overlay elements after the 3D scene was drawn.
    /// </summary>
    /// <param name="camera">Current 3D camera</param>
    public virtual void RenderDebugInfos(Camera3D camera) {
        if (!Configuration.EnableDebugMode) return;

        if (SpriteForge.Core.Dimension == GameDimension.ThreeD) {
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
                (int)screenPos.X - SpriteForge.Core.WorldUnit * 4,
                (int)screenPos.Y - SpriteForge.Core.WorldUnit,
                fontSize,
                Color.White
            );
        }
    }
    
    /// <summary>
    /// This is the Entity's base OnCollision method. It first checks if a collision id possible and then handles the collision logic.
    /// </summary>
    /// <param name="other"></param>
    public virtual void OnCollision(Entity other) {
        // Default collision logic, can be overridden by derived classes
        if (!_isAlive || !_isCollidable || !other.IsCollidable || !other.IsAlive) return;
        
        // 2D Collision Detection
        if (SpriteForge.Core.Dimension == GameDimension.TwoD) {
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
    
    /// <summary>
    /// This method blocks the path of the entity when a collision occurs.
    /// </summary>
    /// <param name="other"></param>
    private void BlockPath(Entity other) {
        if (SpriteForge.Core.Dimension == GameDimension.TwoD) {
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
    private void HandleGravity(float deltaTime) {
        double gravityMult = 1; // Reset gravity multiplier for every update
        if (!IsOnGround) {
            gravityMult = (Configuration.GravityG + Mass) * Configuration.Gravity; // Increase gravity multiplier when in air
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
    
    public double Mass {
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
    
    public double VerticalVelocity {
        get => _verticalVelocity;
        set => _verticalVelocity = value; // Used for jumping and gravity effects
    }
    
    public double Gravity {
        get => _gravity;
        set => _gravity = value; // Used for gravity effects
    }

    public double JumpForce {
        get => _jumpForce;
        set => _jumpForce = value; // Used for jumping effects
    }
}
