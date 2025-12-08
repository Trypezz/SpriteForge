using System.Numerics;
using Raylib_cs;
using SpriteForge.Config;
using SpriteForge.Entities;
using SpriteForge.Entities.BaseType;
using SpriteForge.Config.Utils;

namespace SpriteForge;

/// <summary>
/// The SpriteForge class serves as the main class for initializing and managing a window.
/// It provides functions for configuring window parameters, FPS display, and low-level logs.
/// All values are provided by the SpriteForgeInitializer
/// </summary>
public class Core {
    private string _os = Environment.OSVersion.ToString();
    
    private int _windowHeight;
    private int _windowWidth;
    private readonly string _windowTitle;
    private int _targetFps;
    private bool _showFps;
    private readonly bool _fullscreen;
    // This is mostly for experienced users
    private bool _enableLowLevelLogs;

    private Camera2D _camera2D;
    
    private readonly int _worldWidth;
    private readonly int _worldHeight;
    private readonly bool _vsync;
    private Player? _player;
    
    private const float CameraMovementSpeed = 30f; // How fast the cam moves
    private const float Sharpness = 10f; // How smooth the cam moves.

    private bool _camera2DInitialized;
    
    // Game related stuff
    private readonly List<Entity> _entities = [];

    /// <summary>
    /// Initialize a SpriteForge-Window with custom values.
    /// </summary>
    public Core(int windowWidth, int windowHeight, string windowTitle, int targetFps, bool showFps, bool enableLowLevelLogs,
        int worldWidth, int worldHeight, bool vsync, bool fullscreen) {
        _targetFps = targetFps;
        _showFps = showFps;
        _enableLowLevelLogs = enableLowLevelLogs;
        
        // World related stuff
        _worldWidth = worldWidth;
        _worldHeight = worldHeight;

        // Window related stuff
        _windowWidth = windowWidth;
        _windowHeight = windowHeight;
        _windowTitle = windowTitle;
        _vsync = vsync;
        _fullscreen = fullscreen;
        
        InitSpriteForge();
    }

    /// <summary>
    /// Runs SpriteForge with set values
    /// <para>
    /// Default if none are set
    /// </para>
    /// </summary>
    public void Run() {
        if (_entities.Count > 0) {
            Console.WriteLine("\n[SpriteForge] Entities: " + _entities.Count + "\n");
        }
        else {
            Console.WriteLine("\n[SpriteForge] Entities: 0\n");
        }
        while (!Raylib.WindowShouldClose()) {
            if (Raylib.IsKeyPressed(KeyboardKey.Escape)) {
                Raylib.WindowShouldClose();
            }
            float deltaTime = Raylib.GetFrameTime();

            Update(deltaTime);
            Render();
        }

        ShutdownSpriteForge();
    }
    
    /// <summary>
    /// Initialize SpriteForge with the set values
    /// <para>Initialize the Window</para>
    /// <para>Initialize AudioDevice</para>
    /// <para>Set the Target FPS</para>
    /// </summary>
    private void InitSpriteForge() {
        if (_os.ToLowerInvariant().StartsWith("unix")) {
            _os = "Linux " + _os;
        }
        
        PrintBanner();
        Console.WriteLine("[SpriteForge] Initiating SpriteForge...");
        Console.WriteLine("[SpriteForge] OS: " + _os);
        if (!_enableLowLevelLogs) {
            Console.WriteLine("[SpriteForge] Low-Level-Logs: Disabled");
            Raylib.SetTraceLogLevel(TraceLogLevel.None);
        }
        else {
            Console.WriteLine("[SpriteForge] Low-Level-Logs: Enabled");
        }
        
        if (_vsync) {
            Raylib.SetConfigFlags(ConfigFlags.VSyncHint);
            Console.WriteLine("[SpriteForge] VSync: Enabled");
        }
        else {
            Console.WriteLine("[SpriteForge] VSync: Disabled");
        }
        
        
        Raylib.InitWindow(_windowWidth, _windowHeight, _windowTitle);
        
        if (_fullscreen) {
            _windowWidth = Raylib.GetMonitorWidth(0);
            _windowHeight = Raylib.GetMonitorHeight(0);
            Raylib.SetWindowSize(_windowWidth, _windowHeight);
            Raylib.ToggleFullscreen();
            Console.WriteLine("[SpriteForge] Fullscreen: Enabled");
        }
        else {
            Console.WriteLine("[SpriteForge] Fullscreen: Disabled");
        }
        
        Console.WriteLine("[SpriteForge] Window Initialized");
        Console.WriteLine("[SpriteForge] Window Dimensions: " + _windowWidth + "x" + _windowHeight);
        Console.WriteLine("[SpriteForge] Window Title: " + _windowTitle);
        Raylib.InitAudioDevice();
        Console.WriteLine("[SpriteForge] Audio Initialized");
        Raylib.SetTargetFPS(_targetFps);
        Console.WriteLine("[SpriteForge] TargetFPS: " + _targetFps);

        Vector2 cameraOffset = new Vector2(_windowWidth * 0.5f, _windowHeight * 0.5f);
        Vector2 cameraTarget = _player != null ? Helper.Utility.GetEntityCenter2D(_player) : new Vector2(Configuration.WorldCenterX, Configuration.WorldCenterY);

        _camera2D = new Camera2D {
            Offset = cameraOffset,
            Target = cameraTarget,
            Rotation = 0,
            Zoom = 25f
        };
    }

