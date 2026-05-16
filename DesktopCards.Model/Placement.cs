namespace DesktopCards.Model
{
    using DesktopCards.Model.Serialization;

    [JsonGenericPolymorphic(TypeDiscriminatorPropertyName = "$type")]
    [JsonGenericDerivedType(typeof(PilePlacement<>), "pile")]
    [JsonGenericDerivedType(typeof(CardPlacement<>), "card")]
    public record class Placement<TPoint>
    {
        public required TPoint Point { get; init; }
    }

    public record class CardPlacement<TPoint> : Placement<TPoint>
    {
        public required Card Card { get; init; }
    }

    public record class PilePlacement<TPoint> : Placement<TPoint>
    {
        public required Pile Pile { get; init; }
    }
}
