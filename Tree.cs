using static TrainScene.Shapes;

namespace TrainScene;

/// A tree: brown trunk and three layers of triangular foliage.
public sealed class Tree(float x, float y, float size)
{
    public void Draw(Renderer r)
    {
        Rect(r, x - 5 * size, y, 10 * size, 40 * size, Rgb(0x8B4A1C), Rgb(0xC9772F));
        for (int i = 0; i < 3; i++)
        {
            float b = y + (30 + 20 * i) * size, half = (36 - 7 * i) * size;
            Triangle(r, x - half, b, x + half, b, x, b + 36 * size, Rgb(0x138A13), Rgb(0x9BE82B));
        }
    }
}
