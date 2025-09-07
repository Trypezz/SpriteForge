using System.Numerics;
using Raylib_cs;
using SpriteForge.Config;
using SpriteForge.Config.Core;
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
    private int _height;
    private int _width;
    private readonly string _title;
    private int _targetFps;
    private bool _showFps;
    private bool _fullscreen = false;
    // This is mostly for experienced users
    private bool _enableLowLevelLogs;

    private readonly GameDimension _dimension;
    private Camera2D _camera2D;
    private static Camera3D _camera3D;
    
    private int _worldWidth;
    private int _worldHeight;
    private int _worldDepth;
    private double _nearPlane;
    private double _farPlane;
    private bool _vsync;
    private Player? _player;
    
    // Gravity and Physics related stuff. Do not be misguided by your IDE!
    // It will say they are not used but they are used while the Engine is running!
    public static bool EnableGravity;
    public static double Gravity;
    
    // Camera control fields for 3D
    private float _cameraYaw = 0f; // Horizontal rotation for 3D
    private float _cameraPitch = 45f; // Vertical rotation for 3D
    private const float _mouseSensitivity = 0.3f; // Sensitivity for mouse movement
    private float _cameraDistance = 10f; // Distance from the player in 3D
    private const float _cameraMovementSpeed = 30f; // Manual camera movement speed in 3D
    private const float _initialCameraHeight = 10f; // Default height for free camera
    private const float sharpness = 10f; // How smooth the cam moves.

    private bool camera3DInitialized = false;
    private bool camera2DInitialized = false;
    
    public static GameDimension Dimension { get; private set; }
    
    // Game related stuff
    private readonly List<Entity> _entities = new();

    /// <summary>
    /// Initialize a SpriteForge-Window with custom values.
    /// </summary>
    public Core(int width, int height, string title, int targetFps, bool showFps, bool enableLowLevelLogs, GameDimension dimension,
        int worldWidth, int worldHeight, int worldDepth, double nearPlane, double farPlane, bool vsync, bool fullscreen,
        double gravity, bool enableGravity) {
        _targetFps = targetFps;
        _showFps = showFps;
        _enableLowLevelLogs = enableLowLevelLogs;
        
        // Dimension related stuff
        _dimension = dimension;
        Dimension = dimension;
        
        
        // World related stuff
        _worldWidth = worldWidth;
        _worldHeight = worldHeight;
        _worldDepth = worldDepth;
        _nearPlane = nearPlane;
        _farPlane = farPlane;

        // Window related stuff
        _width = width;
        _height = height;
        _title = title;
        _vsync = vsync;
        _fullscreen = fullscreen;
        
        // Physics related stuff
        EnableGravity = enableGravity;
        Gravity = gravity;
        
        InitSpriteForge();
    }

    /// <summary>
    /// Runs SpriteForge with set values
    /// <para>
    /// Default if none are set
    /// </para>
    /// </summary>
    public void Run() {
        if (_player == null) {
            _cameraYaw = 90f; // Default yaw to look straight ahead
            _cameraPitch = 0f; // Default pitch to look straight ahead
        }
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

            Update(deltaTime, _camera3D);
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
        PrintBanner();
        Console.WriteLine("[SpriteForge] Initiating SpriteForge...");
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
        
        
        Raylib.InitWindow(_width, _height, _title);
        
        if (_fullscreen) {
            _width = Raylib.GetMonitorWidth(0);
            _height = Raylib.GetMonitorHeight(0);
            Raylib.SetWindowSize(_width, _height);
            Raylib.ToggleFullscreen();
            Console.WriteLine("[SpriteForge] Fullscreen: Enabled");
        }
        else {
            Console.WriteLine("[SpriteForge] Fullscreen: Disabled");
        }
        
        Console.WriteLine("[SpriteForge] Window Initialized");
        Console.WriteLine("[SpriteForge] Window Dimensions: " + _width + "x" + _height);
        Console.WriteLine("[SpriteForge] Window Title: " + _title);
        Raylib.InitAudioDevice();
        Console.WriteLine("[SpriteForge] Audio Initialized");
        Raylib.SetTargetFPS(_targetFps);
        Console.WriteLine("[SpriteForge] TargetFPS: " + _targetFps);

        if (_dimension == GameDimension.ThreeD) {
            Vector3 cameraPosition;
            Vector3 cameraTarget;

            if (_player != null) {
                cameraTarget = GetPlayerCenter3D();
                cameraPosition = cameraTarget + new Vector3(0f, _initialCameraHeight, _cameraDistance);

            } else {
                cameraTarget = Vector3.Zero;
                cameraPosition = new Vector3(Configuration.WorldCenterX, _initialCameraHeight, _cameraDistance);
            }

            _camera3D = new Camera3D(
                cameraPosition,
                cameraTarget,
                Vector3.UnitY,
                65.0f,
                CameraProjection.Perspective);
            Rlgl.SetClipPlanes(_nearPlane, _farPlane);

        }
        else {
            Vector2 cameraOffset = new Vector2(_width * 0.5f, _height * 0.5f);
            Vector2 cameraTarget;

            cameraTarget = _player != null ? GetPlayerCenter2D() : Vector2.Zero;

            _camera2D = new Camera2D {
                Offset = cameraOffset,
                Target = cameraTarget,
                Rotation = 0,
                Zoom = 50f
            };
        }
    }
    
    /// <summary>
    /// This returns the Players position in the World
    /// </summary>
    /// <returns>Vector3 with the Players position</returns>
    private Vector3 GetPlayerCenter3D() {
        float depth = _player.Width; // Is only a cube at the moment.
        return new Vector3(
            (float)_player.X + _player.Width * 0.5f,
            (float)_player.Y + _player.Height * 0.5f,
            (float)_player.Z + depth * 0.5f
        );
    }

    /// <summary>
    /// This returns the Players position in the World
    /// </summary>
    /// <returns>Vector2 with the Player position</returns>
    private Vector2 GetPlayerCenter2D() {
        return new Vector2(
            (float)_player.X + _player.Width * 0.5f,
            (float)_player.Y + _player.Height * 0.5f
        );
    }

    /// <summary>
    /// Updates everything in every frame depending on the DeltaTime
    /// </summary>
    /// <param name="deltaTime">We need DeltaTime to not bound our Game to the FPS.</param>
    private void Update(float deltaTime, Camera3D cam) {
        float framerateFix = 1f - MathF.Exp(-sharpness * deltaTime);
        if (Configuration.EnableDebugMode) {
            if (Raylib.IsKeyPressed(KeyboardKey.G)) {
                EnableGravity = !EnableGravity;
                Console.WriteLine($"[SpriteForge] Gravity: {EnableGravity}");
            }
        }
        foreach (Entity entity in _entities.OfType<Entity>()) {
            entity.Update(deltaTime, cam);
            if (entity is not Player) continue;
            if (_dimension == GameDimension.ThreeD) {
                HandleCam3D(framerateFix);
            }
            else {
                HandleCam2D(framerateFix);
            }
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
    /// This handles the Camera for 3D Environments
    /// </summary>
    /// <param name="framerateFix"></param>
    private void HandleCam3D(float framerateFix) {
        Vector3 playerPosition = GetPlayerCenter3D();
        if (!camera3DInitialized) {
            _camera3D.Target = playerPosition;
        }

        _camera3D.Target = Vector3.Lerp(_camera3D.Target, playerPosition, framerateFix);
        _camera3D.Position = playerPosition + new Vector3(0f, _initialCameraHeight, _cameraDistance);
                
        camera3DInitialized = true;
    }

    /// <summary>
    /// This handles the Camera for 2D Environments
    /// </summary>
    /// <param name="framerateFix"></param>
    private void HandleCam2D(float framerateFix) {
        Vector2 playerPosition = GetPlayerCenter2D();
        if (!camera2DInitialized) {
            _camera2D.Target = playerPosition;
        }
                
        _camera2D.Target = Vector2.Lerp(_camera2D.Target, playerPosition, framerateFix);
                
        camera2DInitialized = true;
    }
    
    /// <summary>
    /// Updates the Camera depending on the Player's position
    /// </summary>
    private void UpdateCamera(float deltaTime) {
        float framerateFix = 1f - MathF.Exp(-sharpness * deltaTime);
        if (_player == null) {
            if (_dimension == GameDimension.ThreeD) {
                if (Raylib.IsMouseButtonDown(MouseButton.Right)) {
                    Vector2 delta = Raylib.GetMouseDelta();
                    _cameraYaw -= delta.X * _mouseSensitivity;
                    _cameraPitch += delta.Y * _mouseSensitivity;
                    _cameraPitch = Math.Clamp(_cameraPitch, -89f, 89f);
                }

                float yawRad = MathF.PI / 180f * _cameraYaw;
                float pitchRad = MathF.PI / 180f * _cameraPitch;

                Vector3 forward = new Vector3(
                    MathF.Sin(yawRad) * MathF.Cos(pitchRad),
                    -MathF.Sin(pitchRad),
                    MathF.Cos(yawRad) * MathF.Cos(pitchRad)
                );
                Vector3 right = Vector3.Normalize(Vector3.Cross(forward, Vector3.UnitY));
                Vector3 movement = Vector3.Zero;

                if (Raylib.IsKeyDown(KeyboardKey.W) || Raylib.IsKeyDown(KeyboardKey.Up)) movement += forward;
                if (Raylib.IsKeyDown(KeyboardKey.S) || Raylib.IsKeyDown(KeyboardKey.Down)) movement -= forward;
                if (Raylib.IsKeyDown(KeyboardKey.A) || Raylib.IsKeyDown(KeyboardKey.Left)) movement -= right;
                if (Raylib.IsKeyDown(KeyboardKey.D) || Raylib.IsKeyDown(KeyboardKey.Right)) movement += right;
                if (Raylib.IsKeyDown(KeyboardKey.Q)) movement += Vector3.UnitY;
                if (Raylib.IsKeyDown(KeyboardKey.E)) movement -= Vector3.UnitY;

                float wheel = Raylib.GetMouseWheelMove();
                if (wheel != 0) {
                    _camera3D.Position += forward * (wheel * 50f);
                }

                if (movement != Vector3.Zero) {
                    movement = Vector3.Normalize(movement) * _cameraMovementSpeed * deltaTime;
                    _camera3D.Position += movement;
                }

                _camera3D.Target = _camera3D.Position + forward;
            }
            else {
                Vector2 movement = Vector2.Zero;
                if (Raylib.IsKeyDown(KeyboardKey.W) || Raylib.IsKeyDown(KeyboardKey.Up)) movement.Y -= 1f;
                if (Raylib.IsKeyDown(KeyboardKey.S) || Raylib.IsKeyDown(KeyboardKey.Down)) movement.Y += 1f;
                if (Raylib.IsKeyDown(KeyboardKey.A) || Raylib.IsKeyDown(KeyboardKey.Left)) movement.X -= 1f;
                if (Raylib.IsKeyDown(KeyboardKey.D) || Raylib.IsKeyDown(KeyboardKey.Right)) movement.X += 1f;
                if (movement.Length() > 1f) movement = Vector2.Normalize(movement);

                _camera2D.Target += movement * _cameraMovementSpeed * deltaTime;

                float wheel = Raylib.GetMouseWheelMove();
                if (wheel != 0) {
                    float zoom = _camera2D.Zoom + wheel * 0.1f;
                    _camera2D.Zoom = Math.Clamp(zoom, 0.1f, 10f);
                }
            }

            return;
        }

        if (_dimension == GameDimension.ThreeD) {
            // Cam zoom
            float wheel = Raylib.GetMouseWheelMove();
            if (wheel != 0) {
                _cameraDistance -= wheel * 5f; // Adjust zoom speed as needed
                _cameraDistance = Math.Clamp(_cameraDistance, 1f, 10000f); // Limit zoom distance
            }
            
            
            // Cam Control
            if (Raylib.IsMouseButtonDown(MouseButton.Right)) {
                Vector2 delta = Raylib.GetMouseDelta();
                _cameraYaw -= delta.X * _mouseSensitivity;
                _cameraPitch += delta.Y * _mouseSensitivity;
                _cameraPitch = Math.Clamp(_cameraPitch, -89f, 89f); // Prevent camera from flipping
            }
            
            Vector3 target = new Vector3(
                (float)_player.X + _player.Width / 2f, // center of X
                (float)_player.Y + _player.Height / 2f, // center of Y
                (float)_player.Z + _player.Width / 2f); // center of Z
            float yawRad = MathF.PI / 180f * _cameraYaw;
            float pitchRad = MathF.PI / 180f * _cameraPitch;
            
            Vector3 offset = new Vector3(
                _cameraDistance * MathF.Sin(yawRad) * MathF.Cos(pitchRad), // X
                _cameraDistance * MathF.Sin(pitchRad),                     // Y
                _cameraDistance * MathF.Cos(yawRad) * MathF.Cos(pitchRad)  // Z
            );

            Vector3 desiredPosition = target + offset;

            _camera3D.Position = desiredPosition;
            _camera3D.Target = Vector3.Lerp(_camera3D.Target, target, framerateFix);
        }
        else {
            Vector2 target = new Vector2(
                (float)_player.X + _player.Width / 2f,
                (float)_player.Y + _player.Height / 2f
            );

            _camera2D.Target = Vector2.Lerp(_camera2D.Target, target, framerateFix);
        }
    }

    /// <summary>
    /// Renders the contents of the window
    /// </summary>
    private void Render() {
        Raylib.BeginDrawing();
        Raylib.ClearBackground(Color.DarkGray);

        // 3D Rendering
        if (_dimension == GameDimension.ThreeD) {
            if (_player == null) {
                Vector3 pos = _camera3D.Position;
                string camPosText = $"Camera Pos: X={pos.X:F2}, Y={pos.Y:F2}, Z={pos.Z:F2}";
                int textWidth = Raylib.MeasureText(camPosText, 20);
                Raylib.DrawText(camPosText, _width - textWidth, 40, 20, Color.White);
            }
            
            Raylib.BeginMode3D(_camera3D);
            // Rendering Components
            foreach (Entity entity in _entities) {
                if (entity == null) {
                    ShowEntityError();
                    continue;
                }
                
                entity.Render();
            }

            DrawWorldGrid3D();
            
            Raylib.EndMode3D();
        }
        else {
            Raylib.BeginMode2D(_camera2D);
            foreach (Entity entity in _entities) {
                if (entity == null) {
                    ShowEntityError();
                    continue;
                }

                entity.Render();
            }

            DrawWorldGrid2D();
            Raylib.EndMode2D();
        }

        // Draw Overlays
        if (_dimension == GameDimension.ThreeD) {
            foreach (Entity entity in _entities) {
                // Under construction
                /*
                entity?.RenderDebugInfos(_camera3D);
                */
            }
        }

        if (_showFps) {
            Raylib.DrawFPS((int)(_width * 0.02), (int)(_height * 0.02));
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
    public void ShowFPS(bool showFps) {
        this._showFps = showFps;
    }

    private void DrawWorldGrid3D() {
        Color gridColor = Color.LightGray;
        
        // Draw vertical lines
        for (int i = 0; i <= _worldWidth; i++) {
            float x = i;
            Raylib.DrawLine3D(
                new Vector3(x, 0, 0),
                new Vector3(x, 0, _worldDepth),
                gridColor);
        }
        
        // Draw horizontal lines
        for (int j = 0; j <= _worldHeight; j++) {
            float z = j;
            Raylib.DrawLine3D(
                new Vector3(0, 0, z),
                new Vector3(_worldWidth, 0, z),
                gridColor);
        }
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
        Helper.DrawCenteredText(message, fontSize, Color.Yellow);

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