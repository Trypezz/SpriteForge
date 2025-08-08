using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Raylib_cs;
using SpriteForge.Core;

namespace SpriteForge.Config;

/// <summary>
/// The Configuration class serves as a centralized configuration manager for the SpriteForge Engine.
/// </summary>
public static class Configuration {
    public static int WindowWidth { get; set; } = 800; // Default width of the Window
    public static int WindowHeight { get; set; } = 600; // Default height of the Window
    public static string WindowTitle { get; set; } = "SpriteForge"; // Default title of the Window
    public static int TargetFps { get; set; } = 60; // Default target FPS
    public static bool ShowFps { get; set; } = true; // Default for showing FPS
    public static bool EnableLowLevelLogs { get; set; } = false; // Default for showing Low-Level-Log
    public static bool EnableDebugMode { get; set; } = true; // Default for enabling Debug Mode
    
    // Size of the world the game takes place in
    public static int WorldWidth { get; set; } = 2000;
    public static int WorldHeight { get; set; } = 2000;
    public static int WorldDepth { get; set; } = 2000; // Only used for 3D games
    
    public static bool VSyncEnabled = true; // Default for enabling VSync
    
    public static bool IsFullscreen { get; set; } = false; // Default for fullscreen mode
    
    public static int CenterX => WindowWidth / 2; // Center X position based on window width
    public static int CenterY => WindowHeight / 2; // Center Y position based on window height
    
    public static int WorldCenterX => WorldWidth / 2; // Center X position based on world width
    public static int WorldCenterY => WorldHeight / 2; // Center Y position based on world height
    
    public static float Gravity { get; set; } = 627.84f; // Default gravity value for the game world
    public static float JumpForce { get; set; } = 675f; // Default jump force for the game world
    
    // 3D Stuff
    /// <summary>
    /// This is the world unit size for 3D games.
    /// Default is 64, which means 1 world unit equals 64 pixels.
    /// </summary>
    public static int WorldUnit { get; set; } = 64; // Default world unit size for 3D games
    
    /// <summary>
    /// This is the default game dimension for the SpriteForge Engine (2D).
    /// </summary>
    public static GameDimension Dimension { get; set; } = GameDimension.TwoD; // Default game dimension is 2D
    
    // Camera settings
    /// <summary>
    /// This is the near plane for 3D games. (How close the camera can be to objects)
    /// </summary>
    public static double NearPlane { get; set; } = 0.1; // Near plane for 3D games
    
    /// <summary>
    /// This is the far plane for 3D games. (How far the camera can see) Default is 5000.0.
    /// </summary>
    public static double FarPlane { get; set; } = 5000.0; // Far plane for 3D games
}