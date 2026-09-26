using SFML.Graphics;

namespace pixelXPEye.Rendering;

public sealed class CanvasPresenter : IDisposable
{
    readonly PixelCanvas canvas;
    readonly Texture texture;
    readonly Sprite sprite;
    readonly byte[] regionBuffer;

    public CanvasPresenter(PixelCanvas canvas)
    {
        this.canvas = canvas;
        texture = new Texture((uint)canvas.Width, (uint)canvas.Height);
        sprite = new Sprite(texture);
        regionBuffer = new byte[canvas.Pixels.Length];
    }

    public void UploadAll() => texture.Update(canvas.Pixels);

    public void Upload(PixelRect region)
    {
        var clipped = region.Intersect(canvas.Bounds);
        if (clipped.IsEmpty)
        {
            return;
        }

        canvas.CopyRegion(clipped, regionBuffer);
        texture.Update(regionBuffer, (uint)clipped.Width, (uint)clipped.Height, (uint)clipped.X, (uint)clipped.Y);
    }

    public void Draw(RenderTarget target) => target.Draw(sprite);

    public void Dispose()
    {
        sprite.Dispose();
        texture.Dispose();
    }
}
