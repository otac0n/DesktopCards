// Copyright © John Gietzen. All Rights Reserved. This source is subject to the MIT license. Please see license.md for more information.

namespace DesktopCards.Model
{
    using System.Collections.Immutable;

    public record GameState<TPoint>
    {
        public required ImmutableDictionary<int, Deck> Decks { get; init; }

        public required ImmutableList<Placement<TPoint>> Placements { get; init; } = [];

        public ImmutableList<Placement<TPoint>> Held { get; init; } = [];
    }
}
