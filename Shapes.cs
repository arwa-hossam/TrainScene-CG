using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace TrainScene;

/// Reusable shape functions.
public static class Shapes
{
    public static Color4 Rgb(int hex) =>
        new(((hex >> 16) & 255) / 255f, ((hex >> 8) & 255) / 255f, (hex & 255) / 255f, 1f);

    // Thickness is built from parallel GL lines (wide lines are unsupported in core profile).
    public static void DrawLine(Renderer r, float x1, float y1, float x2, float y2, Color4 c, float thickness = 1)
    {
        var d = new Vector2(x2 - x1, y2 - y1).Normalized();
        for (float o = -thickness / 2; o <= thickness / 2; o += 0.3f)
            r.Draw(PrimitiveType.Lines,
                new V(x1 - d.Y * o, y1 + d.X * o, c), new V(x2 - d.Y * o, y2 + d.X * o, c));
    }

    public static void DrawEllipse(Renderer r, float cx, float cy, float rx, float ry, Color4 c)
    {
        const int n = 40;
        var v = new V[n + 2];
        v[0] = new V(cx, cy, c);
        for (int i = 0; i <= n; i++)
        {
            float a = MathHelper.TwoPi * i / n;
            v[i + 1] = new V(cx + rx * MathF.Cos(a), cy + ry * MathF.Sin(a), c);
        }
        r.Draw(PrimitiveType.TriangleFan, v);
    }

    public static void DrawCircle(Renderer r, float cx, float cy, float radius, Color4 c) =>
        DrawEllipse(r, cx, cy, radius, radius, c);

    // Rectangle with a left-to-right colour gradient.
    public static void Rect(Renderer r, float x, float y, float w, float h, Color4 left, Color4? right = null)
    {
        var c2 = right ?? left;
        r.Draw(PrimitiveType.TriangleStrip,
            new V(x, y, left), new V(x + w, y, c2), new V(x, y + h, left), new V(x + w, y + h, c2));
    }

    public static void Triangle(Renderer r, float x1, float y1, float x2, float y2, float x3, float y3,
                                Color4 c, Color4? tip = null) =>
        r.Draw(PrimitiveType.Triangles, new V(x1, y1, c), new V(x2, y2, c), new V(x3, y3, tip ?? c));

    public static void Frame(Renderer r, float x, float y, float w, float h, Color4 c) =>
        r.Draw(PrimitiveType.LineLoop,
            new V(x, y, c), new V(x + w, y, c), new V(x + w, y + h, c), new V(x, y + h, c));
}
