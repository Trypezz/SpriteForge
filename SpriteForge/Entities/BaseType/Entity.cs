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
    private int _hp;

    // Position properties

    // gravity properties

    // Hitbox properties

    /// <summary>
    /// This is the Entity's Hitbox. It is used to determine the collision area of the Entity in the game world.
    /// </summary>
    private Rectangle Hitbox => new Rectangle((int)X, (int)Y, Width, Height);
    
    /// <summary>
    /// This is the Entity's Base Constructor. It initializes the Entity with basic properties such as name, health, position, size, and physics properties.
    /// </summary>
    protected Entity (string name, int hp, int maxHp, bool isCollidable, bool isControllable, double x, double y, double z, int width, int height, double jumpforce, double weight) {
        Name = name;
        this._hp = hp;
        this.MaxHp = maxHp;
        IsAlive = hp > 0;
        IsCollidable = isCollidable;
        IsControllable = isControllable;
        X = x;
        Y = y;
        Z = z; // Not used in 2D, but can be useful for 3D entities
        Width = width;
        Height = height;
        VerticalVelocity = -0.5; // Initialize vertical velocity
        Gravity = Configuration.Gravity; // Set gravity from configuration
        JumpHeight = jumpforce;
        Mass = weight; // Set mass for physics calculations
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
                (float)(X + Width / 2f),
                (float)(Y + Height / 2f),
                (float)(Z + Width / 2f)
            );
            Raylib.DrawCube(center, Width, Height, Width, Color);
            if (Configuration.EnableDebugMode) {
                Raylib.DrawCubeWires(center, Width , Height, Width, Color.Blue);
            }
        }
        else {
            Raylib.DrawRectangleRec(new Rectangle((float)X, (float)Y, Width, Height), Color);
            if (Configuration.EnableDebugMode) {
                Raylib.DrawRectangleLines((int)X, (int)Y, Width , Height, Color.Red);
            }
        }
        
        // Under construction
        /*
        if (Configuration.EnableDebugMode && Core.Dimension == GameDimension.TwoD) {
            Raylib.DrawText($"PosX: {X} / PosY: {Y}", (int)X, (int)Y - 40, 10, Color.White);
        }
        */
    }
    
    /// <summary>
    /// Renders 2D overlay elements after the 3D scene was drawn.
    /// </summary>
    /// <param name="camera">Current 3D camera</param>
    public virtual void RenderDebugInfos(Camera3D camera) {
        if (!Configuration.EnableDebugMode) return;

        // Under construction
        
        /*
        if (Core.Dimension == GameDimension.ThreeD) {
            Vector3 aboveEntity = new Vector3(
                (float)(_x + _width / 2f),
                (float)(_y + _height + 5),
                (float)_z
            );
            Vector2 screenPos = Raylib.GetWorldToScreen(aboveEntity, camera);

            string text =
                $"PosX: {X:F2} / PosY: {Y:F2} / PosZ: {Z:F2} / Speed: {VerticalVelocity:F2}";

            Raylib.DrawText(text, (int)screenPos.X, (int)screenPos.Y, 24, Color.White);
        }
        */
    }
    
    /// <summary>
    /// This is the Entity's base OnCollision method. It first checks if a collision id possible and then handles the collision logic.
    /// </summary>
    /// <param name="other"></param>
    public virtual void OnCollision(Entity other) {
        // Default collision logic, can be overridden by derived classes
        if (!IsAlive || !IsCollidable || !other.IsCollidable || !other.IsAlive) return;
        
        // 2D Collision Detection
        if (Core.Dimension == GameDimension.TwoD) {
            if (Raylib.GetCollisionRec(this.Hitbox, other.Hitbox).Width > 0) {
                Console.WriteLine($"{Name} collided with {other.Name}");
                BlockPath(other);
            }
        }
        // 3D Collision Detection
        else {
            // For 3D, we use a more complex collision detection
            
            // Here we calculate the distance between the centers of the two entities
            Vector3 thisCenter = new Vector3((float)X + Width / 2f, (float)Y + Height / 2f, (float)Z + Width / 2f);
            
            // Assuming other entity has the same properties for simplicity
            Vector3 otherCenter = new Vector3((float)other.X + other.Width / 2f, (float)other.Y + other.Height / 2f, (float)other.Z + other.Width / 2f);
            
            // Calculate the distance between the two centers
            float distance = Vector3.Distance(thisCenter, otherCenter);
            float combinedRadius = (Width + other.Width) / 2f; // Assuming both entities are cubes for simplicity
            
            // Check if the distance is less than the combined radius of the two entities
            if (distance < combinedRadius) {
                Console.WriteLine($"{Name} collided with {other.Name}");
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

        if (IsOnGround() && VerticalVelocity >= 0) {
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

        double acceleration = (-gravity - dragForce / Mass);

        VerticalVelocity += acceleration * deltaTime;
        Y += VerticalVelocity * deltaTime;

        if (Y <= 0) {
            Y = 0;
            if (VerticalVelocity < 0) VerticalVelocity = 0;
        }
    }



    protected bool IsOnGround() {
        return Y <= 0;
    }
    
    // Getters and Setters
    private Color Color {
        get;
        set;
        // Used for rendering
    } = Color.White;

    /// <summary>
    /// This is the weight of the Entity. It is used for physics calculations, such as gravity and jumping.
    /// </summary>
    private double Mass {
        get;
        set;
        // Used for physics calculations
    }

    /// <summary>
    /// This is the Entity's Name. It returns the Entity's name.
    /// </summary>
    /// /// <returns>The name as a string</returns>
    protected string Name { get; set; }

    /// <summary>
    /// The Entity's HP check. It returns the HP and sets the 'Is-Alive'-Flag if its HP reaches 0.
    /// </summary>
    /// <returns>The integer HP</returns>
    public int Hp {
        get => _hp;
        set {
            _hp = value;
            IsAlive = _hp > 0;
        }
    }
    
    /// <summary>
    /// This is the Entity's MaxHP. It's used for giving a maximum amount of health.
    /// </summary>
    /// <returns>The integer MaxHp</returns>
    public int MaxHp { get; set; }

    /// <summary>
    /// This is the 'Is-Alive'-Flag for the Entity. It's used to check if the Entity has its HP above 0. 
    /// </summary>
    /// <returns>boolean if Entity is alive</returns>
    private bool IsAlive { get; set; }

    /// <summary>
    /// This is the 'Collidable'-Flag for the Entity. It determines if an Entity is able to collide with other things.
    /// </summary>
    private bool IsCollidable { get; set; }

    /// <summary>
    /// This is the 'Controllable'-Flag for the Entity. It determines if an Entity is controllable or not.
    /// </summary>
    public bool IsControllable { get; set; }

    /// <summary>
    /// This is the Entity's X-Position.
    /// </summary>
    public double X { get; protected set; }

    /// <summary>
    /// This is the Entity's Y-Position.
    /// </summary>
    public double Y { get; protected set; }

    /// <summary>
    /// This is the Entity's Z-Position.
    /// It's only used in the 3D-Environment.
    /// </summary>
    public double Z {
        get;
        set;
    } = 0;

    /// <summary>
    /// This is the Entity's Width. It is used to determine the size of the Entity and their Hitbox in the game world.
    /// </summary>
    public int Width { get; set; }

    /// <summary>
    /// This is the Entity's Height. It is used to determine the size of the Entity and their Hitbox in the game world.
    /// </summary>
    public int Height { get; set; }

    /// <summary>
    /// Vertical velocity for gravity effects. It is used to simulate falling and jumping.
    /// </summary>
    protected double VerticalVelocity {
        get;
        set;
    }

    /// <summary>
    /// This is the gravity constant used for the Entity. It is used to simulate gravity effects on the Entity.
    /// </summary>
    public double Gravity {
        get;
        set;
    } = 0;

    /// <summary>
    /// This is the jump force applied to the Entity when jumping. It is used to simulate jumping effects.
    /// </summary>
    protected double JumpHeight {
        get;
        set;
    } = 0f;
}
