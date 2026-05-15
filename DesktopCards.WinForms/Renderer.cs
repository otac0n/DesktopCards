namespace DesktopCards.WinForms
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics.CodeAnalysis;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Globalization;
    using System.Linq;
    using System.Threading.Tasks;
    using DesktopCards.Assets;
    using DesktopCards.Model;

    internal class Renderer
    {
        public const int Scale = 2;
        public static readonly Size CardSize = new(24 * Scale, 32 * Scale);

        private static readonly Dictionary<string, Task<Bitmap>> sprites = new();
        private static readonly AssetLoader assetLoader = new();

        public static void Render(Graphics graphics, AppState gameState)
        {
            graphics.CompositingQuality = CompositingQuality.HighSpeed;
            graphics.PixelOffsetMode = PixelOffsetMode.HighSpeed;
            graphics.SmoothingMode = SmoothingMode.HighSpeed;
            graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
            RenderPlacements(graphics, gameState, gameState.Placements);
            RenderBox(graphics, gameState);
            RenderPlacements(graphics, gameState, gameState.Held);
        }

        private static void RenderPlacements(Graphics graphics, AppState gameState, IEnumerable<Placement<Point>> placements)
        {
            foreach (var placement in placements)
            {
                switch (placement)
                {
                    case CardPlacement<Point> card:
                        Render(graphics, gameState, card);
                        break;
                    case PilePlacement<Point> pile:
                        Render(graphics, gameState, pile);
                        break;
                }
            }
        }

        public static bool HitTest(AppState gameState, Point point, [NotNullWhen(true)] out Placement<Point>? hit)
        {
            for (var i = gameState.Placements.Count - 1; i >= 0; i--)
            {
                switch (gameState.Placements[i])
                {
                    case CardPlacement<Point> card:
                        if (HitTest(card, point))
                        {
                            hit = card;
                            return true;
                        }

                        break;

                    case PilePlacement<Point> pile:
                        if (HitTest(pile, point))
                        {
                            hit = pile;
                            return true;
                        }

                        break;
                }
            }

            hit = default;
            return false;
        }

        public static bool HitTest(AppState gameState, Rectangle area, [NotNullWhen(true)] out Placement<Point>? hit, out Direction direction)
        {
            for (var i = gameState.Placements.Count - 1; i >= 0; i--)
            {
                switch (gameState.Placements[i])
                {
                    case CardPlacement<Point> card:
                        if (HitTest(card, area, out direction))
                        {
                            hit = card;
                            return true;
                        }

                        break;

                    case PilePlacement<Point> pile:
                        if (HitTest(pile, area, out direction))
                        {
                            hit = pile;
                            return true;
                        }

                        break;
                }
            }

            hit = default;
            direction = Direction.None;
            return false;
        }

        public static bool HitTest(AppState gameState, Point point, [NotNullWhen(true)] out Placement<Point>? hit, out int index)
        {
            for (var i = gameState.Placements.Count - 1; i >= 0; i--)
            {
                switch (gameState.Placements[i])
                {
                    case CardPlacement<Point> card:
                        if (HitTest(card, point))
                        {
                            hit = card;
                            index = -1;
                            return true;
                        }

                        break;

                    case PilePlacement<Point> pile:
                        if (HitTest(pile, point, out index))
                        {
                            hit = pile;
                            return true;
                        }

                        break;
                }
            }

            hit = default;
            index = -1;
            return false;
        }

        public static Rectangle GetBounds(AppState gameState, Placement<Point> placement)
        {
            return placement switch
            {
                CardPlacement<Point> card => GetBounds(card),
                PilePlacement<Point> pile => GetBounds(pile),
                _ => throw new NotSupportedException(),
            };
        }

        private static void Render(Graphics graphics, AppState gameState, PilePlacement<Point> pile)
        {
            var offset = GetPileOffset(pile);

            for (var i = 0; i < pile.Pile.Cards.Count; i++)
            {
                var point = pile.Point;
                point.X += (int)Math.Round(offset.X * i);
                point.Y += (int)Math.Round(offset.Y * i);
                RenderCard(graphics, gameState, point, pile.Pile.Cards[i]);
            }
        }

        private static bool HitTest(PilePlacement<Point> pile, Point point) => GetBounds(pile).Contains(point);

        private static bool HitTest(PilePlacement<Point> pile, Rectangle area, out Direction direction)
        {
            direction = Direction.None;
            var point = area.Location + area.Size / 2;
            return GetBounds(pile).Contains(point);
        }

        private static Rectangle GetBounds(PilePlacement<Point> pile)
        {
            var offset = GetPileOffset(pile);

            var last = pile.Pile.Cards.Count - 1;

            var rect = new Rectangle(pile.Point, CardSize);

            var left = Math.Min(rect.Left + (int)Math.Round(offset.X * last), rect.Left);
            var top = Math.Min(rect.Top + (int)Math.Round(offset.Y * last), rect.Top);
            var right = Math.Max(rect.Right + (int)Math.Round(offset.X * last), rect.Right);
            var bottom = Math.Max(rect.Bottom + (int)Math.Round(offset.Y * last), rect.Bottom);
            return new Rectangle(left, top, right - left, bottom - top);
        }

        public static bool HitTest(PilePlacement<Point> pile, Point point, out int index)
        {
            var offset = GetPileOffset(pile);

            var last = pile.Pile.Cards.Count - 1;

            var rect = new Rectangle(pile.Point, CardSize);

            var left = Math.Min(rect.Left + (int)Math.Round(offset.X * last), rect.Left);
            var top = Math.Min(rect.Top + (int)Math.Round(offset.Y * last), rect.Top);
            var right = Math.Max(rect.Right + (int)Math.Round(offset.X * last), rect.Right);
            var bottom = Math.Max(rect.Bottom + (int)Math.Round(offset.Y * last), rect.Bottom);
            rect = new Rectangle(left, top, right - left, bottom - top);
            if (rect.Contains(point))
            {
                float relPos;
                float magnitude;

                if (offset.Y != 0)
                {
                    magnitude = MathF.Abs(offset.Y);
                    relPos = offset.Y > 0
                        ? point.Y - pile.Point.Y
                        : pile.Point.Y + CardSize.Height - 1 - point.Y;
                }
                else
                {
                    magnitude = MathF.Abs(offset.X);
                    relPos = offset.X > 0
                        ? point.X - pile.Point.X
                        : pile.Point.X + CardSize.Width - 1 - point.X;
                }

                var k = Math.Clamp((int)MathF.Floor(relPos / magnitude), 0, last);
                index = k;
                return true;
            }

            index = -1;
            return false;
        }

        private static void Render(Graphics graphics, AppState gameState, CardPlacement<Point> card)
        {
            RenderCard(graphics, gameState, card.Point, card.Card);
        }

        private static bool HitTest(CardPlacement<Point> card, Point point) => GetBounds(card).Contains(point);

        private static bool HitTest(CardPlacement<Point> card, Rectangle area, out Direction direction)
        {
            var point = area.Location + area.Size / 2;
            var bounds = GetBounds(card);
            if (bounds.Contains(point))
            {
                var center = new Point(bounds.Left + bounds.Width / 2, bounds.Top + bounds.Height / 2);
                var dx = point.X - center.X;
                var dy = point.Y - center.Y;

                if (Math.Abs(dx) > CardSize.Width / 8 || Math.Abs(dy) > CardSize.Height / 8)
                {
                    var angle = Math.Atan2(dy, dx) * (180 / Math.PI);
                    if (angle < 0)
                    {
                        angle += 360;
                    }
                    direction = angle switch
                    {
                        >= 45 and < 135 => Direction.Bottom,
                        >= 135 and < 225 => Direction.Left,
                        >= 225 and < 315 => Direction.Top,
                        _ => Direction.Right,
                    };
                }
                else
                {
                    direction = Direction.None;
                }

                return true;
            }

            direction = Direction.None;
            return false;
        }

        private static Rectangle GetBounds(CardPlacement<Point> card) => new(card.Point, CardSize);

        private static void RenderCard(Graphics graphics, AppState gameState, Point position, Card card)
        {
            var task = GetCardAssetTask(gameState, card);
            if (task?.IsCompletedSuccessfully == true)
            {
                graphics.DrawImage(task.Result, new Rectangle(position, CardSize));
            }
        }

        public static Rectangle? GetBoxBounds(AppState gameState)
        {
            var task = GetBoxAssetTask(gameState);
            if (task?.IsCompletedSuccessfully == true)
            {
                return new Rectangle(gameState.BoxPosition, task.Result.Size * Scale);
            }

            return null;
        }

        private static void RenderBox(Graphics graphics, AppState gameState)
        {
            var task = GetBoxAssetTask(gameState);
            if (task?.IsCompletedSuccessfully == true)
            {
                var image = task.Result;
                graphics.DrawImage(image, new Rectangle(gameState.BoxPosition, image.Size * Scale));
            }
        }

        public static bool HitTestBox(AppState gameState, Point point)
        {
            return GetBoxBounds(gameState)?.Contains(point) ?? false;
        }

        private static PointF GetPileOffset(PilePlacement<Point> pile)
        {
            if (pile.Pile is Stack stack && TryConvertDirectionToSize(stack.Direction, out var size))
            {
                var thickness = CardSize.Height / 4f;
                return new(size.Width * thickness, size.Height * thickness);
            }
            else
            {
                return new(0, -Scale / 5f);
            }
        }

        public static Size GetDragHandle(Direction direction)
        {
            TryConvertDirectionToSize(direction, out var size);
            size.Width *= 3 * CardSize.Width / 8;
            size.Height *= 3 * CardSize.Height / 8;
            return size - CardSize / 2;
        }

        private static bool TryConvertDirectionToSize(Direction direction, out Size size)
        {
            var (x, y) = (0, 0);
            if ((direction & Direction.Left) == Direction.Left)
            {
                if ((direction & Direction.Right) == Direction.Right)
                {
                    size = default;
                    return false;
                }

                x = -1;
            }
            else if ((direction & Direction.Right) == Direction.Right)
            {
                x = +1;
            }

            if ((direction & Direction.Top) == Direction.Top)
            {
                if ((direction & Direction.Bottom) == Direction.Bottom)
                {
                    size = default;
                    return false;
                }

                y = -1;
            }
            else if ((direction & Direction.Bottom) == Direction.Bottom)
            {
                y = +1;
            }

            size = new(x, y);
            return x != 0 || y != 0;
        }

        private static Task<Bitmap> GetCardAssetTask(AppState gameState, Card card) => GetAssetOrCreateAssetTask(GetCardAssetName(gameState.Decks[card.DeckId], card));

        private static Task<Bitmap> GetBoxAssetTask(AppState gameState) => GetAssetOrCreateAssetTask(gameState.Decks.TryGetValue(1, out var deck) ? $@"{deck.Design.Style}\box_{deck.Design.CardBack}.png" : $@"{"dark"}\box_{"blue"}.png");

        private static Task<Bitmap> GetAssetOrCreateAssetTask(string assetName)
        {
            return sprites.TryGetValue(assetName, out var task) ? task : (sprites[assetName] = assetLoader.Load<Bitmap>(assetName, async stream => Image.FromStream(stream) as Bitmap));
        }

        private static string GetCardAssetName(Deck deck, Card card)
        {
            if (card.Flipped)
            {
                return $@"{deck.Design.Style}\back_{deck.Design.CardBack}.png";
            }

            if (card.Id < 52)
            {
                var rankStr = card.Rank switch
                {
                    1 => "A",
                    11 => "J",
                    12 => "Q",
                    13 => "K",
                    var c => c.ToString(CultureInfo.InvariantCulture),
                };
                var suitStr = card.Suit.ToString().ToLowerInvariant();
                return $@"{deck.Design.Style}\{suitStr}_{rankStr}.png";
            }

            switch (card.Id - 52)
            {
                case 0: return $@"{deck.Design.Style}\joker_1.png";
                case 1: return $@"{deck.Design.Style}\joker_2.png";
                default: throw new ArgumentOutOfRangeException(nameof(card), $"Invalid card ID: {card.Id}");
            }
        }
    }
}
