namespace DesktopCards.Model
{
    public record class CardDesign
    {
        public required string Style { get; init; }

        public required string CardBack { get; init; }
    }
}
