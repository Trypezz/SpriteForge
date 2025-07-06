using SpriteForge.Config;

namespace SpriteForge.Core;

/// <summary>
/// The SpriteForgeInitializer class serves as a builder for the SpriteForge class.
/// It enables a fluid API for configuring window parameters.
/// </summary>
public class SpriteForgeInitializer {
    private int _width = Configuration.WindowWidth;
    private int _height = Configuration.WindowHeight;
    private string _title = Configuration.WindowTitle;
    private int _targetFps = Configuration.TargetFps;
    private bool _showFps = Configuration.ShowFps;
    // This is mostly for experienced users
    private bool _enableLowLevelLogs = Configuration.EnableLowLevelLogs;
    private GameDimension _dimension = GameDimension.TwoD;
    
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
    /// Sets the height of the window.
    /// </summary>
    /// <param name="height">The desired height of the window</param>
    /// <returns>The current instance of SpriteForgeInitializer</returns>
    public SpriteForgeInitializer SetHeight(int height) {
        _height = height;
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
    /// Sets the target FPS (frames per second).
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
    /// <param name="dimension"></param>
    /// <returns></returns>
    public SpriteForgeInitializer SetGameDimension(GameDimension dimension) {
        _dimension = dimension;
        return this;
    }
    
    /// <summary>
    /// Creates a new instance of the SpriteForge class with the configured values.
    /// </summary>
    /// <returns>A new instance of the SpriteForge class</returns>
    public SpriteForge Create() {
        return new SpriteForge(_width, _height, _title, _targetFps, _showFps, _enableLowLevelLogs, _dimension);
    }
}
