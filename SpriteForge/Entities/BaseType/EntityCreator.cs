using System.Reflection;
using SpriteForge.Config;

namespace SpriteForge.Entities.BaseType;

/// <summary>
/// The EntityCreator class serves as a creator for creating entities in the SpriteForge framework.
/// It allows for a fluid API to set various properties of the entity such as name, health points, position, size, and more.
/// It has a generic Create method to create different types of entities, such as Player or Enemy.
/// Use Create&lt;T&gt;(); to create an entity of type T, where T is a subclass of Entity.
/// </summary>
public class EntityCreator {
    private string _name = "Entity";
    private int _hp = 1;
    private int _maxHp = 1;
    private bool _isCollidable;
    private bool _isControllable;
    private int _width = 1, _height = 1;
    private double _x = Configuration.WorldCenterX;
    private double _y = Configuration.WorldCenterY;

    private readonly Dictionary<Type, Func<Entity>> _creators;
    private static readonly HashSet<Type> RegisteredTypes = [];

    /// <summary>
    /// Initiates a new instance of the EntityCreator class to create entities.
    /// </summary>
    /// <example>
    /// <code>
    /// Player p = new EntityCreator().SetName("Hero").Create&lt;Player&gt;();
    /// </code>
    /// </example>
    public EntityCreator() {
        _creators = new Dictionary<Type, Func<Entity>> {
            {typeof(Player), CreatePlayer},
            {typeof(Enemy), CreateEnemy},
            {typeof(DefaultEntity), CreateDefaultEntity}
        };
    }

    /// <summary>
    /// Sets the name of the entity.
    /// </summary>
    /// <param name="name">The name of the entity.</param>
    /// <returns>The current instance of EntityCreator</returns>
    public EntityCreator SetName(string name) { _name = name; return this; }
    
    /// <summary>
    /// Sets the health points (HP) of the entity.
    /// </summary>
    /// <param name="hp">This determines the Health-Points the Entity starts with.</param>
    /// <returns>The current instance of EntityCreator</returns>
    public EntityCreator SetHp(int hp) { _hp = hp; return this; }

    /// <summary>
    /// Sets the maximum health points (Max HP) of the entity.
    /// </summary>
    /// <param name="maxHp">This determines the maximum Health-Points an Entity starts with.</param>
    /// <returns>The current instance of EntityCreator</returns>
    public EntityCreator SetMaxHp(int maxHp) {
        _maxHp = maxHp;
        _hp = Math.Min(_hp, maxHp); // Ensure current HP does not exceed max HP
        return this;
    }
    
    /// <summary>
    /// Sets whether the entity is collidable.
    /// Default: false, which means the Entity can't collide with other Entities.
    /// </summary>
    /// <param name="collidable">This determines if the Entity is collidable.</param>
    /// <returns>The current instance of EntityCreator</returns>
    public EntityCreator SetCollidable(bool collidable) { _isCollidable = collidable; return this; }
    
    /// <summary>
    /// Sets whether the entity is controllable (e.g., player-controlled).
    /// Default: false, which means the Entity is not controllable.
    /// </summary>
    /// <param name="controllable">This determines if the Entity is controllable. Mostly used for playable Entities.</param>
    /// <returns>The current instance of EntityCreator</returns>
    public EntityCreator SetControllable(bool controllable) { _isControllable = controllable; return this; }

    /// <summary>
    /// Sets the position of the entity in a 2D space.
    /// Default is centered horizontally and vertically.
    /// </summary>
    /// <param name="x">This determines the X Position of the Entity.</param>
    /// <param name="y">This determines the Y Position of the Entity.</param>
    /// <returns>The current instance of EntityCreator</returns>
    public EntityCreator SetPosition(int x, int y) {
        _x = x;
        _y = y;
        return this;
    }

    /// <summary>
    /// Sets the size of the entity.
    /// </summary>
    /// <param name="width">This determines the width of the Entity.</param>
    /// <param name="height">This determines the height of the Entity.</param>
    /// <example>
    /// <code>
    /// .SetSize(5, 1); // Sets the size of the entity to 5 units wide and 1 unit tall.
    /// </code>
    /// </example>
    /// <returns>The current instance of EntityCreator</returns>
    public EntityCreator SetSize(int width, int height) {
        _width = width;
        _height = height;
        return this;
    }
    
