namespace SpriteForge.Config;

/// <summary>
/// The Configuration class serves as a centralized configuration manager for the SpriteForge Engine.
/// <para>These are the default settings for the SpriteForge Engine.</para>
/// <para>DO NOT CHANGE THEM IN THE CONFIGURATION-CLASS UNLESS YOU KNOW WHAT YOU ARE DOING!</para>
/// <para>Some of them can be changed via the SpriteForgeInitializer, so they can be set properly before the Engine starts.</para>
/// But some of them are crucial for the engine to work properly, so they should not be changed.
/// </summary>
public static class Configuration {
    /// <summary>
    /// This is the default Window Width for the SpriteForge Engine.
    /// </summary>
    /// <para>Can be changed via SpriteForgeInitializer!</para>
    public static int WindowWidth { get; set; } = 1920;
    
    /// <summary>
    /// This is the default Window Height for the SpriteForge Engine.
    /// <para>Can be changed via SpriteForgeInitializer!</para>
    /// </summary>
    public static int WindowHeight { get; set; } = 1080;
    
    /// <summary>
    /// This is the default Window Title for the SpriteForge Engine.
    /// <para>Can be changed via SpriteForgeInitializer!</para>
    /// </summary>
    public static string WindowTitle { get; set; } = "SpriteForge";
    
    /// <summary>
    /// This is the default TargetFPS for the SpriteForge Engine. Default: 60
    /// <para>For better performance you should leave it as is.</para>
    /// <para>Can be changed via SpriteForgeInitializer!</para>
    /// </summary>
    public static int TargetFps { get; set; } = 60;
    
    /// <summary>
    /// This is the default value for showing FPS in the SpriteForge Engine.
    /// <para>Can be changed via SpriteForgeInitializer!</para>
    /// </summary>
    public static bool ShowFps { get; set; } = true;
    
    /// <summary>
    /// This is the default option for showing LowLevelLogs for the SpriteForge Engine.
    /// <para>Can be changed via SpriteForgeInitializer!</para>
    /// </summary>
    public static bool EnableLowLevelLogs { get; set; } = false;
    
    /// <summary>
    /// This is the default option for enabling the DebugMode for the SpriteForge Engine.
    /// <para>Can't be changed via SpriteForgeInitializer yet!</para>
    /// </summary>
    public static bool EnableDebugMode { get; set; } = true; // Default for enabling Debug Mode
    
    // Size of the world the game takes place in
    /// <summary>
    /// This is the default World-Width for the SpriteForge Engine.
    /// <para>Can't be changed via SpriteForgeInitializer!</para>
    /// </summary>
    public static int WorldWidth { get; set; } = 500;
    
    /// <summary>
    /// This is the default World-Height for the SpriteForge Engine.
    /// <para>Can't be changed via SpriteForgeInitializer!</para>
    /// </summary>
    public static int WorldHeight { get; set; } = 500;
    
    
    /// <summary>
    /// This is the default option for enabling VSync for the SpriteForge Engine. Default: true
    /// <para>For better performance you should leave it as is</para>
    /// <para>Can be changed via SpriteForgeInitializer!</para>
    /// </summary>
    public static bool VSyncEnabled = true; // Default for enabling VSync
    
    
    /// <summary>
    /// This is the default option setting your Window in FullScreen for the SpriteForge Engine.
    /// <para>Can be changed via SpriteForgeInitializer!</para>
    /// </summary>
    public static bool IsFullscreen { get; set; } = false; // Default for fullscreen mode
    
    
    /// <summary>
    /// This is the CenterX of the Window in the SpriteForge Engine.
    /// <para>DO NOT TOUCH IT! Otherwise, the calculations are wrong!</para>
    /// </summary>
    public static int CenterX => WindowWidth / 2;
    
    /// <summary>
    /// This is the CenterY of the Window in the SpriteForge Engine.
    /// <para>DO NOT TOUCH IT! Otherwise, the calculations are wrong!</para>
    /// </summary>
    public static int CenterY => WindowHeight / 2;
    
    
    /// <summary>
    /// This is the WorldCenterX of a World in the SpriteForge Engine.
    /// <para>DO NOT TOUCH IT! Otherwise, the calculations are wrong!</para>
    /// </summary>
    public static int WorldCenterX => WorldWidth / 2;
    
    /// <summary>
    /// This is the WorldCenterY of a World in the SpriteForge Engine.
    /// <para>DO NOT TOUCH IT! Otherwise, the calculations are wrong!</para>
    /// </summary>
    public static int WorldCenterY => WorldHeight / 2;
    
    // Camera settings for future render stuff
    /// <summary>
    /// This is the near plane for 3D games. (How close the camera can be to objects)
    /// </summary>
    public static double NearPlane { get; set; } = 0.1; // Near plane for 3D games
    
    /// <summary>
    /// This is the far plane for 3D games. (How far the camera can see) Default: 40 pixels
    /// <para>Remember: Higher render distance = worse performance</para>
    /// </summary>
    public static int FarPlane { get; set; } = 40; // Far plane for 3D games in pixels
}