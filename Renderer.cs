using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace TrainScene;

/// One vertex: position and colour.
public readonly record struct V(float X, float Y, Color4 C);

/// Owns the VAO/VBO and draws primitives.
public sealed class Renderer : IDisposable
{
    private readonly int _vao, _vbo;
    public Shader Shader { get; }

    public Renderer()
    {
        Shader = new Shader("Shaders/shader.vert", "Shaders/shader.frag");
        _vao = GL.GenVertexArray();
        _vbo = GL.GenBuffer();
        GL.BindVertexArray(_vao);
        GL.BindBuffer(BufferTarget.ArrayBuffer, _vbo);
        int stride = 5 * sizeof(float);
        GL.VertexAttribPointer(0, 2, VertexAttribPointerType.Float, false, stride, 0);
        GL.EnableVertexAttribArray(0);
        GL.VertexAttribPointer(1, 3, VertexAttribPointerType.Float, false, stride, 2 * sizeof(float));
        GL.EnableVertexAttribArray(1);
    }

    public void Transform(float x = 0, float y = 0, float angle = 0, float sx = 1, float sy = 1)
    {
        Shader.Set("uTranslate", new Vector2(x, y));
        Shader.Set("uAngle", angle);
        Shader.Set("uScale", new Vector2(sx, sy));
    }

    public void Tint(Vector3 tint) => Shader.Set("uTint", tint);

    public void Draw(PrimitiveType type, params V[] verts)
    {
        var data = new float[verts.Length * 5];
        for (int i = 0; i < verts.Length; i++)
        {
            var v = verts[i];
            new[] { v.X, v.Y, v.C.R, v.C.G, v.C.B }.CopyTo(data, i * 5);
        }
        GL.BindVertexArray(_vao);
        GL.BindBuffer(BufferTarget.ArrayBuffer, _vbo);
        GL.BufferData(BufferTarget.ArrayBuffer, data.Length * sizeof(float), data, BufferUsageHint.DynamicDraw);
        GL.DrawArrays(type, 0, verts.Length);
    }

    public void Dispose()
    {
        GL.DeleteBuffer(_vbo);
        GL.DeleteVertexArray(_vao);
        Shader.Dispose();
    }
}
