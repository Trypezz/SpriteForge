using Raylib_cs;

namespace SpriteForge.Entities.BaseType;

/// <summary>
/// This is an abstract Entity Class. It is used to update and render Objects as Entites.
/// </summary>
public abstract class Entity {
    // Entity properties
    private string _name;
    private int hp;
    private int maxHp;
    private bool _isAlive;
    private bool _isCollidable;
    private bool _isControllable;
    
    // Position properties
    private int _x;
    private int _y;
    
    // Hitbox properties
    private int _width;
    private int _height;
    private Rectangle Hitbox => new Rectangle(_x, _y, _width, _height);
    
    protected Entity (string name, int hp, int maxHp, bool isCollidable, bool isControllable, int x, int y, int width, int height) {
        _name = name;
        this.hp = hp;
        this.maxHp = maxHp;
        _isAlive = hp > 0;
        _isCollidable = isCollidable;
        _isControllable = isControllable;
        _x = x;
        _y = y;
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
        get => hp;
        set {
            hp = value;
            _isAlive = hp > 0;
        }
    }
    
    public int MaxHp {
        get => maxHp;
        set => maxHp = value;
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
    
    public int Width {
        get => _width;
        set => _width = value;
    }
    
    public int Height {
        get => _height;
        set => _height = value;
    }
}
