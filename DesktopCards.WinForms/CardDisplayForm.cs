namespace DesktopCards.WinForms
{
    using System;
    using System.Collections.Generic;
    using System.Collections.Immutable;
    using System.Drawing;
    using System.Globalization;
    using System.Linq;
    using System.Threading.Tasks;
    using System.Windows.Forms;
    using DesktopCards.Assets;
    using DesktopCards.Model;

    public partial class CardDisplayForm : ChromaKeyForm
    {
        private readonly AssetLoader assetLoader = new();
        private readonly Dictionary<string, Task<Bitmap>> sprites = new();
        private readonly GameState<Point> gameState;

        public CardDisplayForm()
        {
            var decks = new Deck[]
            {
                new()
                {
                    Id = 1,
                    Design = new()
                    {
                        Style = "classic",
                        CardBack = "blue",
                    },
                },
                new()
                {
                    Id = 2,
                    Design = new()
                    {
                        Style = "classic",
                        CardBack = "blue_plain",
                    },
                },
                new()
                {
                    Id = 3,
                    Design = new()
                    {
                        Style = "classic",
                        CardBack = "red",
                    },
                },
                new()
                {
                    Id = 4,
                    Design = new()
                    {
                        Style = "classic",
                        CardBack = "red_plain",
                    },
                },
            };

            this.gameState = new()
            {
                Decks = decks.ToImmutableDictionary(d => d.Id),
                Placements = [.. decks.Select((deck, i) => (Placement<Point>)new PilePlacement<Point>
                {
                    Point = new(50 * (i + 1), 50),
                    Pile = new Stack()
                    {
                        Direction = Direction.Bottom,
                        Cards = Enumerable.Range(0, 54).Select(id => new Card
                        {
                            DeckId = deck.Id,
                            Id = id,
                            //Flipped = true,
                        }).Aggregate(ImmutableStack<Card>.Empty, (s, e) => s.Push(e)),
                    },
                })],
            };

            this.InitializeComponent();
        }

        private void Form_Paint(object sender, PaintEventArgs e)
        {
            Render(e.Graphics, this.gameState);
        }

        private void Render(Graphics graphics, GameState<Point> gameState)
        {
            foreach (var placement in this.gameState.Placements)
            {
                switch (placement)
                {
                    case CardPlacement<Point> card:
                        this.Render(graphics, card);
                        break;
                    case PilePlacement<Point> pile:
                        this.Render(graphics, pile);
                        break;
                }
            }
        }

        private void Render(Graphics graphics, PilePlacement<Point> pile)
        {
            PointF offset = pile.Pile switch
            {
                Stack stack => stack.Direction switch
                {
                    Direction.Top => new(0, -8),
                    Direction.Right => new(8, 0),
                    Direction.Bottom => new(0, 8),
                    Direction.Left => new(-8, 0),
                },
                _ => new(0, -1 / 3f),
            };

            void Render(ref int count, ImmutableStack<Card> cards)
            {
                var rest = cards.Pop(out var card);
                if (!rest.IsEmpty)
                {
                    Render(ref count, rest);
                }

                var point = pile.Point;
                point.X = (int)Math.Round(point.X + offset.X * count);
                point.Y = (int)Math.Round(point.Y + offset.Y * count);
                RenderCard(graphics, point, card);
                count += 1;
            }

            var count = 0;
            Render(ref count, pile.Pile.Cards);
        }

        private void Render(Graphics graphics, CardPlacement<Point> card)
        {
            RenderCard(graphics, card.Point, card.Card);
        }

        private void RenderCard(Graphics graphics, Point position, Card card)
        {
            var task = this.GetCardAssetTask(card);
            if (task?.IsCompletedSuccessfully == true)
            {
                graphics.DrawImageUnscaled(task.Result, position);
            }
        }

        private Task<Bitmap> GetCardAssetTask(Card card)
        {
            var assetName = GetCardAssetName(this.gameState.Decks[card.DeckId], card);
            return this.sprites.TryGetValue(assetName, out var task) ? task : (this.sprites[assetName] = this.assetLoader.Load<Bitmap>(assetName, async stream => Image.FromStream(stream) as Bitmap));
        }

        static string GetCardAssetName(Deck deck, Card card)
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
