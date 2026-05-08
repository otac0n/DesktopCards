namespace DesktopCards.WinForms
{
    using System;
    using System.Collections.Generic;
    using System.Collections.Immutable;
    using System.Drawing;
    using System.Linq;
    using DesktopCards.Model;

    public static class Games
    {

        public static IEnumerable<Placement<Point>> BasicDeck(Deck deck, Point center, bool includeJokers = true) =>
            [
                new PilePlacement<Point>
                {
                    Point = new(center.X - Renderer.CardSize.Width / 2, center.Y - Renderer.CardSize.Height / 2),
                    Pile = new()
                    {
                        Cards = Enumerable.Range(0, includeJokers ? 54 : 52).Select(id => new Card
                        {
                            DeckId = deck.Id,
                            Id = id,
                            Flipped = true,
                        }).Aggregate(ImmutableStack<Card>.Empty, (s, e) => s.Push(e)),
                    },
                }
            ];

        public static IEnumerable<Placement<Point>> FiftyTwoCardPickUp(Deck deck, Point center, bool includeJokers = true) =>
            Enumerable.Range(0, includeJokers ? 54 : 52).Select(id => (Placement<Point>)new CardPlacement<Point>
            {
                Point = new((int)Random.Shared.NextDoubleNormal(center.X, center.X / 5), (int)Random.Shared.NextDoubleNormal(center.Y, center.Y / 5)),
                Card = new Card
                {
                    DeckId = deck.Id,
                    Id = id,
                    Flipped = Random.Shared.Next(0, 2) == 0,
                },
            });

        public static IEnumerable<Placement<Point>> FreeCell(Deck deck, Point center)
        {
            var shuffled = Enumerable.Range(0, 52)
                .Select(id => new Card { DeckId = deck.Id, Id = id })
                .Shuffle();

            ImmutableStack<Card>[] piles = [[], [], [], [], [], [], [], []];
            for (var i = 0; i < shuffled.Count; i++)
            {
                piles[i % piles.Length] = piles[i % piles.Length].Push(shuffled[i]);
            }

            var cardW = Renderer.CardSize.Width;
            var gapXY = cardW / 8;
            var stride = cardW + gapXY;
            var leftX = center.X - (piles.Length * stride - gapXY) / 2;

            for (var p = 0; p < piles.Length; p++)
            {
                yield return new PilePlacement<Point>
                {
                    Point = new(leftX + p * stride, center.Y),
                    Pile = new Stack { Cards = piles[p], Direction = Direction.Bottom },
                };
            }
        }

        public static IEnumerable<Placement<Point>> Klondike(Deck deck, Point center)
        {
            var shuffled = Enumerable.Range(0, 52)
                .Select(id => new Card { DeckId = deck.Id, Id = id, Flipped = true })
                .Shuffle();

            ImmutableStack<Card>[] piles = [[], [], [], [], [], [], []];
            for (var p = 0; p < piles.Length; p++)
            {
                for (var i = 0; i <= p; i++)
                {
                    var card = shuffled[^1];
                    piles[p] = piles[p].Push(i == p ? card with { Flipped = false } : card);
                    shuffled.RemoveAt(shuffled.Count - 1);
                }
            }

            var cardW = Renderer.CardSize.Width;
            var gapXY = cardW / 8;
            var stride = cardW + gapXY;
            var leftX = center.X - (piles.Length * stride - gapXY) / 2;
            var tableauY = center.Y;
            var upperRow = tableauY - (Renderer.CardSize.Height + gapXY);

            for (var p = 0; p < piles.Length; p++)
            {
                yield return new PilePlacement<Point>
                {
                    Point = new(leftX + p * stride, tableauY),
                    Pile = new Stack { Cards = piles[p], Direction = Direction.Bottom },
                };
            }

            yield return new CardPlacement<Point>
            {
                Point = new(leftX + stride, upperRow),
                Card = shuffled[^1] with { Flipped = false },
            };

            shuffled.RemoveAt(shuffled.Count - 1);

            yield return new PilePlacement<Point>
            {
                Point = new(leftX, upperRow),
                Pile = new Pile { Cards = shuffled.Aggregate(ImmutableStack<Card>.Empty, (s, c) => s.Push(c)) },
            };
        }

        public static IEnumerable<Placement<Point>> Pyramid(Deck deck, Point center)
        {
            var shuffled = Enumerable.Range(0, 52)
                .Select(id => new Card { DeckId = deck.Id, Id = id })
                .Shuffle();

            var cardW = Renderer.CardSize.Width;
            var cardH = Renderer.CardSize.Height;
            var gapXY = cardW / 8;
            var strideX = cardW + gapXY;
            var strideY = cardH / 2;
            var topY = center.Y - (7 * strideY - gapXY) / 2;
            var bottomRow = topY + 9 * strideY + gapXY;

            for (var row = 0; row < 7; row++)
            {
                var rowOffset = -(row * strideX + cardW) / 2;
                for (var col = 0; col <= row; col++)
                {
                    yield return new CardPlacement<Point>
                    {
                        Point = new(
                            center.X + rowOffset + col * strideX,
                            topY + row * strideY),
                        Card = shuffled[^1],
                    };
                    shuffled.RemoveAt(shuffled.Count - 1);
                }
            }

            yield return new CardPlacement<Point>
            {
                Point = new(center.X - (2 * strideX - gapXY) / 2 + strideX, bottomRow),
                Card = shuffled[^1] with { Flipped = false },
            };

            shuffled.RemoveAt(shuffled.Count - 1);

            yield return new PilePlacement<Point>
            {
                Point = new(center.X - (2 * strideX - gapXY) / 2, bottomRow),
                Pile = new Pile { Cards = shuffled.Aggregate(ImmutableStack<Card>.Empty, (s, c) => s.Push(c with { Flipped = true })) },
            };
        }

        public static IEnumerable<Placement<Point>> Spider(Deck deck, Point center) => Spider(deck, deck, center);

        public static IEnumerable<Placement<Point>> Spider(Deck deck1, Deck deck2, Point center)
        {
            var shuffled = Enumerable.Range(0, 104)
                .Select(id => new Card { DeckId = id < 52 ? deck1.Id : deck2.Id, Id = id % 52, Flipped = true })
                .Shuffle();

            ImmutableStack<Card>[] piles = [[], [], [], [], [], [], [], [], [], []];
            for (var i = 0; i < 54; i++)
            {
                piles[i % piles.Length] = piles[i % piles.Length].Push(shuffled[^1]);
                shuffled.RemoveAt(shuffled.Count - 1);
            }

            var cardW = Renderer.CardSize.Width;
            var gapXY = cardW / 8;
            var stride = cardW + gapXY;
            var leftX = center.X - (piles.Length * stride - gapXY) / 2;

            for (var p = 0; p < piles.Length; p++)
            {
                yield return new PilePlacement<Point>
                {
                    Point = new(leftX + p * stride, center.Y),
                    Pile = new Stack { Cards = piles[p].Pop(out var last).Push(last with { Flipped = false }), Direction = Direction.Bottom },
                };
            }

            yield return new PilePlacement<Point>
            {
                Point = new(leftX, center.Y - Renderer.CardSize.Height - gapXY),
                Pile = new Pile { Cards = shuffled.Aggregate(ImmutableStack<Card>.Empty, (s, c) => s.Push(c)) },
            };
        }

        public static IEnumerable<Placement<Point>> Golf(Deck deck, Point center)
        {
            var shuffled = Enumerable.Range(0, 52)
                .Select(id => new Card { DeckId = deck.Id, Id = id })
                .Shuffle();

            var cardW = Renderer.CardSize.Width;
            var cardH = Renderer.CardSize.Height;
            var gapXY = cardW / 8;
            var stackY = cardH / 4;
            var stride = cardW + gapXY;
            var leftX = center.X - (7 * stride - gapXY) / 2;
            for (var col = 0; col < 7; col++)
            {
                var cards = shuffled.Skip(col * 5).Take(5)
                    .Aggregate(ImmutableStack<Card>.Empty, (s, c) => s.Push(c));

                yield return new PilePlacement<Point>
                {
                    Point = new(leftX + col * stride, center.Y - (Renderer.CardSize.Height + stackY * 5)),
                    Pile = new Stack { Cards = cards, Direction = Direction.Bottom },
                };
            }

            yield return new CardPlacement<Point>
            {
                Point = new(center.X - (2 * stride - gapXY) / 2 + stride, center.Y),
                Card = shuffled[35],
            };

            var stock = shuffled.Skip(36)
                .Select(c => c with { Flipped = true })
                .Aggregate(ImmutableStack<Card>.Empty, (s, c) => s.Push(c));

            yield return new PilePlacement<Point>
            {
                Point = new(center.X - (2 * stride - gapXY) / 2, center.Y),
                Pile = new Pile { Cards = stock },
            };
        }
    }
}
