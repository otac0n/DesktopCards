namespace DesktopCards.WinForms
{
    using System;
    using System.Collections.Immutable;
    using System.Drawing;
    using System.Linq;
    using System.Windows.Forms;
    using DesktopCards.Model;
    using Microsoft.Win32;

    public partial class CardDisplayForm : ChromaKeyForm
    {
        private GameState<Point> gameState;
        private Rectangle screenExtents;
        private Point dragStart;
        private bool readyToMove;

        public CardDisplayForm()
        {
            this.InitializeComponent();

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
            };

            var center = new Point(Screen.PrimaryScreen.Bounds.Size / 2);
            this.gameState = new()
            {
                Decks = decks.ToImmutableDictionary(d => d.Id),
                Placements = [.. decks.SelectMany((deck, i) => Games.BasicDeck(deck, center))],
            };

            this.screenExtents = GetScreenExtents();
            SystemEvents.DisplaySettingsChanged += (e, a) =>
            {
                this.screenExtents = GetScreenExtents();
                ////BringCardsWithinScreen();
            };

            this.MouseDown += this.CardDisplayForm_MouseDown;
            this.MouseMove += this.CardDisplayForm_MouseMove;
            this.MouseUp += this.CardDisplayForm_MouseUp;

            this.FormBorderStyle = FormBorderStyle.None;
            this.DoubleBuffered = true;
        }

        private void CardDisplayForm_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && this.gameState.Held.Count == 0)
            {
                var point = this.PointToScreen(e.Location);
                if (Renderer.HitTest(this.gameState, point, out var hit))
                {
                    this.dragStart = point;
                    if (hit is PilePlacement<Point> pile)
                    {
                        Renderer.HitTest(pile, point, out var index);
                        if (pile.Pile is Stack stack)
                        {
                            if (index > 0)
                            {
                                var cards = stack.Cards.RemoveRange(index, stack.Cards.Count - index);
                                var held = stack.Cards.RemoveRange(0, index);

                                this.gameState = this.gameState with
                                {
                                    Placements = this.gameState.Placements.Replace(hit, cards.Count > 1
                                        ? pile with { Pile = stack with { Cards = cards } }
                                        : new CardPlacement<Point> { Card = cards[0], Point = pile.Point }),
                                    Held = [
                                        held.Count > 1
                                            ? new PilePlacement<Point> { Pile = new Stack { Direction = stack.Direction, Cards = held }, Point = new(point.X - Renderer.CardSize.Width / 2, point.Y - Renderer.CardSize.Height / 8) }
                                            : new CardPlacement<Point> { Card = held[0], Point = point - Renderer.CardSize / 2 }
                                    ],
                                };
                                this.Invalidate();
                                return;
                            }
                        }
                        else if (index == pile.Pile.Cards.Count - 1)
                        {
                            var top = pile.Pile.Cards[index];
                            var cards = pile.Pile.Cards.RemoveAt(index);

                            this.gameState = this.gameState with
                            {
                                Placements = this.gameState.Placements.Replace(hit, cards.Count > 1 ? pile with { Pile = pile.Pile with { Cards = cards } } : new CardPlacement<Point> { Card = cards[^1], Point = pile.Point }),
                                Held = [new CardPlacement<Point> { Card = top, Point = point - Renderer.CardSize / 2 }],
                            };
                            this.Invalidate();
                            return;
                        }
                    }

                    this.gameState = this.gameState with
                    {
                        Placements = this.gameState.Placements.Remove(hit),
                        Held = [hit],
                    };
                }
            }
            else if (e.Button == MouseButtons.Right && this.gameState.Held.Count == 0)
            {
                var point = this.PointToScreen(e.Location);
                if (Renderer.HitTest(this.gameState, point, out var hit))
                {
                    switch (hit)
                    {
                        case CardPlacement<Point> card:
                            this.gameState = this.gameState with
                            {
                                Placements = this.gameState.Placements.Remove(hit).Add(card with { Card = card.Card with { Flipped = !card.Card.Flipped } }),
                            };
                            this.Invalidate(this.RectangleToClient(Renderer.GetBounds(this.gameState, hit)));
                            break;

                        case PilePlacement<Point> pile:
                            Renderer.HitTest(pile, point, out var index);
                            if (pile.Pile is Stack stack)
                            {

                                this.gameState = this.gameState with
                                {
                                    Placements = this.gameState.Placements.Remove(hit).Add(pile with { Pile = pile.Pile with { Cards = [.. pile.Pile.Cards.Select((c, i) => i >= index ? c with { Flipped = !c.Flipped } : c)] } }),
                                };
                                this.Invalidate(this.RectangleToClient(Renderer.GetBounds(this.gameState, hit)));
                            }
                            else if (index == pile.Pile.Cards.Count - 1)
                            {
                                this.gameState = this.gameState with
                                {
                                    Placements = this.gameState.Placements.Remove(hit).Add(pile with { Pile = pile.Pile with { Cards = pile.Pile.Cards.SetItem(pile.Pile.Cards.Count - 1, pile.Pile.Cards[^1] with { Flipped = !pile.Pile.Cards[^1].Flipped }) } }),
                                };
                                this.Invalidate(this.RectangleToClient(Renderer.GetBounds(this.gameState, hit)));
                            }

                            break;
                    }
                }
            }
            else if (e.Button == MouseButtons.Right && this.gameState.Held.Count == 1)
            {
                switch (this.gameState.Held[0])
                {
                    case CardPlacement<Point> card:
                        this.gameState = this.gameState with
                        {
                            Held = [card with { Card = card.Card with { Flipped = !card.Card.Flipped } }],
                        };
                        break;

                    case PilePlacement<Point> pile:
                        this.gameState = this.gameState with
                        {
                            Held = [pile with { Pile = pile.Pile with { Cards = [.. (pile.Pile is Stack ? pile.Pile.Cards : pile.Pile.Cards.Reverse()).Select(c => c with { Flipped = !c.Flipped })] } }],
                        };
                        break;
                }
            }
        }

        private void CardDisplayForm_MouseMove(object? sender, MouseEventArgs e)
        {
            if (this.gameState.Held.Count > 0)
            {
                this.DragHeld(this.PointToScreen(e.Location));
            }
        }

        private void CardDisplayForm_MouseUp(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && this.gameState.Held.Count > 0)
            {
                var point = this.PointToScreen(e.Location);
                this.DragHeld(point);
                this.Capture = false;

                if (this.gameState.Held.Count == 1 && Renderer.HitTest(this.gameState, point, out var hit))
                {
                    switch (hit)
                    {
                        case CardPlacement<Point> card:
                            switch (this.gameState.Held[0])
                            {
                                case CardPlacement<Point> heldCard:
                                    this.gameState = this.gameState with
                                    {
                                        Placements = this.gameState.Placements.Replace(hit, new PilePlacement<Point> { Point = card.Point, Pile = new Pile { Cards = [card.Card, heldCard.Card] } }),
                                        Held = [],
                                    };
                                    return;

                                case PilePlacement<Point> heldPile:
                                    this.gameState = this.gameState with
                                    {
                                        Placements = this.gameState.Placements.Replace(hit, heldPile with { Point = card.Point, Pile = heldPile.Pile with { Cards = heldPile.Pile.Cards.Insert(0, card.Card) } }),
                                        Held = [],
                                    };
                                    return;
                            }

                            break;

                        case PilePlacement<Point> pile when pile.Pile is Stack stack:
                            switch (this.gameState.Held[0])
                            {
                                case CardPlacement<Point> heldCard:
                                    this.gameState = this.gameState with
                                    {
                                        Placements = this.gameState.Placements.Replace(hit, pile with { Pile = pile.Pile with { Cards = [.. pile.Pile.Cards, heldCard.Card] } }),
                                        Held = [],
                                    };
                                    return;

                                case PilePlacement<Point> heldPile when heldPile.Pile is Stack heldStack:
                                    if (stack.Direction == heldStack.Direction)
                                    {
                                        this.gameState = this.gameState with
                                        {
                                            Placements = this.gameState.Placements.Replace(hit, pile with { Pile = pile.Pile with { Cards = [.. pile.Pile.Cards, .. heldPile.Pile.Cards] } }),
                                            Held = [],
                                        };
                                        return;
                                    }

                                    break;
                            }

                            break;

                        case PilePlacement<Point> pile:
                            switch (this.gameState.Held[0])
                            {
                                case CardPlacement<Point> heldCard:
                                    this.gameState = this.gameState with
                                    {
                                        Placements = this.gameState.Placements.Replace(hit, pile with { Pile = pile.Pile with { Cards = [.. pile.Pile.Cards, heldCard.Card] } }),
                                        Held = [],
                                    };
                                    return;

                                case PilePlacement<Point> heldPile:
                                    this.gameState = this.gameState with
                                    {
                                        Placements = this.gameState.Placements.Replace(hit, pile with { Pile = pile.Pile with { Cards = [.. pile.Pile.Cards, .. heldPile.Pile.Cards] } }),
                                        Held = [],
                                    };
                                    return;
                            }

                            break;
                    }
                }

                this.gameState = this.gameState with
                {
                    Placements = this.gameState.Placements.AddRange(this.gameState.Held),
                    Held = [],
                };
            }
        }

        private void DragHeld(Point point)
        {
            if (this.gameState.Held.Count > 0)
            {
                var delta = new Size(Point.Subtract(point, new(this.dragStart)));
                this.dragStart = point;
                this.gameState = this.gameState with
                {
                    Held = [.. this.gameState.Held.Select(p => p with { Point = p.Point + delta })],
                };
                this.Capture = true;
                this.Invalidate();
            }
        }

        private static Rectangle GetScreenExtents()
        {
            var fullExtents = Screen.AllScreens.Aggregate(
                new
                {
                    Min = new Point(int.MaxValue, int.MaxValue),
                    Max = new Point(int.MinValue, int.MinValue),
                },
                (e, s) => new
                {
                    Min = new Point(Math.Min(e.Min.X, s.Bounds.Left), Math.Min(e.Min.Y, s.Bounds.Top)),
                    Max = new Point(Math.Max(e.Max.X, s.Bounds.Right), Math.Max(e.Max.Y, s.Bounds.Bottom)),
                });
            return new Rectangle(fullExtents.Min, new(Point.Subtract(fullExtents.Max, new(fullExtents.Min))));
        }

        private static Rectangle GetGameStateExtents(GameState<Point> gameState)
        {
            var fullExtents = gameState.Placements.Concat(gameState.Held).Select(e => Renderer.GetBounds(gameState, e)).Aggregate(
                new
                {
                    Min = new Point(int.MaxValue, int.MaxValue),
                    Max = new Point(int.MinValue, int.MinValue),
                },
                (e, b) => new
                {
                    Min = new Point(Math.Min(e.Min.X, b.Left), Math.Min(e.Min.Y, b.Top)),
                    Max = new Point(Math.Max(e.Max.X, b.Right), Math.Max(e.Max.Y, b.Bottom)),
                });
            return new Rectangle(fullExtents.Min, new(Point.Subtract(fullExtents.Max, new(fullExtents.Min))));
        }

        private void Form_Paint(object sender, PaintEventArgs e)
        {
            bool SizeFormAroundCards()
            {
                var fullExtents = this.screenExtents;
                var stateExtents = GetGameStateExtents(this.gameState);
                stateExtents.Intersect(fullExtents); // TODO: We can move things back on screen if they aren't in hand.

                var resize = false;
                if (this.Top > stateExtents.Top ||
                    this.Left > stateExtents.Left ||
                    this.Bottom < stateExtents.Bottom ||
                    this.Right < stateExtents.Right)
                {
                    resize = true;
                }

                if (resize)
                {
                    if (this.DoubleBuffered && !this.readyToMove)
                    {
                        // return true to clear the back buffer and invalidate again, allowing the form to move while invisible
                        return true;
                    }

                    this.Top = Math.Max(fullExtents.Top, stateExtents.Top - 200);
                    this.Left = Math.Max(fullExtents.Left, stateExtents.Left - 200);
                    var right = Math.Min(fullExtents.Right, stateExtents.Right + 200);
                    var bottom = Math.Min(fullExtents.Bottom, stateExtents.Bottom + 200);
                    this.Width = right - this.Left;
                    this.Height = bottom - this.Top;
                }

                return false;
            }

            if (SizeFormAroundCards())
            {
                this.readyToMove = true;
                this.Invalidate();
                return;
            }

            var state = e.Graphics.Save();
            try
            {
                var offset = this.PointToScreen(Point.Empty);
                e.Graphics.TranslateTransform(-offset.X, -offset.Y);
                Renderer.Render(e.Graphics, this.gameState);

#if DEBUG
                foreach (var placement in this.gameState.Placements)
                {
                    var r = Renderer.GetBounds(this.gameState, placement);
                    r.X -= 1;
                    r.Y -= 1;
                    r.Width += 1;
                    r.Height += 1;
                    e.Graphics.DrawRectangle(Pens.White, r);
                }
#endif

                this.readyToMove = false;
            }
            finally
            {
                e.Graphics.Restore(state);
            }

#if DEBUG
            var rect = this.ClientRectangle;
            rect.Width -= 1;
            rect.Height -= 1;
            e.Graphics.DrawRectangle(Pens.Red, rect);
#endif
        }
    }
}
