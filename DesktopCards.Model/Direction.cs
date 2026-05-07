namespace DesktopCards.Model
{
    using System;

    [Flags]
    public enum Direction
    {
        None = 0,
        Top = 0b0001,
        Right = 0b0010,
        Bottom = 0b0100,
        Left = 0b1000,
        TopLeft = Top | Left,
        TopRight = Top | Right,
        BottomRight = Bottom | Right,
        BottomLeft = Bottom | Left,
    }
}
