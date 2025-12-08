using Raylib_cs;
using SpriteForge.Config;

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
    private Rectangle Hitbox => new Rectangle((int)X, (int)Y, (int)Width, (int)Height);
    
    /// <summary>
    /// This is the Entity's Base Constructor. It initializes the Entity with basic properties such as name, health, position, size, and physics properties.
    /// </summary>
    protected Entity (string name, int hp, int maxHp, bool isCollidable, bool isControllable, double x, double y, double width, double height) {
        Name = name;
        this._hp = hp;
        this.MaxHp = maxHp;
        IsAlive = hp > 0;
        IsCollidable = isCollidable;  
        IsControllable = isControllable;
        X = x;
        Y = y;
        Width = width;
        Height = height;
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
        Raylib.DrawRectangleRec(new Rectangle((float)X, (float)Y, (float)Width, (float)Height), Color);
        if (Configuration.IsDebug) {
            Raylib.DrawRectangleLines((int)X, (int)Y, (int)Width , (int)Height, Color.Red);
        }
    }
    
    /// <summary>
    /// This is the Entity's base OnCollision method. It first checks if a collision id possible and then handles the collision logic.
    /// </summary>
    /// <param name="other"></param>
    public virtual void OnCollision(Entity other) {
        // Default collision logic, can be overridden by derived classes
        if (!IsAlive || !IsCollidable || !other.IsCollidable || !other.IsAlive) return;
        
        // 2D Collision Detection
        if (Raylib.GetCollisionRec(this.Hitbox, other.Hitbox).Width > 0) {
            Console.WriteLine($"{Name} collided with {other.Name}");
            BlockPath(other);
        }
        
    }
    
    /// <summary>
    /// This method blocks the path of the entity when a collision occurs.
    /// </summary>
    /// <param name="other"></param>
    private void BlockPath(Entity other) {
        // TODO: Implement path blocking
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
    /// This is the Entity's Width. It is used to determine the size of the Entity and their Hitbox in the game world.
    /// </summary>
    public double Width { get; set; }

    /// <summary>
    /// This is the Entity's Height. It is used to determine the size of the Entity and their Hitbox in the game world.
    /// </summary>
    public double Height { get; set; }
}
