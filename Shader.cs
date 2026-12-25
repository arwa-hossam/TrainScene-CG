using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace TrainScene;

/// Loads, compiles and links the GLSL program.
public sealed class Shader : IDisposable
{
    private readonly int _program;

    public Shader(string vertexPath, string fragmentPath)
    {
        int vs = Compile(ShaderType.VertexShader, vertexPath);
        int fs = Compile(ShaderType.FragmentShader, fragmentPath);
        _program = GL.CreateProgram();
        GL.AttachShader(_program, vs);
        GL.AttachShader(_program, fs);
        GL.LinkProgram(_program);
        GL.GetProgram(_program, GetProgramParameterName.LinkStatus, out int ok);
        if (ok == 0) throw new Exception("Link error: " + GL.GetProgramInfoLog(_program));
        GL.DetachShader(_program, vs);
        GL.DetachShader(_program, fs);
        GL.DeleteShader(vs);
        GL.DeleteShader(fs);
    }

    private static int Compile(ShaderType type, string path)
    {
        int id = GL.CreateShader(type);
        GL.ShaderSource(id, File.ReadAllText(Path.Combine(AppContext.BaseDirectory, path)));
        GL.CompileShader(id);
        GL.GetShader(id, ShaderParameter.CompileStatus, out int ok);
        if (ok == 0) throw new Exception($"{path}: {GL.GetShaderInfoLog(id)}");
        return id;
    }

    private int Loc(string name) => GL.GetUniformLocation(_program, name);
    public void Use() => GL.UseProgram(_program);
    public void Set(string name, float v) => GL.Uniform1(Loc(name), v);
    public void Set(string name, Vector2 v) => GL.Uniform2(Loc(name), v);
    public void Set(string name, Vector3 v) => GL.Uniform3(Loc(name), v);
    public void Set(string name, Matrix4 m) => GL.UniformMatrix4(Loc(name), false, ref m);
    public void Dispose() => GL.DeleteProgram(_program);
}
