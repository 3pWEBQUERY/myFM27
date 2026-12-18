using System;

namespace FootballLegacy.Simulation.Match
{
    // Tabellen der Schnellsimulation nach V13.
    public sealed partial class MatchRules
    {
        // Gewicht je Position in der Reihenfolge der Positionen.
        internal int[] QuickBuildWeight, QuickThreatWeight, QuickStopWeight, QuickShootWeight, QuickAssistWeight, QuickFoulWeight;
        // Wirkung der Teamanweisungen je Stufe in Promille.
        internal int[] QuickMentalityThreat, QuickMentalityStop, QuickTempoChance, QuickTempoBuild, QuickTempoDrain, QuickPassLengthBuild, QuickPassLengthThreat,
            QuickPassLengthOffside;
        internal int[] QuickWidthHeader, QuickBuildUpHeader, QuickPressBuild, QuickPressFoul, QuickPressDrain, QuickPressHeightBuild, QuickPressHeightThreat;
        internal int[] QuickLineOffside, QuickLineThreat, QuickHardnessFoul, QuickHardnessCard, QuickHardnessStop;
        internal int[] QuickZoneOpen, QuickZoneSet, QuickPitchBuild, QuickDrain;
        // Summe der Gewichte der ersten Formation. Sie ist der Bezug: Eine Formation mit mehr Verteidigern verteidigt stärker.
        internal long QuickBuildSum, QuickThreatSum, QuickStopSum;

        private void LoadQuick()
        {
            const int Positions = (int)Position.Striker + 1;
            QuickBuildWeight = Take("QuickBuildWeight", Positions, 0, 100);
            QuickThreatWeight = Take("QuickThreatWeight", Positions, 0, 100);
            QuickStopWeight = Take("QuickStopWeight", Positions, 0, 100);
            QuickShootWeight = Take("QuickShootWeight", Positions, 0, 100);
            QuickAssistWeight = Take("QuickAssistWeight", Positions, 0, 100);
            QuickFoulWeight = Take("QuickFoulWeight", Positions, 0, 100);
            QuickMentalityThreat = Take("QuickMentalityThreat", 5, -500, 500);
            QuickMentalityStop = Take("QuickMentalityStop", 5, -500, 500);
            QuickTempoChance = Take("QuickTempoChance", 3, -500, 500);
            QuickTempoBuild = Take("QuickTempoBuild", 3, -500, 500);
            QuickTempoDrain = Take("QuickTempoDrain", 3, -500, 500);
            QuickPassLengthBuild = Take("QuickPassLengthBuild", 3, -500, 500);
            QuickPassLengthThreat = Take("QuickPassLengthThreat", 3, -500, 500);
            QuickPassLengthOffside = Take("QuickPassLengthOffside", 3, -900, 900);
            QuickWidthHeader = Take("QuickWidthHeader", 3, -900, 900);
            QuickBuildUpHeader = Take("QuickBuildUpHeader", 3, -900, 900);
            QuickPressBuild = Take("QuickPressBuild", 3, -500, 500);
            QuickPressFoul = Take("QuickPressFoul", 3, -900, 900);
            QuickPressDrain = Take("QuickPressDrain", 3, -500, 500);
            QuickPressHeightBuild = Take("QuickPressHeightBuild", 3, -500, 500);
            QuickPressHeightThreat = Take("QuickPressHeightThreat", 3, -500, 500);
            QuickLineOffside = Take("QuickLineOffside", 3, -900, 900);
            QuickLineThreat = Take("QuickLineThreat", 3, -500, 500);
            QuickHardnessFoul = Take("QuickHardnessFoul", 3, -900, 900);
            QuickHardnessCard = Take("QuickHardnessCard", 3, -900, 900);
            QuickHardnessStop = Take("QuickHardnessStop", 3, -500, 500);
            QuickZoneOpen = Take("QuickZoneOpen", 6, 0, 1000);
            QuickZoneSet = Take("QuickZoneSet", 6, 0, 1000);
            QuickPitchBuild = Take("QuickPitchBuild", 3, -500, 0);
            QuickDrain = Take("QuickDrain", 2, 0, 100_000);
            foreach (var (name, zones) in new[] { ("QuickZoneOpen", QuickZoneOpen), ("QuickZoneSet", QuickZoneSet) })
            {
                int sum = 0;
                foreach (int share in zones) sum += share;
                if (sum != 1000) throw new FormatException($"«{name}» muss zusammen 1000 Promille ergeben.");
            }
            // Anteile dürfen nicht negativ sein, zusammengehörige Promillewerte ergeben höchstens das Ganze.
            foreach (P share in new[] { P.QuickChance, P.QuickCorner, P.QuickFoul, P.QuickFoulAttack, P.QuickOffside, P.QuickYellow, P.QuickRed,
                P.QuickSecondYellow, P.QuickPenalty, P.QuickFreeKickShot, P.QuickFreeKickCross, P.QuickFreeKickBlocked, P.QuickCornerShot,
                P.QuickCornerAfterShot, P.QuickHeader, P.QuickSetHeader, P.QuickGoal, P.QuickSaved, P.QuickBlocked, P.QuickPenaltySaved,
                P.QuickAssist, P.QuickTired, P.QuickTimeWasting, P.QuickOffsideCost, P.QuickCrowd, P.QuickAwayPitch, P.QuickPossession, P.QuickChanceSlope,
                P.QuickFinishSlope })
                if (V[(int)share] < 0) throw new FormatException($"«{share}» darf nicht negativ sein.");
            if (V[(int)P.QuickTimeWasting] > 500) throw new FormatException("«QuickTimeWasting» liegt ausserhalb von 0 bis 500.");
            if (V[(int)P.QuickPhases] < 1 || V[(int)P.QuickPhases] > 60) throw new FormatException("«QuickPhases» liegt ausserhalb von 1 bis 60.");
            if (V[(int)P.QuickSaved] + V[(int)P.QuickBlocked] > 1000 || V[(int)P.QuickPenaltySaved] > 1000
                || V[(int)P.QuickSaved] + V[(int)P.QuickFreeKickBlocked] > 1000)
                throw new FormatException("Gehaltene und geblockte Schüsse der Schnellsimulation ergeben zusammen höchstens 1000 Promille.");
            if (V[(int)P.QuickPenalty] + V[(int)P.QuickFreeKickShot] + V[(int)P.QuickFreeKickCross] > 1000)
                throw new FormatException("Strafstoss, Freistossschuss und Freistossflanke der Schnellsimulation ergeben zusammen höchstens 1000 Promille.");
            var reference = Tactics.Formations[0];
            foreach (var position in reference.Positions)
            {
                QuickBuildSum += QuickBuildWeight[(int)position];
                QuickThreatSum += QuickThreatWeight[(int)position];
                QuickStopSum += QuickStopWeight[(int)position];
            }
            if (QuickBuildSum == 0 || QuickThreatSum == 0 || QuickStopSum == 0)
                throw new FormatException("Die Gewichte der Schnellsimulation ergeben für die erste Formation null.");
        }
    }
}
