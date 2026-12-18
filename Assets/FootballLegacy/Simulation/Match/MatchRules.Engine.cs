using System;

namespace FootballLegacy.Simulation.Match
{
    public sealed partial class MatchRules
    {
        internal int[] V;
        internal int[] MentalityAdvance, MentalityCommit, MentalityRisk, MentalityShot, WidthScale, LineGap, LineHigh, PressLine;
        internal int[] TempoHold, TempoWait, TempoDribble, BuildUpWide, HardnessWill, HardnessFoul, HardnessSeverity, PressCommit, MentalityDefend;
        internal int[] CornerDepth, CornerSide, Xg;
        internal int JumpBase, JumpPoint, KeeperArmUp;

        private void LoadEngine()
        {
            const int Wide = 100_000_000;
            MentalityAdvance = Take("MentalityAdvance", 5, -30, 30);
            MentalityCommit = Take("MentalityCommit", 5, 0, 3000);
            MentalityRisk = Take("MentalityRisk", 5, -600, 600);
            MentalityShot = Take("MentalityShot", 5, -900, 2000);
            MentalityDefend = Take("MentalityDefend", 5, 500, 2000);
            WidthScale = Take("WidthScale", 3, 300, 1200);
            LineGap = Take("LineGap", 3, 5, 50);
            LineHigh = Take("LineHigh", 3, -45, 20);
            PressLine = Take("PressLine", 3, -53, 53);
            TempoHold = Take("TempoHold", 3, -200, 200);
            TempoWait = Take("TempoWait", 3, 0, 200);
            TempoDribble = Take("TempoDribble", 3, -200, 200);
            BuildUpWide = Take("BuildUpWide", 3, -200, 200);
            HardnessWill = Take("HardnessWill", 3, -500, 500);
            PressCommit = Take("PressCommit", 3, -500, 500);
            HardnessFoul = Take("HardnessFoul", 3, -500, 500);
            HardnessSeverity = Take("HardnessSeverity", 3, -500, 500);
            JumpBase = One("JumpBase", 0, 1000);
            JumpPoint = One("JumpPoint", 0, 100);
            KeeperArmUp = One("KeeperArmUp", 0, 1000);
            CornerDepth = Take("CornerDepth", 6, 5, 300);
            CornerSide = Take("CornerSide", 6, -300, 300);
            Xg = Take("Xg", 9, 0, 1000);
            string[] names = Enum.GetNames(typeof(P));
            V = new int[names.Length];
            for (int i = 0; i < names.Length; i++) V[(int)Enum.Parse(typeof(P), names[i])] = One(names[i], -Wide, Wide);
            foreach (P positive in new[] { P.PassPace, P.TouchGapError, P.DribbleGapSpeed, P.ThreatSpread, P.WallSize, P.RestartMax })
                if (V[(int)positive] <= 0) throw new FormatException($"«{positive}» muss positiv sein.");
            if (V[(int)P.BackDepth] >= 40) throw new FormatException("«BackDepth» muss unter 40 liegen.");
        }

        // Höhe in mm, die der Kopf im Sprung erreicht.
        internal int JumpTop(Actor actor) => actor.Profile.HeightCm * 10 + JumpBase + actor.Skill(PlayerAttribute.Jumping) * JumpPoint;
        internal int HeadReach(Actor actor) => JumpTop(actor) * (Pitch.Metre / 1000);
        internal int KeeperReachHigh(Actor actor) => (JumpTop(actor) + KeeperArmUp) * (Pitch.Metre / 1000);
    }
}
