namespace DesktopCards.WinForms
{
    using System;
    using System.Collections.Generic;
    using System.Collections.Immutable;
    using System.Diagnostics;
    using System.Drawing;
    using System.IO;
    using System.Linq;
    using System.Text.Json;
    using System.Windows.Forms;
    using DesktopCards.Model;
    using DesktopCards.Serialization;
    using Microsoft.Win32;

    public partial class CardDisplayForm : ChromaKeyForm
    {
        private enum BoxDragMode
        {
            None = 0,
            MoveAll,
            MoveBox,
        }

        private AppState gameState;
        private Rectangle screenExtents;
        private Point dragStart;
        private BoxDragMode dragBox;
        private bool readyToMove;

        private static string SavePath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "cards", "user.json");

        public CardDisplayForm()
        {
            this.InitializeComponent();
            var codeMenuItem = new AttributionMenuItem("Code by ", "@otac0n");
            var artMenuItem = new AttributionMenuItem("Art by ", "@SeeOne");
            codeMenuItem.Click += (s, e) => Process.Start(new ProcessStartInfo("https://otac0n.com/links") { UseShellExecute = true });
            artMenuItem.Click += (s, e) => Process.Start(new ProcessStartInfo("https://seeone.itch.io/") { UseShellExecute = true });
            this.boxMenu.Items.Add(codeMenuItem);
            this.boxMenu.Items.Add(artMenuItem);
            this.trayIcon.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);

            AppState? gameState = null;

            try
            {
                gameState = JsonSerializer.Deserialize<AppState>(File.ReadAllText(SavePath), DefaultOptions.Instance);
                ////BringCardsWithinScreen();
            }
            catch (IOException)
            {
            }
            catch (JsonException)
            {
            }

            if (gameState != null)
            {
                this.gameState = gameState;
            }
            else
            {
                var center = Screen.PrimaryScreen.Bounds.Center;
                this.gameState = new()
                {
                    BoxPosition = new(center.X - 3 * Renderer.CardSize.Width / 2, center.Y - Renderer.CardSize.Height / 2),
                    Decks =
                    [
                        new()
                        {
                            Style = "classic",
                            CardBack = "blue",
                        },
                    ],
                    Placements = [],
                };

                this.DealNewGame((deckId, origin) => Games.BasicDeck(deckId, origin));
            }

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
            var point = this.PointToScreen(e.Location);
            if (Renderer.HitTestBox(this.gameState, point))
            {
                if (e.Button == MouseButtons.Left)
                {
                    this.dragStart = point;
                    this.dragBox = Renderer.HitTest(this.gameState, Renderer.GetBoxBounds(this.gameState)!.Value, out _, out _) ? BoxDragMode.MoveBox : BoxDragMode.MoveAll;
                }
                else if (e.Button == MouseButtons.Right)
                {
                    var design = this.gameState.Decks[0];
                    this.lightToolStripMenuItem.Checked = design.Style == "classic";
                    this.darkToolStripMenuItem.Checked = design.Style == "dark";
                    this.blueToolStripMenuItem.Checked = design.CardBack == "blue";
                    this.blueplainToolStripMenuItem.Checked = design.CardBack == "blue_plain";
                    this.redToolStripMenuItem.Checked = design.CardBack == "red";
                    this.redPlainToolStripMenuItem.Checked = design.CardBack == "red_plain";
                    this.boxMenu.Show(point);
                }

                return;
            }

