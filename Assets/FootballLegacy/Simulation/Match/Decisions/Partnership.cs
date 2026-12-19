using System;
using System.IO;
using System.Linq;

namespace FootballLegacy.Simulation
{
    internal sealed partial class MatchPlayer
    {
        internal TeamPractice CompletedPractice;
        // Bei jedem Wechsel der Besetzung oder Formation neu zuordnen.
        internal readonly byte[] Partnership = new byte[11];

        internal int CoordinationWith(int mateIndex)
        {
            int slot = mateIndex - 11 * Side;
            return (uint)slot < 11 && mateIndex != Index ? Partnership[slot] : 0;
        }
    }

    // Der gespeicherte Stand enthält ganze Minuten pro Formation und Spielerpaar.
    // Nur der Verein behält die Werte. Plätze der Aufstellung sind austauschbar.
    internal sealed class TeamPractice
    {
        internal const int Limit = 540;
        private readonly int[] ids;
        private readonly ushort[,] shapes;
        private readonly ushort[,] pairs;
        internal static TeamPractice Empty { get; } = new TeamPractice(0);
        internal int Count => ids.Length;

        private TeamPractice(int count)
        {
            ids = new int[count];
            shapes = new ushort[count, 3];
            pairs = new ushort[count, count];
        }

        internal int WithFormation(int id, int formation)
        {
            int i = Array.BinarySearch(ids, id);
            return i < 0 ? 0 : shapes[i, formation];
        }

        internal int Shared(int a, int b)
        {
            int i = Array.BinarySearch(ids, a), j = Array.BinarySearch(ids, b);
            return i < 0 || j < 0 ? 0 : pairs[Math.Max(i, j), Math.Min(i, j)];
        }

        private int Total(int i) => shapes[i, 0] + shapes[i, 1] + shapes[i, 2];

        internal int Coordination(MatchPlayer a, MatchPlayer b, int formation)
        {
            int shared = Shared(a.PersonId, b.PersonId);
            if (shared == 0) return 0;
            int familiar = Math.Min(270, Math.Min(WithFormation(a.PersonId, formation),
                WithFormation(b.PersonId, formation)));
            if (familiar == 0) return 0;
            int teamwork = a.Skill(PlayerAttribute.Teamwork) + b.Skill(PlayerAttribute.Teamwork);
            // Gleiche Gewichtung von gemeinsamer Spielzeit und Erfahrung
            // in der Grundordnung. Teamwork verstärkt die Wirkung beider.
            return 1 + (shared + 2 * familiar) * (36 + teamwork) / (4 * 2 * Limit);
        }

        internal static TeamPractice Complete(TeamPractice prior, int[] roster,
            int[,] formationTicks, int[,] pairTicks)
        {
            const int minute = 60 * MatchMath.Hertz;
            var used = Enumerable.Range(0, roster.Length).Where(i =>
                prior.WithFormation(roster[i], 0) + prior.WithFormation(roster[i], 1) +
                prior.WithFormation(roster[i], 2) > 0 || formationTicks[i, 0] >= minute ||
                formationTicks[i, 1] >= minute || formationTicks[i, 2] >= minute).ToArray();
            var result = new TeamPractice(used.Length);
            for (int i = 0; i < used.Length; i++)
            {
                int a = used[i], id = roster[a];
                result.ids[i] = id;
                for (int f = 0; f < 3; f++)
                    result.shapes[i, f] = (ushort)Math.Min(Limit,
                        prior.WithFormation(id, f) + formationTicks[a, f] / minute);
                for (int j = 0; j < i; j++)
                {
                    int b = used[j];
                    int limit = Math.Min(Limit, Math.Min(result.Total(i), result.Total(j)));
                    result.pairs[i, j] = (ushort)Math.Min(limit,
                        prior.Shared(id, roster[b]) + pairTicks[a, b] / minute);
                }
            }
            return result;
        }

