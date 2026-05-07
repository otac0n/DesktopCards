namespace DesktopCards.Model
{
    public record class StackItem
    {
    }

    public record class CardItem : StackItem
    {
        public required Card Card { get; init; }
    }

    public record class SubStack : StackItem
    {
        public required Stack Stack { get; init; }
    }
}