    /// <summary>
    /// Creates a new instance of the Player entity using the current configuration of the EntityCreator.
    /// </summary>
    /// <returns>A new Player entity with the configured properties.</returns>
    private Player CreatePlayer() {
        return new Player(_name, _hp, _maxHp, _isCollidable, _isControllable, _x, _y, _width, _height);
    }

    /// <summary>
    /// Creates a new instance of the Enemy entity using the current configuration of the EntityCreator.
    /// </summary>
    /// <returns>A new Enemy entity with the configured properties.</returns>
    private Enemy CreateEnemy() {
        return new Enemy(_name, _hp, _maxHp, _isCollidable, _isControllable, _x, _y, _width, _height);
    }
    
    /// <summary>
    /// Creates a new instance of a Default entity using the current configuration of the EntityCreator.
    /// Only used if no specific entity type is found.
    /// </summary>
    /// <returns>A new DefaultEntity with the configured properties.</returns>
    private DefaultEntity CreateDefaultEntity() {
        return new DefaultEntity(_name, _hp, _maxHp, _isCollidable, _isControllable, _x, _y, _width, _height);
    }

    /// <summary>
    /// Registers a custom entity type for use with the Create&lt;T&gt;() method.
    /// Your class must extend <see cref="Entity"/> and have a compatible constructor.
    /// </summary>
    /// <typeparam name="T">The custom entity type.</typeparam>
    /// <returns>True if registration was successful, false otherwise</returns>
    /// <example>
    /// <code>
    /// EntityCreator.RegisterEntityType&lt;MyEntity&gt;();
    /// MyEntity entity = new EntityCreator().SetName("Goblin").Create&lt;MyEntity&gt;();
    /// </code>
    /// </example>
    public static bool RegisterEntityType<T>() where T : Entity {
        ConstructorInfo? ctor = typeof(T).GetConstructor([
            typeof(string), typeof(int), typeof(int),
            typeof(bool), typeof(bool),
            typeof(double), typeof(double),
            typeof(double), typeof(double)
        ]);

        if (ctor == null) {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[SpriteForge] ERROR:\nNo suitable constructor found for entity type '{typeof(T).Name}'.");
            Console.ResetColor();
            return false;
        }

        RegisteredTypes.Add(typeof(T));
        Console.WriteLine($"[SpriteForge] Registered entity type: {typeof(T).Name}");
        return true;
    }

    
    /// <summary>
    /// This method creates an entity of type T.
    /// So if you want to create a Player, you can call Create&lt;Player&gt;();
    /// So type T is anything that this Creator Class provides. If you want to create a custom Entity, you have to register it first with RegisterEntityType&lt;T&gt;().
    /// </summary>
    /// <typeparam name="T">This determines the type of the Entity that should be created.</typeparam>
    /// <returns>It returns the desired Entity type</returns>
    /// <exception cref="EntityTypeNotFound">If this exception occurs, SpriteForge will return a default Entity. It is rendered in Red to identify the not registered Entity.</exception>
    public Entity Create<T>() where T : Entity {

        if (_creators.TryGetValue(typeof(T), out var creator)) {
            return creator();
        }

        if (RegisteredTypes.Contains(typeof(T))) {
            ConstructorInfo? ctor = typeof(T).GetConstructor([
                typeof(string), typeof(int), typeof(int),
                typeof(bool), typeof(bool),
                typeof(double), typeof(double),
                typeof(double), typeof(double)
            ]);
            
            if (ctor != null) {
                return (Entity)ctor.Invoke([
                    _name, _hp, _maxHp,
                    _isCollidable, _isControllable,
                    _x, _y, _width, _height
                ]);
            }
        }
        
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"[SpriteForge] EntityTypeNotFound:\nWARNING: No creator registered for entity type {typeof(T).Name}. Returning DefaultEntity.");
        Console.WriteLine($"[SpriteForge] ToolTipp:\nSpriteForge doesn't know how to create '{typeof(T).Name}' yet.\nUse: EntityCreator.RegisterEntityType<{typeof(T).Name}>();");
        Console.ResetColor();

        return new DefaultEntity(
            _name,
            _hp,
            _maxHp,
            _isCollidable,
            _isControllable,
            _x,
            _y,
            _width,
            _height
        );
    }
}