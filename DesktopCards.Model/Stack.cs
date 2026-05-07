namespace DesktopCards.Model
{
    public record class Stack : Pile
    {
        public required Direction Direction { get; init; }
    }
}
