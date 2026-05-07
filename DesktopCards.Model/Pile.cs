namespace DesktopCards.Model
{
    using System.Collections.Immutable;

    public record class Pile
    {
        public ImmutableStack<Card> Cards { get; init; } = [];
    }
}
