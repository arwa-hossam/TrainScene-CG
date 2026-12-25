using static TrainScene.Shapes;

namespace TrainScene;

/// A house: body, triangular roof, windows and door.
public sealed class House(float x, float width, float height, int leftColor, int rightColor, int roofColor)
{
    private const float Ground = 105;

    public void Draw(Renderer r)
    {
        var frame = Rgb(0x5A2E0C);
        Rect(r, x, Ground, width, height, Rgb(leftColor), Rgb(rightColor));
        Triangle(r, x - 8, Ground + height, x + width + 8, Ground + height,
                 x + width / 2, Ground + height + 45, Rgb(roofColor));

        // two windows
        foreach (float wx in new[] { x + 8, x + width - 24 })
        {
            Rect(r, wx, Ground + height - 26, 16, 18, Rgb(0xFFFF99));
            Frame(r, wx, Ground + height - 26, 16, 18, frame);
        }
        // door
        Rect(r, x + width / 2 - 10, Ground, 20, 34, Rgb(0x8B4513));
        Frame(r, x + width / 2 - 10, Ground, 20, 34, frame);
    }
}
