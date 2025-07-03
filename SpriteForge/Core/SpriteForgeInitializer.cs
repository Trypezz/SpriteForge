namespace SpriteForge.Core;

/// <summary>
/// The SpriteForgeInitializer class serves as a builder for the SpriteForge class.
/// It enables a fluid API for configuring window parameters such as width, height, title, FPS, and more.
/// </summary>
public class SpriteForgeInitializer {
    private int _width = 800; // Default width of the Window
    private int _height = 600; // Default height of the Window
    private string _title = "SpriteForge"; // Default title of the Window
    private int _targetFps = 60; // Default target FPS
    private bool _showFps = true; // Default for showing FPS
    // This is mostly for experienced users
    private bool _enableLowLevelLogs = false; // Default for showing Low-Level-Log
    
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
    /// Creates a new instance of the SpriteForge class with the configured values.
    /// </summary>
    /// <returns>A new instance of the SpriteForge class</returns>
    public SpriteForge Build() {
        return new SpriteForge(_width, _height, _title, _targetFps, _showFps, _enableLowLevelLogs);
    }
}
