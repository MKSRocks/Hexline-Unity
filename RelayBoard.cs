using System.Collections.Generic;

namespace MKS.Hexline
{
    // Axial coordinates on a 7 by 5 parallelogram. A turn advances the laser phase.
    public sealed class RelayBoard
    {
        public const int Width = 7, Count = 35, Budget = 16;
        public const string Tiles = "S..#..R" + ".#A.B#." + "..B#A.." + ".#A.B#." + "R..#..E";
        public int Cell { get; private set; }
        public int Keys { get; private set; }
        public int Turn { get; private set; }
        public bool Won { get { return Cell == 34 && Keys == 3; } }
        public bool Lost { get { return Turn >= Budget && !Won; } }

        public static bool Hot(int cell, int turn)
        {
            return Tiles[cell] == (turn % 2 == 0 ? 'A' : 'B');
        }

        public bool Legal(int next)
        {
            if (Won || Lost || next < 0 || next >= Count || Tiles[next] == '#' || Hot(next, Turn + 1))
                return false;
            int q = next % Width - Cell % Width, r = next / Width - Cell / Width;
            // Staying in place is a legal wait unless the floor fires next turn.
            return System.Math.Abs(q) <= 1 && System.Math.Abs(r) <= 1 && System.Math.Abs(q + r) <= 1;
        }

        public bool Move(int next)
        {
            if (!Legal(next)) return false;
            Cell = next;
            Turn++;
            if (next == 6) Keys |= 1;
            if (next == 28) Keys |= 2;
            return true;
        }

        // Earlier visits dominate later ones only at equal phase and relay mask.
        public int Hint()
        {
            var queue = new Queue<RelayBoard>();
            var seen = new HashSet<int>();
            queue.Enqueue(this);
            while (queue.Count > 0)
            {
                var state = queue.Dequeue();
                if (state.Won) return state.firstStep;
                int id = (state.Keys * 2 + state.Turn % 2) * Count + state.Cell;
                if (!seen.Add(id)) continue;
                for (int i = 0; i < Count; i++)
                {
                    if (!state.Legal(i)) continue;
                    var child = (RelayBoard)state.MemberwiseClone();
                    child.firstStep = state == this ? i : state.firstStep;
                    child.Move(i);
                    queue.Enqueue(child);
                }
            }
            return -1;
        }

        private int firstStep = -1;
    }
}
