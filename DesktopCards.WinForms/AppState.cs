namespace DesktopCards.WinForms
{
    using System.Drawing;
    using DesktopCards.Model;

    public record class AppState : GameState<Point>
    {
        public required Point BoxPosition { get; init; }
    }
}