            if (e.Button == MouseButtons.Left && this.gameState.Held.Count == 0)
            {
                if (Renderer.HitTest(this.gameState, point, out var hit, out var index))
                {
                    this.dragStart = point;
                    if (hit is PilePlacement<Point> pile)
                    {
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
                                            ? new PilePlacement<Point> { Pile = new Stack { Direction = stack.Direction, Cards = held }, Point = point + Renderer.GetDragHandle(stack.Direction) }
                                            : new CardPlacement<Point> { Card = held[0], Point = point + Renderer.GetDragHandle(Direction.None) }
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
                                Held = [new CardPlacement<Point> { Card = top, Point = point + Renderer.GetDragHandle(Direction.None) }],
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
                if (Renderer.HitTest(this.gameState, point, out var hit, out var index))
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
            if (this.dragBox != BoxDragMode.None || this.gameState.Held.Count > 0)
            {
                this.DragHeld(this.PointToScreen(e.Location));
            }
        }

        private void CardDisplayForm_MouseUp(object? sender, MouseEventArgs e)
        {
            var point = this.PointToScreen(e.Location);
            this.DragHeld(point);
            if (this.dragBox != BoxDragMode.None)
            {
                this.dragBox = BoxDragMode.None;
                return;
            }

            if (e.Button == MouseButtons.Left && this.gameState.Held.Count > 0)
            {
                this.Capture = false;

                if (this.gameState.Held.Count == 1)
                {
                    var held = this.gameState.Held[0];
                    var direction = Direction.None;
                    if (held is CardPlacement<Point>
                        ? Renderer.HitTest(this.gameState, new Rectangle(held.Point, Renderer.CardSize), out var hit, out direction)
                        : Renderer.HitTest(this.gameState, held.Point + Renderer.CardSize / 2, out hit))
                    {
                        switch (hit)
                        {
                            case CardPlacement<Point> card:
                                switch (held)
                                {
                                    case CardPlacement<Point> heldCard:
                                        var pile = direction == Direction.None
                                            ? new Pile { Cards = [card.Card, heldCard.Card] }
                                            : new Stack { Direction = direction, Cards = [card.Card, heldCard.Card] };
                                        this.gameState = this.gameState with
                                        {
                                            Placements = this.gameState.Placements.Replace(hit, new PilePlacement<Point> { Point = card.Point, Pile = pile }),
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
                                switch (held)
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
                                switch (held)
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
            if (this.dragBox != BoxDragMode.None || this.gameState.Held.Count > 0)
            {
                var delta = new Size(Point.Subtract(point, new(this.dragStart)));
                this.dragStart = point;
                this.Capture = true;
                this.Invalidate();

                if (this.dragBox != BoxDragMode.None)
                {
                    this.gameState = this.gameState with
                    {
                        BoxPosition = this.gameState.BoxPosition + delta,
                        Placements = this.dragBox == BoxDragMode.MoveAll ? [.. this.gameState.Placements.Select(p => p with { Point = p.Point + delta })] : this.gameState.Placements,
                    };
                }
                else
                {
                    this.gameState = this.gameState with
                    {
                        Held = [.. this.gameState.Held.Select(p => p with { Point = p.Point + delta })],
                    };
                }
            }
        }

        private static Rectangle GetScreenExtents() =>
            Screen.AllScreens.Select(s => s.Bounds).GetBounds();

        private static Rectangle GetGameStateExtents(AppState gameState) =>
            gameState.Placements.Concat(gameState.Held).Select(e => Renderer.GetBounds(gameState, e)).Concat(Renderer.GetBoxBounds(gameState) is Rectangle rect ? [rect] : []).GetBounds();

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
                if (Debugger.IsAttached)
                {
                    this.RenderDebugAreas(e.Graphics, this.gameState);
                }

                this.readyToMove = false;
            }
            finally
            {
                e.Graphics.Restore(state);
            }
        }

        [Conditional("DEBUG")]
        private void RenderDebugAreas(Graphics g, AppState gameState)
        {
            return;
            foreach (var placement in gameState.Placements)
            {
                var r = Renderer.GetBounds(gameState, placement);
                r.X -= 1;
                r.Y -= 1;
                r.Width += 1;
                r.Height += 1;
                g.DrawRectangle(Pens.White, r);
            }

            var rect = this.ClientRectangle;
            rect.Width -= 1;
            rect.Height -= 1;
            g.DrawRectangle(Pens.Red, this.RectangleToScreen(rect));
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "cards", "user.json");
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.WriteAllText(path, JsonSerializer.Serialize(this.gameState, DefaultOptions.Instance));
            }
            catch (IOException)
            {
            }
            catch (JsonException)
            {
            }

            this.Close();
        }

        private void resetDeckToolStripMenuItem_Click(object sender, EventArgs e) => this.DealNewGame((deck, origin) => Games.BasicDeck(deck, origin));

        private void klondikeToolStripMenuItem_Click(object sender, EventArgs e) => this.DealNewGame(Games.Klondike);

        private void freeCellToolStripMenuItem_Click(object sender, EventArgs e) => this.DealNewGame(Games.FreeCell);

        private void spiderToolStripMenuItem_Click(object sender, EventArgs e) => this.DealNewGame(Games.Spider);

        private void pyramidToolStripMenuItem_Click(object sender, EventArgs e) => this.DealNewGame(Games.Pyramid);

        private void golfToolStripMenuItem_Click(object sender, EventArgs e) => this.DealNewGame(Games.Golf);

        private void pickUpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var screen = Screen.FromControl(this);
            var center = screen.Bounds.Center;
            this.DealNewGame((deck, origin) => Games.FiftyTwoCardPickUp(deck, center, screen.Bounds.Size / 10), state => state with { BoxPosition = new(center.X - 3 * Renderer.CardSize.Width / 2, center.Y - Renderer.CardSize.Height / 2) });
        }

        private void DealNewGame(Func<int, Point, IEnumerable<Placement<Point>>> makeDeck, Func<AppState, AppState>? updateState = null)
        {
            updateState ??= s => s;
            var cardSize = Renderer.CardSize;
            var boxSize = Renderer.GetBoxBounds(this.gameState)?.Size ?? Size.Empty;
            var origin = this.gameState.BoxPosition + new Size(cardSize.Width + cardSize.Height / 4, (boxSize.Height - cardSize.Height) / 2);
            var cards = Enumerable.Range(0, this.gameState.Decks.Count).SelectMany(deckId => makeDeck(deckId, origin)).ToImmutableList();
            this.gameState = updateState(this.gameState with { Placements = cards });
            this.Invalidate();
        }

        private void lightToolStripMenuItem_Click(object sender, EventArgs e) => this.UpdateStyle(design => design with { Style = "classic" });

        private void darkToolStripMenuItem_Click(object sender, EventArgs e) => this.UpdateStyle(design => design with { Style = "dark" });

        private void blueToolStripMenuItem_Click(object sender, EventArgs e) => this.UpdateStyle(design => design with { CardBack = "blue" });

        private void bluePlainToolStripMenuItem_Click(object sender, EventArgs e) => this.UpdateStyle(design => design with { CardBack = "blue_plain" });

        private void redToolStripMenuItem_Click(object sender, EventArgs e) => this.UpdateStyle(design => design with { CardBack = "red" });

        private void redPlainToolStripMenuItem_Click(object sender, EventArgs e) => this.UpdateStyle(design => design with { CardBack = "red_plain" });

        private void UpdateStyle(Func<DeckDesign, DeckDesign> updateDeck)
        {
            this.gameState = this.gameState with
            {
                Decks = [.. this.gameState.Decks.Select(updateDeck)],
            };
            this.Invalidate();
        }
    }
}
