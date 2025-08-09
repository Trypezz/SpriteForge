using SpriteForge.Config;
using SpriteForge.Config.Core;

namespace SpriteForge;

/// <summary>
/// The SpriteForgeInitializer class serves as a builder for the SpriteForge class.
/// It enables a fluid API for configuring window properties, game dimensions, rendering settings, and other parameters before creating an instance of the SpriteForge class.
/// </summary>
public class SpriteForgeInitializer {
    private int _width = Configuration.WindowWidth;
    private int _height = Configuration.WindowHeight;
    private string _title = Configuration.WindowTitle;
    private int _targetFps = Configuration.TargetFps;
    private bool _showFps = Configuration.ShowFps;
    // This is mostly for experienced users
    private bool _enableLowLevelLogs = Configuration.EnableLowLevelLogs;
    private GameDimension _dimension = Configuration.Dimension;
    private bool _vsync = Configuration.VSyncEnabled;
    private int _worldUnit = Configuration.WorldUnit;
    
    private int _worldWidth = Configuration.WorldWidth;
    private int _worldHeight = Configuration.WorldHeight;
    private int _worldDepth = Configuration.WorldDepth;
    
    // gravity settings
    private double _gravity = Configuration.Gravity;
    private double _jumpForce = Configuration.JumpForce;
    
    // Render distance settings for 3D games
    private double _nearPlane = Configuration.NearPlane;
    private double _farPlane = Configuration.FarPlane;
    private bool _fullscreen = Configuration.IsFullscreen;
    
    /// <summary>
    /// Sets the width of the window.
    /// </summary>
    /// <param name="width">The desired width of the window</param>
    /// <returns>The current instance of SpriteForgeInitializer</returns>
    public SpriteForgeInitializer SetWidth(int width) {
        _width = width;
        return this;
    }
    
    /// <summary>
    /// This sets the world unit size for 3D games. Default is 64, which means 1 world unit equals 64 pixels.
    /// </summary>
    /// <param name="worldUnit"></param>
    /// <returns>The current instance of SpriteForgeInitializer</returns>
    public SpriteForgeInitializer SetWorldUnit(int worldUnit) {
        _worldUnit = worldUnit;
        return this;
    }
    
    /// <summary>
    /// This sets the gravity value for the game world. Default is 5, which means 5 pixels per second.
    /// </summary>
    /// <param name="gravity"></param>
    /// <para>It's more like a base force than actual pixels</para>
    /// <para>Just experiment with it :D</para>
    ///<returns>The current instance of SpriteForgeInitializer</returns>
    public SpriteForgeInitializer SetGravity(double gravity) {
        _gravity = gravity;
        return this;
    }
    
    
    /// <summary>
    /// This sets the jump force for the game world. Default is 700, which means 700 pixels per second.
    /// </summary>
    /// <param name="jumpForce"></param>
    /// <para>It's more like a base force than actual pixels.</para>
    /// <para>Just experiment with it :D</para>
    ///<returns>The current instance of SpriteForgeInitializer</returns>
    public SpriteForgeInitializer SetJumpForce(double jumpForce) {
        _jumpForce = jumpForce;
        return this;
    }
    
    /// <summary>
    /// Sets the height of the window.
    /// </summary>
    /// <param name="height">The desired height of the window</param>
    /// <returns>The current instance of SpriteForgeInitializer</returns>
    public SpriteForgeInitializer SetHeight(int height) {
        _height = height;
        return this;
    }
    
    /// <summary>
    /// This sets whether the game should run in fullscreen mode or not.
    /// </summary>
    /// <param name="enable"></param>
    /// <returns></returns>
    public SpriteForgeInitializer SetFullscreen(bool enable) {
        _fullscreen = enable;
        return this;
    }
    
    /// <summary>
    /// Sets the width and height of the window.
    /// </summary>
    /// <param name="width">The desired width of the window</param>
    /// <param name="height">The desired height of the window</param>
    /// <returns>The current instance of SpriteForgeInitializer</returns>
    public SpriteForgeInitializer SetDimensions(int width, int height) {
        _width = width;
        _height = height;
        return this;
    }
    
    /// <summary>
    /// Sets the window title.
    /// </summary>
    /// <param name="title">The desired window title</param>
    /// <returns>The current instance of SpriteForgeInitializer</returns>
    public SpriteForgeInitializer SetTitle(string title) {
        _title = title;
        return this;
    }
    
