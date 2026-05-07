namespace DesktopCards.Model
{
    public record class Card
    {
        public required int DeckId { get; init; }

        public required int Id { get; init; }

        public bool Flipped { get; init; }

        public int Rank => this.Id >= 52 ? 0 : this.Id % 13 + 1;

        public Suit Suit => this.Id >= 52 ? Suit.None : (Suit)(this.Id / 13 + 1);
    }
}
