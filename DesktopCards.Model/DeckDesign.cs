namespace DesktopCards.Model
{
    public record class DeckDesign
    {
        public required string Style { get; init; }

        public required string CardBack { get; init; }
    }
}
