using OpenTK.Graphics.OpenGL4;
using static TrainScene.Shapes;

namespace TrainScene;

/// A bird that bounces between screen edges; direction -1 reflects it.
public sealed class Bird(float x, float y, int direction)
{
    private const float Speed = 65, Margin = 22;
    private float _time = x;

    public void Update(float dt)
    {
        _time += dt;
        x += direction * Speed * dt;
        if (x > Game.WorldWidth - Margin) { x = Game.WorldWidth - Margin; direction = -1; }
        if (x < Margin) { x = Margin; direction = 1; }
    }

    public void Draw(Renderer r)
    {
        float flap = 9 + 6 * MathF.Sin(_time * 8);
        r.Transform(x, y, 0, direction, 1);   // reflection happens in the vertex shader
        var body = Rgb(0x2E9E44);
        DrawEllipse(r, 0, 0, 11, 4, body);
        DrawCircle(r, 11, 2, 4, body);
        Triangle(r, 14, 4, 14, 0, 21, 1, Rgb(0xD83A2A));
        Triangle(r, -9, 0, -19, 5, -19, -5, body);
        for (int i = 0; i < 4; i++)
            r.Draw(PrimitiveType.LineStrip,
                new V(-13, flap - i, body), new V(0, -i * 0.5f, body), new V(8, flap + 3 - i, body));
        r.Transform();
    }
}