        internal void Write(BinaryWriter writer)
        {
            writer.Write(checked((byte)Count));
            for (int i = 0; i < Count; i++)
            {
                writer.Write(ids[i]);
                for (int f = 0; f < 3; f++) writer.Write(shapes[i, f]);
            }
            for (int i = 1; i < Count; i++)
                for (int j = 0; j < i; j++) writer.Write(pairs[i, j]);
        }

        internal static TeamPractice Read(BinaryReader reader)
        {
            int count = reader.ReadByte();
            if (count < 1 || count > 25) throw Invalid();
            var result = new TeamPractice(count);
            for (int i = 0; i < count; i++)
            {
                int id = reader.ReadInt32();
                if (id <= (i == 0 ? 0 : result.ids[i - 1])) throw Invalid();
                result.ids[i] = id;
                for (int f = 0; f < 3; f++)
                {
                    ushort value = reader.ReadUInt16();
                    if (value > Limit) throw Invalid();
                    result.shapes[i, f] = value;
                }
                if (result.Total(i) == 0) throw Invalid();
            }
            for (int i = 1; i < count; i++)
            for (int j = 0; j < i; j++)
            {
                ushort value = reader.ReadUInt16();
                if (value > Limit || value > result.Total(i) || value > result.Total(j)) throw Invalid();
                result.pairs[i, j] = value;
            }
            return result;
        }

        private static ArgumentException Invalid() => new ArgumentException("Ungültige Einsatzzeiten.");
    }

    // Zwischen zwei Änderungen der Aufstellung, der Formation oder der
    // Spielerzahl ist die Besetzung konstant. Die Zeit wird einmal verbucht.
    internal sealed class PracticeClock
    {
        private readonly int[] ids;
        private readonly TeamPractice prior;
        private readonly int[,] formations, pairs;
        private int last;

        internal PracticeClock(int[] roster, TeamPractice prior)
        {
            ids = roster.OrderBy(id => id).ToArray();
            this.prior = prior;
            formations = new int[ids.Length, 3];
            pairs = new int[ids.Length, ids.Length];
        }

        internal void Add(MatchPlayer[] players, int side, int formation, int tick)
        {
            int elapsed = tick - last;
            if (elapsed <= 0) return;
            last = tick;
            Span<int> active = stackalloc int[11];
            int count = 0;
            for (int slot = 0; slot < 11; slot++)
            {
                var p = players[side * 11 + slot];
                if (!p.Active) continue;
                int i = Array.BinarySearch(ids, p.PersonId);
                formations[i, formation] += elapsed;
                for (int k = 0; k < count; k++)
                {
                    int j = active[k];
                    pairs[Math.Max(i, j), Math.Min(i, j)] += elapsed;
                }
                active[count++] = i;
            }
        }

        internal TeamPractice Complete() => TeamPractice.Complete(prior, ids, formations, pairs);
    }

    public sealed partial class MatchEngine
    {
        private readonly PracticeClock[] practice = new PracticeClock[2];

        private TacticalHistory History(int side) => side == 0 ? setup.HomeHistory : setup.AwayHistory;

        private void AccumulatePractice(int side) =>
            practice[side].Add(Players, side, plans[side].Formation, fieldTicks);

        private void AssignPartnerships(int side)
        {
            var past = History(side).Practice;
            if (past.Count == 0) return;
            for (int i = 0; i < 11; i++)
            {
                var a = Players[side * 11 + i];
                for (int j = 0; j < i; j++)
                {
                    var b = Players[side * 11 + j];
                    int value = a.Active && b.Active ? past.Coordination(a, b, plans[side].Formation) : 0;
                    a.Partnership[j] = b.Partnership[i] = (byte)value;
                }
            }
        }

        private void CompletePractice()
        {
            for (int side = 0; side < 2; side++)
            {
                AccumulatePractice(side);
                var completed = practice[side].Complete();
                foreach (var p in participants)
                    if (p.Side == side) p.CompletedPractice = completed;
            }
        }
    }
}
