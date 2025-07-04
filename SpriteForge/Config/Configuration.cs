namespace SpriteForge.Config;

/// <summary>
/// The Configuration class serves as a centralized configuration manager for the SpriteForge application.
/// </summary>
public static class Configuration {
    public static int WindowWidth { get; set; } = 800; // Default width of the Window
    public static int WindowHeight { get; set; } = 600; // Default height of the Window
    public static string WindowTitle { get; set; } = "SpriteForge"; // Default title of the Window
    public static int TargetFps { get; set; } = 60; // Default target FPS
    public static bool ShowFps { get; set; } = true; // Default for showing FPS
    public static bool EnableLowLevelLogs { get; set; } = false; // Default for showing Low-Level-Log
    public static bool EnableDebugMode { get; set; } = false; // Default for enabling Debug Mode
    
    public static int CenterX => WindowWidth / 2; // Center X position based on window width
    public static int CenterY => WindowHeight / 2; // Center Y position based on window height
}