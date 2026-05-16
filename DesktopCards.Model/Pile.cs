namespace DesktopCards.Model
{
    using System.Collections.Immutable;
    using System.Text.Json.Serialization;

    [JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
    [JsonDerivedType(typeof(Pile), "pile")]
    [JsonDerivedType(typeof(Stack), "stack")]
    public record class Pile
    {
        public ImmutableList<Card> Cards { get; init; } = [];
    }
}
