using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TempleOfDoom.Domain
{
    public interface IDoorVisitor
    {
        void VisitBase(BaseDoor door);
        void VisitColored(ColoredDoor door);
        void VisitToggle(ToggleDoor door);
        void VisitClosingGate(ClosingGate door);
        void VisitOpenOnOdd(OpenOnOddDoor door);
        void VisitOpenOnStones(OpenOnStonesDoor door);

    }
}