    /// <summary>
    /// Updates everything in every frame depending on the DeltaTime
    /// </summary>
    /// <param name="deltaTime">We need DeltaTime to not bound our Game to the FPS.</param>
    private void Update(float deltaTime) {
        float framerateFix = 1f - MathF.Exp(-Sharpness * deltaTime);
        foreach (Entity entity in _entities.OfType<Entity>()) {
            entity.Update(deltaTime);
            if (entity is not Player) continue;
            HandleCam2D(framerateFix);
        }
        for (int i = 0; i < _entities.Count; i++) {
            for (int j = i + 1; j < _entities.Count; j++) {
                Entity a = _entities[i];
                Entity b = _entities[j];
                a.OnCollision(b);
            }
        }
        UpdateCamera(deltaTime);
    }

    /// <summary>
    /// This handles the Camera for 2D Environments
    /// </summary>
    /// <param name="framerateFix"></param>
    private void HandleCam2D(float framerateFix) { 
        if (_player == null) return;
        Vector2 playerPosition = Helper.Utility.GetEntityCenter2D(_player);
        if (!_camera2DInitialized) {
            _camera2D.Target = playerPosition;
        }
                
        _camera2D.Target = Vector2.Lerp(_camera2D.Target, playerPosition, framerateFix);
                
        _camera2DInitialized = true;
    }
    
    /// <summary>
    /// Updates the Camera depending on the Player's position
    /// </summary>
    private void UpdateCamera(float deltaTime) {
        float framerateFix = 1f - MathF.Exp(-Sharpness * deltaTime);
        if (_player == null) {
            Vector2 movement = Vector2.Zero;
            if (Raylib.IsKeyDown(KeyboardKey.W) || Raylib.IsKeyDown(KeyboardKey.Up)) movement.Y -= 1f;
            if (Raylib.IsKeyDown(KeyboardKey.S) || Raylib.IsKeyDown(KeyboardKey.Down)) movement.Y += 1f;
            if (Raylib.IsKeyDown(KeyboardKey.A) || Raylib.IsKeyDown(KeyboardKey.Left)) movement.X -= 1f;
            if (Raylib.IsKeyDown(KeyboardKey.D) || Raylib.IsKeyDown(KeyboardKey.Right)) movement.X += 1f;
            if (movement.Length() > 1f) movement = Vector2.Normalize(movement);

            _camera2D.Target += movement * CameraMovementSpeed * deltaTime;

            float wheel = Raylib.GetMouseWheelMove();
            if (wheel == 0) return;
            float zoom = _camera2D.Zoom + wheel * 0.1f;
            _camera2D.Zoom = Math.Clamp(zoom, 0.1f, 10f);

            return;
        }
        
        Vector2 target = new Vector2(
            (float)(_player.X + _player.Width / 2f),
            (float)(_player.Y + _player.Height / 2f)
        );

        _camera2D.Target = Vector2.Lerp(_camera2D.Target, target, framerateFix);
    }

    /// <summary>
    /// Renders the contents of the window
    /// </summary>
    private void Render() {
        Raylib.BeginDrawing();
        Raylib.ClearBackground(Color.DarkGray);
        
        Raylib.BeginMode2D(_camera2D);
        foreach (Entity entity in _entities) {
            if (entity == null) {
                ShowEntityError();
                continue;
            }
            entity.Render();
        }

        if (Configuration.IsDebug) {
            DrawWorldGrid2D();
        }

        Raylib.EndMode2D();
        
        if (_showFps) {
            Raylib.DrawFPS((int)(_windowWidth * 0.02), (int)(_windowHeight * 0.02));
        }
        
        Raylib.EndDrawing();
    }

