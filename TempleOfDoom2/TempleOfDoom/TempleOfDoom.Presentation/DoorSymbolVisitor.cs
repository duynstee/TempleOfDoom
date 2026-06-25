using TempleOfDoom.Domain;

namespace TempleOfDoom.Presentation
{
    public class DoorSymbolVisitor : IDoorVisitor
    {
        public char Symbol { get; private set; }
        public ConsoleColor Color { get; private set; } = ConsoleColor.Gray;
        private bool _horizontal;

        public DoorSymbolVisitor(bool horizontal)
        {
            _horizontal = horizontal;
            Symbol = horizontal ? '=' : '|';   // standaard deur-uiterlijk
        }

        public void VisitBase(BaseDoor d) { }

        public void VisitColored(ColoredDoor d)
        {
            Color = ColorFor(d._color);
        }

        public void VisitToggle(ToggleDoor d)
        {
            Symbol = '\u22A5';   // ⊥
        }

        public void VisitClosingGate(ClosingGate d)
        {
            Symbol = '\u2229';   // ∩
        }

        public void VisitOpenOnOdd(OpenOnOddDoor d) { }
        public void VisitOpenOnStones(OpenOnStonesDoor d) { }

        private ConsoleColor ColorFor(string color) => color switch
        {
            "red" => ConsoleColor.Red,
            "green" => ConsoleColor.Green,
            "blue" => ConsoleColor.Blue,
            _ => ConsoleColor.Gray
        };
    }
}
