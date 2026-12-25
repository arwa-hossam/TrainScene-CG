using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using static TrainScene.Shapes;

namespace TrainScene;

/// Sky, sun/moon, stars, buildings, landscape and railway.
public sealed class Scenery
{
    public bool Night { get; set; }
    private float _time;

    private readonly House[] _houses =
    {
        new(118, 82, 105, 0x8B5A2B, 0xFFD27F, 0xF5193F),   // tower
        new(198, 185, 68, 0xFFA000, 0xFFD080, 0xF2A23A),   // hall
        new(390, 65, 45, 0xC9731C, 0xFFB347, 0xF5193F),    // small house
        new(12, 58, 90, 0x3F7FD0, 0x9FD0F0, 0x8FB8E8),     // blue house
    };

    private readonly Tree[] _trees =
    {
        new(90, 105, 0.9f), new(485, 105, 1.0f), new(555, 110, 1.25f), new(600, 100, 0.8f)
    };

    public void Update(float dt) => _time += dt;

    public void DrawSky(Renderer r)
    {
        r.Tint(Vector3.One);
        var top = Rgb(Night ? 0x0B1440 : 0x3FA9F5);
        var bottom = Rgb(Night ? 0x2F5C78 : 0xBDE8FF);
        r.Draw(PrimitiveType.TriangleStrip,
            new V(0, 100, bottom), new V(Game.WorldWidth, 100, bottom),
            new V(0, Game.WorldHeight, top), new V(Game.WorldWidth, Game.WorldHeight, top));

        if (Night)
        {
            GL.PointSize(3);
            var stars = new V[45];
            for (int i = 0; i < stars.Length; i++)
                stars[i] = new V(i * 137 % 601, 180 + i * 53 % 98, Color4.White);
            r.Draw(PrimitiveType.Points, stars);
        }

        float pulse = 1 + 0.07f * MathF.Sin(_time * 2.5f);
        r.Transform(413, 235, Night ? 0 : _time * 0.4f, pulse, pulse);
        if (Night)   // moon with craters
        {
            DrawCircle(r, 0, 0, 18, Rgb(0xFFF6B0));
            DrawCircle(r, -6, 4, 4, Rgb(0xE5D98A));
            DrawCircle(r, 5, -6, 3, Rgb(0xE5D98A));
        }
        else
        {
            for (int i = 0; i < 12; i++)
            {
                float a = MathHelper.TwoPi * i / 12, c = MathF.Cos(a), s = MathF.Sin(a);
                DrawLine(r, 22 * c, 22 * s, 31 * c, 31 * s, Rgb(0xFFD400), 1.5f);
            }
            DrawCircle(r, 0, 0, 18, Rgb(0xFFE21F));
        }
        r.Transform();
    }

    public void DrawLand(Renderer r)
    {
        r.Tint(Night ? new Vector3(0.72f, 0.75f, 0.85f) : Vector3.One);

        Rect(r, 0, 100, Game.WorldWidth, 35, Rgb(0x35D800));
        foreach (var h in _houses) h.Draw(r);

        // round window on the tower and central gable, as in the reference
        DrawCircle(r, 159, 177, 14, Rgb(0xFFFF99));
        Triangle(r, 240, 150, 350, 150, 295, 200, Rgb(0xFFC56B));
        Triangle(r, 260, 150, 330, 150, 295, 184, Rgb(0x8B5418));
        foreach (var t in _trees) t.Draw(r);

        // grass tufts behind the track
        for (float x = 0; x < Game.WorldWidth; x += 18)
            if (x < 100 || x > 450)
                Triangle(r, x, 105, x + 20, 105, x + 10, 125 + x % 4 * 6, Rgb(0x0E9B12), Rgb(0xB6F52A));

        Rect(r, 0, 0, Game.WorldWidth, 105, Rgb(0xE6DC82));   // sandy ground
        Rect(r, 0, 0, Game.WorldWidth, 24, Rgb(0x35B81E));    // foreground grass
        for (float x = 0; x < Game.WorldWidth; x += 12)
            Triangle(r, x, 0, x + 10, 0, x + 5, 17, Rgb(0x1E8C12), Rgb(0x7BE02A));
        DrawLine(r, 0, 105, Game.WorldWidth, 105, Rgb(0x2C8C10));  // ground boundaries
        DrawLine(r, 0, 24, Game.WorldWidth, 24, Rgb(0x2C8C10));

        // sleepers then the two rails; rail top is y = 62
        for (float x = 8; x < Game.WorldWidth; x += 24)
            DrawLine(r, x, 48, x, 67, Rgb(0x9B2D12), 9);
        DrawLine(r, 0, 60, Game.WorldWidth, 60, Rgb(0x5A1A0A), 4);
        DrawLine(r, 0, 51, Game.WorldWidth, 51, Rgb(0x5A1A0A), 3);
    }
}