    /// <summary>
    /// Initiate the Shutdown Process of SpriteForge
    /// <para>Closes AudioDevice</para>
    /// <para>Closes Window</para>
    /// </summary>
    private static void ShutdownSpriteForge() {
        Console.WriteLine("[SpriteForge] Initiating Shutdown...");
        Raylib.CloseAudioDevice();
        Console.WriteLine("[SpriteForge] Audio Disabled");
        Raylib.CloseWindow();
        Console.WriteLine("[SpriteForge] Shutdown successfully");
    }
    
    // Game related stuff
    /// <summary>
    /// Adds an entity to the game
    /// </summary>
    /// <param name="entity">The single Entity you want to add to SpriteForge.</param>
    public void AddEntity(Entity entity) {
        _entities.Add(entity);
        if (entity is Player p) {
            _player = p;
        }
    }

    /// <summary>
    /// Adds multiple entities to the game at once
    /// </summary>
    /// <param name="entitiesToAdd">Here you can add multiple Entities at once.</param>
    /// <example>
    /// <code>
    /// // You can add multiple entities like this:
    /// spriteForge.AddEntities(entity1, entity2);
    /// spriteForge.AddEntities(entity1, entity2, entity3);
    /// // Or you can also use an array:
    /// spriteForge.AddEntities(new Entity[] { entity1, entity2, entity3 });
    /// </code>
    /// </example>
    public void AddEntities(params Entity[] entitiesToAdd) {
        foreach (Entity entity in entitiesToAdd) {
            _entities.Add(entity);
            if (entity is Player p) {
                _player = p;
            }
        }
    }

    /// <summary>
    /// Removes an entity from the game
    /// <para>Perhaps it's dead or something...</para>
    /// </summary>
    /// <param name="entity"></param>
    public void RemoveEntity(Entity entity) {
        _entities.Remove(entity);
    }

    public void RemoveEntities(params Entity[] entitiesToRemove) {
        foreach (Entity entity in entitiesToRemove) {
            _entities.Remove(entity);
        }
    }
    
    // Getter and Setter

    /// <summary>
    /// This is for the experienced user!
    /// <para>This shows low-level-logs provided by Raylib</para>
    /// </summary>
    /// <param name="showLogs"></param>
    public void EnableLowLevelLogs(bool showLogs) {
        this._enableLowLevelLogs = showLogs;
    }
    
    /// <summary>
    /// Sets the preferred Target FPS (Maximum)
    /// </summary>
    /// <param name="targetFps"></param>
    public void SetFps(int targetFps) {
        this._targetFps = targetFps;
    }

    /// <summary>
    /// Set if the fps should show inside the window
    /// </summary>
    /// <param name="showFps"></param>
    public void ShowFps(bool showFps) {
        this._showFps = showFps;
    }

    private void DrawWorldGrid2D() {
        Color gridColor = Color.LightGray;

        // Draw vertical lines
        for (int x = 0; x <= _worldWidth; x++) {
            Raylib.DrawLine(x, 0, x, _worldHeight, gridColor);
        }

        // Draw horizontal lines
        for (int y = 0; y <= _worldHeight; y++) {
            Raylib.DrawLine(0, y, _worldWidth, y, gridColor);
        }
    }
    
    private void ShowEntityError() {
        const string message = "⚠ Missing Entity";
        const int fontSize = 20;
        Helper.Ui.DrawCenteredText(message, fontSize, Color.Yellow);

    }

    private static void PrintBanner() {
        const string banner = """


                               _____            _ _      ______                   
                              /  ___|          (_) |     |  ___|                  
                              \ `--. _ __  _ __ _| |_ ___| |_ ___  _ __ __ _  ___ 
                               `--. \ '_ \| '__| | __/ _ \  _/ _ \| '__/ _` |/ _ \
                              /\__/ / |_) | |  | | ||  __/ || (_) | | | (_| |  __/
                              \____/| .__/|_|  |_|\__\___\_| \___/|_|  \__, |\___|
                                    | |       » Powered by Raylib «     __/ |     
                                    |_|       » Created by Trypezz «   |___/      


                              """;
        Console.WriteLine(banner);
        Console.WriteLine();
    }
}