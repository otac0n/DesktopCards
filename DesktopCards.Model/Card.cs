namespace DesktopCards.Model
{
    using System.Text.Json.Serialization;

    public record class Card
    {
        public required int DeckId { get; init; }

        public required int Id { get; init; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public bool Flipped { get; init; }

        [JsonIgnore]
        public int Rank => this.Id >= 52 ? 0 : this.Id % 13 + 1;

        [JsonIgnore]
        public Suit Suit => this.Id >= 52 ? Suit.None : (Suit)(this.Id / 13 + 1);
    }
}
