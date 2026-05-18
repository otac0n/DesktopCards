namespace DesktopCards
{
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Linq;

    public static class DrawingExtensions
    {
        extension(Rectangle rect)
        {
            public Point Center => rect.Location + rect.Size / 2;
        }

        public static Rectangle GetBounds(this IEnumerable<Rectangle> rectangles)
        {
            var (min, max) = rectangles.Aggregate(
                (Min: new Point(int.MaxValue, int.MaxValue), Max: new Point(int.MinValue, int.MinValue)),
                (e, b) => (
                    new(Math.Min(e.Min.X, b.Left), Math.Min(e.Min.Y, b.Top)),
                    new(Math.Max(e.Max.X, b.Right), Math.Max(e.Max.Y, b.Bottom))));
            return new(min, new(max - new Size(min)));
        }
    }
}
