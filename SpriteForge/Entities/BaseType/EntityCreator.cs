using System.Reflection;
using SpriteForge.Config;

namespace SpriteForge.Entities.BaseType;

/// <summary>
/// The EntityCreator class serves as a builder for creating entities in the SpriteForge framework.
/// It allows for a fluid API to set various properties of the entity such as name, health points, position, size, and more.
/// It has a generic Build method to create different types of entities, such as Player or Enemy.
/// Use Build&lt;T&gt;(); to create an entity of type T, where T is a subclass of Entity.
/// <para></para>
/// Currently supported Types:
/// <para>Player</para> Enemy
/// </summary>
public class EntityCreator {
    private string _name = "Entity";
    private int _hp = 1;
    private int _maxHp = 1;
    private bool _isCollidable = true;
    private bool _isControllable = false;
    private int _width = 50, _height = 50;
    private int _x = 0, _y = 0;

    private bool _hasCustomPos = false;

    private readonly Dictionary<Type, Func<Entity>> _builders;
    private static readonly HashSet<Type> _registeredTypes = new();

    public EntityCreator() {
        _builders = new Dictionary<Type, Func<Entity>> {
            {typeof(Player), () => BuildPlayer()},
            {typeof(Enemy), () => BuildEnemy()}
        };
    }

    /// <summary>
    /// Sets the name of the entity.
    /// </summary>
    /// <param name="name"></param>
    /// <returns>The current instance of EntityCreator</returns>
    public EntityCreator SetName(string name) { _name = name; return this; }
    
    /// <summary>
    /// Sets the health points (HP) of the entity.
    /// </summary>
    /// <param name="hp"></param>
    /// <returns>The current instance of EntityCreator</returns>
    public EntityCreator SetHp(int hp) { _hp = hp; return this; }
    
    /// <summary>
    /// Sets the maximum health points (Max HP) of the entity.
    /// </summary>
    /// <param name="maxHp"></param>
    /// <returns>The current instance of EntityCreator</returns>
    public EntityCreator SetMaxHp(int maxHp) { _maxHp = maxHp; return this; }
    
    /// <summary>
    /// Sets whether the entity is collidable.
    /// </summary>
    /// <param name="collidable"></param>
    /// <returns>The current instance of EntityCreator</returns>
    public EntityCreator SetCollidable(bool collidable) { _isCollidable = collidable; return this; }
    
    /// <summary>
    /// Sets whether the entity is controllable (e.g., player-controlled).
    /// </summary>
    /// <param name="controllable"></param>
    /// <returns>The current instance of EntityCreator</returns>
    public EntityCreator SetControllable(bool controllable) { _isControllable = controllable; return this; }

    /// <summary>
    /// Sets the position of the entity.
    /// </summary>
    /// <param name="x"></param>
    /// <param name="y"></param>
    /// <returns>The current instance of EntityCreator</returns>
    public EntityCreator SetPosition(int x, int y) {
        _x = x;
        _y = y;
        _hasCustomPos = true;
        return this;
    }
    
    /// <summary>
    /// Sets the size of the entity.
    /// </summary>
    /// <param name="width"></param>
    /// <param name="height"></param>
    /// <returns>The current instance of EntityCreator</returns>
    public EntityCreator SetSize(int width, int height) { _width = width; _height = height; return this; }
    
    private Player BuildPlayer() {
        return new Player(_name, _hp, _maxHp, _isCollidable, _isControllable, _x, _y, _width, _height);
    }

    private Enemy BuildEnemy() {
        return new Enemy(_name, _hp, _maxHp, _isCollidable, _isControllable, _x, _y, _width, _height);
    }

    /// <summary>
    /// Registers a custom entity type for use with the Build&lt;T&gt;() method.
    /// Your class must extend Entity and have a compatible constructor.
    /// </summary>
    /// <typeparam name="T">The custom entity type</typeparam>
    /// <returns>True if registration was successful, false otherwise</returns>
    public static bool RegisterEntityType<T>() where T : Entity {
        ConstructorInfo? ctor = typeof(T).GetConstructor([
            typeof(string), typeof(int), typeof(int),
            typeof(bool), typeof(bool),
            typeof(int), typeof(int), typeof(int), typeof(int)
        ]);

        if (ctor == null) {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[SpriteForge] ERROR:\nNo suitable constructor found for entity type '{typeof(T).Name}'.");
            Console.ResetColor();
            return false;
        }

        _registeredTypes.Add(typeof(T));
        Console.WriteLine($"[SpriteForge] Registered entity type: {typeof(T).Name}");
        return true;
    }

    
    /// <summary>
    /// This method builds an entity of type T.
    /// So if you want to build a Player, you can call Build&lt;Player&gt;();
    /// So type T is anything that this Creator Class provides
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <returns>It returns the desired Entity type</returns>
    /// <exception cref="EntityTypeNotFound">If this exception occurs, SpriteForge will return a null type to prevent crashing.</exception>
    public T Build<T>() where T : Entity {
        if (!_hasCustomPos) {
            _x = Configuration.WindowWidth / 2 - _width / 2;
            _y = Configuration.WindowHeight / 2 - _height / 2;
        }

        if (_builders.TryGetValue(typeof(T), out var builder)) {
            return (T)builder();
        }

        if (_registeredTypes.Contains(typeof(T))) {
            ConstructorInfo? ctor = typeof(T).GetConstructor([
                typeof(string), typeof(int), typeof(int),
                typeof(bool), typeof(bool),
                typeof(int), typeof(int), typeof(int), typeof(int)
            ]);
            
            if (ctor != null) {
                return (T)ctor.Invoke([
                    _name, _hp, _maxHp,
                    _isCollidable, _isControllable,
                    _x, _y, _width, _height
                ]);
            }
        }
        
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"[SpriteForge] EntityTypeNotFound:\nWARNING: No builder registered for entity type {typeof(T).Name}.");
        Console.ResetColor();

        return null;
    }
}