    /// <summary>
    /// Sets the camera near and far clip planes. This is only used for 3D games and determines the rendering distance. Here is the nearClipPlane included if you want to set it manually.
    /// </summary>
    /// <param name="near">Near clip plane distance (How close the camera can be to objects)</param>
    /// <param name="far">Far clip plane distance (How far the camera can see)</param>
    /// <returns>The current instance of SpriteForgeInitializer</returns>
    public SpriteForgeInitializer SetRenderRange(double near, double far) {
        _nearPlane = near;
        _farPlane = far;
        return this;
    }
    
    /// <summary>
    /// This is only used for 3D games and determines the rendering distance.
    /// </summary>
    /// <param name="distance">Far clip plane distance (How far the camera can see)</param>
    /// <returns>The current instance of SpriteForgeInitializer</returns>
    public SpriteForgeInitializer SetRenderDistance(double distance) {
        _farPlane = distance;
        return this;
    }
    
    /// <summary>
    /// Sets whether VSync is enabled or disabled. VSync synchronizes the frame rate of the game with the monitor's refresh rate to prevent screen tearing.
    /// </summary>
    /// <param name="enable"></param>
    /// <returns></returns>
    public SpriteForgeInitializer SetVSync(bool enable) {
        _vsync = enable;
        return this;
    }
    
    /// <summary>
    /// Sets the size of the world in which the game takes place.
    /// </summary>
    /// <param name="width">World width</param>
    /// <param name="height">World height</param>
    /// <returns>The current instance of SpriteForgeInitializer</returns>
    public SpriteForgeInitializer SetWorldSize(int width, int height) {
        _worldWidth = width;
        _worldHeight = height;
        return this;
    }

    /// <summary>
    /// Sets the depth of the world (only used for 3D games).
    /// </summary>
    /// <param name="depth">World depth</param>
    /// <returns>The current instance of SpriteForgeInitializer</returns>
    public SpriteForgeInitializer SetWorldDepth(int depth) {
        _worldDepth = depth;
        return this;
    }
    
    /// <summary>
    /// Sets the target FPS (frames per second) Default is 60 FPS. If set to 0, the game will run with unlimited FPS.
    /// <para>Be aware that setting a very high FPS (over 220 in most cases) could lead to input problems or performance issues and is not recommended.</para>
    /// <para>If VSync is enabled, the target FPS will be capped to the monitor's refresh rate.</para>
    /// <example>You can enable VSync with:
    /// <code>SetVSync(true)</code>
    /// </example>
    /// <para>VSync is enabled by default to prevent input issues</para>
    /// </summary>
    /// <param name="targetFps">The desired target FPS</param>
    /// <returns>The current instance of SpriteForgeInitializer</returns>
    public SpriteForgeInitializer SetTargetFps(int targetFps) {
        _targetFps = targetFps;
        return this;
    }
    
    /// <summary>
    /// Specifies whether the FPS should be displayed in the window.
    /// </summary>
    /// <param name="showFps">Specifies whether the FPS should be displayed.</param>
    /// <returns>The current instance of SpriteForgeInitializer</returns>
    public SpriteForgeInitializer ShowFps(bool showFps) {
        _showFps = showFps;
        return this;
    }
    
    /// <summary>
    /// Enables or disables low-level logs from Raylib.
    /// </summary>
    /// <param name="enable">Specifies whether low-level logs should be enabled.</param>
    /// <returns>The current instance of SpriteForgeInitializer</returns>
    public SpriteForgeInitializer EnableLowLevelLogs(bool enable) {
        _enableLowLevelLogs = enable;
        return this;
    }

    /// <summary>
    /// Choose the game dimension (2D or 3D).
    /// </summary>
    /// <param name="enable">Sets whether the game should render in 3D or 2D</param>
    /// <returns>The current instance of SpriteForgeInitializer</returns>
    public SpriteForgeInitializer RenderIn3D(bool enable) {
        _dimension = enable ? GameDimension.ThreeD : GameDimension.TwoD;
        return this;
    }
    
    /// <summary>
    /// Creates a new instance of the SpriteForge class with the configured values.
    /// </summary>
    /// <returns>A new instance of the SpriteForge class</returns>
    public Core Create() {
        return new Core(
            _width,
            _height,
            _title,
            _targetFps,
            _showFps,
            _enableLowLevelLogs,
            _dimension,
            _worldWidth,
            _worldHeight,
            _worldDepth,
            _nearPlane,
            _farPlane,
            _vsync,
            _fullscreen,
            _worldUnit,
            _gravity,
            _jumpForce
            );
    }
}
