using static TrainScene.Shapes;

namespace TrainScene;

/// A slow cloud made of overlapping ellipses.
public sealed class Cloud(float x, float y, float size)
{
    private const float Speed = 12;

    public void Update(float dt)
    {
        x += Speed * dt;
        if (x - 60 * size > Game.WorldWidth) x = -60 * size;
    }

    public void Draw(Renderer r)
    {
        var c = Rgb(0xF2F2F2);
        r.Transform(x, y, 0, size, size);
        DrawEllipse(r, -28, 0, 25, 15, c);
        DrawEllipse(r, 0, 9, 28, 22, c);
        DrawEllipse(r, 28, 0, 27, 16, c);
        DrawEllipse(r, 0, -5, 35, 13, c);
        r.Transform();
    }
}
