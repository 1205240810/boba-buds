using Godot;

namespace Boba;

// Logical coordinates are shared with the command hit zones and automatic play tests.
public partial class Interface : Node2D
{
    public Canvas Layout;
    Texture2D atlas;
    readonly Texture2D[] cards = new Texture2D[4];
    public override void _Ready()
    {
        TextureFilter = TextureFilterEnum.Linear;
        atlas = GD.Load<Texture2D>("res://Art/bakery.png");
    }
    public override void _Draw()
    {
        foreach (var q in Layout.Quads)
        {
            Texture2D picture = q.Card == 0 ? atlas :
                (cards[q.Card - 1] ??= GD.Load<Texture2D>($"res://Art/Street/Card{q.Card - 1}.png"));
            DrawTextureRectRegion(picture, new Rect2(q.X, q.Y, q.W, q.H),
                new Rect2(q.U, q.V, q.A, q.B), Island.Swatch(q.Color, q.Alpha), false, false);
        }
    }
}
