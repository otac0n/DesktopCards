namespace DesktopCards.Model
{
    public record class Deck
    {
        public required int Id { get; init; }

        public required CardDesign Design { get; init; }
    }
}
