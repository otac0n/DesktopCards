namespace DesktopCards.Model
{
    using System.Collections.Immutable;

    public record class Pile
    {
        public ImmutableList<Card> Cards { get; init; } = [];
    }
}
