using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace TrainScene;

/// Window, input, update loop and rendering order.
public sealed class Game : GameWindow
{
    public const float WorldWidth = 603, WorldHeight = 280;   // reference image size

    private Renderer _renderer = null!;
    private AudioManager _audio = null!;
    private readonly Scenery _scenery = new();
    private readonly Train _train = new();
    private readonly Cloud[] _clouds = { new(40, 265, 1.1f), new(230, 250, 0.7f), new(370, 278, 1f) };
    private readonly Bird[] _birds = { new(60, 245, 1), new(450, 238, -1), new(270, 215, 1) };

    public Game() : base(GameWindowSettings.Default, new NativeWindowSettings
    {
        ClientSize = new Vector2i(1206, 560),
        Title = "Animated Train Scene",
        APIVersion = new Version(3, 3),
        Profile = ContextProfile.Core,
        Flags = ContextFlags.ForwardCompatible
    }) { }

    protected override void OnLoad()
    {
        base.OnLoad();
        VSync = VSyncMode.On;
        _renderer = new Renderer();
        _audio = new AudioManager();
        Letterbox(FramebufferSize.X, FramebufferSize.Y);
    }

    // Letterbox: keep the aspect ratio and centre the scene.
    private void Letterbox(int width, int height)
    {
        if (width <= 0 || height <= 0) return;        // minimised
        float scale = MathF.Min(width / WorldWidth, height / WorldHeight);
        int w = (int)(WorldWidth * scale), h = (int)(WorldHeight * scale);
        GL.Viewport((width - w) / 2, (height - h) / 2, w, h);
        GL.Enable(EnableCap.ScissorTest);
        GL.Scissor((width - w) / 2, (height - h) / 2, w, h);   // hide objects in the bars
        _renderer.Shader.Use();
        _renderer.Shader.Set("uProjection",
            Matrix4.CreateOrthographicOffCenter(0, WorldWidth, 0, WorldHeight, -1, 1));
    }

    protected override void OnFramebufferResize(FramebufferResizeEventArgs e)
    {
        base.OnFramebufferResize(e);
        Letterbox(e.Width, e.Height);
    }

    protected override void OnUpdateFrame(FrameEventArgs args)
    {
        base.OnUpdateFrame(args);
        HandleInput();
        float dt = MathF.Min((float)args.Time, 0.1f);   // deltaTime, limited after stalls
        _train.Update(dt);
        _scenery.Update(dt);
        foreach (var c in _clouds) c.Update(dt);
        foreach (var b in _birds) b.Update(dt);
        _audio.SetTrainMoving(_train.Moving);
    }

    private void HandleInput()
    {
        var k = KeyboardState;
        if (k.IsKeyPressed(Keys.Escape)) Close();
        if (k.IsKeyPressed(Keys.Space)) _train.TogglePause();
        if (k.IsKeyPressed(Keys.Up)) _train.ChangeSpeed(1);
        if (k.IsKeyPressed(Keys.Down)) _train.ChangeSpeed(-1);
        if (k.IsKeyPressed(Keys.Left)) _train.SetDirection(-1);
        if (k.IsKeyPressed(Keys.Right)) _train.SetDirection(1);
        if (k.IsKeyPressed(Keys.N)) _scenery.Night = !_scenery.Night;
        if (k.IsKeyPressed(Keys.W)) _audio.Whistle();
    }

    protected override void OnRenderFrame(FrameEventArgs args)
    {
        base.OnRenderFrame(args);
        GL.Disable(EnableCap.ScissorTest);          // clear the whole window
        GL.ClearColor(0, 0, 0, 1);
        GL.Clear(ClearBufferMask.ColorBufferBit);
        GL.Enable(EnableCap.ScissorTest);
        _renderer.Shader.Use();
        _renderer.Transform();

        _scenery.DrawSky(_renderer);
        foreach (var c in _clouds) c.Draw(_renderer);
        _scenery.DrawLand(_renderer);
        foreach (var b in _birds) b.Draw(_renderer);
        _renderer.Tint(Vector3.One);
        _train.Draw(_renderer);
        SwapBuffers();
    }

    protected override void OnUnload()
    {
        _audio.Dispose();
        _renderer.Dispose();
        base.OnUnload();
    }
}
