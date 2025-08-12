using System.Numerics;
using Raylib_cs;
using SpriteForge.Config;
using SpriteForge.Config.Core;

namespace SpriteForge.Entities.BaseType;

/// <summary>
/// This is an abstract Entity Class. It is used to update and render Objects as Entities.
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
    private double _x;
    private double _y;
    private double _z = 0; // Only for 3D Rendering, not used in 2D
    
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
    private double _jumpHeight = 0f; // Force applied when jumping, can be adjusted for different effects
    
    /// <summary>
    /// This is a simple ground check to determine if the Entity is on the ground. It is used to prevent jumping when not on the ground.
    /// </summary>
    private bool _isOnGround; // Simple ground check, can be improved with actual collision detection
    
    /// <summary>
    /// This is the weight of the Entity. It is used for physics calculations, such as gravity and jumping.
    /// </summary>
    private double _weight; // weight of the entity, can be used for physics calculations
    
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
    private Rectangle Hitbox => new Rectangle((int)_x, (int)_y, _width, _height);
    
    /// <summary>
    /// This is the Entity's Base Constructor. It initializes the Entity with basic properties such as name, health, position, size, and physics properties.
    /// </summary>
    protected Entity (string name, int hp, int maxHp, bool isCollidable, bool isControllable, double x, double y, double z, int width, int height, double jumpforce, double weight) {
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
        _verticalVelocity = -0.5; // Initialize vertical velocity
        _gravity = Configuration.Gravity; // Set gravity from configuration
        _jumpHeight = jumpforce;
        _weight = weight; // Set mass for physics calculations
    }

    /// <summary>
    /// This is the Entity's base update loop to update specific things for every Entity.
    /// </summary>
    /// <param name="deltaTime"></param>
    public virtual void Update(float deltaTime, Camera3D cam) {
        // Default update logic, can be overridden by derived classes
        if (Core.Dimension == GameDimension.ThreeD) {
            HandleGravity(deltaTime);
        }
    }


    /// <summary>
    /// This is the Entity's base Render loop. It renders base components of every Entity.
    /// </summary>
    public virtual void Render() {
        // Default render logic, can be overridden by derived classes
        if (Core.Dimension == GameDimension.ThreeD) {
            Vector3 center = new Vector3(
                (float)(_x + _width / 2f),
                (float)(_y + _height / 2f),
                (float)(_z + _width / 2f)
            );
            Raylib.DrawCube(center, _width, _height, _width, _color);
            if (Configuration.EnableDebugMode) {
                Raylib.DrawCubeWires(center, _width + 1 , _height + 1, _width + 1, Color.Blue);
            }
        }
        else {
            Raylib.DrawRectangle((int)_x, (int)_y , _width, _height, _color);
            if (Configuration.EnableDebugMode) {
                Raylib.DrawRectangleLines((int)X, (int)Y, Width +1 , Height + 1, Color.Red);
            }
        }
        
        if (Configuration.EnableDebugMode && Core.Dimension == GameDimension.TwoD) {
            Raylib.DrawText($"PosX: {X} / PosY: {Y}", (int)X, (int)Y - 40, 10, Color.White);
        }
    }
    
    /// <summary>
    /// Renders 2D overlay elements after the 3D scene was drawn.
    /// </summary>
    /// <param name="camera">Current 3D camera</param>
    public virtual void RenderDebugInfos(Camera3D camera) {
        if (!Configuration.EnableDebugMode) return;

        if (Core.Dimension == GameDimension.ThreeD) {
            Vector3 aboveEntity = new Vector3(
                (float)(_x + _width / 2f),
                (float)(_y + _height + 5),
                (float)_z
                );
            Vector2 screenPos = Raylib.GetWorldToScreen(aboveEntity, camera);

            // Use a fixed font size and offset in pixels for readability
            int fontSize = 24;
            if (IsOnGround()) {
                VerticalVelocity = 0; // Reset vertical velocity when on the ground
            }

            Raylib.DrawText(
                $"PosX: {X:F2} / PosY: {Y:F2} / PosZ: {Z:F2} / Speed: {VerticalVelocity:F2}",
                (int)screenPos.X * 10,
                (int)screenPos.Y,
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
        if (Core.Dimension == GameDimension.TwoD) {
            if (Raylib.GetCollisionRec(this.Hitbox, other.Hitbox).Width > 0) {
                Console.WriteLine($"{_name} collided with {other.Name}");
                BlockPath(other);
            }
        }
        // 3D Collision Detection
        else {
            // For 3D, we use a more complex collision detection
            
            // Here we calculate the distance between the centers of the two entities
            Vector3 thisCenter = new Vector3((float)_x + _width / 2f, (float)_y + _height / 2f, (float)_z + _width / 2f);
            
            // Assuming other entity has the same properties for simplicity
            Vector3 otherCenter = new Vector3((float)other.X + other.Width / 2f, (float)other.Y + other.Height / 2f, (float)other.Z + other.Width / 2f);
            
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
        if (Core.Dimension == GameDimension.TwoD) {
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
        if (!Core.EnableGravity) {
            VerticalVelocity = 0;
            return;
        }

        if (IsOnGround()) {
            VerticalVelocity = 0;
            Y = 0;
            return;
        }

        double gravity = Configuration.Gravity;
        double luft = 1.2041;
        
        double airResistanceCoefficient = luft * 1.5 * 1;

        double dragForce = (airResistanceCoefficient * VerticalVelocity * VerticalVelocity) / 2;

        if (VerticalVelocity < 0) {
            dragForce = -dragForce;
        }

        double acceleration = (_weight * gravity - dragForce) / _weight;

        VerticalVelocity += acceleration * deltaTime;
        Y -= VerticalVelocity * deltaTime;

        if (Y < 0) {
            Y = 0;
            VerticalVelocity = 0;
        }
    }



    protected bool IsOnGround() {
        return Y <= 0;
    }
    
    // Getters and Setters
    public Color Color {
        get => _color;
        set => _color = value; // Used for rendering
    }
    
    public double Mass {
        get => _weight;
        set => _weight = value; // Used for physics calculations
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
    
    public double X {
        get => _x;
        set => _x = value;
    }
    
    public double Y {
        get => _y;
        set => _y = value;
    }
    
    public double Z {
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

    public double JumpHeight {
        get => _jumpHeight;
        set => _jumpHeight = value; // Used for jumping effects
    }
}
