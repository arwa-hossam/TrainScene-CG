using static TrainScene.Shapes;

namespace TrainScene;

/// Locomotive and two cars: movement, speed, direction and wheels.
public sealed class Train
{
    private const float MaxSpeed = 300, Step = 30, Radius = 13, AxleY = 75, HalfLength = 180;
    private float _x = 260, _speed = 140, _wheelAngle;
    private int _direction = 1;

    public bool Paused { get; private set; }
    public bool Moving => !Paused && _speed > 0;

    public void TogglePause() => Paused = !Paused;
    public void ChangeSpeed(int sign) => _speed = Math.Clamp(_speed + sign * Step, 0, MaxSpeed);
    public void SetDirection(int direction) => _direction = direction;

    public void Update(float dt)
    {
        if (!Moving) return;
        float distance = _direction * _speed * dt;
        _x += distance;
        _wheelAngle -= distance / Radius;   // rolling without slipping
        float limit = Game.WorldWidth + HalfLength;
        if (_x > limit) _x = -HalfLength;
        if (_x < -HalfLength) _x = limit;
    }

    public void Draw(Renderer r)
    {
        // local coordinates: centre of train at x = 0, locomotive at the front (+x)
        r.Transform(_x, 0, 0, _direction, 1);
        var dark = Rgb(0x263F4A);
        Rect(r, -170, 80, 325, 8, dark);                  // couplings and chassis

        Car(r, -170, 0x000099);
        Car(r, -65, 0x580096);

        Rect(r, 40, 75, 62, 80, Rgb(0xFF0000));           // locomotive cab
        Rect(r, 36, 155, 70, 6, dark);
        Window(r, 50, 112, 42);
        Rect(r, 102, 75, 63, 40, Rgb(0xFFFF00));          // boiler
        Rect(r, 131, 115, 20, 27, Rgb(0xF5194F));         // chimney
        Rect(r, 126, 142, 30, 6, dark);
        Triangle(r, 165, 75, 182, 66, 165, 100, dark);    // cow catcher

        foreach (float wx in new float[] { -142, -108, -37, -3, 58, 92, 140 })
            Wheel(r, _x + _direction * wx);
        r.Transform();
    }

    private static void Car(Renderer r, float x, int color)
    {
        Rect(r, x, 75, 85, 80, Rgb(color));
        Rect(r, x - 5, 155, 95, 6, Rgb(0x263F4A));
        Window(r, x + 12, 112, 61);
    }

    private static void Window(Renderer r, float x, float y, float width)
    {
        Rect(r, x, y, width, 32, Rgb(0xFFFF99));
        Frame(r, x, y, width, 32, Rgb(0x222222));
    }

    private void Wheel(Renderer r, float worldX)
    {
        r.Transform(worldX, AxleY, _wheelAngle);          // rotation + translation
        DrawCircle(r, 0, 0, Radius, Rgb(0x050505));
        var spoke = Rgb(0xBBBBBB);
        DrawLine(r, -9, 0, 9, 0, spoke);
        DrawLine(r, 0, -9, 0, 9, spoke);
        DrawCircle(r, 0, 0, 3, spoke);
    }
}
